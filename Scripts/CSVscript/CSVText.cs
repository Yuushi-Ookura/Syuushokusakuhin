using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class CSVText : MonoBehaviour
{
    public TextAsset csvFile;
 
    [SerializeField] public List<string[]> csvData = new List<string[]>(); //csvファイルの中身を入れるリスト
    public int i = 0;  //現在地
                       //名前を表示
    public TextMeshProUGUI Logtext;     //地の文・セリフ表示
    public Image LeftImg;　　//左の立ち絵
    public Image RightImg;　 //右の立ち絵
   
    public TextMeshProUGUI Name;
    public GameObject SceneObject,tobira,ranck,Takarabako;
  　
    
   

 

    [SerializeField] bool isTyping,csvFinisyu;
    [SerializeField] GameObject QuestionButton;

    bool TestBool = false;

    bool activeNum = false;
    // Start is called before the first frame update
    void Start()
    {
        CSVTouroku(csvFile);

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
        Name.text = csvData[i][0];

        QuestionButton.SetActive(false);

        string text = csvData[i][1];
        StartCoroutine(Text(text));


       

        if (!TestBool)
        {
            LeftImg.sprite = Resources.Load<Sprite>("Image/" + csvData[i][2]);
            RightImg.sprite = Resources.Load<Sprite>("Image/" + csvData[i][4]);
            LeftImageColor(float.Parse(csvData[i][3]));
            RightImageColor(float.Parse(csvData[i][5]));
            activeChange();

        }
    }

    // Update is called once per frame
    void Update()
    {
        if (i >= csvData.Count)
        {
            csvData.Clear();
            QuestionButton.SetActive(true);
            csvFinisyu = true;
            i = 0;
            activeNum = false;
            LeftImageColor(1f);
            RightImageColor(0.5f);
            TestBool = true;
          
        }
     
        if (!csvFinisyu)
        {
            if (Input.GetKeyDown(KeyCode.S) && !isTyping )
            {            
                    i++;
                if (i < csvData.Count)
                {
                    string text = csvData[i][1];
                    StartCoroutine(Text(text));
                    Name.text = csvData[i][0];
                    LeftImageColor(float.Parse(csvData[i][3]));
                    RightImageColor(float.Parse(csvData[i][5]));

                    if (!TestBool)
                    {
                        LeftImg.sprite = Resources.Load<Sprite>("Image/" + csvData[i][2]);
                        RightImg.sprite = Resources.Load<Sprite>("Image/" + csvData[i][4]);
                        activeChange();

                    }
                    activeChange2();
                }
            }
        }
       
       
       
      
    }
    public  void NextActive()
    {
        activeNum = true;
    }
   
    
    /// <summary>
    /// CSVファイルを登録する関数
    /// </summary>
    /// <param name="asset"></param>
    public void Question(TextAsset asset)
    {
      
        CSVTouroku(asset);
        csvFinisyu = false;
    }

   
   private void activeChange2()
    {

        if (activeNum)
        {
            bool num = bool.TryParse(csvData[i][2], out bool result) ? result : false;
        Takarabako.SetActive(num);
        }
    }

    /// <summary>
    /// 詳しい画像の表示・非表示
    /// </summary>
    private void activeChange()
    {
      
      bool num = bool.TryParse(csvData[i][6], out bool result) ? result : false;
      SceneObject.SetActive(num);


      bool num2 = bool.TryParse(csvData[i][7], out bool result2) ? result2 : false;
      tobira.SetActive(num2);


      bool num3 = bool.TryParse(csvData[i][8], out bool result3) ? result3 : false;
      ranck.SetActive(num3);
     
 
     
     

     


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
    private void  RightImageColor(float num)
    {
        Color color = LeftImg.color;
        color.a =num ;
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
            yield return new WaitForSeconds(0.05f);
        }

        isTyping = false;
    }

}
