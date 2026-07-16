using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;

using UnityEngine;
using UnityEngine.Playables;

/// <summary>
/// TriggerTimeLineクラスは、プレイヤーが特定のトリガーエリアに入った際に、
/// PlayableDirectorを使用してタイムラインを再生する機能を提供します。
/// プレイヤーがエリアに入ると、上階または下階に移動する選択肢が表示され、
/// 入力に応じてタイムラインが再生されます。
/// </summary>
public class TriggerTimeLine : MonoBehaviour
{
    // 上階と下階のタイムラインを制御するPlayableDirector
    [SerializeField] PlayableDirector player_Up, Player_Down;
    // プレイヤーの位置（上階または下階）を示す列挙型
    [SerializeField] playerpos test;
    // 入力時間を計測するタイマー
    [SerializeField] float timer;
    // 入力が有効な最大時間
    [SerializeField] float maxtime;

    // タイムラインが再生中かどうかのフラグ
    bool isplay;

    /// <summary>
    /// 初期化処理（現在は未使用）
    /// </summary>
    void Start()
    {
    }

    /// <summary>
    /// 毎フレーム呼ばれる処理。
    /// プレイヤーがトリガーエリア内にいる間、入力を監視し、
    /// 条件を満たした場合にタイムラインを再生します。
    /// </summary>
    void Update()
    {
        // タイムラインが再生可能でない場合は処理を中断
        if (!isplay)
        {
            return;
        }

        // 入力が行われ、タイマーが最大時間を超えていない場合
        if ((Input.GetKey(KeyCode.V) || Input.GetKey(KeyCode.Joystick1Button1)) && timer < intaractiv.Inc.Maxtimer)
        {
            timer += Time.deltaTime;
            intaractiv.Inc.Maxtimer = maxtime;
            intaractiv.Inc.Timer(timer);
        }

        // タイマーが最大時間を超えた場合、タイムラインを再生
        if (timer > intaractiv.Inc.Maxtimer)
        {
            timer = 0;
            intaractiv.Inc.panell.SetActive(false);
            Playermove.Inc.PlayTaimeLine = true;
            // 上階に移動するタイムラインを再生
            if (test == playerpos.Up)
            {
                player_Up.Play();
                return;
            }

            // 下階に移動するタイムラインを再生
            if (test == playerpos.Down)
            {
                Player_Down.Play();
            }
        }
    }

    /// <summary>
    /// プレイヤーがトリガーエリアに入った際の処理。
    /// 入力パネルを表示し、上階または下階への移動選択肢を表示します。
    /// </summary>
    /// <param name="collsion">トリガーに入ったオブジェクト</param>
    private void OnTriggerEnter(Collider collsion)
    {
        if (collsion.CompareTag("Playerhand"))
        {
            isplay = true;
            intaractiv.Inc.Intaractiv.fillAmount = default;
            intaractiv.Inc.panell.SetActive(true);

          
        }
    }

    private void OnTriggerStay(Collider collsion)
    {
        if (collsion.CompareTag("Playerhand"))
        {
            // 上階への移動選択肢を表示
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

            // 下階への移動選択肢を表示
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
    /// <summary>
    /// プレイヤーがトリガーエリアから出た際の処理。
    /// 入力パネルを非表示にし、タイムライン再生を無効化します。
    /// </summary>
    /// <param name="collsion">トリガーから出たオブジェクト</param>
    private void OnTriggerExit(Collider collsion)
    {
        if (collsion.CompareTag("Playerhand"))
        {
            intaractiv.Inc.Intaractiv.fillAmount = default;
            intaractiv.Inc.panell.SetActive(false);
            isplay = false;
        }
    }

    /// <summary>
    /// デバッグ用にトリガーエリアをSceneビューで可視化します。
    /// </summary>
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
    public void EndLine()
    {
        Playermove.Inc.PlayTaimeLine = false;

    }
    /// <summary>
    /// プレイヤーの位置を示す列挙型。
    /// 上階（Up）または下階（Down）を指定します。
    /// </summary>
    public enum playerpos
    {
        Up = 0,   // 上階
        Down = 1, // 下階
    }
}
