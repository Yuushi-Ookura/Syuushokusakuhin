using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UI;

/// <summary>
/// audioMixserクラスは、BGM（背景音楽）とSE（効果音）の音量を管理するスクリプトです。
/// プレイヤーが音量を変更できるようにします。
/// </summary>
public class audioMixser : MonoBehaviour
{
    // 定数
    const int MinorityConversion = 100; // 入力値をスライダー値に変換する係数
    const int Silent = -80;             // 無音状態のデシベル値
    const int DecibelConversion = 20;  // 音量をデシベルに変換する係数

    // AudioMixer（音量調整を行う）
    [SerializeField] AudioMixer audiomixer;

    // 入力アクションアセット（Input Systemを使用）
    [SerializeField] InputActionAsset inputActions;

    // BGMとSEのスライダーおよび対応するイメージ
    [SerializeField] Slider BGM, SE;
    [SerializeField] Image BGM_Imge, SE_Imge;

    // 入力アクション
    private InputAction SettingsAction; // 設定切り替えアクション
    private InputAction SliderValue;    // スライダー値変更アクション

    // 現在の設定対象（BGMまたはSE）
    [SerializeField] private Setting setting;

    /// <summary>
    /// 初期化処理。
    /// 入力アクションを有効化し、オブジェクトを非アクティブに設定します。
    /// </summary>
    void Start()
    {
        this.gameObject.SetActive(false); // 初期状態で非アクティブ

        // 入力アクションを取得
        SettingsAction = inputActions.FindAction("settingInput/Settings");
        SliderValue = inputActions.FindAction("settingInput/SliderValue");

        // 入力アクションを有効化
        SettingsAction.Enable();
        SliderValue.Enable();
    }

    /// <summary>
    /// 毎フレーム呼ばれる処理。
    /// 入力に応じて設定対象（BGMまたはSE）を切り替え、スライダー値を変更します。
    /// </summary>
    void Update()
    {
        // 設定対象を切り替える
        if (SettingsAction.WasPressedThisFrame())
        {
            if (setting == Setting.BGM)
            {
                setting = Setting.SE;
            }
            else if (setting == Setting.SE)
            {
                setting = Setting.BGM;
            }
        }

        // 現在の設定対象に応じてスライダーを操作
        SwitchSlider(setting);
    }

    /// <summary>
    /// 現在の設定対象に応じてスライダー値を変更します。
    /// </summary>
    /// <param name="setting">現在の設定対象（BGMまたはSE）</param>
    private void SwitchSlider(Setting setting)
    {
        Vector2 value = SliderValue.ReadValue<Vector2>(); // 入力値を取得
        float sliderValue = value.x; // X軸の値を使用

        switch (setting)
        {
            case Setting.BGM:
                // BGMスライダーの値を変更
                BGM.value += sliderValue / MinorityConversion;
                BGM_Imge.color = Color.yellow; // BGMスライダーを強調表示
                SE_Imge.color = Color.white;  // SEスライダーを通常表示
                break;
            case Setting.SE:
                // SEスライダーの値を変更
                SE.value += sliderValue / MinorityConversion;
                SE_Imge.color = Color.yellow; // SEスライダーを強調表示
                BGM_Imge.color = Color.white; // BGMスライダーを通常表示
                break;
        }
    }

    /// <summary>
    /// BGMの音量を変更します。
    /// </summary>
    /// <param name="volune">スライダーから取得した音量値（0.0〜1.0）</param>
    public void BGMChange(float volune)
    {
        if (volune <= 0f)
        {
            audiomixer.SetFloat("BGM", Silent); // 無音扱い
        }
        else
        {
        　　  //音量をデシベルに変換して設定
            audiomixer.SetFloat("BGM", Mathf.Log10(volune) * DecibelConversion);
        }
    }

    /// <summary>
    /// SEの音量を変更します。
    /// </summary>
    /// <param name="volune">スライダーから取得した音量値（0.0〜1.0）</param>
    public void SEChange(float volune)
    {
        if (volune <= 0f)
        {
            audiomixer.SetFloat("SE", Silent); // 無音扱い
        }
        else
        {
        　　  //音量をデシベルに変換して設定
            audiomixer.SetFloat("SE", Mathf.Log10(volune) * DecibelConversion);
        }
    }
}

/// <summary>
/// 設定対象を示す列挙型。
/// BGM（背景音楽）またはSE（効果音）を指定します。
/// </summary>
public enum Setting
{
    BGM, // 背景音楽
    SE   // 効果音
}
