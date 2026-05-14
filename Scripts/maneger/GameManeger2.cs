using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManeger2 : MonoBehaviour
{
    public static GameManeger2 Ins { get; set; }
    // Start is called before the first frame update
    void Start()
    {
        Ins = this;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
