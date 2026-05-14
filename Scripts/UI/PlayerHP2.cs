using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;


public class PlayerHP2 : MonoBehaviour
{
    [SerializeField] Slider playerslider;
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] Scriptobj_S scriptobj_s;



    [SerializeField] Scriptobj_S stetacu;
    // Start is called before the first frame update
    void Start()
    {
        playerslider.maxValue += stetacu.HPup;
        playerslider.value = playerslider.maxValue;
        
     
    }

    // Update is called once per frame
    void Update()
    {
        Gamemaneger.Instance.PlayerHP = playerslider.value-scriptobj_s.HPup;
        if (Gamemaneger.Instance.enemyatack>=100)
        {
        Gamemaneger.Instance.enemyatack -=Gamemaneger.Instance.enemyatack/2;
        }

        if (Gamemaneger.Instance.playerHPup2 == true)
        {
           

            playerslider.maxValue += stetacu.HPup;
            
            Debug.Log("aaaa");
            Gamemaneger.Instance.playerHPup2 = false;
        }
       


        playerslider.value = playerslider.maxValue - Gamemaneger.Instance.enemyatack;
        text.text = playerslider.value + " / " + playerslider.maxValue;
        
    }
}
