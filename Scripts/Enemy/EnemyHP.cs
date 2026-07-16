using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHP : MonoBehaviour
{
    // --- マジックナンバー対策の定数 ---
    private const float BOSS_HP = 1000f;          // ボス敵の最大HP
    private const float NORMAL_HP = 100f;         // 通常敵の最大HP
    private const int NORMAL_ENEMY_NUM = 1;       // 通常色（赤にならない）扱いとなる敵番号

    private const int EXP_MIN = 90;               // 撃破時の経験値ランダム範囲（最小）
    private const int EXP_MAX = 100;              // 撃破時の経験値ランダム範囲（最大・exclusive）
    private const int DEFEATED_ALLY_DIE_INDEX = 1;// 敵撃破時にセットするDie配列添字

    private const float COLOR_FLASH_INTERVAL = 0.1f; // 色変化演出の待機時間

    [SerializeField] Slider enemyslider;
    [SerializeField] float hp;

    [SerializeField] TextMeshProUGUI text;
    [SerializeField] AudioSource enemy_audioSource;
    [SerializeField] AudioSource Player_audioSource;
    [SerializeField] Scriptobj_S stetasu;

    [SerializeField, HideInInspector] public SkinnedMeshRenderer EnemyMeshe;

    [SerializeField] public Color DamegeColor;

    [SerializeField] int Count_Damege;
    [SerializeField] int Count_Kaihuku;

    [SerializeField, HideInInspector] public EnemyAction EnemyAction;
    // Start is called before the first frame update
    void Start()
    {
        if (Gamemaneger.Instance.bossenemy)
        {
            hp = BOSS_HP;
        }
        else
        {
            hp = NORMAL_HP;
        }
        enemyslider.maxValue = hp;

        enemyslider.value = enemyslider.maxValue;

        if (Gamemaneger.Instance.Enemynum != NORMAL_ENEMY_NUM)
        {
            DamegeColor = Color.red;
        }
    }

    // Update is called once per frame
    void Update()
    {

        text.text = enemyslider.value.ToString() + "/" + enemyslider.maxValue;

        if (enemyslider.value > 0)
        {
            enemyslider.value = enemyslider.maxValue - Gamemaneger.Instance.atack;

        }








    }
    public void EnemyisDie()
    {
        int exp;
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
        Gamemaneger.Instance.Die[DEFEATED_ALLY_DIE_INDEX] = true;
        //Exp = Random.Range(stetasu.EXP / 10, stetasu.EXP / 5);
        exp = Random.Range(EXP_MIN, EXP_MAX);
        //Gamemaneger.Instance.Experience += Random.Range(stetasu.EXP/10,stetasu.EXP/5);
        Gamemaneger.Instance.Experience += exp;
        Gamemaneger.Instance.Experience2 += exp;
        Gamemaneger.Instance.batolu = false;
        if (Gamemaneger.Instance.bossenemy)
        {
            Gamemaneger.Instance.bossenemy_Die = true;
            Gamemaneger.Instance.Gamecuria = true;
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
                    yield return new WaitForSeconds(COLOR_FLASH_INTERVAL);
                    EnemyMeshe.material.color = Color.green;
                    yield return new WaitForSeconds(COLOR_FLASH_INTERVAL);
                    EnemyMeshe.material.color = Color.white;

                }
                EnemyAction = EnemyAction.Damege;
                break;

            case EnemyAction.Damege:
                for (int i = 0; i < Count_Damege; i++)
                {
                    yield return new WaitForSeconds(COLOR_FLASH_INTERVAL);
                    EnemyMeshe.material.color = DamegeColor;
                    yield return new WaitForSeconds(COLOR_FLASH_INTERVAL);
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
