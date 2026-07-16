using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CSVText1 : MonoBehaviour
{
    // --- CSVの列番号（マジックナンバー対策） ---
    private const int COL_NAME = 0;              // 名前
    private const int COL_TEXT = 1;               // セリフ・地の文
    private const int COL_LEFT_IMAGE = 2;          // 左立ち絵の画像名
    private const int COL_LEFT_ALPHA = 3;          // 左立ち絵の透明度
    private const int COL_RIGHT_IMAGE = 4;         // 右立ち絵の画像名
    private const int COL_RIGHT_ALPHA = 5;         // 右立ち絵の透明度
    private const int COL_SCENE_OBJECT_ACTIVE = 6; // SceneObjectの表示切替
    private const int COL_TOBIRA_ACTIVE = 7;       // tobiraの表示切替
    private const int COL_RANCK_ACTIVE = 8;        // ranckの表示切替
    private const int COL_TAKARABAKO_ACTIVE = 9;   // Takarabakoの表示切替
    private const int COL_CSV_STOP = 10;           // 質問システムで停止するか
    private const int COL_SOUND = 11;              // セリフ音声のファイル名

    // --- その他のマジックナンバー ---
    private const int QUESTION_START_INDEX = 12;   // 質問システム開始時のcsvData添字
    private const float STOPPED_LEFT_ALPHA = 1f;    // 停止時の左立ち絵の透明度
    private const float STOPPED_RIGHT_ALPHA = 0.5f; // 停止時の右立ち絵の透明度
    private const float TYPING_INTERVAL_SECONDS = 0.05f; // 一文字ずつ表示する間隔
    private const int NEXT_SCENE_INDEX = 1;         // 会話終了後に読み込むシーン番号

    public TextAsset csvFile;

    [SerializeField] public List<string[]> csvData = new List<string[]>(); //csvファイルの中身を入れるリスト
    public int i = 0;  //現在地
                       //名前を表示
    public TextMeshProUGUI Logtext;     //地の文・セリフ表示
    public Image LeftImg;　　//左の立ち絵
    public Image RightImg;  //右の立ち絵

    public TextMeshProUGUI Name;
    public GameObject SceneObject, tobira, ranck, Takarabako;

    public TextMeshProUGUI NextText;

    [SerializeField] InputActionAsset NextTextinput;

    private InputAction NextTextaction;



    [SerializeField] bool isTyping, csvFinisyu;
    [SerializeField] GameObject QuestionButton;

    [SerializeField] AudioSource SerihuSaund;

    public bool CSVStop;

    bool activeNum = false;
    // Start is called before the first frame update
    void Start()
    {
        CSVTouroku(csvFile);
        NextTextaction = NextTextinput.FindAction("NextText/text");
        NextTextaction.Enable();
    }
    /// <summary>
    /// SCVファイル登録こうしているのは後々質問システムを入れるため
    /// </summary>
    /// <param name="asset"></param>
    private void CSVTouroku(TextAsset asset)
    {
        StringReader reader = new StringReader(asset.text); //TextAssetをStringReaderに変換

        while (reader.Peek() != -1)
        {
            string line = reader.ReadLine();   //１行ずつ読み込み 
            csvData.Add(line.Split(','));    //csvDataリストに追加
        }
        //名前を表示
        Name.text = csvData[i][COL_NAME];

        QuestionButton.SetActive(false);

        string text = csvData[i][COL_TEXT];
        StartCoroutine(Text(text));




        LeftImg.sprite = Resources.Load<Sprite>("Image/" + csvData[i][COL_LEFT_IMAGE]);
        RightImg.sprite = Resources.Load<Sprite>("Image/" + csvData[i][COL_RIGHT_IMAGE]);
        LeftImageColor(float.Parse(csvData[i][COL_LEFT_ALPHA]));
        RightImageColor(float.Parse(csvData[i][COL_RIGHT_ALPHA]));
        activeChange();


    }

    // Update is called once per frame
    void Update()
    {
        if (CSVStop)
        {

            QuestionButton.SetActive(true);

            i = QUESTION_START_INDEX;
            activeNum = false;
            LeftImageColor(STOPPED_LEFT_ALPHA);
            RightImageColor(STOPPED_RIGHT_ALPHA);
            CSVStop = true;

        }

        if (!CSVStop)
        {
            if (NextTextaction.WasPressedThisFrame() && !isTyping)
            {
                i++;
                if (i < csvData.Count)
                {
                    Logtext.text = "";

                    string text = csvData[i][COL_TEXT];
                    StartCoroutine(Text(text));
                    Name.text = csvData[i][COL_NAME];
                    LeftImageColor(float.Parse(csvData[i][COL_LEFT_ALPHA]));
                    RightImageColor(float.Parse(csvData[i][COL_RIGHT_ALPHA]));


                    LeftImg.sprite = Resources.Load<Sprite>("Image/" + csvData[i][COL_LEFT_IMAGE]);
                    RightImg.sprite = Resources.Load<Sprite>("Image/" + csvData[i][COL_RIGHT_IMAGE]);
                    activeChange();

                    SerihuSaund.clip = Resources.Load<AudioClip>("Sound/" + csvData[i][COL_SOUND]);
                    SerihuSaund.Play();

                }
                else
                {
                    scenemaneger.Inc.UIobj.SetActive(true);
                    StartCoroutine(scenemaneger.Inc.scene(NEXT_SCENE_INDEX));
                }
            }
            bool CSVSTOP = bool.TryParse(csvData[i][COL_CSV_STOP], out bool rezultcsv) ? rezultcsv : false;

            CSVStop = CSVSTOP;
        }

        if (Gamemaneger.Instance.Contororar)
        {
            NextText.text = "Bボタンで次へ";
        }
        else
        {
            NextText.text = "Sキーで次へ";

        }


    }
    public void NextActive()
    {
        activeNum = true;
    }



    /// <summary>
    /// CSVファイルを登録する関数
    /// </summary>
    /// <param name="asset"></param>
    public void Question(int asset)
    {

        i = asset;
        StartCoroutine(Text(csvData[i][COL_TEXT]));
        Name.text = csvData[i][COL_NAME];
        LeftImageColor(float.Parse(csvData[i][COL_LEFT_ALPHA]));
        RightImageColor(float.Parse(csvData[i][COL_RIGHT_ALPHA]));


        LeftImg.sprite = Resources.Load<Sprite>("Image/" + csvData[i][COL_LEFT_IMAGE]);
        RightImg.sprite = Resources.Load<Sprite>("Image/" + csvData[i][COL_RIGHT_IMAGE]);
        activeChange();
        CSVStop = false;
        QuestionButton.SetActive(false);

    }




    /// <summary>
    /// 詳しい画像の表示・非表示
    /// </summary>
    private void activeChange()
    {

        bool num = bool.TryParse(csvData[i][COL_SCENE_OBJECT_ACTIVE], out bool result) ? result : false;
        SceneObject.SetActive(num);


        bool num2 = bool.TryParse(csvData[i][COL_TOBIRA_ACTIVE], out bool result2) ? result2 : false;
        tobira.SetActive(num2);


        bool num3 = bool.TryParse(csvData[i][COL_RANCK_ACTIVE], out bool result3) ? result3 : false;
        ranck.SetActive(num3);


        bool num4 = bool.TryParse(csvData[i][COL_TAKARABAKO_ACTIVE], out bool result4) ? result4 : false;
        Takarabako.SetActive(num4);





    }

    /// <summary>
    /// 左の立ち絵の透明度変更
    /// </summary>
    private void LeftImageColor(float num)
    {
        Color color = LeftImg.color;
        color.a = num;
        LeftImg.color = color;
    }
    /// <summary>
    /// 右の立ち絵の透明度変更
    /// </summary>
    private void RightImageColor(float num)
    {
        Color color = LeftImg.color;
        color.a = num;
        RightImg.color = color;
    }


    /// <summary>
    /// 一文字ずつ表示するコルーチン
    /// </summary>
    /// <param name="text"></param>
    /// <returns></returns>
    IEnumerator Text(string text)
    {


        Logtext.text = "";



        for (int i = 0; i < text.Length; i++)
        {
            isTyping = true;
            // タグ開始
            if (text[i] == '<')
            {
                // > まで一気に表示（待たない）
                while (i < text.Length && text[i] != '>')
                {
                    Logtext.text += text[i];
                    i++;
                }

                if (i < text.Length)
                    Logtext.text += text[i];

                continue;
            }




            // 通常文字
            Logtext.text += text[i];
            yield return new WaitForSeconds(TYPING_INTERVAL_SECONDS);
        }

        isTyping = false;
    }

}
