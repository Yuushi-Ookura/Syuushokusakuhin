using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// cameramoveクラスは、プレイヤーの動きに追従するカメラの挙動を制御します。
/// マウスやコントローラーの入力に応じてカメラの回転や位置を調整し、
/// プレイヤーを追尾する機能を提供します。
/// </summary>
public class cameramove : MonoBehaviour
{
    // カメラの水平方向回転速度（マウスX）
    [SerializeField] float mouseSensitivity;

    // プレイヤーのGameObject（カメラが追従する対象）
    [SerializeField] GameObject Player_goj;

    // プレイヤーの現在座標を記録する変数
    [SerializeField] Vector3 Playervector;

    // 垂直方向の回転角度
    public float mouseY;

    // カメラの回転情報
    public Vector3 roteto;

    // カメラの垂直方向の回転ポイントとカメラの位置
    public Transform verticalPoint, CameraPos;

    // 水平方向の回転角度
    float RotetionX;

    // マウスの水平方向の移動量
    [HideInInspector] float mouseX;

    // カメラの垂直方向の回転制限（マウス操作時）
    [SerializeField] float minCameraY = -8f;
    [SerializeField] float maxCameraY = 70f;

    // カメラの垂直方向の回転制限（コントローラー操作時）
    [SerializeField] float minCameraY_C;
    [SerializeField] float maxCameraY_C;

    /// <summary>
    /// 初期化処理。
    /// プレイヤーの初期位置を記録し、カメラの初期位置を設定します。
    /// </summary>
    void Start()
    {
        // プレイヤーの初期位置を記録
        Playervector = Player_goj.transform.position;

        // カメラの初期位置を設定
        this.transform.position = CameraPos.position;
    }

    /// <summary>
    /// 毎フレーム呼ばれる処理。
    /// プレイヤーの動きに追従し、入力に応じてカメラの回転を制御します。
    /// </summary>
    void Update()
    {
        // ゲームが停止中の場合は処理を中断
        if (Inputsystem.Ins.isstop)
        {
            return;
        }

        // プレイヤーの移動分だけカメラも移動させる（追従）
        transform.position += Gamemaneger.Instance.playerpos - Playervector;

        // プレイヤーの現在位置を更新
        Playervector = Gamemaneger.Instance.playerpos;

        // マウスまたはコントローラーの入力に応じてカメラを回転
        if (!Gamemaneger.Instance.Contororar) // マウス操作
        {
            mouseX += Input.GetAxisRaw("Mouse X") * mouseSensitivity * Time.deltaTime;
            mouseY += Input.GetAxisRaw("Mouse Y") * -mouseSensitivity * Time.deltaTime;

            // 垂直方向の回転を制限
            mouseY = Mathf.Clamp(mouseY, minCameraY, maxCameraY);

            // カメラの回転を設定
            transform.rotation = Quaternion.Euler(0, mouseX, 0);
            verticalPoint.localRotation = Quaternion.Euler(mouseY, 0, 0);
        }
        else // コントローラー操作
        {
            mouseX += Input.GetAxis("R_Stick_H") * mouseSensitivity * Time.deltaTime;
            mouseY += Input.GetAxis("R_stick_V") * mouseSensitivity * Time.deltaTime;

            // 垂直方向の回転を制限
            mouseY = Mathf.Clamp(mouseY, minCameraY_C, maxCameraY_C);

            // カメラの回転を設定
            transform.rotation = Quaternion.Euler(0, mouseX, 0);
            verticalPoint.localRotation = Quaternion.Euler(-mouseY, 0, 0);
        }

        // カメラの現在位置をGameManagerに記録
        Gamemaneger.Instance.camerapos = this.transform.position;
    }
}
    


