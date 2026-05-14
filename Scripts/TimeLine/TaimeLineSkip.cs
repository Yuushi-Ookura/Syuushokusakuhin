using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;

public class TaimeLineSkip : MonoBehaviour
{
    [SerializeField] PlayableDirector TaimeLine;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void SkipTaimeLine(float taime)
    {
        TaimeLine.time = taime;
    }

}
