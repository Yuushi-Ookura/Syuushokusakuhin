using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("移動設定")]
    public float moveSpeed = 5f;          // 移動速度
    public float gravity;// 重力


    [Header("カメラ")]
    public Transform cameraTransform;     // Cinemachine が追従する Main Camera

    private CharacterController controller;
    private Vector3 velocity;             // Y方向の速度（重力・ジャンプ用）
    private bool isGrounded;              // 接地判定

    public Rigidbody rd;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // カメラ未設定なら Main Camera を自動で取得
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        // --- 1. 接地判定 ---
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f; // 接地中は落下速度をリセット

        // --- 2. 入力取得 ---
        float h = Input.GetAxis("Horizontal"); // A/D
        float v = Input.GetAxis("Vertical");   // W/S

        // --- 3. カメラ基準の移動ベクトル作成 ---
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        // Y軸成分を無視して水平移動
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        // 入力値とカメラ方向を掛け合わせて移動ベクトルを作成
        Vector3 move = forward * v + right * h;

        // --- 4. 移動実行 ---
        controller.Move(move * moveSpeed * Time.deltaTime);

        // --- 5. プレイヤー回転（移動方向に向ける） ---
        if (move != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(move);
        }

        // --- 6. ジャンプ ---
       
        // --- 7. 重力適用 ---
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        Vector3 dir = rd.velocity.normalized;
        dir.y = 0;
        // 移動方向がゼロでなければ、その方向を向く
        if (dir != Vector3.zero)
        {
            transform.forward = dir;
        }
      
    }
}