using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// 宝箱の生成・管理を行うクラス。
/// シーン開始時と、宝箱が全て取得された（Chastcount==0）タイミングで
/// 宝箱をランダムな配置ポイントに再生成する。
/// </summary>
public class createmaneger_chest : MonoBehaviour
{
    // 一度に生成する宝箱の最大数
    const int MaxTreasurechest = 3;

    [SerializeField] Transform Player;

    // 宝箱のプレファブ（生成元）
    [SerializeField] GameObject Chast;

    // 宝箱の残り数などを管理しているScriptableObject
    [SerializeField] Scriptobj_S Get_S;

    // 宝箱をまだ生成していない配置ポイント（Transform代わりにGameObjectのリストを使用）
    [SerializeField] List<GameObject> chast = new List<GameObject>();

    // 一度使用した配置ポイントを退避しておくリスト（後で chast に戻して再利用する）
    [SerializeField] List<GameObject> chast_reset = new List<GameObject>();

    // 宝箱を開けたときのステータス表示演出を管理しているクラスへの参照
    [SerializeField] bahumaneger Bahumaneger;

    // Start is called before the first frame update
    void Start()
    {
        int randomu = 0;

        // 初回起動時、宝箱数が未設定（0）の場合は最大数で初期化する
        if (Get_S.Chastcount == 0)
        {
            Get_S.Chastcount = MaxTreasurechest;
        }

        // 設定された数だけ宝箱を生成する
        for (int i = 0; i < Get_S.Chastcount; i++)
        {
            // 配置ポイントリストからランダムに1つ選ぶ
            randomu = Random.Range(0, chast.Count);

            // 選ばれた配置ポイントの位置・回転で宝箱を生成し、このオブジェクトの子にする
            GameObject game = Instantiate(Chast, chast[randomu].transform.position, chast[randomu].transform.rotation, this.gameObject.transform);

            // 使用した配置ポイントはリストから削除（重複配置を防ぐ）
            chast.RemoveAt(randomu);

            // 生成した宝箱に、ステータス演出管理クラスの参照を渡す
            game.GetComponent<cesttrigger>().Bahumaneger = Bahumaneger;

            
            Chast.SetActive(true);
        }

        // 使用済みの配置ポイントを元のリストに戻し、次回の抽選に使えるようにする
        chast.AddRange(chast_reset);
    }

    // Update is called once per frame
    void Update()
    {
        int randomu = 0;

        // 宝箱の残り数が0（＝全部取得された）になったら、宝箱を再生成する
        if (Get_S.Chastcount == 0)
        {
            for (int i = 0; i < MaxTreasurechest; i++)
            {
                // 配置ポイントリストからランダムに1つ選ぶ
                randomu = Random.Range(0, chast.Count);

                // 選ばれた配置ポイントの位置・回転で宝箱を生成し、このオブジェクトの子にする
                GameObject game = Instantiate(Chast, chast[randomu].transform.position, chast[randomu].transform.rotation, this.gameObject.transform);

                // 生成した宝箱に、ステータス演出管理クラスの参照を渡す
                game.GetComponent<cesttrigger>().Bahumaneger = Bahumaneger;

                // 使用した配置ポイントはリストから削除（重複配置を防ぐ）
                chast.RemoveAt(randomu);

                // ※本来は生成した宝箱(game)をアクティブにしたい可能性あり（下部の補足参照）
                Chast.SetActive(true);
            }

            // 宝箱数を最大値にリセットする
            Get_S.Chastcount = MaxTreasurechest;

            // 使用済みの配置ポイントを元のリストに戻し、次回の抽選に使えるようにする
            chast.AddRange(chast_reset);
        }
    }
}