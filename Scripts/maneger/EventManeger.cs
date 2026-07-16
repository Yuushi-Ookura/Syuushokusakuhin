using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// プレイヤーのアニメーション制御と、シーン読み込み（ローディング演出付き）を管理するクラス。
/// </summary>
public class EventManeger : MonoBehaviour
{
    [SerializeField] Animator Animator;

    // シーンロード中の進捗を表示するスライダー
    [SerializeField] Slider Slider;

    // 次に読み込むシーンのビルドインデックス（Build Settings上の並び順に対応）
    const int NextSceneIndex = 3;

    // AsyncOperation.progress は 0.9 で「読み込み完了直前」を表す仕様のため、
    // 0.9で割ることで進捗バーを 0～1 の範囲に正規化している
    const float SceneLoadProgressMax = 0.9f;

    // Animu() に渡すアニメーション操作の種類
    private enum AnimuCommand
    {
        StartRun = 0,   // 走りアニメーションを開始する
        StopRun = 1,    // 走りアニメーションを停止する
        Attack = 2      // 攻撃アニメーションのトリガーを発火する
    }

    // Update is called once per frame
    void Update()
    {
        // 毎フレーム、プレイヤーが走っているかどうかをAnimatorに反映する
        Animator.SetBool("RanAnimu", Gamemaneger.Instance.PlayerRan);
    }

    /// <summary>
    /// アニメーションイベントなどから呼び出され、指定した種類のアニメーション操作を行う。
    /// </summary>
    /// <param name="num">AnimuCommand に対応する数値（0:走り開始, 1:走り停止, 2:攻撃）</param>
    public void Animu(int num)
    {
        switch ((AnimuCommand)num)
        {
            case AnimuCommand.StartRun:
                // 走りアニメーションON（Update側のSetBoolに反映される）
                Gamemaneger.Instance.PlayerRan = true;
                break;

            case AnimuCommand.StopRun:
                // 走りアニメーションOFF
                Gamemaneger.Instance.PlayerRan = false;
                break;

            case AnimuCommand.Attack:
                // 攻撃アニメーションのトリガーを発火
                Animator.SetTrigger("AtackAnimu");
                break;
        }
    }

    /// <summary>
    /// 次のシーン（NextSceneIndex）への遷移を開始する。
    /// </summary>
    public void Scene()
    {
        StartCoroutine(LoadScene(NextSceneIndex));
    }

    /// <summary>
    /// 指定したビルドインデックスのシーンを非同期で読み込みつつ、
    /// 読み込み進捗をSliderに反映する。
    /// </summary>
    /// <param name="num">読み込むシーンのビルドインデックス</param>
    IEnumerator LoadScene(int num)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(num);

        while (!operation.isDone)
        {
            // operation.progress は 0.9 までしか上がらない仕様のため、
            // 0.9で割って 0～1 のスライダー値に変換している
            float progress = Mathf.Clamp01(operation.progress / SceneLoadProgressMax);
            Slider.value = progress;
            yield return null;
        }
    }
}