using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class bahumaneger : MonoBehaviour
{
    [SerializeField] Scriptobj_S scriptobj;
    [SerializeField] public GameObject Panel;
    [SerializeField] public TextMeshProUGUI Text;

    [HideInInspector] public bool BahuTexton;
  
    // Start is called before the first frame update
    void Start()
    {
        Panel.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {
        //攻撃力減少
        if (Gamemaneger.Instance.Rand >= 50)
        {
            Gamemaneger.Instance.atackdown += 5;
            Debug.Log("攻撃力がダウンしました。");
            Gamemaneger.Instance.Rand = -1;
            Gamemaneger.Instance.batolu = true;
            Gamemaneger.Instance.StatusUPnum = (StatusType)3;



            Gamemaneger.Instance.Rand = 0;


        }

        //防御力増加
        if (Gamemaneger.Instance.Rand >= 10)
        {
            Gamemaneger.Instance.bougozouka += 20;
            Debug.Log("防御力増加");

            Gamemaneger.Instance.Rand = -1;
            Gamemaneger.Instance.batolu = true;
            Gamemaneger.Instance.StatusUPnum = (StatusType)2;

            Gamemaneger.Instance.Rand = 0;




        }

        //攻撃力増加
        if (Gamemaneger.Instance.Rand>=1)
      {  
        Gamemaneger.Instance.atackUP+=20;
        Debug.Log("攻撃力増加");
        Gamemaneger.Instance.Rand=-1;
       Gamemaneger.Instance.batolu=true;
       Gamemaneger.Instance.StatusUPnum = (StatusType) 1;

           
            Gamemaneger.Instance.Rand = 0;

          
      }


  
     
     
     
      if(!Gamemaneger.Instance.batolu)
        {
        Gamemaneger.Instance.atackdown=0;
        Gamemaneger.Instance.atackUP=0;
        Gamemaneger.Instance.bougozouka=0;
            Gamemaneger.Instance.StatusUPnum = (StatusType)0;
        }

        if (BahuTexton)
        {
            StartCoroutine(bahu(Gamemaneger.Instance.StatusUPnum));
            BahuTexton = false;
        }
    }

    /// <summary>
    /// 分かりやすくテキスト表示をしている
    /// </summary>
    /// <param name="statusType"></param>
    /// <returns></returns>
  private IEnumerator bahu(StatusType statusType)
    {
        Panel.SetActive(true);
        switch (statusType) 
        {
            case StatusType.AttackUP:
                Text.text = "攻撃力が20上がった！";
               
                break;
           case StatusType.DefenseUP:
                Text.text = "防御力が20上がった！";
               
                break;
           case StatusType.AttackDown:
                Text.text = "攻撃力が5下がった…";
              
                break;

        }


        yield return new WaitForSeconds(2f);
    
        Panel.SetActive(false);
    }
}
