using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class buttonmaneger : MonoBehaviour
{
    const string DELETO="データを削除しました。";
    public static buttonmaneger Instance { get; private set; }
    [SerializeField] Scriptobj_S scbj;
    [SerializeField] GameObject panelu;
    [SerializeField] PlayableDirector playable;
    [SerializeField] GameObject Image;
 

    [SerializeField] public bool Question_button1, Question_button2, Question_button3;
    // Start is called before the first frame update
    void Start()
    {

       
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

    }
    public void continuebutton()
    {
        panelu.SetActive(false);
    }
    public void GamecuriaButton(string URL)
    {
        Application.OpenURL(URL);
    }
    public void TaimeLine()
    {
        playable.Play();
        Image.SetActive(false);
        ResetKansuu();
    }
    /// <summary>
    /// 変数のリセット
    /// </summary>
    private void ResetKansuu()
    {

        Gamemaneger.Instance.atack = 0;
        Gamemaneger.Instance.atacknum = 0;
        Gamemaneger.Instance.caracter = Who.Empty;
        Gamemaneger.Instance.Select = false;
        Gamemaneger.Instance.startzanken = false;
        Gamemaneger.Instance.isaction = false;
        Gamemaneger.Instance.isaction2 = false;
        Gamemaneger.Instance.Atack_selection = false;
        Gamemaneger.Instance.magic_selection = false;
        Gamemaneger.Instance.Turn = false;
        Gamemaneger.Instance.isdamage = false;
        for (int i = 0; i < Gamemaneger.Instance.maingame_bools.Length; i++)
        {
            Gamemaneger.Instance.maingame_bools[i] = false;
        }
        for (int i = 0; i < Gamemaneger.Instance.Die.Length; i++)
        {
            Gamemaneger.Instance.Die[i] = false;
        }
        for (int i = 0; i < Gamemaneger.Instance.ismagic.Length; i++)
        {
            Gamemaneger.Instance.ismagic[i] = false;
        }
        scbj.EnemyRandmu = 0;
        Gamemaneger.Instance.Bossfaite = false;
        Gamemaneger.Instance.Gamecuria = false;
        Gamemaneger.Instance.bossenemy = false;
        Gamemaneger.Instance.bossenemy_Die = false;
      
    }
    public void ResetVecter() 
    {

        Gamemaneger.Instance.camerapos = Gamemaneger.Instance.defaultcamerapos;
        Gamemaneger.Instance.playerpos = Gamemaneger.Instance.defaults_playerpos;
        Gamemaneger.Instance.roteto = Gamemaneger.Instance.defaults_roteto;

    }
    public void Scene(int num)
    {
        SceneManager.LoadScene(num);
    }
    public void SetActiv_true(GameObject obj)
    {
        obj.SetActive(true);
    }
    public void SetActiv_false(GameObject obj)
    {
        obj.SetActive(false);
    }
    public void Kye_plus(Button button)
    {
        scbj.kye += 1;


        button.interactable = false;
    }
    public void Buttoninteractable(int num)
    {
        switch (num)
        {
            case(int) Buttonnum.Quest_button1:
                   QuestManeger.Ins.Quest1_Clear = false;
                //
                //
               
                SaveManeger.Instance.FirstSave();

                break;
            case (int)Buttonnum.Quest_button2:
                
                   QuestManeger.Ins.Quest2_Clear = false;
                SaveManeger.Instance.FirstSave();

                break;
            case (int)Buttonnum.Quest_button3:
              QuestManeger.Ins.Quest3_Clear = false;
                SaveManeger.Instance.FirstSave();

                break;
        }
    }
    public void Audio(AudioSource audio)
    {
        audio.Play();
    }

    public void audio_stop(AudioSource audio)
    {
        audio.Stop();
    }
    public void Ansaer(bool ansawr)
    {
        Gamemaneger.Instance.Bossfaite = ansawr;
        Gamemaneger.Instance.bossenemy = ansawr;
        setactiv1.Instance.ButtonActive = ansawr;
        
        if (ansawr)
        {
            return;
        }
        else
        {
            Inputsystem.Ins.isstop = false;
        }
    }
       
    public void Textactiv(string text)
    {
        StartCoroutine(DeletoData.Ins.Text(text));
    }


}
public enum Buttonnum
{
   Quest_button1=1,
   Quest_button2=2,
    Quest_button3=3,
}
