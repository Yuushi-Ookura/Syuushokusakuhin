using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Playables;

// プレイヤーやキャラクターのアニメーション制御を行うクラス
public class animator : MonoBehaviour
{
    // UnityのAnimatorコンポーネントへの参照
    [SerializeField] Animator animation;

    [SerializeField] PlayableAsset Atack1;
    [SerializeField] PlayableAsset Atack2;
    [SerializeField] PlayableAsset Atack3;
  
    // 効果音やBGMなどのオーディオ管理用ScriptableObjectへの参照
    [SerializeField] ScriptObj_audio scriptObj_audio;

    [SerializeField] public PlayableDirector playeratack;

    // Startはゲーム開始時に一度だけ呼ばれるメソッド
    void Start()
    {
        // このGameObjectにアタッチされているAnimatorコンポーネントを取得
        animation = GetComponent<Animator>();
    }

    // Updateは毎フレーム呼ばれるメソッド
    void Update()
    {
        if (Gamemaneger.Instance.maingame_bools[(int)AtackType.NomalAtack])
        {
            playeratack.playableAsset = Atack1;
            playeratack.Play();
            Gamemaneger.Instance.maingame_bools[(int)AtackType.NomalAtack] = false;
        }

        if (Gamemaneger.Instance.maingame_bools[(int)AtackType.ComboAttack])
        {
            playeratack.playableAsset = Atack2;
            playeratack.Play();
            Gamemaneger.Instance.maingame_bools[(int)AtackType.ComboAttack] = false;
        }

        animation.SetBool("PlayerDie", Gamemaneger.Instance.Die[(int)WhoDie.Player]);

        if (Gamemaneger.Instance.maingame_bools[(int)AtackType.ToripleAttack])
        {
            playeratack.playableAsset = Atack3;
            playeratack.Play();
            Gamemaneger.Instance.maingame_bools[(int)AtackType.ToripleAttack] = false;
        }
    }

    // アニメーション終了時などに呼び出すことで、状態をリセットするメソッド
    public void animatorstop(int num)
    {
       
　　　　　
        // プレイヤーのターンを切り替え、ダメージ判定を有効にする
        
        Gamemaneger.Instance.isaction = true;
      
    }
  
    public void Die()
    {
        Destroy(this.gameObject);
    }
}
public enum AtackType
{
    NomalAtack=1,
    ComboAttack=0,
    ToripleAttack=2,
}
public enum WhoDie
{
    Player=0,
    Enemy=1,
}