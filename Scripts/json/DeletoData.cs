using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DeletoData : MonoBehaviour
{
    public static DeletoData Ins { get; private set; } 

    const string KAKUNINN="本当にデータを削除しますか？\nデータを削除すると元に戻せません。";
    const float WaitTime = 0.05f;

    [SerializeField] TextMeshProUGUI text;
    [SerializeField] string deta;
    [SerializeField] AudioSource charaudio;
    [SerializeField] bool active;
    [SerializeField] GameObject[] button;

    bool num;
    // Start is called before the first frame update
    void Start()
    {

        
       
    }
    void Awake()
    {
        if (Ins == null)
        {
            Ins = this;
         
        }
     
    }
    // Update is called once per frame

    private void OnEnable()
    {
        StartCoroutine(Text(KAKUNINN));
    }

    void Update()
    {
        for (int i = 0; i < button.Length; i++)
        {
            button[i].SetActive(active);
        }
       
           
        

        
    }
   public IEnumerator Text(string num)
    {
       text.text = null;
        foreach (char c in num)
        {
            text.text += c;
            if(c!=' ' && c != '\n')
            {
                charaudio.Play();
            }
           
            yield return new WaitForSeconds(WaitTime);
        }
       
        active=true;
        
    }
}
