using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UI;

public class RezltTMP : MonoBehaviour
{
const string MOUSUBUTTON = "";

    [SerializeField] TextMeshProUGUI rezlttekisuto;
    [SerializeField] TextMeshProUGUI rezlttekisuto2;
    [SerializeField] AudioSource selihu;
    string rezlt;
    string rezlt2="";
    string test; 
    string test2 = "";
    // Start is called before the first frame update
    void Start()
    {
        Gamemaneger.Instance.senntoukaunnto++;
    }

    // Update is called once per frame
    void Update()
    {
       Cursor.visible = false;
        Cursor.lockState= CursorLockMode.Locked;
        switch (Gamemaneger.Instance.caracter)
        {
            case Who.Player
            :
                if (test == null)
                {
                    test = "You Win:\n" + "あなたは合計" + Gamemaneger.Instance.Experience.ToString() + "exp獲得しました。\n" + MOUSUBUTTON;
                }
                StartCoroutine(rezulttext(Who.Player));
                this.enabled = false;
                break;
            case Who.Enemy:
               

                if (Gamemaneger.Instance.bossenemy)
                {
                    Debug.Log("AA");
                    if (test == null)
                    {
                        rezlt = "You Lose:\n" + "レッドドラゴンに敗北しました" + MOUSUBUTTON;
                    }
                    StartCoroutine(rezulttext(Who.Enemy));
                    this.enabled = false;

                }
                else
                {
                    switch (Gamemaneger.Instance.Enemynum)
                    {
                        case 1:
                            if (rezlt == null)
                            {
                                rezlt = "You Lose:\n" + "スライムに負けました。\n" + MOUSUBUTTON;
                            }
                            StartCoroutine(rezulttext(Who.Enemy));
                            this.enabled = false;



                            break;
                        case 2:
                            if (rezlt == null)
                            {
                                rezlt = "You Lose:\n" + "トゲゾウに負けました。\n" + MOUSUBUTTON;
                            }
                            StartCoroutine(rezulttext(Who.Enemy));
                            this.enabled = false;


                            break;
                        case 3:
                            if (rezlt == null)
                            {
                                rezlt = "You Lose:\n" + "サボテンマンに負けました。\n" + MOUSUBUTTON;
                            }
                            StartCoroutine(rezulttext(Who.Enemy));
                            this.enabled = false;

                            break;
                        case 4:
                            if (rezlt == null)
                            {
                                rezlt = "You Lose:\n" + "キノコ星人に負けました。\n" + MOUSUBUTTON;
                            }
                            StartCoroutine(rezulttext(Who.Enemy));

                            this.enabled = false;
                            break;
                        case 5:
                            if (rezlt == null)
                            {
                                rezlt = "You Lose:\n" + "スケルトンに負けました。\n" + MOUSUBUTTON;
                            }
                            StartCoroutine(rezulttext(Who.Enemy));
                            this.enabled = false;

                            break;

                    }
                }
                    break;
               
        }
       

    }
    IEnumerator rezulttext(Who num)
    {
        switch (num)
        {
            case Who.Player:
                rezlttekisuto.text = "";
                foreach(char c in test)
                {
                    rezlttekisuto.text += c;
                    if(c!=' ' && c !='\n')
                    {
                        selihu.Play();
                    }
                    yield return new WaitForSeconds(0.05f);
                }

                break;
            case Who.Enemy:
                
                rezlttekisuto2.text = "";
               foreach(char c in rezlt)
                {
                    rezlttekisuto2.text += c;
                    if(c!=' ' && c != '\n') { selihu.Play(); }
                    yield return new WaitForSeconds(0.05f);
                }
              
                break;
        }
        
    }
    
  
}
public enum Who
{
    Empty = 0,
    Player = 1,
    Enemy = 2,
    bossenemy=3,
}
public enum Enemy
{
    suraim=1,
    togezou=2,
    sabotenn=3,
    kinoko=4,
    sukeruton=5,
} 
