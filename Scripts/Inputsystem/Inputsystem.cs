using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

// InputsystemクラスはActionButtonを継承し、UI表示制御やテスト機能を管理します。
public class Inputsystem : ActionButton
{
    public static Inputsystem Ins { get; private set; }

    // --- マジックナンバー対策の定数 ---
        // 卒展モードでロードするシーン番号
    private const int ENEMY_SPAWN_RATE_MAX = 100;     // 敵の出現確率を100%にする値（テスト用）
    private const float TIME_SCALE_PAUSED = 0f;       // 一時停止時のTime.timeScale
    private const float TIME_SCALE_NORMAL = 1f;       // 通常時のTime.timeScale
    private const double TIMELINE_RESET_TIME = 0d;    // タイムライン再生位置のリセット値

    // ステータスUIオブジェクト（メイン）
    [SerializeField] PlayableDirector StatacuPanel;
    [SerializeField] GameObject panel, settingPanel;
    [SerializeField] GameObject statasuManeger;
    // ステータスUIオブジェクト（サブ）とレベルアップボタン
    [SerializeField] GameObject StatacuUI2, LV_Upbutton;
    [HideInInspector, SerializeField]
    public bool isstop;

    // UIの表示状態管理フラグ
    [SerializeField] public bool active;


    // スクリプタブルオブジェクト（敵の出現確率設定用）
    [SerializeField] Scriptobj_S rand;


    // メッシュフィルター（インスペクターで非表示）
    [SerializeField, HideInInspector] MeshFilter mesh;


    // メッシュオブジェクト（切り替え用）
    [SerializeField] Mesh Mesh2;


    // メッシュオブジェクト（切り替え用）
    [SerializeField] Mesh Mesh3;

    [SerializeField] AudioSource PlayerMoove;

    [SerializeField] GameObject Buttons, Quest;

    [Header("インプットシステム系")]
    [SerializeField] InputActionAsset PlayerInput;

    private InputAction settingAction;
    private InputAction OpenStats;

    //参照
    [HideInInspector] public bool TaimeLinStop;
    private void Awake()
    {
        if (Ins == null)
        {
            Ins = this;
        }
    }
    // Startは初期化処理
    void Start()
    {
        // 初期状態ではステータスUIを非表示にする
        //StatacuPanel.gameObject.SetActive(false);
        //panel.SetActive(false);
        statasuManeger.SetActive(false);
        Buttons.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        settingAction = PlayerInput.FindAction("settingInput/Settei");
        settingAction.Enable();
        OpenStats = PlayerInput.FindAction("ActivInput/OpenStats");
        OpenStats.Enable();

    }

    // Updateは毎フレーム呼ばれ、入力処理やUI更新を行う

    void Update()
    {
      
        // Iキーまたはコントローラーのボタン2でステータスUIの表示/非表示を切り替え

        // レベルアップ可能な場合、レベルアップボタンを表示
        if (Gamemaneger.Instance.Lv_Up)
        {
            LV_Upbutton.SetActive(true);
        }
        else
        {
            LV_Upbutton.SetActive(false);
        }
        // コントローラーのボタン3でレベルアップ実行
        if (OpenStats.WasPerformedThisFrame())
        {
            isstop = true;

            TaimeLinStop = false;



            switch (active)
            {
                case true:
                    // メインUIを非表示
                    StatacuPanel.Play();
                    Quest.SetActive(false);
                    // サブUIを表示
                    // ゲームの時間を通常に戻す
                    active = false;



                    break;
                case false:


                    StatacuPanel.Play();
                    // メインUIを表示
                    //StatacuUI2.SetActive(false); // サブUIを非表示
                    PlayerMoove.Stop();
                    // ゲームの時間を停止
                    active = true;
                    Quest.SetActive(false);

                    break;
            }
        }
        if (Input.GetKeyDown(KeyCode.Joystick1Button3) || Input.GetKeyDown(KeyCode.X))
        {
            if (Gamemaneger.Instance.Lv_Up)
            {
                base.LV_up();

            }
        }
        if (settingAction.WasPressedThisFrame())
        {
            settingPanel.SetActive(!settingPanel.activeSelf);

            if (settingPanel.activeSelf)
                Time.timeScale = TIME_SCALE_PAUSED;
            else
                Time.timeScale = TIME_SCALE_NORMAL;
        }

        //===ここから下はデバック作業を行うためのコード群===


        // デモモードでない場合はテスト機能を無効化
        if (!Gamemaneger.Instance.Demo)
        {
            return;
        }
        // テストプレイ時に発動する機能群
        // Zキーで敵の出現確率を100%に設定
        if (Input.GetKeyDown(KeyCode.Z))
        {
            rand.EnemyRandmu = ENEMY_SPAWN_RATE_MAX;
        }
        // 数字キー1で敵の数を1に設定
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Gamemaneger.Instance.Enemynum = (int)Enemys.Mushroom;
        }
        // 数字キー2で敵の数を2に設定
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            Gamemaneger.Instance.Enemynum = (int)Enemys.Togezo;
        }
        // 数字キー3で敵の数を3に設定
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            Gamemaneger.Instance.Enemynum = (int)Enemys.Cactus;
        }
        // 数字キー4で敵の数を4に設定
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            Gamemaneger.Instance.Enemynum = (int)Enemys.Mushroom;
        }
        // 数字キー5で敵の数を5に設定
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            Gamemaneger.Instance.Enemynum = (int)Enemys.Skeleton;
        }
        // Cキーセーブデータ削除
        if (Input.GetKeyDown(KeyCode.C))
        {
            // 将来的な機能拡張用
            SaveManeger.Instance.Delete();
        }

        // Bキーでボス敵フラグを有効化
        if (Input.GetKeyDown(KeyCode.B))
        {
            Gamemaneger.Instance.bossenemy = true;
        }

    }
    public void TimeLine()
    {
        StatacuPanel.Pause();
        StatacuUI2.SetActive(false);
        //Buttons.SetActive(true);
        TaimeLinStop = true;

    }
    public void Statasu()
    {
        //statasuManeger.SetActive(false);

        //panel.SetActive(true);
        StatacuUI2.SetActive(true);
        StatacuPanel.time = TIMELINE_RESET_TIME;
        StatacuPanel.Pause();
        isstop = false;
        TaimeLinStop = false;

        //Buttons.SetActive(false);
    }
}
public enum Enemys 
{
    Slime=1,
    Togezo=2,
    Cactus,
    Mushroom,
    Skeleton,

}
