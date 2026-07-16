using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static PlayerStatusText;



public class Gamemaneger : MonoBehaviour
{

    public static Gamemaneger Instance { get; private set; }

    [Header("バグ対策用")]
    public bool isPlayerAction;

    [Header("バトル画面で使う変数")]

    public bool SentouFinisyu;

    public bool[] maingame_bools;
    public int atack;
    public int atackText;
    public bool isaction;

    public bool Enemykaihuku;

    public bool isaction2;

    public bool[] Die;

    public bool PlayerTrun;
    public int enemyatack;
    public int atacknum;
    public bool Atack_selection;
    public bool magic_selection;
    public int Mp;
    public bool Turn;
    public bool isdamage;
    
    public bool[] ismagic;

    public int Enemynum;

    public bool istrigger;
    public bool Zyankenselection;
    public Result zyankennum;
    public Result Enemyzyankennum;
    public bool Result;
    public StatusType StatusUPnum;

    public int comand_explanation_V;
    public int comand_explanation_H;

    public bool startzanken;
    public bool Select;
   
    public Who caracter;
   

    [Header("バフ系")]
    public int bougozouka;

    public int atackUP;

    public int atackdown;
    public bool batolu;

    public int AtackUPBahu;

    public bool atackUp;

    public int AtackupCount;

    [Header("プレイヤーのポジション")]
    public Vector3 playerpos;
    public Vector2 roteto;
    public Vector3 defaults_playerpos;
    public Vector3 defaults_roteto;
    public float PlayerHP;
    [Header("カメラ")]
  
    public Vector3 camerapos;
    public Vector3 defaultcamerapos;

    [Header("レベル系")]
    public int Experience;
    public int Experience2;
    public bool Lv_Up;
    public bool playerHPup;
    public bool playerHPup2;

    [Header("テストプレイの時だけtrueにする")]
    public bool Demo;
    public int senntoukaunnto;

    [Header("コントローラーを使う時だけtrueにして")]
    public bool Contororar;

    [Header("その他")]
    public int Rand;
    //public int key;
    public int Chastcount;
    public bool Gameover,Gamecuria;
    public bool Bossfaite;
    public int textnum;
    
    public bool PlayerRan;



    public float bgmvolume=1f;
    public float maxbgmvolume;
    public float minbgmvolume;
    public bool PlayerDie;

    [Header("クエスト用")]
    public int Slimesuu_killCount;
    public List<string> strings = new List<string>();
    public int pease;

    [Header("ボス戦専用")]
    public bool bossenemy;
    public bool isatack;

    public bool bossenemy_Die;

    [Header("卒展専用")]
    public bool sotsuten_mode;


    // Start is called before the first frame update
  
    public void Awake()
    {
      

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
