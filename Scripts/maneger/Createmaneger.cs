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
                switch (Gamemaneger.Instance.Enemynum)
                {
                    case 1: StartCoroutine(audio(0.05f, 0.03f, 0.05f)); break;

                    case 2: StartCoroutine(audio(0.2f, 0.03f, 0.2f)); break;

                    case 3: StartCoroutine(audio(0.1f, 0.04f, 0.1f)); break;

                    case 4: StartCoroutine(audio(0.08f, 0.03f, 0.08f)); break;

                    case 5: StartCoroutine(audio(0.1f, 0.04f, 0.1f)); break;
                }
            }


            if (Gamemaneger.Instance.bossenemy == true)
            {
                GameObject cloane = Instantiate(bossenemy2, oya);
                cloane.transform.position = oya.transform.position;
                cloane.transform.rotation = oya.transform.rotation;
                SkinnedMeshRenderer EnemyMeshuu = cloane.GetComponentInChildren<SkinnedMeshRenderer>(true);
                enemy.EnemyMeshe = EnemyMeshuu;

             


                BossBGM.Play();
                StartCoroutine(audio(0.2f, 0.03f, 0.2f));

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
                switch (Gamemaneger.Instance.Enemynum)
                {
                    case 1: StartCoroutine(audio(0.05f, 0.03f, 0.05f)); break;

                    case 2: StartCoroutine(audio(0.2f, 0.03f, 0.2f)); break;

                    case 3: StartCoroutine(audio(0.1f, 0.04f, 0.1f)); break;

                    case 4: StartCoroutine(audio(0.08f, 0.03f, 0.08f)); break;

                    case 5: StartCoroutine(audio(0.1f, 0.04f, 0.1f)); break;
                }

            }


            if (Gamemaneger.Instance.bossenemy == true)
            {
                Createenemy(Gamemaneger.Instance.Enemynum);


                BossBGM.Play();
                StartCoroutine(audio(0.2f, 0.03f, 0.2f));
            }
        }
    }
    // Start is called before the first frame update
    void Start()
    {
      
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

    // Update is called once per frame
    void Update()
    {
      
       
    }
    IEnumerator audio(float max,float min,float First)
    {
      
        yield return null;
    }
}
