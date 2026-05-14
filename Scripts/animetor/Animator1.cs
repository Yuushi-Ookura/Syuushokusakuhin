using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class animator1 : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] public GameObject enemy;
    [SerializeField] ParticleSystem Atackpriticle;
    [SerializeField] AudioSource atackaudio;

    
      // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        //敵に当たったら
        animator.SetBool("isatack", Gamemaneger.Instance.Turn);
        
        animator.SetBool("Enemydie",Gamemaneger.Instance.Die[1]);
    }

  
    public void Animu()
    {
        Debug.Log("Animu");
       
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
    public void atack(int num)
    {
        switch(num){
            case 0:
             Atackpriticle.gameObject.SetActive(true);
              Atackpriticle.Play();
              atackaudio.Play();

             
              Debug.Log("SDGAadfg");
           
          break;
          case 1:

              Atackpriticle.Pause();
              Atackpriticle.gameObject.SetActive(false);
              atackaudio.Stop();

                Gamemaneger.Instance.Turn = false;
      
                Gamemaneger.Instance.isaction2 = false;
        Gamemaneger.Instance.isatack=false;

          break;
        }

    }
}
