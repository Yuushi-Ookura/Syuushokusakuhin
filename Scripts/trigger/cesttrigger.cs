using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Playables;

/// <summary>
/// cesttriggerクラスは、プレイヤーが特定の宝箱に接触した際の挙動を制御します。
/// 宝箱を開けると、タイムラインの再生、サウンドの再生、
/// パーティクルの表示、ステータスの変更などを行います。
/// </summary>
public class cesttrigger : MonoBehaviour
{
    // 宝箱のメッシュを管理するフィールド
    [SerializeField] MeshFilter mesh;       // 現在のメッシュ
    [SerializeField] Mesh GetMesh;          // 宝箱を開けた後のメッシュ
    [SerializeField] Mesh resetmesh;        // 宝箱を閉じた状態のメッシュ
    [SerializeField] bool GetMeshBool;      // 宝箱が開けられる状態かどうか

    // サウンド再生用のAudioSource
    [SerializeField] AudioSource Audio;

    // パーティクルシステム
    [SerializeField] ParticleSystem system;

    // ステータス情報を保持するScriptableObject
    [SerializeField] Scriptobj_S scj;

    // タイムライン再生用のPlayableDirector
    [SerializeField] PlayableDirector playable;

    // カメラオブジェクト
    [SerializeField] GameObject Camera;

    // タイマー関連
    [SerializeField] float timer;           // 現在のタイマー値
    [SerializeField] float maxtimer;        // タイマーの最大値

    // カメラ制御用のCinemaCamera
    [SerializeField] CinemaCamera RayCamera;

    // 宝箱の管理を行うbahumaneger
    [SerializeField] public bahumaneger Bahumaneger;

    // 宝箱が開けられたかどうかのフラグ
    private bool OpenChest;

    /// <summary>
    /// 初期化処理。カメラを非アクティブに設定します。
    /// </summary>
    void Start()
    {
        Camera.SetActive(false);
    }

    /// <summary>
    /// 毎フレーム呼ばれる処理。
    /// 宝箱が開けられる状態で、プレイヤーが入力を行った場合に宝箱を開けます。
    /// </summary>
    void Update()
    {
        // 宝箱が開けられない状態の場合は処理を中断
        if (!GetMeshBool)
        {
            return;
        }

        // 入力が行われ、タイマーが最大値を超えていない場合
        if ((Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.Joystick1Button0)) && GetMeshBool && timer < intaractiv.Inc.Maxtimer)
        {
            intaractiv.Inc.Maxtimer = maxtimer;
            timer += Time.deltaTime;
            intaractiv.Inc.Timer(timer);
        }

        // タイマーが最大値を超えた場合、宝箱を開ける処理を実行
        if (timer > intaractiv.Inc.Maxtimer && !OpenChest)
        {
            mesh.mesh = GetMesh; // 宝箱を開けた後のメッシュに変更
            Gamemaneger.Instance.Rand = Random.Range(1, 100); // ランダム値を生成
            Debug.Log(Gamemaneger.Instance.Rand);
            scj.Chastcount--; // 宝箱の残り数を減少

            StartCoroutine(timeline()); // タイムラインを再生
            Audio.Play(); // サウンドを再生
            timer = default;
            intaractiv.Inc.Intaractiv.fillAmount = default;
            intaractiv.Inc.panell.SetActive(false);
            intaractiv.Inc.enabled = false;
            OpenChest = true; // 宝箱が開けられたフラグを設定
            Playermove.Inc.PlayTaimeLine = true;
        }

        // サウンドが再生中の場合、パーティクルの色を変更して再生
        if (Audio.isPlaying)
        {
            switch (Gamemaneger.Instance.StatusUPnum)
            {
                case StatusType.AttackUP:
                    var main = system.main;
                    main.startColor = Color.red;
                    break;
                case StatusType.DefenseUP:
                    var main2 = system.main;
                    main2.startColor = Color.green;
                    break;
                case StatusType.AttackDown:
                    var main3 = system.main;
                    main3.startColor = Color.blue;
                    break;
            }
            system.Play(); // パーティクルを再生
        }
    }

    /// <summary>
    /// プレイヤーが宝箱に接触した際の処理。
    /// 宝箱を開けるためのUIを表示します。
    /// </summary>
    /// <param name="other">接触したオブジェクト</param>
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("player"))
        {
            GetMeshBool = true;
            intaractiv.Inc.panell.SetActive(true);
            intaractiv.Inc.Intaractiv.fillAmount = default;
        }
    }

    /// <summary>
    /// プレイヤーが宝箱に接触している間の処理。
    /// 宝箱を開けるための操作説明を表示します。
    /// </summary>
    /// <param name="other">接触しているオブジェクト</param>
    private void OnCollisionStay(Collision other)
    {
        if (other.gameObject.CompareTag("player"))
        {
            if (!Gamemaneger.Instance.Contororar)
            {
                intaractiv.Inc.text.text = "Spaceを押して宝箱を開けよう！！";
                RayCamera.Player = other.transform;
            }
            else
            {
                intaractiv.Inc.text.text = "Aボタンを押して宝箱を開けよう！！";
            }
        }
    }

    /// <summary>
    /// プレイヤーが宝箱から離れた際の処理。
    /// 宝箱を閉じた状態に戻し、UIを非表示にします。
    /// </summary>
    /// <param name="other">離れたオブジェクト</param>
    private void OnCollisionExit(Collision other)
    {
        if (other.gameObject.CompareTag("player"))
        {
            mesh.mesh = resetmesh; // 宝箱を閉じた状態に戻す
            GetMeshBool = false;
            intaractiv.Inc.Intaractiv.fillAmount = default;
            intaractiv.Inc.panell.SetActive(false);
            RayCamera.Player = null;
        }
    }

    /// <summary>
    /// タイムラインを再生するコルーチン。
    /// </summary>
    IEnumerator timeline()
    {
        playerzanki.Inc.Camera.SetActive(false);
        Playermove.Inc.Anim_player.SetTrigger("FirstSave");
        Playermove.Inc.Anim_player.SetBool("otakaraget", true);
        Playermove.Inc.PlayerMesh.enabled = true;
        playable.Play(); // タイムラインを再生
        yield return null;
    }

    /// <summary>
    /// 宝箱を削除する処理。
    /// </summary>
    public void Desutoroy()
    {
        Bahumaneger.BahuTexton = true;
        playerzanki.Inc.Camera.SetActive(true);
        Playermove.Inc.Anim_player.SetBool("otakaraget", false);
        Playermove.Inc.PlayerMesh.enabled = false;
        Playermove.Inc.PlayTaimeLine = false;
        Destroy(gameObject); // 宝箱オブジェクトを削除
    }
}
