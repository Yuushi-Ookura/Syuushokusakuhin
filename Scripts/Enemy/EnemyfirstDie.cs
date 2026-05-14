using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemyfirstDie : MonoBehaviour
{
    public static EnemyfirstDie Instance { get; private set; }

    [SerializeField] enemy Enemy;

    // Start is called before the first frame update

    // Update is called once per frame

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
           
        }
       
    }
    public void Die()
    {
      
        switch (Enemy)
        {
            case enemy.slime:
                Gamemaneger.Instance.strings.Add("・スライム");
                Gamemaneger.Instance.Slimesuu_killCount += 1;
             
                Gamemaneger.Instance.Enemynum = 0;
                Enemy = enemy.Enepty;

                break;
            case enemy.togezou:
                Gamemaneger.Instance.strings.Add("・トゲゾー");
                Gamemaneger.Instance.Enemynum = 0;
                Enemy = enemy.Enepty;
                break;
            case enemy.sabotenn:
                Gamemaneger.Instance.strings.Add("・サボテン");
                Gamemaneger.Instance.Enemynum = 0;
                    Enemy = enemy.Enepty;
                break;
            case enemy.kinoko:
                Gamemaneger.Instance.strings.Add("・キノコ");
                Gamemaneger.Instance.Enemynum = 0;
                    Enemy = enemy.Enepty;
                break;
            case enemy.sukelton:
                Gamemaneger.Instance.strings.Add("・スケルトン");
                Gamemaneger.Instance.Enemynum = 0;
                Enemy = enemy.Enepty;
                break;
        }


        if (Enemy == enemy.Doragon)
        {
            return;
        }
           SaveManeger.Instance.FirstSave();









    }
    public enum enemy
    {
        Enepty=0,
        slime = 1,
        togezou = 2,
        sabotenn = 3,
        kinoko = 4,
        sukelton = 5,
        Doragon=6,
    }
}
