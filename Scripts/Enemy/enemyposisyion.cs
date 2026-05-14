using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class enemyposisyion : MonoBehaviour
{
  
    // Start is called before the first frame update
    void Start()
    {
      
    }

    // Update is called once per frame
    void Update()
    {
       
        if (Gamemaneger.Instance.Turn == true && this.gameObject != null && Gamemaneger.Instance.Die[1] == false)
        {
                this.transform.position = new Vector3(0.1f, -0.15f, 1.2f);           
        }
      
    }
}
