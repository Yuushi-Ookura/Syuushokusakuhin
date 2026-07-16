using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class isdamege : MonoBehaviour
{
 
   [SerializeField] public TextMeshProUGUI DamageText;
    [SerializeField] AudioSource enemy_audioSource;

    [SerializeField] public ScriptObj_audio enemy_audio;
    [SerializeField] public Scriptobj_S stetacu;

   
    [SerializeField] SkinnedMeshRenderer player;

    [SerializeField] int maxCpunt;
    // Start is called before the first frame update
    void Start()
    {
        DamageText.text = null;
    }

    // Update is called once per frame
    void Update()
    {
   
    }

  
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "skerutonatack" )  // 未処理の場合のみ実行
        {
            StartCoroutine(isDamege(5));
        }
        
        if(other.gameObject.CompareTag("enemyatack2"))
        {
            StartCoroutine(isDamege(6));

        } 
        if(other.gameObject.CompareTag("enmy"))
        {
            StartCoroutine(isDamege(4));

        } 
        if(other.gameObject.CompareTag("isdamege_k"))
        {
            StartCoroutine(isDamege(7));

        }
        
    }
    

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        BoxCollider collider = GetComponent<BoxCollider>();
        if (collider != null)
        {
            // コライダーのローカル→ワールド変換行列を作成
            Matrix4x4 oldMatrix = Gizmos.matrix;
            Gizmos.matrix = transform.localToWorldMatrix;

            // ローカル空間で描画
            Gizmos.DrawWireCube(collider.center, collider.size);

            // 元に戻す
            Gizmos.matrix = oldMatrix;
        }
    }
    public IEnumerator isDamege(int num)
    {
        int damege;
        //敵の攻撃力を10加算
        bool atack = false;

        if (Gamemaneger.Instance.Die[1] == false)
        {

            damege = Random.Range(stetacu.Atack_Enemy + num, stetacu.Atack_Enemy + num) - Gamemaneger.Instance.bougozouka;
            if (damege <= 0)
            {
                damege = 10;
            }
            Gamemaneger.Instance.enemyatack += damege;
            DamageText.text = "ダメージ\n" + damege.ToString();
            enemy_audioSource.clip = enemy_audio.enemyatack_audioClip[0];

            

            enemy_audioSource.Play();

        


            atack = true;
        }

        StartCoroutine(PlayerDame(Color.red,maxCpunt));

     

        yield return null;
    }

    /// <summary>
    /// プレイヤーがダメージを受けた際にマテリアルの色を変更する関数
    /// </summary>
    /// <returns></returns>
    public IEnumerator PlayerDame(Color color,int maxCount)
    {
        for(int i = 0; i < maxCount; i++)
        {
            yield return new WaitForSeconds(0.1f);
            player.material.color = color;
            yield return new WaitForSeconds(0.1f);
            player.material.color = Color.black;

        }
        yield return new WaitForSeconds(1f);

        DamageText.text = null;
        

        yield return null;


    }

}


