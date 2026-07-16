
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ActionButtonクラスは、バトルコマンドの選択や実行、
/// レベルアップ処理、攻撃・魔法・じゃんけんの実行など
/// プレイヤーのアクションに関する共通処理をまとめた基底クラスです。
/// 各種サウンド再生やセーブデータのロード・保存も担当します。
/// </summary>
public class ActionButton : MonoBehaviour
{
    // 攻撃や魔法などのサウンド再生用AudioSource
    [SerializeField] public AudioSource audioSource;
    // 攻撃・魔法・レベルアップなどのサウンドクリップをまとめたScriptableObject
    [SerializeField] public ScriptObj_audio scriptObj_audio;
    // プレイヤーのステータス情報を保持するScriptableObject
    [SerializeField] public Scriptobj_S statasu;
    // レベルアップ時の処理を行うかどうかのフラグ
    [SerializeField] public bool lvup;


    private int _atackAudioNum;
    // セーブデータ

  
    /// <summary>
    /// Startは初期化処理。
    /// lvupフラグが立っている場合はセーブデータからプレイヤーステータスを復元します。
    /// </summary>
    void Start()
    {
       
        if (lvup)
        {
            SaveData data = SaveManeger.Instance.Load();
            statasu.LV_up = data.Lv;
            statasu.EXP = data.exp;
            statasu.HPup = (int)data.PlayerHP;
            statasu.Atack_Player = data.Atack_Player;
        }
    }

    /// <summary>
    /// Updateは毎フレーム呼ばれます。
    /// MPが100を超えた場合は100に制限します。
    /// </summary>
    void Update()
    {
       
       
    }

    /// <summary>
    /// コマンド選択時の処理。
    /// numに応じて攻撃・魔法・じゃんけんの選択状態を切り替えます。
    /// </summary>
    public void action(int num)
    {
        switch (num)
        {
            case(int)Comand.Atack:
                // 攻撃選択
                Gamemaneger.Instance.Atack_selection = true;
                Gamemaneger.Instance.magic_selection = false;
                Gamemaneger.Instance.Zyankenselection = false;
                break;
            case (int)Comand.Magic:
                // 魔法選択
                Gamemaneger.Instance.magic_selection = true;
                Gamemaneger.Instance.Atack_selection = false;
                Gamemaneger.Instance.Zyankenselection = false;
                break;
            case(int)Comand.Zyanken:
                // じゃんけん選択
                Gamemaneger.Instance.Zyankenselection = true;
                Gamemaneger.Instance.magic_selection = false;
                Gamemaneger.Instance.Atack_selection = false;
                break;
        }
    }
   
    /// <summary>
    /// 攻撃コマンド実行時の処理。
    /// numで攻撃の種類を指定し、MP消費・サウンド再生・状態更新を行います。
    /// </summary>  
    public void isatack(int num)
    {
        Gamemaneger.Instance.atacknum = num;
        Gamemaneger.Instance.Atack_selection = false;
       
        Gamemaneger.Instance.isaction2 = true;
        Gamemaneger.Instance.maingame_bools[num] = true;

        Gamemaneger.Instance.PlayerTrun = false;


        // 攻撃ごとのMP消費
        switch (num)
        {
            case (int)AtackComand.ComboAttack:
                Gamemaneger.Instance.Mp -= 20;
                break;
            case (int)AtackComand.SingleAttack:
                Gamemaneger.Instance.Mp -= 10;
                break;
            case (int)AtackComand.ThreeStageAttack:
                Gamemaneger.Instance.Mp -= 30;
                
                break;
        }
    }

    /// <summary>
    /// 魔法コマンド実行時の処理。
    /// numで魔法の種類を指定し、MPやHPの増減、サウンド再生、パーティクル再生などを行います。
    /// </summary>
    public void magic(int num)
    {
        Gamemaneger.Instance.magic_selection = false;
        audioSource.clip = scriptObj_audio.magic_audioClip[num];
        audioSource.Play();
        Gamemaneger.Instance.isaction2 = true;
        Gamemaneger.Instance.ismagic[num] = true;

        Gamemaneger.Instance.PlayerTrun = false;

        switch (num)
        {
            case (int)MagicComand.MpRecovery:
                // MP回復魔法
                if (Gamemaneger.Instance.Mp <= 100)
                {
                    Gamemaneger.Instance.Mp += 60;
                    setactiv.Ins.MP_particle.Play();
                }
                break;
            case (int)MagicComand.StaminaRecovery:
                // HP回復魔法
                if (Gamemaneger.Instance.enemyatack <= 100 + statasu.HPup)
                {
                    Gamemaneger.Instance.enemyatack -= 60;
                    setactiv.Ins.HP_particle.Play();
                    Gamemaneger.Instance.Mp -= 50;
                }
                if (Gamemaneger.Instance.enemyatack <= 0)
                {
                    Gamemaneger.Instance.enemyatack = 0;
                }
                break;
            case (int)MagicComand.AttackPowerUp:
                if (!Gamemaneger.Instance.atackUp)
                {
                    Gamemaneger.Instance.AtackUPBahu += 30;
                    Gamemaneger.Instance.atackUp = true;
                    Gamemaneger.Instance.Mp -= 80;
                    setactiv.Ins.AtackUpParticle.Play();
                }
                break;
        }
    }

    /// <summary>
    /// レベルアップ時の処理。
    /// ステータスの増加、サウンド再生、セーブデータの保存を行います。
    /// </summary>
    public void LV_up()
    {
        statasu.HPup += 30;
        Gamemaneger.Instance.playerHPup = true;
        Gamemaneger.Instance.playerHPup2 = true;
        statasu.LV_up++;
        statasu.EXP += 200;
        statasu.Atack_Player += 5;
        Gamemaneger.Instance.Experience = 0;
        Gamemaneger.Instance.Lv_Up = false;
        Gamemaneger.Instance.enemyatack = 0;
        audioSource.clip = scriptObj_audio.LV_up;
        audioSource.Play();
        lvup = true;

        // セーブデータ保存
        SaveManeger.Instance.FirstSave();
    }

    /// <summary>
    /// じゃんけんコマンド実行時の処理。
    /// プレイヤーと敵の手を決定し、結果判定フラグを立てます。
    /// </summary>
    public void Zyankenselction(Result num)
    {
        Gamemaneger.Instance.Zyankenselection = false;
        Gamemaneger.Instance.zyankennum = num;
        Gamemaneger.Instance.Enemyzyankennum = (Result)Random.Range(0, 3);
        Gamemaneger.Instance.Result = true;
    }
}
