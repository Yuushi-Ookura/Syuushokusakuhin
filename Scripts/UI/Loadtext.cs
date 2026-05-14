using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net.NetworkInformation;
using System.Xml;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Loadtext : MonoBehaviour
{
    public static Loadtext Ins {  get; private set; }

    [Header("キーマウ操作方法")]
    [SerializeField] TextMeshProUGUI datatext;
    [SerializeField] TextAsset text;
    [SerializeField] private string path;
    string[] loadotext;
   private int textnum=0;
    [SerializeField] AudioSource seleh;

    [Header("コントローラー")]
    [SerializeField] TextAsset contorlorartext;
    [SerializeField] string paht2;
    
    public  string[] loadotext_c;
    [SerializeField] GameObject waku,selectionwaku_1,selectionwaku_2;
    [SerializeField] GameObject panelu;

    [SerializeField] int[] setactiv;

    [HideInInspector] public static bool setumei;

    [SerializeField] InputActionAsset Setumei;

    private InputAction setumeiaction;

    private int currentLine = 0;
    private bool isTyping;

    private bool LogNext;

    private Coroutine typingCoroutin;

    public bool num;
   
    private void Awake()
    {
        if (Ins == null)
        {
            Ins = this;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        setumeiaction= Setumei.FindAction("Setumei/LoadText");

        setumeiaction.Enable();

        path = text.text;
        // 改行コードの\rを除去
       
        loadotext = path.Split('\n');
        panelu.SetActive(false);
        waku.SetActive(false);

        paht2 = contorlorartext.text;
       
       
        loadotext_c = paht2.Split('\n');


        panelu.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {

        if (setumeiaction.WasPressedThisFrame())
        {
            if (!num)
            {
                num = true;
                Gamemaneger.Instance.textnum = 0;
            }
            else 
            {
                num = false;
              
            }
            panelu.SetActive(num);
            UseSetumei(num);
        }
        if (!Gamemaneger.Instance.Contororar)
        {
            textasette();

        }
        else
        {
            sousasetumei_C();
        }

    }
        
    /// <summary>
    /// キーマウ時の操作説明
    /// </summary>
    private void sousasetumei_C()
    {
       
        if (Gamemaneger.Instance.textnum > loadotext_c.Length - 1)
        {
            datatext.text = null;
            panelu.SetActive(false);
            Gamemaneger.Instance.textnum = 0;
            setumei = false;
           

        }
      
        if (Input.GetKeyDown(KeyCode.Joystick1Button3))
        {
            datatext.text = null;
           
            Gamemaneger.Instance.textnum++;
            StartCoroutine(Setumei_C(loadotext_c[Gamemaneger.Instance.textnum]));

        }
        if (Gamemaneger.Instance.textnum == setactiv[0])
        {
            waku.SetActive(true);
        }
        else
        {
            waku.SetActive(false);
        }
        if (Gamemaneger.Instance.textnum == setactiv[1])
        {
            selectionwaku_1.SetActive(true);
        }
        if (Gamemaneger.Instance.textnum == setactiv[2])
        {
            selectionwaku_2.SetActive(true);
            selectionwaku_1.SetActive(false);
        }
        if (Gamemaneger.Instance.textnum > 10)
        {
            selectionwaku_2.SetActive(false);
            selectionwaku_1.SetActive(false);
        }


    }
    /// <summary>
    /// コントローラーの操作説明
    /// </summary>
    private void textasette()
    {
       
        if (Gamemaneger.Instance.textnum > loadotext.Length - 1)
        {
            datatext.text = null;
            panelu.SetActive(false);
            setumei = false;
            Gamemaneger.Instance.textnum = 0;
           
        }
       
       
        if (Input.GetMouseButtonDown(1))
        {
            datatext.text = null;
            Gamemaneger.Instance.textnum++;
            StartCoroutine(setumeitexst(loadotext[Gamemaneger.Instance.textnum]));
        }
      
        if (Gamemaneger.Instance.textnum == setactiv[0])
        {
            waku.SetActive(true);
        }
        else
        {
            waku.SetActive(false);
        }
        if (Gamemaneger.Instance.textnum == setactiv[1])
        {
            selectionwaku_1.SetActive(true);
        }
        if (Gamemaneger.Instance.textnum == setactiv[2])
        {
            selectionwaku_2.SetActive(true);
            selectionwaku_1.SetActive(false);
        }
        if (Gamemaneger.Instance.textnum > 10)
        {
            selectionwaku_2.SetActive(false);
            selectionwaku_1.SetActive(false);
        } 
    }
 
    public void UseSetumei(bool num)
    {
       
        setumei = num;
        if (num)
        { 
            panelu.SetActive(true);
            if (!Gamemaneger.Instance.Contororar)
            {
                StartCoroutine(setumeitexst(loadotext[Gamemaneger.Instance.textnum]));
            }
            else
            {
                StartCoroutine(Setumei_C(loadotext_c[Gamemaneger.Instance.textnum]));
            }
                         
        }

        else { 
            panelu.SetActive(false);
          waku.SetActive(false);
            
            
            Gamemaneger.Instance.textnum = 0;
        }
    }
    public void tyukai(playhouhou num)
    {
        switch (num)
        {
            case playhouhou.Keyboard:
                StartCoroutine(setumeitexst(loadotext[Gamemaneger.Instance.textnum]));
            break;


            case playhouhou.Contororar:
              
                StartCoroutine(Setumei_C(loadotext_c[Gamemaneger.Instance.textnum]));
            break;
        }
    }
    
       
    
    IEnumerator setumeitexst(string line)
    {
        datatext.text = "";
      
        foreach(char c in line)
        {
            datatext.text += c;
            if(c!=' ' && c != '\n')
            {
                seleh.Play();
            }
          
            yield return new WaitForSeconds(0.05f);

        }
       
    }
    IEnumerator Setumei_C(string line)
    {
        datatext.text = "";
        //Debug.Log("２回呼ばれてる");
        foreach (char c in line)
        {
            datatext.text += c;
            if (c != ' ' && c != '\n')
            {
                seleh.Play();
            }
         
            yield return new WaitForSeconds(0.05f);
        }
       
        //Gamemaneger.Instance.textnum++;

    }


}
public enum playhouhou 
{
    Keyboard=0,
    Contororar=1,
}

