using System.Collections;
using System.Collections.Generic;
using System.Net.Http;
using UnityEngine;


// 敵キャラクターの行動を制御するクラス
public class enemyaction : MonoBehaviour
{
    public static enemyaction Ins { get; private set; }
    // この敵が現在行動中かどうかを示すフラグ

    // --- マジックナンバー対策の定数 ---
    private const int SELF_DIE_INDEX = 2;        // このスクリプトが対象とする敵のDie配列添字
    private const int ALLY_DIE_INDEX = 1;         // 回復対象となる味方のDie配列添字

    private const int RANDOM_ACTION_MIN = 0;      // 行動抽選の乱数最小値
    private const int RANDOM_ACTION_MAX = 110;    // 行動抽選の乱数最大値（exclusive）
    private const int HEAL_ACTION_THRESHOLD = 50; // これを超えたら回復行動、以下なら攻撃行動

    private const int ATTACK_VALUE_LOW_THRESHOLD = 50; // atackがこの値未満かどうかで減少量を分岐
    private const int ATTACK_DECREASE_LOW = 10;         // atackが閾値未満のときの減少量
    private const int ATTACK_DECREASE_HIGH = 20;        // atackが閾値以上のときの減少量

    private const int HEAL_AUDIO_CLIP_INDEX = 1;  // 回復音のクリップ添字


    [SerializeField, HideInInspector] Createmaneger EnemyCreate;

    // このスクリプトがアタッチされている敵オブジェクト
    [SerializeField] public GameObject enemy;
    // 敵の音声データ（ScriptableObject）
    [SerializeField] public ScriptObj_audio enemy_audio;

    // 敵の音声を再生するためのAudioSource
    [SerializeField] public AudioSource enemy_audioSource;

    [SerializeField] public int Random_action;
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

        if (Gamemaneger.Instance.Die[SELF_DIE_INDEX]) return;
        // 攻撃値が0未満にならないように補正
        if (Gamemaneger.Instance.atack < 0)
        {
            Gamemaneger.Instance.atack = 0;
        }

        // ゲームマネージャーのisactionフラグによって敵の行動を制御
        switch (Gamemaneger.Instance.isaction)
        {
            case true:
                // 0〜100の乱数を生成し、行動を分岐
                Random_action = Random.Range(RANDOM_ACTION_MIN, RANDOM_ACTION_MAX);

                if (Random_action > HEAL_ACTION_THRESHOLD && Gamemaneger.Instance.Die[ALLY_DIE_INDEX] == false)
                {
                    setactiv.Ins.HP_particle2.Play(); // 回復エフェクトを再生

                    isaction = true;
                    if (Gamemaneger.Instance.atack < ATTACK_VALUE_LOW_THRESHOLD)
                    {
                        Gamemaneger.Instance.atack -= ATTACK_DECREASE_LOW;
                    }
                    else
                    {
                        Gamemaneger.Instance.atack -= ATTACK_DECREASE_HIGH;
                    }
                    // 回復行動：値を減らし、回復音を再生

                    enemyHP.EnemyAction = EnemyAction.Kaihuku;
                    Gamemaneger.Instance.Enemykaihuku = true; // 敵の回復フラグをオン
                    enemy_audioSource.clip = enemy_audio.enemyatack_audioClip[HEAL_AUDIO_CLIP_INDEX]; // 回復音をセット
                    enemy_audioSource.Play(); // 回復音を再生
                    Gamemaneger.Instance.isaction = false;// 行動終了
                    Gamemaneger.Instance.bgmvolume = Gamemaneger.Instance.maxbgmvolume;

                    return;

                }

                if (Random_action <= HEAL_ACTION_THRESHOLD && Gamemaneger.Instance.Die[ALLY_DIE_INDEX] == false)
                {
                    EnemyCreate.EnemyAtack.Play();
                    //敵のターン
                    Gamemaneger.Instance.Turn = true;
                    Gamemaneger.Instance.isdamage = true;
                    Gamemaneger.Instance.isaction = false; // 行動終了


                }
                break;
            case false:

                // 行動しない場合は乱数を0にリセット
                Random_action = 0;
                break;

        }
    }
}