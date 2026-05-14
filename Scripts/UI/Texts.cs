using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class Texts : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI[] Playertext;
    [SerializeField] TextMeshProUGUI Enemytext;

    [SerializeField] TextMeshProUGUI Victory_defeat;
    [SerializeField] GameObject enemyobj;
    [SerializeField] Color[] texts;
    [SerializeField] string Victory_defeat_char;

    [SerializeField] ScriptObj_audio Audio;
    [SerializeField] AudioSource source;

    [SerializeField] Animation TextAnim;

    bool num;


    // Start is called before the first frame update
    void Start()
    {

        //enemyaction a = enemyobj.GetComponent<enemyaction>();
       
        
    }

    // Update is called once per frame
    void Update()
    {
        switch(Gamemaneger.Instance.ismagic[0],Gamemaneger.Instance.ismagic[1])
        {
            case (false,true):
                Playertext[0].text = "+50HP回復";
                Playertext[1].text = "-50MP";
                
                break;
            case(false,false):
                Playertext[0].text = "";
                Playertext[1].text = "";
                break;
            case(true,false):
              
                Playertext[1].text = "+60MP回復";
                
                break;
           
        }
        switch(Gamemaneger.Instance.maingame_bools[0],Gamemaneger.Instance.maingame_bools[1])
        {
            case(true,false):
                Playertext[2].text = "-20MP";
                TextAnim.Play();
                break;
            case(false,true):
                Playertext[2].text = "-10MP"; 
                TextAnim.Play();

                break;
          
               

        }

        if (Gamemaneger.Instance.maingame_bools[2])
        {
            Playertext[2].text = "-30MP";
            TextAnim.Play();

        }
        if (enemyobj!=null){

        
                if(enemyaction.Ins.isaction)
                {
                  if (Gamemaneger.Instance.atack < 50)
                  {
                    Enemytext.text = "+10回復";

                  }
                   else
                   {
                    Enemytext.text = "+20回復";

                   }
                }
                else
                {
                    Enemytext.text = "";
                }
        }
        //0がプレイヤーで1がenemy側
        switch (Gamemaneger.Instance.Die[0], Gamemaneger.Instance.Die[1])
        {
           
            case (false, true):
                Victory_defeat.color = texts[1];
                Victory_defeat_char = "YOU\nWIN!!";
                Gamemaneger.Instance.bgmvolume = 0f;
                if (num == false)
                {
                    source.PlayOneShot(Audio.Victory_defeat[1]);
                    num = true;
                }
                
                break;
            case (true, false):
                Victory_defeat_char = "YOU\nLOSE";
                Gamemaneger.Instance.bgmvolume = 0f;

                Victory_defeat.color = texts[0];

                if (num == false)
                {
                    source.PlayOneShot(Audio.Victory_defeat[0]);
                    num = true;
                }
                break;
        }
        if (Gamemaneger.Instance.Die[2])
        {
            Victory_defeat.color = texts[1];
            Victory_defeat_char = "YOU\nWIN!!";
            if (num == false)
            {
                source.PlayOneShot(Audio.Victory_defeat[1]);
                num = true;
            }
        }
        Victory_defeat.text = Victory_defeat_char;
    }
  
   
}
