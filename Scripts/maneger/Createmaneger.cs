using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Playables;

public class Createmaneger : MonoBehaviour
{
   
    [SerializeField] GameObject[] enemysu;
    [SerializeField] GameObject bossenemy2;
 
    [SerializeField] Transform oya;
    [SerializeField] AudioSource BossBGM,normalAudio;
    [SerializeField] AudioClip[] normalBGM;
    [SerializeField] EnemyHP enemy;
    [SerializeField] public PlayableDirector EnemyAtack;

    private void OnEnable()
    {
        if (Gamemaneger.Instance.Demo == false)
        {
            if (Gamemaneger.Instance.bossenemy == false)
            {
                Gamemaneger.Instance.Enemynum = Random.Range(1, enemysu.Length);
                Createenemy(Gamemaneger.Instance.Enemynum);


                normalAudio.clip = normalBGM[Gamemaneger.Instance.Enemynum];
                normalAudio.Play();
              
            }


            if (Gamemaneger.Instance.bossenemy == true)
            {
                GameObject cloane = Instantiate(bossenemy2, oya);
                cloane.transform.position = oya.transform.position;
                cloane.transform.rotation = oya.transform.rotation;
                SkinnedMeshRenderer EnemyMeshuu = cloane.GetComponentInChildren<SkinnedMeshRenderer>(true);
                enemy.EnemyMeshe = EnemyMeshuu;
                EnemyAtack = cloane.GetComponentInChildren<PlayableDirector>();




                BossBGM.Play();
              

            }
        }
        else
        {
            if (Gamemaneger.Instance.bossenemy == false)
            {

                GameObject cloan = Instantiate(enemysu[Gamemaneger.Instance.Enemynum], oya);
                cloan.transform.position = oya.transform.position;
                cloan.transform.rotation = oya.transform.rotation;
                SkinnedMeshRenderer EnemyMeshuu = cloan.GetComponentInChildren<SkinnedMeshRenderer>(true);
                enemy.EnemyMeshe = EnemyMeshuu;
                EnemyAtack=cloan.GetComponentInChildren<PlayableDirector>();
                normalAudio.clip = normalBGM[Gamemaneger.Instance.Enemynum];

                normalAudio.Play();
             

            }


            if (Gamemaneger.Instance.bossenemy == true)
            {

                GameObject cloane = Instantiate(bossenemy2, oya);
                cloane.transform.position = oya.transform.position;
                cloane.transform.rotation = oya.transform.rotation;
                SkinnedMeshRenderer EnemyMeshuu = cloane.GetComponentInChildren<SkinnedMeshRenderer>(true);
                enemy.EnemyMeshe = EnemyMeshuu;
                EnemyAtack = cloane.GetComponentInChildren<PlayableDirector>();



                BossBGM.Play();
                
            }
        }
    }
   

    /// <summary>
    /// 敵の生成処理
    /// </summary>
    /// <param name="num"></param>
    private void Createenemy(int num)
    {
       
        GameObject cloan = Instantiate(enemysu[Gamemaneger.Instance.Enemynum], oya);


        cloan.transform.position = oya.transform.position;
        cloan.transform.rotation = oya.transform.rotation;
        SkinnedMeshRenderer EnemyMeshu = cloan.GetComponentInChildren<SkinnedMeshRenderer>(true);
        //生成されたobjectからタイムラインを取得している
        EnemyAtack = cloan.gameObject.GetComponentInChildren<PlayableDirector>();
        enemy.EnemyMeshe = EnemyMeshu;
     
    }

 
  
}
