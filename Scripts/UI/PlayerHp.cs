using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHp : MonoBehaviour
{
    [SerializeField] Slider playerslider;
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] AudioSource Player_audioSource;
    [SerializeField] GameObject game;

    [SerializeField] ScriptObj_audio scriptObj_audio;
    [SerializeField] Scriptobj_S stetacu;
    // Start is called before the first frame update
    void Start()
    {
        playerslider.value = playerslider.maxValue;
        playerslider.maxValue += stetacu.HPup;

    }

    // Update is called once per frame
    void Update()
    {
        if (Gamemaneger.Instance.playerHPup == true)
        {
            playerslider.maxValue += stetacu.HPup;
            Gamemaneger.Instance.playerHPup = false;
        }
       
            playerslider.value = playerslider.maxValue - Gamemaneger.Instance.enemyatack;
            text.text = playerslider.value + " / " + playerslider.maxValue;
        
           


    }
    public void HP()
    {
        if (playerslider.value <= 0)
        {
            Gamemaneger.Instance.Select = false;

            Gamemaneger.Instance.SentouFinisyu = true;

            Player_audioSource.clip=scriptObj_audio.Player_dai;
            Player_audioSource.volume = 1f;
            Player_audioSource.Play();
            Gamemaneger.Instance.Die[0] = true;
           Gamemaneger.Instance.PlayerDie=true;
            Gamemaneger.Instance.enemyatack=(int)playerslider.maxValue;
            Gamemaneger.Instance.batolu=false;

        }
    }
}
