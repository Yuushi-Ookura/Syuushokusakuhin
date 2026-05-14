using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Posstion : MonoBehaviour
{
    [SerializeField] GameObject[] games;
   
    // Start is called before the first frame update
    void Start()
    {
     
    }

    // Update is called once per frame
    void Update()
    {
        //playerの位置
        if (Gamemaneger.Instance.Turn == false && Gamemaneger.Instance.Die[0]==false)
        {


            switch (Gamemaneger.Instance.maingame_bools[Gamemaneger.Instance.atacknum])
            {
                case true:
                    games[0].transform.position = new Vector3(0.95f, -0.01f, 7.24f);

                    break;
            }
        }

       
        

                
    }
}
