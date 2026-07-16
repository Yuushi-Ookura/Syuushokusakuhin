
using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

/// <summary>
/// CinemaCameraクラスは、カメラの位置や挙動を制御するスクリプトです。
/// 主に壁などの障害物を検知し、カメラがプレイヤーを視認できるように調整します。
/// また、デバッグ用にRay（光線）を描画する機能も備えています。
/// </summary>
public class CinemaCamera : MonoBehaviour
{
    // カメラオブジェクト（Rayを発射するカメラ）
    [SerializeField] Camera RayCamer;
    // Ray（光線）の最大距離
    [SerializeField] float RayDistance;
    // Rayが検知するレイヤー（壁など）
    [SerializeField] LayerMask wallLayer;
    // カメラのリセット位置
    [SerializeField] Transform ResetPos;
    // Cinemachineの仮想カメラ
    [SerializeField] CinemachineVirtualCamera vcam;

  
    // プレイヤーのTransform
   public Transform Player;
    
  

    /// <summary>
    /// 毎フレーム呼ばれる処理。
    /// プレイヤーの位置に基づいてカメラの挙動を制御し、
    /// 障害物がある場合はカメラ位置を調整します。
    /// </summary>
    void Update()
    {
        // プレイヤーが設定されている場合、カメラをプレイヤーの方向に向ける（現在はコメントアウト）
        if (Player != null)
        {
           RayCamer.transform.LookAt(Player);
            vcam.LookAt = Player;
            vcam.Follow = Player;
        }

        // RayCamerがアクティブな場合、Rayを発射して障害物を検知
        if (RayCamer.gameObject.activeSelf)
        {
            // カメラから現在のオブジェクトへの方向を計算
            Vector3 dir = (ResetPos.position - transform.position).normalized;
            float distance = Vector3.Distance(transform.position, ResetPos.transform.position);

            // Rayを発射して障害物を検知
            if (Physics.Raycast(transform.position, dir, out RaycastHit hit, distance, wallLayer))
            {
                // 障害物がある場合、カメラを壁の手前に移動
                RayCamer.transform.position = hit.point - dir * 1f;
                Debug.Log("Ray hit: " + hit.collider.name);
            }
            else
            {
                // 障害物がない場合、カメラをリセット位置に移動
                RayCamer.transform.position = ResetPos.position;
            }
        }
    }

    /// <summary>
    /// デバッグ用にSceneビューでRayを可視化します。
    /// </summary>
    private void OnDrawGizmos()
    {
        if (RayCamer == null) return;

        // 赤い線でRayを描画
        Gizmos.color = Color.red;
        Gizmos.DrawLine(
            transform.position,
            RayCamer.transform.position
        );
    }
}
