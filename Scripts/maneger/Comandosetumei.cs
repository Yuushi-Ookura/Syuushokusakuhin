using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Comandosetumei : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI comanndoExplanation_TMP;

    // コマンドの大分類（縦方向の選択）
    private enum CommandCategory
    {
        Attack = 0,   // 攻撃系コマンド
        Support = 1,  // 回復・強化系コマンド
        Peace = 2     // 平和的解決コマンド（じゃんけん）
    }

    // コマンドの詳細（横方向の選択）
    private enum CommandIndex
    {
        First = 0,
        Second = 1,
        Third = 2
    }

    // Start is called before the first frame update
    void Start()
    {
        comanndoExplanation_TMP.text = null;
    }

    // Update is called once per frame
    void Update()
    {
        if (!Gamemaneger.Instance.Select)
        {
            comanndoExplanation_TMP.text = null;
            return;
        }

        switch ((CommandCategory)Gamemaneger.Instance.comand_explanation_V)
        {
            case CommandCategory.Attack:
                switch ((CommandIndex)Gamemaneger.Instance.comand_explanation_H)
                {
                    case CommandIndex.First:
                        comanndoExplanation_TMP.text = "セカンドスラッシュ:\n敵に二回攻撃を行いダメージが倍入ります！";
                        break;
                    case CommandIndex.Second:
                        comanndoExplanation_TMP.text = "ノーマルスラッシュ:\n敵単体に1発だけのダメージを与えます。";
                        break;
                    case CommandIndex.Third:
                        comanndoExplanation_TMP.text = "トリプルスラッシュ：\n敵に三回攻撃を行いダメージが倍入ります";
                        break;
                }
                break;

            case CommandCategory.Support:
                switch ((CommandIndex)Gamemaneger.Instance.comand_explanation_H)
                {
                    case CommandIndex.First:
                        comanndoExplanation_TMP.text = "MP回復:\n自分のMPを回復します";
                        break;
                    case CommandIndex.Second:
                        comanndoExplanation_TMP.text = "HP回復：\n自分のHPを回復します";
                        break;
                    case CommandIndex.Third:
                        comanndoExplanation_TMP.text = "攻撃力増加\n3ターンの間自身の攻撃+50";
                        break;
                }
                break;

            case CommandCategory.Peace:
                switch ((CommandIndex)Gamemaneger.Instance.comand_explanation_H)
                {
                    case CommandIndex.First:
                        comanndoExplanation_TMP.text = "グーを出し勝てば平和的解決が可能です！！";
                        break;
                    case CommandIndex.Second:
                        comanndoExplanation_TMP.text = "チョキを出し勝てば平和的解決が可能です！！";
                        break;
                    case CommandIndex.Third:
                        comanndoExplanation_TMP.text = "パーを出し勝てば平和的解決が可能です！！";
                        break;
                }
                break;
        }
    }
}