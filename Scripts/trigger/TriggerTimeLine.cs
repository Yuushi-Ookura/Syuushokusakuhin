using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;

using UnityEngine;
using UnityEngine.Playables;

public class TriggerTimeLine : MonoBehaviour
{
    [SerializeField] PlayableDirector player_Up,Player_Down;
    [SerializeField] playerpos test;
    [SerializeField] float timer;
    [SerializeField] float maxtime;
   

    bool isplay;
    // Start is called before the first frame update
    void Start()
    {
      
       
    }

    // Update is called once per frame
    void Update()
    {
        if (!isplay)
        {
            return;
        }
        if (Input.GetKey(KeyCode.V)||Input.GetKey(KeyCode.Joystick1Button1)
            &&timer<intaractiv.Inc.Maxtimer)
        {
            timer += Time.deltaTime;
            intaractiv.Inc.Maxtimer = maxtime;
            intaractiv.Inc.Timer(timer);
        }
        if (timer > intaractiv.Inc.Maxtimer)
        {
            timer = 0;
            intaractiv.Inc.panell.SetActive(false);
           
            if (test == playerpos.Up)
            {
                player_Up.Play();
               
                

                return;
            }
            if (test == playerpos.Down)
            {
                Player_Down.Play();
              
               

            }

        }
    }
    private void OnTriggerEnter(Collider collsion)
    {
        if (collsion.CompareTag("Playerhand"))
        {
           
            isplay = true;
          
                
                intaractiv.Inc.Intaractiv.fillAmount = 0;
                intaractiv.Inc.panell.SetActive(true);

                if (test == playerpos.Up)
                {
                    if (!Gamemaneger.Instance.Contororar)
                    {
                        intaractiv.Inc.text.text = "2階に上がる（Vキー）";
                    }
                    else
                    {
                        intaractiv.Inc.text.text = "2階に上がる（Bボタン）";

                    }

                }
                if (test == playerpos.Down)
                {
                    if (!Gamemaneger.Instance.Contororar)
                    {
                        intaractiv.Inc.text.text = "1階にさがる（Vキー）";

                    }
                    else
                    {
                        intaractiv.Inc.text.text = "1階に上がる（Bボタン）";

                    }

                }

            
          
        }
    }
    private void OnTriggerExit(Collider collsion)
    {
        if (collsion.CompareTag("Playerhand"))
        {

           
            intaractiv.Inc.Intaractiv.fillAmount = 0;
            intaractiv.Inc.panell.SetActive(false);
            isplay = false;

        }
    }

   

    private void OnDrawGizmos()
    {
        // ギズモの色を黄色に設定
        Gizmos.color = Color.yellow;

        // BoxColliderコンポーネントを取得
        BoxCollider collider = GetComponent<BoxCollider>();
        if (collider == null) return;

        // 現在のギズモの変換行列を保存
        Matrix4x4 originalMatrix = Gizmos.matrix;

        // オブジェクトの位置、回転、スケールを反映した変換行列を作成
        Matrix4x4 trs = Matrix4x4.TRS(
            transform.position,    // 位置
            transform.rotation,    // 回転
            transform.lossyScale   // スケール
        );

        // ギズモの変換行列を設定
        Gizmos.matrix = trs;

        // コライダーの中心位置とサイズを考慮してワイヤーフレームのキューブを描画
        Gizmos.DrawWireCube(collider.center, collider.size);

        // ギズモの変換行列を元に戻す
        Gizmos.matrix = originalMatrix;
    }
    public enum playerpos
    {
        Up = 0,
        Down = 1,
    }
}
