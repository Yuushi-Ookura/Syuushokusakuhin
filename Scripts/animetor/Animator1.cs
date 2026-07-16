using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class animator1 : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] public GameObject enemy;


    
      // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
    
        
        animator.SetBool("Enemydie",Gamemaneger.Instance.Die[1]);
    }


    public void Animu()
    {


        Gamemaneger.Instance.isdamage = false;

    }
    public void posistoin()
    {
        //アニメーションが終わったら
        Gamemaneger.Instance.Turn = false;
        Gamemaneger.Instance.PlayerTrun = true;
        Gamemaneger.Instance.isaction2 = false;
      
        Gamemaneger.Instance.bgmvolume = Gamemaneger.Instance.maxbgmvolume;


    }
    public void Die()
    {
        Destroy(this.gameObject);
       
    }
   
}
