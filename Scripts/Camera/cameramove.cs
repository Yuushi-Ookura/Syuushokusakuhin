using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class cameramove : MonoBehaviour
{
    // カメラの水平方向回転速度（マウスX）
    [SerializeField] float mouseSensitivity;
    // カメラの垂直方向回転速度（マウスY）
    

    // プレイヤーのGameObject（カメラが追従する対象）
    [SerializeField] GameObject Player_goj;
    // プレイヤーの現在座標を記録する変数
    [SerializeField] Vector3 Playervector;

    public float mouseY;

   public Vector3 roteto;
    public Transform verticalPoint,CameraPos;

   

    float RotetionX;
   [HideInInspector] float mouseX;
    [SerializeField] float minCameraY=-8f;
    [SerializeField] float maxCameraY =70f;
    [SerializeField] float minCameraY_C;
    [SerializeField] float maxCameraY_C;


    // Startはゲーム開始時に1度だけ呼ばれる関数
    void Start()
    {
        // プレイヤーの初期位置を記録
        Playervector = Player_goj.transform.position;

     
     
         
        this.transform.position = CameraPos.position;

    }

    // Updateは毎フレーム呼ばれる関数
    void  Update()
    {
        if (Inputsystem.Ins.isstop)
        {
            return;
        }
      
        var localu = transform.localEulerAngles;

        //プレイヤーの移動分だけカメラも同じだけ移動させる（カメラがプレイヤーに追従する）
        transform.position += Gamemaneger.Instance.playerpos - Playervector;
        // プレイヤーの現在位置を更新
        Playervector = Gamemaneger.Instance.playerpos;

        // マウスの移動量を取得



        if (!Gamemaneger.Instance.Contororar)
            {
                mouseX += Input.GetAxisRaw("Mouse X")* mouseSensitivity*Time.deltaTime;
                mouseY += Input.GetAxisRaw("Mouse Y") * -mouseSensitivity*Time.deltaTime;
                 mouseY = Mathf.Clamp(mouseY, minCameraY, maxCameraY);
                transform.rotation = Quaternion.Euler(0, mouseX, 0);
                verticalPoint.localRotation = Quaternion.Euler(mouseY, 0, 0);
            }
            else
             {
                mouseX+=Input.GetAxis("R_Stick_H")*mouseSensitivity*Time.deltaTime;
                mouseY+=Input.GetAxis("R_stick_V")*mouseSensitivity*Time.deltaTime;

                mouseY = Mathf.Clamp(mouseY, minCameraY_C, maxCameraY_C);
                transform.rotation = Quaternion.Euler(0, mouseX, 0);
                verticalPoint.localRotation = Quaternion.Euler(-mouseY, 0, 0);
             }
        //Player_goj.transform.Rotate(Vector3.up * mouseX);


      

        //// マウスのX移動でカメラをプレイヤーの周りに水平回転させる
        //transform.RotateAround(Playervector, Vector3.up, mouseX );



        //transform.position = new Vector3 (mouseX, RotetionX, 0f);





        //transform.RotateAround(Playervector, transform.right, -mouseY );


        // 修正: Mathf.Clamp01 は引数を1つだけ受け取るメソッドです。ここでは Mathf.Clamp を使用して範囲を指定します。


        // マウスのY移動でカメラをプレイヤーの周りに垂直回転させる（上下）


        Gamemaneger.Instance.camerapos = this.transform.position;

     


    }

}
    


