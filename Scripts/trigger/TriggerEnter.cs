
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class triggerenter : MonoBehaviour
{
   private int _playerAtackAudio;
  
    [SerializeField] public TextMeshProUGUI atackText;

    [SerializeField] AudioSource AtackAudio;
 
    [SerializeField] public ScriptObj_audio enemy_audio;
    [SerializeField] public Scriptobj_S stetacu;

    // Start is called before the first frame update
    void Start()
    {
        atackText.text = null;

    }

    // Update is called once per frame
    void Update()
    {
      
       if(_playerAtackAudio >= enemy_audio.atack_audioClip.Length)
        {
            _playerAtackAudio = 0;
        }
     

        if (Gamemaneger.Instance.atackUp)
        {
            if (Gamemaneger.Instance.AtackupCount>3)
            {
                Gamemaneger.Instance.AtackupCount = 0;
                Gamemaneger.Instance.AtackUPBahu = 0;
                Gamemaneger.Instance.atackUp = false;
            }
        }

    }
    //敵に当たったら    
    //public void OnTriggerEnter(Collider other)
    //{
      


    //    if (other.tag == "enmy")
    //    {

    //        switch (Gamemaneger.Instance.isdamage)
    //        {
    //            case false:
    //                //switch文は敵の攻撃力を100加算
    //                switch (Gamemaneger.Instance.Turn)
    //                {
    //                    case false:
    //                        //プレイヤーの攻撃力を100加算

    //                        StartCoroutine(atack());

    //                        break;
    //                }
    //                break;


    //        }

    //    }

    //    if (other.CompareTag("enemyatack2"))
    //    {
    //        switch (Gamemaneger.Instance.isdamage)
    //        {
    //            case false:
    //                //switch文は敵の攻撃力を100加算
    //                switch (Gamemaneger.Instance.Turn)
    //                {
    //                    case false:
    //                        //プレイヤーの攻撃力を100加算
    //                        StartCoroutine(atack());
    //                        break;
    //                }
    //                break;


    //        }
    //    }
    //    if (other.CompareTag("isdamege_k"))
    //    {
    //        switch (Gamemaneger.Instance.isdamage)
    //        {
    //            case false:
    //                //switch文は敵の攻撃力を100加算
    //                switch (Gamemaneger.Instance.Turn)
    //                {
    //                    case false:
    //                        //プレイヤーの攻撃力を100加算
    //                        StartCoroutine(atack());
    //                        break;
    //                }
    //                break;


    //        }
    //    }
    //    if (other.CompareTag("skeruton"))
    //    {
    //        StartCoroutine(atack());
    //    }
    //    if (other.CompareTag("Dragon"))
    //    {
    //        StartCoroutine(atack());
    //    }

    //}

    public void EnemyAtack()
    {
        if (_playerAtackAudio < enemy_audio.atack_audioClip.Length)
        {
            AtackAudio.clip = enemy_audio.atack_audioClip[_playerAtackAudio];
            AtackAudio.Play();

        }
        StartCoroutine(atack());

    }

    IEnumerator atack()
    {
        int atack;
        atack = Random.Range(stetacu.Atack_Player, stetacu.Atack_Player + 11)
        +Gamemaneger.Instance.atackUP-Gamemaneger.Instance.atackdown+Gamemaneger.Instance.AtackUPBahu;
        //atack = Random.Range(90, 100);
        if (atack <= 0)
        {
            atack += 10 + Gamemaneger.Instance.AtackUPBahu;
        }
     
        Gamemaneger.Instance.atack += atack;
        Gamemaneger.Instance.atackText = atack;
        atackText.text = "ダメージ\n" + Gamemaneger.Instance.atackText.ToString();
        _playerAtackAudio++;

        yield return new WaitForSeconds(1f);
        atackText.text = null;
        yield return null;

    }
 
}
