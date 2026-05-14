using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;



public class Slider_lvup : MonoBehaviour
{



    [SerializeField] Slider Lvslider;
    [SerializeField] Scriptobj_S statacu;
    [SerializeField] TextMeshProUGUI EXPtext,LV_text,LV_teach_text;

  
    // Start is called before the first frame update
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(1)||Input.GetKeyDown(KeyCode.Joystick1Button1))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
       

        Lvslider.maxValue = ((float)statacu.EXP);

        LV_text.text ="LV：" +statacu.LV_up.ToString("00");

        Lvslider.value = Gamemaneger.Instance.Experience;
        EXPtext.text = Gamemaneger.Instance.Experience.ToString() + "   /   " + ((int)Lvslider.maxValue).ToString();
        if (Gamemaneger.Instance.Experience >=statacu.EXP)
        {
            Gamemaneger.Instance.Lv_Up = true;
           
            statacu.LVup = "レベルUPが可能です";

            
         }
        else
        {

            statacu.LVup = "";
        }
        if (Gamemaneger.Instance.Experience2 >= statacu.EXP)
        {
            Gamemaneger.Instance.Experience2 = 0;
          


           
           SaveManeger.Instance.FirstSave();
        }
       

        LV_teach_text.text = statacu.LVup;
        
    }
  
        
    
}
