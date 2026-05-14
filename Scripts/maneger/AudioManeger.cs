using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManeger : MonoBehaviour
{
    public static AudioManeger Ins { get; private set; }

    [SerializeField] ScriptObj_audio _Audio;
    //[SerializeField] AudioSource source;
    private void Start()
    {
      
    }
    private void Awake()
    {
        if (Ins == null)
        {
            Ins = this;
        }
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.Confined;
    }
    public  IEnumerator AudioPlay(AudioSource audio)
    {
       audio.clip = _Audio.selsectionAudio;
       audio.Play();
        //Debug.Log("AAA");
        yield return null;
    }
    public IEnumerator decision(AudioSource audio) 
    {
        audio.clip = _Audio.decision;
        audio.Play();
        yield return null;
    }
}
