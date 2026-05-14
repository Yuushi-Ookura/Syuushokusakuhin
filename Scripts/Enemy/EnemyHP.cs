using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHP : MonoBehaviour
{
    [SerializeField] Slider enemyslider;
    [SerializeField] float hp;
   
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] AudioSource enemy_audioSource;
    [SerializeField] AudioSource Player_audioSource;
    [SerializeField] Scriptobj_S stetasu;

    [SerializeField,HideInInspector] public SkinnedMeshRenderer EnemyMeshe;

    [SerializeField] public Color DamegeColor;

    [SerializeField] int Count_Damege;
    [SerializeField] int Count_Kaihuku;

    [SerializeField, HideInInspector] public EnemyAction EnemyAction;
    // Start is called before the first frame update
    void Start()
    {
        if(Gamemaneger.Instance.bossenemy)
        {
            hp=1000;
        }
        else
        {
            hp=100;
        }
        enemyslider.maxValue=hp;

        enemyslider.value = enemyslider.maxValue;

        if (Gamemaneger.Instance.Enemynum != 1)
        {
            DamegeColor = Color.red;
        }
    }

    // Update is called once per frame
    void Update()
    {

        text.text = enemyslider.value.ToString() + "/" + enemyslider.maxValue;

        if (enemyslider.value >0)
        {
            enemyslider.value = enemyslider.maxValue - Gamemaneger.Instance.atack;

        }

         

      




    }
    public void EnemyisDie()
    {
        int  exp;
        StartCoroutine(Enemy(EnemyAction));
      
        //敵のHPが0以下になったら

        if (enemyslider.value > 0) { return; }


        Gamemaneger.Instance.SentouFinisyu = true;

        Debug.Log("敵が死んだ");
        Gamemaneger.Instance.Select = false;
            //敵の音を再生
            enemy_audioSource.Play();
           
            //プレイヤーの音を停止
            Player_audioSource.Stop();
            Gamemaneger.Instance.Die[1] = true;
            //Exp = Random.Range(stetasu.EXP / 10, stetasu.EXP / 5);
            exp = Random.Range(90,100);
            //Gamemaneger.Instance.Experience += Random.Range(stetasu.EXP/10,stetasu.EXP/5);
            Gamemaneger.Instance.Experience += exp;
            Gamemaneger.Instance.Experience2 += exp;
            Gamemaneger.Instance.batolu=false;
            if(Gamemaneger.Instance.bossenemy)
            {
                Gamemaneger.Instance.bossenemy_Die=true;
                Gamemaneger.Instance.Gamecuria=true;
            }
        if (EnemyfirstDie.Instance != null)
        {
            EnemyfirstDie.Instance.Die();

        }
        else
        {
                       Debug.Log("EnemyfirstDieのInstanceが見つかりません。");
        }






    }

    /// <summary>
    /// エネミーの色を変更の演出をしている
    /// </summary>
    /// <returns></returns>
   public IEnumerator Enemy(EnemyAction enemyAction)
    {
        switch (enemyAction) 
        {
            case EnemyAction.Kaihuku:
                for (int i = 0; i < Count_Kaihuku; i++)
                {
                    yield return new WaitForSeconds(0.1f);
                    EnemyMeshe.material.color = Color.green;
                    yield return new WaitForSeconds(0.1f);
                    EnemyMeshe.material.color = Color.white;

                }
                EnemyAction =EnemyAction.Damege;
                break;

            case EnemyAction.Damege:
                for (int i = 0; i < Count_Damege; i++)
                {
                    yield return new WaitForSeconds(0.1f);
                    EnemyMeshe.material.color = DamegeColor;
                    yield return new WaitForSeconds(0.1f);
                    EnemyMeshe.material.color = Color.white;

                }
                break;
        }
       
    }
}
public enum EnemyAction
{
    Damege,
    Kaihuku
}

