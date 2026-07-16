using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class bahumaneger : MonoBehaviour
{
    [SerializeField] Scriptobj_S scriptobj;
    [SerializeField] public GameObject Panel;
    [SerializeField] public TextMeshProUGUI Text;
    [HideInInspector] public bool BahuTexton;

    // --- 判定用の閾値（Randの値による分岐条件） ---
    private const int ATTACK_DOWN_THRESHOLD = 50;
    private const int DEFENSE_UP_THRESHOLD = 10;
    private const int ATTACK_UP_THRESHOLD = 1;

    // --- ステータス増減値 ---
    private const int ATTACK_DOWN_VALUE = 5;
    private const int DEFENSE_UP_VALUE = 20;
    private const int ATTACK_UP_VALUE = 20;

    // --- Randのリセット値 ---
    private const int RAND_RESET = 0;
    private const int RAND_NONE = -1;

    // --- テキスト表示時間 ---
    private const float TEXT_DISPLAY_SECONDS = 2f;

    // Start is called before the first frame update
    void Start()
    {
        Panel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        //攻撃力減少
        if (Gamemaneger.Instance.Rand >= ATTACK_DOWN_THRESHOLD)
        {
            Gamemaneger.Instance.atackdown += ATTACK_DOWN_VALUE;
            Debug.Log("攻撃力がダウンしました。");
            Gamemaneger.Instance.Rand = RAND_NONE;
            Gamemaneger.Instance.batolu = true;
            Gamemaneger.Instance.StatusUPnum = StatusType.AttackDown;
            Gamemaneger.Instance.Rand = RAND_RESET;
        }

        //防御力増加
        if (Gamemaneger.Instance.Rand >= DEFENSE_UP_THRESHOLD)
        {
            Gamemaneger.Instance.bougozouka += DEFENSE_UP_VALUE;
            Debug.Log("防御力増加");
            Gamemaneger.Instance.Rand = RAND_NONE;
            Gamemaneger.Instance.batolu = true;
            Gamemaneger.Instance.StatusUPnum = StatusType.DefenseUP;
            Gamemaneger.Instance.Rand = RAND_RESET;
        }

        //攻撃力増加
        if (Gamemaneger.Instance.Rand >= ATTACK_UP_THRESHOLD)
        {
            Gamemaneger.Instance.atackUP += ATTACK_UP_VALUE;
            Debug.Log("攻撃力増加");
            Gamemaneger.Instance.Rand = RAND_NONE;
            Gamemaneger.Instance.batolu = true;
            Gamemaneger.Instance.StatusUPnum = StatusType.AttackUP;
            Gamemaneger.Instance.Rand = RAND_RESET;
        }

        if (!Gamemaneger.Instance.batolu)
        {
            Gamemaneger.Instance.atackdown = 0;
            Gamemaneger.Instance.atackUP = 0;
            Gamemaneger.Instance.bougozouka = 0;
            Gamemaneger.Instance.StatusUPnum = (StatusType)0; // (StatusType)0 に対応する列挙子名に合わせてください
        }

        if (BahuTexton)
        {
            StartCoroutine(bahu(Gamemaneger.Instance.StatusUPnum));
            BahuTexton = false;
        }
    }

    /// <summary>
    /// 分かりやすくテキスト表示をしている
    /// </summary>
    /// <param name="statusType"></param>
    /// <returns></returns>
    private IEnumerator bahu(StatusType statusType)
    {
        Panel.SetActive(true);
        switch (statusType)
        {
            case StatusType.AttackUP:
                Text.text = $"攻撃力が{ATTACK_UP_VALUE}上がった！";
                break;
            case StatusType.DefenseUP:
                Text.text = $"防御力が{DEFENSE_UP_VALUE}上がった！";
                break;
            case StatusType.AttackDown:
                Text.text = $"攻撃力が{ATTACK_DOWN_VALUE}下がった…";
                break;
        }
        yield return new WaitForSeconds(TEXT_DISPLAY_SECONDS);

        Panel.SetActive(false);
    }
}