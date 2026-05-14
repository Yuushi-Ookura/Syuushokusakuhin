using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class setacitvmaneger : MonoBehaviour
{
    [SerializeField] GameObject panelu;
    [SerializeField] Scriptobj_S scbj;
    [SerializeField] GameObject game;
    [SerializeField] AudioSource GameOver;
    // Start is called before the first frame update
    void Start()
    {
            panelu.SetActive(false);
        
    }

    // Update is called once per frame
    void Update()
    {
        if(scbj.playerzannki<=0)
        {
            panelu.SetActive(true);
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;
            scbj.continuecount++;
            GameOver.Play();
            scbj.playerzannki=5;
        
        }
    }
   
}
