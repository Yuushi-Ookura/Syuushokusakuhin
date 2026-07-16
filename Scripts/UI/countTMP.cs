using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class countTMP : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] TextMeshProUGUI chestcount,Keycount;
    [SerializeField] Scriptobj_S script;
    [SerializeField] TextMeshProUGUI setumeitext;

    private void Update()
    {
        chestcount.text="マップ内の宝箱：\n残り"+script.Chastcount+"個";
        Keycount.text = "鍵の所持数："+script.kye+"個";
        if (!Gamemaneger.Instance.Contororar)
        {
            setumeitext.text = "TABキーでステータス画面を表示します！";
        }
        else
        {
            setumeitext.text = "LTボタンでステータス画面を表示します!";
        }
        
    }

}
