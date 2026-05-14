using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class mptext : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI[] text;
    [SerializeField] TextMeshProUGUI RemainingMP;
    [SerializeField] Button[] actionbutton;
    [SerializeField] Button magicbutton;
    [SerializeField] Color textcolor;

    [SerializeField] public Button[] selectbutton;

    [SerializeField] Scriptobj_S statasu;

    private int maxMP;
    // Start is called before the first frame update
    void Start()
    {
        maxMP += 100 + statasu.HPup;   
    }

    // Update is called once per frame
    void Update()
    {
        TextColor();
        Text();
        //残りMP
        RemainingMP.text = "残りMP：" + Gamemaneger.Instance.Mp + "/" + maxMP.ToString();


    }
    private void Text()
    {

        if (!Gamemaneger.Instance.Select)
        {
            for (int i = 0; i < text.Length; i++)
            {
                text[i].text = null;
            }
            return;
        }
        switch (Gamemaneger.Instance.comand_explanation_V)
        {
            case 0:
                text[0].text = "消費MP：20";
                text[1].text = "消費MP：10";
                text[2].text = "消費MP：30";
                break;
            case 1:
                
                text[0].text = "MPを消費しません";
                
                text[1].text = "消費MP：50";

                text[2].text = "消費MP：80";
                break;
            case 2:
                text[0].text = null;
                text[1].text = null;
                text[2].text = null;
                break;
        }
        if (Gamemaneger.Instance.isaction2 == true)
        {


            selectbutton[0].interactable = false;
            selectbutton[1].interactable = false;
            selectbutton[2].interactable = false;
            actionbutton[0].interactable = false;
            actionbutton[1].interactable = false;

            magicbutton.interactable = false;
        }
        else
        {
            selectbutton[0].interactable = true;
            selectbutton[1].interactable = true;
        }
    }
    private void TextColor()
    {
        //mpが20以下になったら
        if (Gamemaneger.Instance.Mp < 20)
        {
            text[0].color = textcolor;
            actionbutton[0].interactable = false;



        }
        else
        {
            text[0].color = Color.white;
            actionbutton[0].interactable = true;


        }

        if (Gamemaneger.Instance.Mp < 80&&Gamemaneger.Instance.magic_selection)
        {
            text[2].color = Color.red;

        }
        else if (Gamemaneger.Instance.Mp < 30 && Gamemaneger.Instance.Atack_selection)
        {
            text[2].color = Color.red;

        }
        else
        {
            text[2].color = Color.white;
        }

        //選択画面で10以下になったら
        if (Gamemaneger.Instance.Mp < 10 && Gamemaneger.Instance.Atack_selection == true)
        {
            text[1].color = textcolor;
            actionbutton[1].interactable = false;
        }
        else if (Gamemaneger.Instance.magic_selection == true && Gamemaneger.Instance.Mp < 50)
        {
            text[1].color = textcolor;
            magicbutton.interactable = false;
        }
        else
        {
            text[1].color = Color.white;
            actionbutton[1].interactable = true;
            magicbutton.interactable = true;
        }

    }
}
