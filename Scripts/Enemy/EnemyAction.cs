using System.Collections;
using System.Collections.Generic;
using System.Net.Http;
using UnityEngine;

// 敵キャラクターの行動を制御するクラス
public class enemyaction : MonoBehaviour
{
    public static enemyaction Ins { get; private set; }
    // この敵が現在行動中かどうかを示すフラグ


    [SerializeField,HideInInspector]  Createmaneger EnemyCreate;
    
    // このスクリプトがアタッチされている敵オブジェクト
    [SerializeField] public GameObject enemy;
    // 敵の音声データ（ScriptableObject）
    [SerializeField] public ScriptObj_audio enemy_audio;

    // 敵の音声を再生するためのAudioSource
    [SerializeField] public AudioSource enemy_audioSource;

    [SerializeField] public  int Random_action;
    [SerializeField] public bool isaction;

    [SerializeField] EnemyHP enemyHP;

    void Awake()
    {
        if (Ins == null)
        {
            Ins = this;
        }
    
    }
    // Startはゲーム開始時に一度だけ呼ばれる
    void Start()
    {
        // ゲームマネージャーのisactionを初期化（敵の行動フラグをオフにする）
        Gamemaneger.Instance.isaction = false;

        //CreateEnemy取得している
        EnemyCreate = this.gameObject.GetComponent<Createmaneger>();
    }

    // Updateは毎フレーム呼ばれる
    void Update()
    {
       
        if (Gamemaneger.Instance.Die[2]) return;
        // 攻撃値が0未満にならないように補正
        if (Gamemaneger.Instance.atack<0)
        {
                Gamemaneger.Instance.atack=0;
        } 

        // ゲームマネージャーのisactionフラグによって敵の行動を制御
        switch(Gamemaneger.Instance.isaction)
        {
            case true:
                // 0〜100の乱数を生成し、行動を分岐
                Random_action = Random.Range(0,110);

                if (Random_action > 50 && Gamemaneger.Instance.Die[1]==false)
                {
                    setactiv.Ins.HP_particle2.Play(); // 回復エフェクトを再生
                   
                    isaction = true;
                    if (Gamemaneger.Instance.atack < 50)
                    {
                        Gamemaneger.Instance.atack -= 10;
                    }
                    else
                    {
                        Gamemaneger.Instance.atack -= 20;
                    }
                    // 回復行動：値を減らし、回復音を再生

                    enemyHP.EnemyAction = EnemyAction.Kaihuku;
                  Gamemaneger.Instance.Enemykaihuku = true; // 敵の回復フラグをオン
                    enemy_audioSource.clip = enemy_audio.enemyatack_audioClip[1]; // 回復音をセット
                    enemy_audioSource.Play(); // 回復音を再生
                    Gamemaneger.Instance.isaction=false;// 行動終了
                    Gamemaneger.Instance.bgmvolume = Gamemaneger.Instance.maxbgmvolume;

                    return;

                }

                if (Random_action <= 50 && Gamemaneger.Instance.Die[1]==false)
               {
                    EnemyCreate.EnemyAtack.Play();
                    //敵のターン
                    Gamemaneger.Instance.Turn = true;
                    Gamemaneger.Instance.isdamage = true;
                    Gamemaneger.Instance.isaction=false; // 行動終了
                   

                }
                break;
            case false:

                // 行動しない場合は乱数を0にリセット
                Random_action = 0;
                break;
         
        }
    }
}