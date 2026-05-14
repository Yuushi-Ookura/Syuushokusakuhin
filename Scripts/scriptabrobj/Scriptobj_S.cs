using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="statacu",menuName = "Scriptobj_S")]
public class Scriptobj_S : ScriptableObject
{
    public float EnemyRandmu;

    public int LV_up;
    public int EXP;
    public string LVup;
    public int kye;

    [Header("プレイヤーの攻撃力")]
    public int Atack_Player;

    public int HPup;

    [Header("敵の攻撃力")]
    public int Atack_Enemy;

    [Header("残機")]
    public int playerzannki;
    public int continuecount;

    [Header("カウント系")]
    public int Chastcount;
 


    // Start is called before the first frame update
   

    // Update is called once per frame
   
}




