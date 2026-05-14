using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewScriptObj_audio", menuName = "ScriptObj_audio")]
public class ScriptObj_audio : ScriptableObject
{
   public AudioClip[] atack_audioClip;
   public AudioClip[] magic_audioClip;

    public AudioClip[] enemyatack_audioClip;

   public AudioClip Player_dai;
    public AudioClip[] Victory_defeat;

    public AudioClip LV_up;

    public AudioClip selsectionAudio, decision;

    public AudioClip[] SetumeiAudio,setumei_C;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}


