using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


/// <summary>
/// Casolクラスは、コマンド選択UIの制御や、
/// 攻撃・魔法・じゃんけん等のコマンド実行を管理するクラスです。
/// プレイヤーの入力に応じてコマンド選択や実行、
/// UIの矢印表示、サウンド再生などを行います。
/// ActionButtonを継承し、親クラスのコマンド実行メソッドも利用します。
/// </summary>
public class Casol : ActionButton
{
    private const string Actionmap = "Casol";
    private const int MaxArrowIndex = 2; // 矢印の最大インデックス
    private const int MaxCommandIndex = 2; // コマンドの最大インデックス
    private const int MaxMpRecovery = 100; // 最大MP回復量

    // MP消費量
    private const int ComboAttackMpCost = 20;
    private const int SingleAttackMpCost = 10;
    private const int ThreeStageAttackMpCost = 30;
    private const int StaminaRecoveryMpCost = 50;
    private const int AttackPowerUpMpCost = 80;

    // コマンド選択用の矢印オブジェクト配列
    public GameObject[] arrow, UB_Aroow;
    // 矢印マネージャー（矢印全体のON/OFF制御用）
    public GameObject arrowmaneger;
    // 横方向（コマンド種別）の選択インデックス
    public int count;
    // 縦方向（コマンドカテゴリ）の選択インデックス
    public int count_V;
    // コマンド選択中かどうか
    public bool selection;
    // Dパッド入力の押しっぱなし防止用フラグ
    public bool[] pad;

    // サウンド再生用AudioSource
    public AudioSource source;
    // サウンド音量
    public float volume;

    [SerializeField] isdamege Player;

    [SerializeField] InputActionAsset Casolaction;
    private InputAction DpadUp;
    private InputAction DpadDown;
    private InputAction DpadLeft;
    private InputAction DpadMigi;

    private int maxMp;
    /// <summary>
    /// 初期化処理。敵の数に応じて音量を調整します。
    /// </summary>
    void Start()
    {
        maxMp = MaxMpRecovery +base.statasu.HPup;
        Gamemaneger.Instance.PlayerTrun = true;
        if (Gamemaneger.Instance.Bossfaite)
        {
            return;
        }
      
        ActionFind();
    }

    /// <summary>
    /// インプットシステムの登録＆有効化
    /// </summary>
    private void ActionFind()
    {
        DpadDown = Casolaction.FindAction(Actionmap+"/casolDown");
        DpadUp = Casolaction.FindAction(Actionmap + "/casolUp");
        DpadLeft = Casolaction.FindAction(Actionmap + "/casolLeft");
        DpadMigi = Casolaction.FindAction(Actionmap + "/casolMigi");

        DpadUp.Enable();
        DpadDown.Enable();
        DpadLeft.Enable();
        DpadMigi.Enable();

    }

    /// <summary>
    /// 毎フレーム呼ばれ、入力処理・UI更新・コマンド実行を行います。
    /// </summary>
    void Update()
    {
        if (Gamemaneger.Instance.Mp > maxMp)
        {
            Gamemaneger.Instance.Mp = maxMp;
        }
      
        if (Gamemaneger.Instance.SentouFinisyu)
        {
            return;
        }
      
        

        // 入力によるコマンド選択処理
        CasolSelection();

        // 選択中のコマンドインデックスをGameManegerに反映
        Gamemaneger.Instance.comand_explanation_V = count_V;
        Gamemaneger.Instance.comand_explanation_H = count;

        // 横方向の選択に応じて攻撃コマンドを実行
        if (selection)
        {
            switch (count)
            {
                case (int)ComandNum.Comand1: StartCoroutine(atackcomand((int)ComandNum.Comand1)); break;
                case (int)ComandNum.Comand2: StartCoroutine(atackcomand((int)ComandNum.Comand2)); break;
                case (int)ComandNum.Comand3: StartCoroutine(atackcomand((int)ComandNum.Comand3)); break;
            }
        }

        // 縦方向の選択に応じてコマンドを実行
        switch (count_V)
        {
            case (int)Comand.Atack: StartCoroutine(comand((int)Comand.Atack)); break;
            case (int)Comand.Magic: StartCoroutine(comand((int)Comand.Magic)); break;
            case (int)Comand.Zyanken: StartCoroutine(comand((int)Comand.Zyanken)); break;
        }

        // コマンド選択中の矢印UI表示制御
        if (selection)
        {
            arrowmaneger.SetActive(true);
            arrow[count].SetActive(true);
            if (count > 0) arrow[count - 1].SetActive(false);

            switch (count)
            {
                case 0:
                    arrow[MaxArrowIndex].SetActive(false);
                    arrow[1].SetActive(false);
                    break;
                case MaxArrowIndex:
                    arrow[0].SetActive(false);
                    break;
            }
        }
        else
        {
            arrowmaneger.SetActive(false);
        }

        // コマンドカテゴリ選択中の矢印UI表示制御
        UB_Aroow[count_V].SetActive(true);
        if (count_V > 0) UB_Aroow[count_V - 1].SetActive(false);
        if (count_V == 0) UB_Aroow[MaxCommandIndex].SetActive(false);
        if (count_V == MaxCommandIndex) UB_Aroow[0].SetActive(false);
    }

    /// <summary>
    /// 入力に応じてコマンド選択インデックスを更新し、
    /// サウンドやUIのON/OFFを制御します。
    /// </summary>
    private void CasolSelection()
    {
      
        // 右入力
        if (DpadMigi.WasPressedThisFrame())
        {
            count++;
            if (count >= arrow.Length) count = 0;
            StartCoroutine(AudioManeger.Ins.AudioPlay(source));
        }
        // 左入力
        if (DpadLeft.WasPressedThisFrame())
        {
            count--;
            if (count < 0) count = 2;
            if (count < 2) arrow[count + 1].SetActive(false);
            StartCoroutine(AudioManeger.Ins.AudioPlay(source));
        }
        // 上入力
        if (DpadUp.WasPressedThisFrame())
        {
            count_V--;
            if (count_V < 0) count_V = 2;
            if (count_V < 2) UB_Aroow[count_V + 1].SetActive(false);
            StartCoroutine(Setactiv(false));
            StartCoroutine(AudioManeger.Ins.AudioPlay(source));
        }
        // 下入力
        if (DpadDown.WasPressedThisFrame())
        {
            count_V++;
            if (count_V >= UB_Aroow.Length) count_V = 0;
            StartCoroutine(Setactiv(false));
            StartCoroutine(AudioManeger.Ins.AudioPlay(source));
        }
    }
    /// <summary>
    /// コマンド実行用コルーチン。
    /// Zキーまたはコントローラーボタン1でコマンドを実行し、
    /// 親クラスのactionメソッドを呼び出します。
    /// </summary>
    IEnumerator comand(int num)
    {
        if (Input.GetKeyDown(KeyCode.X) || Input.GetKeyDown(KeyCode.Joystick1Button1) && Gamemaneger.Instance.PlayerTrun)
        {
            if (Gamemaneger.Instance.Turn || Gamemaneger.Instance.Enemykaihuku || Gamemaneger.Instance.Result
               || Gamemaneger.Instance.Select)
            {
                yield break;
            }
            //numが、1=攻撃、2=魔法、3=じゃんけん、の選択肢をそれぞれ表示している関数
            base.action(num);


            selection = true;


            StartCoroutine(AudioManeger.Ins.decision(source));

            Gamemaneger.Instance.Select = true;
        }
        yield return null;
    }
    /// <summary>
    /// 攻撃コマンド実行用コルーチン。
    /// </summary>
    IEnumerator atackcomand(int num)
    {
        if (Input.GetKeyDown(KeyCode.X) || Input.GetKeyDown(KeyCode.Joystick1Button1) && Gamemaneger.Instance.PlayerTrun)
        {
            if (Gamemaneger.Instance.Turn || Gamemaneger.Instance.Enemykaihuku)
            {
                Gamemaneger.Instance.PlayerTrun = false;
                yield break;
            }

            arrowmaneger.SetActive(false);
            Gamemaneger.Instance.Select = false;
            StartCoroutine(AudioManeger.Ins.decision(source));
            Gamemaneger.Instance.bgmvolume = Gamemaneger.Instance.minbgmvolume;

            if (Gamemaneger.Instance.atackUp)
            {
                Gamemaneger.Instance.AtackupCount++;
            }

            if (Gamemaneger.Instance.PlayerTrun)
            {
                switch (count_V)
                {
                    case (int)Comand.Atack:
                        if (num == (int)AtackComand.ComboAttack && Gamemaneger.Instance.Mp >= ComboAttackMpCost)
                        {
                            base.isatack((int)AtackComand.ComboAttack);
                        }
                        else if (num == (int)AtackComand.SingleAttack && Gamemaneger.Instance.Mp >= SingleAttackMpCost)
                        {
                            base.isatack((int)AtackComand.SingleAttack);
                        }
                        else if (num == (int)AtackComand.ThreeStageAttack && Gamemaneger.Instance.Mp >= ThreeStageAttackMpCost)
                        {
                            base.isatack((int)AtackComand.ThreeStageAttack);
                        }
                        selection = false;
                        break;

                    case (int)Comand.Magic:
                        if (num == (int)MagicComand.StaminaRecovery && Gamemaneger.Instance.Mp >= StaminaRecoveryMpCost)
                        {
                            base.magic((int)MagicComand.StaminaRecovery);
                            selection = false;
                            StartCoroutine(Player.PlayerDame(Color.green, 10));
                        }
                        else if (num == (int)MagicComand.MpRecovery)
                        {
                            base.magic((int)MagicComand.MpRecovery);
                            selection = false;
                            StartCoroutine(Player.PlayerDame(Color.blue, 10));
                        }
                        else if (num == (int)MagicComand.AttackPowerUp && Gamemaneger.Instance.Mp >= AttackPowerUpMpCost)
                        {
                            base.magic((int)MagicComand.AttackPowerUp);
                            selection = false;
                            Color color = new Color(255, 164, 0, 255); // オレンジ
                            StartCoroutine(Player.PlayerDame(color, 10));
                        }
                        break;

                    case (int)Comand.Zyanken:
                        base.Zyankenselction((Result)num);
                        Gamemaneger.Instance.startzanken = true;
                        selection = false;
                        break;
                }
            }
        }
        yield return null;
    }
    /// <summary>
    /// コマンド選択状態をリセットするコルーチン。
    /// </summary>
    IEnumerator Setactiv(bool num)
    {
        Gamemaneger.Instance.Atack_selection = num;
        Gamemaneger.Instance.magic_selection = num;
        Gamemaneger.Instance.Zyankenselection = num;
        Gamemaneger.Instance.Select = num;
        selection = false;
        yield return null;
    }
}
public enum Comand
{
    Atack,
    Magic,
    Zyanken
}

public enum AtackComand
{
    ComboAttack,
    SingleAttack,
    ThreeStageAttack
}

public enum MagicComand
{
    MpRecovery,
    StaminaRecovery,
    AttackPowerUp
}

public enum ComandNum
{
    Comand1,
    Comand2,
    Comand3,
}
