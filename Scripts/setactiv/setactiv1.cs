using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class setactiv1 : MonoBehaviour
{
    public static setactiv1 Instance { get; private set; }

     string CONFIRMATION;

    [SerializeField] TextMeshProUGUI confirmation;
    string test;
    [SerializeField] GameObject UIobj;
    [SerializeField] TextMeshProUGUI text;
    [SerializeField,HideInInspector] int key;
    [SerializeField] Scriptobj_S scriptobj;
    [SerializeField] GameObject Panel;
    [SerializeField] AudioSource textaudio;
    [SerializeField] GameObject YesButton;
    [SerializeField] GameObject NoButton;
  [SerializeField] public  bool ButtonActive;
    // Start is called before the first frame update
    void Start()
    {
        UIobj.SetActive(false);
        Panel.SetActive(false);
       
    }
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
           
        }

    }
    // Update is called once per frame
    void Update()
    {
        if(Gamemaneger.Instance.bossenemy_Die)
        {
            UIobj.SetActive(true);
           Cursor.lockState= CursorLockMode.Confined;
            Cursor.visible= true;
        }
      YesButton.SetActive(ButtonActive);
        NoButton.SetActive(ButtonActive);
        test = scriptobj.Atack_Player.ToString();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("player")&&scriptobj.kye ==3)
        {
            if (Gamemaneger.Instance.bossenemy_Die)
            {
                return;
            }
            //UIobj.SetActive(true);
            CONFIRMATION = "ラストバトルを始めますか？\n現在の攻撃力：" + test;
        
        Panel.SetActive(true);

            // Gamemaneger.Instance.Gamecuria=true;
            StartCoroutine(Text());

            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;
            
            Inputsystem.Ins.isstop = true;

          
           
            text.text = null;
        }
        else
        {
            key=3-scriptobj.kye;
            text.text="鍵があと"+key.ToString()+"個足りません";
        }
        
    }
    void OnCollisionExit(Collision collision)
    {
        text.text=null;
        //Panel.SetActive(false);
        Inputsystem.Ins.isstop = false;

    }
    IEnumerator Text()
    {
        confirmation.text = "";

        foreach (char c in CONFIRMATION)
        {
            confirmation.text += c;
            
            if(c!=' ' && c != '\n')
            {
                textaudio.Play();
            }
           
            ButtonActive = false;
            yield return new WaitForSeconds(0.1f);
        }

        ButtonActive = true;
    }
}
