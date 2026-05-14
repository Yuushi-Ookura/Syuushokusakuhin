using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

/// <summary>
/// SaveDataクラスは、ゲームの進行状況やプレイヤーのステータスなど
/// セーブ・ロードするデータをまとめて管理するデータクラスです。
/// </summary>
[System.Serializable]
public class SaveData
{
    // --- クエストクリア状態 ---
    public bool Quest_button;    // クエスト1クリア済みか
    public bool Quest_button2;   // クエスト2クリア済みか
    public bool Quest_button3;   // クエスト3クリア済みか

    // --- プレイヤーやゲームの進行度 ---
    public int killCount;        // 敵撃破数
    public List<string> strings; // 取得アイテムなどのリスト
    public int PeaceCount;       // 平和度カウント（進行度など）
    public int Playerzannki;    // プレイヤー残機数

    // --- プレイヤーステータス ---
    public int Lv;               // プレイヤーレベル
    public int exp;              // 経験値
    public int key;              // 所持キー数
    public float PlayerHP;       // プレイヤーHP
    public int Atack_enemy;      // 敵の攻撃力
    public int Atack_Player;     // プレイヤーの攻撃力

    //その他、必要なデータを追加可能
    public int ChestCount;     // 宝箱の取得数
}

/// <summary>
/// SaveManegerクラスは、ゲームデータのセーブ・ロード・削除を管理するシングルトンです。
/// PlayerPrefsを使ってデータを保存・復元します。
/// </summary>
public class SaveManeger : MonoBehaviour
{
    public static SaveManeger Instance { get; private set; } // シングルトンインスタンス

    private const string KEY = "SaveData"; // PlayerPrefsで使うキー名

    public bool hasdata;           // セーブデータが存在するかどうか
    public SaveData data1;         // 現在保持しているセーブデータ
    public Scriptobj_S statasu;    // プレイヤーのステータス（ScriptableObject）

    /// <summary>
    /// シングルトン初期化。既に存在する場合は自身を破棄。
    /// </summary>
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // シーン切り替えでも破棄されないようにする
        }
        else
        {
            Destroy(gameObject); // すでに存在するなら重複しないように破棄
        }
    }

    /// <summary>
    /// ゲーム開始時にセーブデータをロード
    /// </summary>
    void Start()
    {
        DataLodo();

      
    }
    void DataLodo()
    {
        data1 = Load();// セーブデータを読み込んで保持

        statasu.Atack_Player = data1.Atack_Player;
        statasu.Atack_Enemy = data1.Atack_enemy;
        statasu.LV_up = data1.Lv;
        statasu.kye = data1.key;
        statasu.EXP = data1.exp;
        statasu.HPup = (int)data1.PlayerHP;
        statasu.playerzannki = data1.Playerzannki; 
        statasu.Chastcount = data1.ChestCount;
    }


    /// <summary>
    /// SaveDataをPlayerPrefsに保存
    /// </summary>
    public void mainSave(SaveData data)
    {
        string json = JsonUtility.ToJson(data); // SaveDataをJSONに変換
        PlayerPrefs.SetString(KEY, json);       // JSON文字列をPlayerPrefsに保存
        PlayerPrefs.Save();                     // 保存を反映
        Debug.Log("保存しました: " + json);
    }

    /// <summary>
    /// セーブデータをロード（PlayerPrefsから取得）
    /// データがなければ初期値で新規作成
    /// </summary>
    public SaveData Load()
    {
        if (PlayerPrefs.HasKey(KEY)) // 保存データが存在するか確認
        {
            string json = PlayerPrefs.GetString(KEY); // 保存データを取得
            Debug.Log("読み込みました: " + json);
            hasdata = true; // データありフラグを立てる
            return JsonUtility.FromJson<SaveData>(json); // JSONをSaveDataに復元
        }
        else
        {
            hasdata = false; // データが存在しない

            // データがない場合は初期値を設定して新規作成
            return new SaveData
            {
               
                killCount = 0,
                strings = new List<string>(),
                Quest_button = false,
                Quest_button2 = false,
                Quest_button3 = false,
                PeaceCount = 0,
                Lv = 1,
                exp = 100,
                PlayerHP = 0f,
                Atack_Player = 10,
                Atack_enemy = 5,
                key = 0,
                Playerzannki = 5,
                ChestCount = 3,
            };
        }
    }

    /// <summary>
    /// セーブデータを削除
    /// </summary>
    public void Delete()
    {
        PlayerPrefs.DeleteKey(KEY); // データを削除
        PlayerPrefs.Save();
        DataLodo();
        Debug.Log("データを削除しました");
    }

    /// <summary>
    /// 現在のゲーム状況からSaveDataを作成して保存
    /// ScriptableObjectや他マネージャーの値をまとめて取得
    /// </summary>
    public void FirstSave()
    {
        mainSave(new SaveData
        {
            killCount = Gamemaneger.Instance.Slimesuu_killCount, // 敵撃破数
            strings = Gamemaneger.Instance.strings,              // アイテムリスト
            PeaceCount = Gamemaneger.Instance.pease,             // 平和度
            Lv = statasu.LV_up,                                  // レベル
            exp = statasu.EXP,                                   // 経験値
            PlayerHP = statasu.HPup,                             // HP
            Atack_Player = statasu.Atack_Player,                 // プレイヤー攻撃力
            Quest_button = QuestManeger.Ins.Quest1_Clear,        // クエスト1
            Quest_button2 = QuestManeger.Ins.Quest2_Clear,       // クエスト2
            Quest_button3 = QuestManeger.Ins.Quest3_Clear,       // クエスト3
            Atack_enemy = statasu.Atack_Enemy,                   // 敵の攻撃力
            key = statasu.kye,                                   // 所持キー数

            Playerzannki =statasu.playerzannki,    // プレイヤー残機数
            ChestCount =statasu.Chastcount,        // 宝箱取得数
        });
    }
    
    
}
