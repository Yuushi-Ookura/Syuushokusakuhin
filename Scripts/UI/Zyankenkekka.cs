using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// じゃんけんの結果表示と処理を担当するクラス
/// </summary>
public class Zyankenkekka : MonoBehaviour
{
    const int MAXexp=100; // 経験値の最大値
    const int Minxp=90;
  
  

    // じゃんけん結果を表示するTextMeshProUGUI
    [SerializeField] TextMeshProUGUI ResultText;
    // 結果テキストの配列（Inspectorで設定、非表示）
    [SerializeField, HideInInspector] string[] ResultTextArray;
    // 状態管理用のカウンタ
    public int num = 0;
    // プレイヤーの手（初期値：グー）
    Result result = Result.Gu;
    // 勝敗判定用フラグ
    bool Win = false;
    // 敵の効果音再生用AudioSource
    [SerializeField] AudioSource enemy_audioSource;
    // 経験値付与済みかどうかのフラグ
    [SerializeField] bool Exp;

  
    // プレイヤー・敵の手や勝敗テキストの定数
    const string PlayerHand_G = "あなた：\nグー";
    const string PlayerHand_C = "あなた:\nチョキ";
    const string PlayerHand_P = "あなた:\nパー";
    const string EnemyHand_G = "相手：\nグー";
    const string EnemyHand_C = "相手：\nチョキ";
    const string EnemyHand_P = "相手：\nパー";
    const string WinText = "あなたの勝ち！";
    const string LoseText = "あなたの負け！";
    const string DrawText = "引き分け！";
    const string TEXTUP = "\n(Sキーで次に進みます)";

    // Startは初期化用（今回は未使用）
    void Start()
    {
    }

    // 毎フレーム呼ばれる
    void Update()
    {
        if (Gamemaneger.Instance.caracter == Who.Player&&
            Gamemaneger.Instance.caracter==Who.Enemy)
        {
            ResultText = null;
        }
        // Sキーが押されたらnumをインクリメント
        if (Input.GetKeyDown(KeyCode.S) && Gamemaneger.Instance.startzanken)
        {
            num++;
        }

        // ゲームマネージャーのResultがtrueなら、プレイヤーの手を表示
        if (Gamemaneger.Instance.Result)
        {
            switch (Gamemaneger.Instance.zyankennum)
            {
                case Result.Gu:
                    ResultText.text = PlayerHand_G+TEXTUP;
                    break;
                case Result.Choki:
                    ResultText.text = PlayerHand_C+TEXTUP;
                    break;
                case Result.Pa:
                    ResultText.text = PlayerHand_P+TEXTUP;
                    break;
            }
        }

        // numが1なら敵の手を表示
        if (num == (int)Procedure.Openhand)
        {
            switch (Gamemaneger.Instance.Enemyzyankennum)
            {
                case Result.Gu:
                    ResultText.text = EnemyHand_G + TEXTUP;
                    break;
                case Result.Choki:
                    ResultText.text =   EnemyHand_C + TEXTUP;
                    break;
                case Result.Pa:
                    ResultText.text = EnemyHand_P + TEXTUP;
                    break;
            }
        }

        // numが2なら勝敗判定と結果表示
        if (num == (int)Procedure.Rizalt)
        {
            // 一度だけ判定するためResultをfalseに
            Gamemaneger.Instance.Result = false;

            // プレイヤーと敵の手で勝敗を判定
            switch (Gamemaneger.Instance.zyankennum, Gamemaneger.Instance.Enemyzyankennum)
            {
                case (Result.Gu, Result.Pa):
                    Win = false;
                    break;
                case (Result.Gu, Result.Choki):
                    Win = true;
                    break;
                case (Result.Choki, Result.Gu):
                    Win = false;
                    break;
                case (Result.Choki, Result.Pa):
                    Win = true;
                    break;
                case (Result.Pa, Result.Gu):
                    Win = true;
                    break;
                case (Result.Pa, Result.Choki):
                    Win = false;
                    break;
            }

            // 勝利時の処理（経験値付与は一度だけ）
            if (Win == true && Exp == false)
            {

                


                int exp = 0;
                ResultText.text = WinText + TEXTUP;

                // 敵の効果音を再生x
                enemy_audioSource.Play();

                // 敵の死亡フラグを立てる
                Gamemaneger.Instance.Die[(int)WhoDie.Enemy] = true;

                // 経験値をランダムで加算

                    exp = Random.Range(Minxp, MAXexp);
                    Gamemaneger.Instance.Experience += exp;
                    Gamemaneger.Instance.Experience2 += exp;

                Gamemaneger.Instance.pease++;
                SaveManeger.Instance.FirstSave();
                //SaveManeger.Instance.mainSave(data);
                Exp = true;
            }
            else if(Win==false&&Exp==false)
            {
                // 敗北時のテキスト表示
                ResultText.text = LoseText + TEXTUP;
              
            }

            // あいこの場合
            if (Gamemaneger.Instance.zyankennum == Gamemaneger.Instance.Enemyzyankennum)
            {
                ResultText.text = DrawText + TEXTUP;
               
            }
        }

        // numが3ならリセット処理
        if (num == (int)Procedure.Tie)
        {
            ResultText.text = null;
            Gamemaneger.Instance.isaction = true;
            num = 0;
            Gamemaneger.Instance.startzanken=false;
        }
    }
}

/// <summary>
/// じゃんけんの手を表す列挙型
/// </summary>
public enum Result
{
    Gu = 0,    // グー
    Choki = 1, // チョキ
    Pa = 2,    // パー
}

public enum Procedure
{
    Openhand=1,
    Rizalt,
    Tie
}
