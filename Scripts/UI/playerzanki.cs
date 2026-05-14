using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Playables;

public class playerzanki : MonoBehaviour
{
    public static playerzanki Inc {  get; private set; }
    [SerializeField] TextMeshProUGUI zankiText;
    [SerializeField] TextMeshProUGUI zannkicount,playerZanki;
    [SerializeField] Scriptobj_S scbj;
   [SerializeField] public  GameObject Camera;
    [SerializeField] public GameObject chest;
    [SerializeField] PlayableDirector PlayerZankidwun;
  
    // Start is called before the first frame update
    private void Awake()
    {
        if (Inc == null)
        {
            Inc = this;
        }
    }

   
    // Update is called once per frame
    void Update()
    {
        zankiText.text = "：X" + scbj.playerzannki.ToString();
        zannkicount.text = "コンテニュー数：" + scbj.continuecount.ToString() + "回";
        if (Gamemaneger.Instance.PlayerDie)
        {
            PlayerZankidwun.Play();
            Gamemaneger.Instance.PlayerDie = false;
        }
        playerZanki.text= scbj.playerzannki.ToString();
    }

    public void Zankicountdown()
    {

        scbj.playerzannki--;
    }
}
