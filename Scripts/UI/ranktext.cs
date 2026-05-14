using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class ranktext : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI Rank;
    [SerializeField] Scriptobj_S Get_S;
    [SerializeField] string ranck;
    [SerializeField] Color[] textcolor;
    int num;
    [SerializeField] GameObject button;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        switch(Get_S.continuecount)
        {
            case 0:
              ranck="S";
              num=0;  
            break;
            case 1:
            ranck="A";
            num=1;
            break;
            case 3:
            ranck="B";
            num=2;
            break;
            case 5:
                ranck="C";
                num=3;
                break;
            default:
                ranck="E";
                num=4;
                break;
          
        }
        StartCoroutine(Text());

          
    }
  
   IEnumerator Text()
   {
        yield return new WaitForSeconds(3f);
          Rank.color=textcolor[num];
        Rank.text=ranck;
        button.SetActive(true);
    }

}

