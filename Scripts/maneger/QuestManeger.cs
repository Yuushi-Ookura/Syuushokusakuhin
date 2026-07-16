using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Assertions.Must;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class QuestManeger : MonoBehaviour
{
    const int QuestCount = 3;

    public static QuestManeger Ins { get; private set; }
    [SerializeField] Slider questSlider, PeaceSlider;
    [SerializeField] GameObject[] Questyazirusi,button;
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] Button[] Buttons;
    [SerializeField] public bool Quest1_Clear, Quest2_Clear, Quest3_Clear;
  
   

    [SerializeField] InputActionAsset inputActions;
    [SerializeField,HideInInspector] InputAction Up,down;

    [SerializeField] Scriptobj_S stetas;



    // Start is called0 before the first frame update
    void Start()
    {
    


        for (int i = 0; i < button.Length; i++)
        {
            button[i].SetActive(false);
        }

        Gamemaneger.Instance.strings =
           Gamemaneger.Instance.strings.Distinct().ToList();


        SaveData data = SaveManeger.Instance.Load();

        data.strings = data.strings.Distinct().ToList();

        Gamemaneger.Instance.strings = data.strings;
        Gamemaneger.Instance.Slimesuu_killCount = data.killCount;
        Gamemaneger.Instance.pease = data.PeaceCount;
        Quest1_Clear= data.Quest_button;
        Quest2_Clear= data.Quest_button2;
        Quest3_Clear= data.Quest_button3;
    
       
    }
  　 private　void Awake()
    {

        if (Ins == null)
        {
            Ins = this;

        }

    }
    // Update is called once per frame
    void Update()
    {




        if (stetas.kye <= QuestCount)
        {
            quest1();
            quest2();
            quest3();
        }
        else
        {
            stetas.kye = QuestCount;
        }
        

    }

   
    private void getkey()
    {
        stetas.kye ++;
    }
  
    public void quest1()
    {

        questSlider.value = Gamemaneger.Instance.Slimesuu_killCount;
        if (Gamemaneger.Instance.Slimesuu_killCount >= questSlider.maxValue
           &&!Quest1_Clear)
        {
            
           
               getkey();

            
            button[(int)Quest.ClearButton_1].SetActive(true);
            Quest1_Clear = true;
        }
    }
    
  

    public void quest2()
    {
        string result = "";

       
       
       
        if (Gamemaneger.Instance.strings.Count == (int)Enemycount.kannryou
            &&!Quest2_Clear)
        {
          
            button[(int)Quest.ClearButton_2].SetActive(true);
            getkey();
            Quest2_Clear = true;
        }
        foreach (string list in Gamemaneger.Instance.strings)
        {
            result += list + "、";

        }
        text.text = result;
    }
    public void quest3()
    {
        PeaceSlider.value = Gamemaneger.Instance.pease;
        if (Gamemaneger.Instance.pease>= PeaceSlider.maxValue&&!Quest3_Clear)
        {
        
            button[(int)Quest.Clear_Button_3].SetActive(true);
           Quest3_Clear = true;
            getkey();

        }

    }
}
public enum Enemycount
{
    kannryou = 2,
}

public enum Quest
{
    ClearButton_1 = 0,
    ClearButton_2 = 1,
    Clear_Button_3 = 2,
}
