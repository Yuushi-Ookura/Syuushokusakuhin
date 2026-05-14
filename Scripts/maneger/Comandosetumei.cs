using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Comandosetumei : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI comanndoExplanation_TMP;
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


        switch (Gamemaneger.Instance.comand_explanation_V) 
        {
            case 0:
                switch (Gamemaneger.Instance.comand_explanation_H)
                {
                    case 0:
                     comanndoExplanation_TMP.text = "セカンドスラッシュ:\n敵に二回攻撃を行いダメージが倍入ります！";
                        break;
                    case 1:
                        comanndoExplanation_TMP.text = "ノーマルスラッシュ:\n敵単体に1発だけのダメージを与えます。";
                        break;
                        case 2:
                        comanndoExplanation_TMP.text = "トリプルスラッシュ：\n敵に三回攻撃を行いダメージが倍入ります";
                        break;
                }
                break;

            case 1:
                switch (Gamemaneger.Instance.comand_explanation_H)
                {
                    case 0:
                        comanndoExplanation_TMP.text = "MP回復:\n自分のMPを回復します";
                        break;
                    case 1:
                        comanndoExplanation_TMP.text = "HP回復：\n自分のHPを回復します";
                        break;
                    case 2:
                        comanndoExplanation_TMP.text = "攻撃力増加\n3ターンの間自身の攻撃+50";
                        break;
                  
                }
                break;
            case 2:
                switch (Gamemaneger.Instance.comand_explanation_H)
                {
                    case 0:
                        comanndoExplanation_TMP.text = "グーを出し勝てば平和的解決が可能です！！";
                        break;
                    case 1:
                        comanndoExplanation_TMP.text= "チョキを出し勝てば平和的解決が可能です！！";
                        break;
                    case 2:
                        comanndoExplanation_TMP.text = "パーを出し勝てば平和的解決が可能です！！";
                        break;
                }
                break;
        }
       

    }
}
