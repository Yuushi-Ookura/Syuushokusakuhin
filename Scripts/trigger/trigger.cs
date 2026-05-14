using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class trigger : MonoBehaviour
{
    [SerializeField] PlayableDirector playable_U, plaable_D;
    [SerializeField] Pos pos;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Playerhand"))
        {
            if (pos == Pos.Up)
            {
                playable_U.Play();
               
                return;
            }
            if (pos == Pos.Down)
            {
                plaable_D.Play();
                return;
            }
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
}
public enum Pos
{
    Up,
    Down

}
