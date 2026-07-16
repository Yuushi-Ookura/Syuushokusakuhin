using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// =============================
// setactivクラス
// UIやエフェクトの表示・非表示、魔法演出の管理などを行うクラスです。
// =============================
public class setactiv : MonoBehaviour
{
    public static setactiv Ins { get; private set; }

    // 選択画面のUIオブジェクトへの参照
    [SerializeField] GameObject AtackButton;


    // 魔法選択画面のUIオブジェクトへの参照
    [SerializeField] GameObject MazickButton, Zyankenselection;

    // 汎用的に使うUIオブジェクトへの参照（外部からもアクセス可能）
    [SerializeField] public GameObject game3;


    // HP回復時のパーティクルエフェクトへの参照（外部からもアクセス可能）
    [SerializeField] public ParticleSystem HP_particle;
    [SerializeField] public ParticleSystem HP_particle2;
    [SerializeField] public ParticleSystem AtackUpParticle;


    // MP回復時のパーティクルエフェクトへの参照（外部からもアクセス可能）
    [SerializeField] public ParticleSystem MP_particle;

    // 魔法演出の経過時間を管理する変数
    [SerializeField] public float time;

    [SerializeField] public GameObject enemys;

    [SerializeField] public float time2;

    void Awake()
    {
        // シングルトンパターンの実装
        if (Ins == null)
        {
            Ins = this;

        }

    }
    // パーティクルエフェクトを非表示にして初期化します。
    void Start()
    {

        time2 = HP_particle.main.duration;


        // MP回復エフェクトを非表示
    }


    // UIやエフェクトの表示・非表示、魔法演出の進行管理を行います。
    void Update()
    {



      
        AtackButton.SetActive(Gamemaneger.Instance.Atack_selection);
        // 魔法選択画面の表示切り替え
        // Gamemaneger.Instance.magic_selectionがtrueなら魔法選択画面を表示
        MazickButton.SetActive(Gamemaneger.Instance.magic_selection);

        Zyankenselection.SetActive(Gamemaneger.Instance.Zyankenselection);

        // 選択画面・魔法選択画面の状態に応じてgame3の表示を切り替え
        switch (Gamemaneger.Instance.Atack_selection, Gamemaneger.Instance.magic_selection)
        {
            case (true, false):
                game3.SetActive(true); // 通常選択時にgame3を表示
                break;
            case (false, true):
                game3.SetActive(true); // 魔法選択時にもgame3を表示
                break;
            case (false, false):
                game3.SetActive(false); // どちらも非選択時は非表示
                break;
        }


        // 魔法演出の進行管理
        // ismagic[0]: MP回復魔法, ismagic[1]: HP回復魔法の発動フラグ,ismagic[2]: 攻撃力アップ魔法の発動フラグ
        switch (Gamemaneger.Instance.ismagic[0], Gamemaneger.Instance.ismagic[1], Gamemaneger.Instance.ismagic[2])
        {
            case (true, false,false):
                // HP回復魔法が発動中
                time += Time.deltaTime; // 経過時間を加算
                //HP_particle.Play(); // HP回復エフェクトを再生
                // HP回復エフェクトの1.5分の1の時間が経過したら処理を進める
                if (time > MP_particle.main.duration/1.5f)
                {

                    Gamemaneger.Instance.isaction = true;

                    Gamemaneger.Instance.ismagic[0] = false; // HP回復魔法フラグをリセット
                    time = default; // 経過時間をリセット
                }
                break;
            case (false, true, false):
                // MP回復魔法が発動中
                time += Time.deltaTime; // 経過時間を加算

                // MP回復エフェクトの1.5分の1の時間が経過したら処理を進める
                if (time >HP_particle.main.duration/1.5f)
                {
                    Gamemaneger.Instance.isaction = true;
                    Gamemaneger.Instance.ismagic[1] = false; // MP回復魔法フラグをリセット
                    time = default; // 経過時間をリセット
                }
                break;
            case (false, false, true):
                time += Time.deltaTime; // 経過時間を加算

                // MP回復エフェクトの1.5分の1の時間が経過したら処理を進める
                if (time > AtackUpParticle.main.duration / 1.5f)
                {
                    Gamemaneger.Instance.isaction = true;
                    Gamemaneger.Instance.ismagic[2] = false; // MP回復魔法フラグをリセット
                    time = default; // 経過時間をリセット
                }
                break;
        }

        if (enemyaction.Ins != null)
        {
            switch (enemyaction.Ins.isaction)
            {
                case true:
                    time += Time.deltaTime;
                    if (time >HP_particle2.main.duration/1.5f)
                    {
                        enemyaction.Ins.isaction = false;
                        Gamemaneger.Instance.bgmvolume = Gamemaneger.Instance.maxbgmvolume;
                        Gamemaneger.Instance.isaction2 = false;
                        Debug.Log("isaction");
                        Gamemaneger.Instance.Enemykaihuku = false;
                        Gamemaneger.Instance.PlayerTrun = true;
                        time = default;
                    }
                    break;
            }
        }
       


    }
}