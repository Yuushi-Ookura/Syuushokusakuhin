using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class createmaneger_chest : MonoBehaviour
{
    [SerializeField] Transform Player;

    [SerializeField] GameObject Chast;
  

    [SerializeField] Scriptobj_S Get_S;

    [SerializeField] List<GameObject> chast=new List<GameObject>();
    [SerializeField] List<GameObject> chast_reset=new List<GameObject>();

    [SerializeField] bahumaneger Bahumaneger;
   
    // Start is called before the first frame update
    void Start()
    {
                int randomu=0;
                if(Get_S.Chastcount==0){
                    Get_S.Chastcount=3;
                }



         for(int i=0;i<Get_S.Chastcount;i++)
            {
               randomu=Random.Range(0,chast.Count);
              GameObject game= Instantiate(Chast,chast[randomu].transform.position,chast[randomu].transform.rotation,this.gameObject.transform);
              chast.RemoveAt(randomu);
            game.GetComponent<cesttrigger>().Bahumaneger = Bahumaneger;
            game.GetComponent<CinemaCamera>().target =Player;
            Chast.SetActive(true);

            }
           chast.AddRange(chast_reset);
    

            
    }

    // Update is called once per frame
    void Update()
    {
        int randomu=0;
        if(Get_S.Chastcount==0)
        {
            for(int i=0;i<3;i++)
            {
                randomu=Random.Range(0,chast.Count);

               GameObject game= Instantiate(Chast,chast[randomu].transform.position,chast[randomu].transform.rotation,this.gameObject.transform);
               game.GetComponent<cesttrigger>().Bahumaneger=Bahumaneger;
              
                chast.RemoveAt(randomu);
                Chast.SetActive(true);

            }
            Get_S.Chastcount=3;
           chast.AddRange(chast_reset);

        }

    }
}
