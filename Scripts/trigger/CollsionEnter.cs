using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CollsionEnter : MonoBehaviour
{
    [SerializeField] int atackdamege=50;
        public GameObject player;
        
    // Start is called before the first frame update
    void Start()
    {
        player=GameObject.Find("root");
    }
    private void Reset()
    {
        atackdamege=50;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
      void OnParticleCollision(GameObject other) 
      {
       //other.gameObject.SetActive(false);
       if(other.gameObject.CompareTag("body")&&!Gamemaneger.Instance.isatack)
       {
         isdamege damege = player.GetComponent<isdamege>();


      
         //damege.atack();

             StartCoroutine(damege.isDamege(atackdamege));
         Debug.Log("ASHKUA");

         Gamemaneger.Instance.isatack=true;
       } 
    

        
    }
  
}
