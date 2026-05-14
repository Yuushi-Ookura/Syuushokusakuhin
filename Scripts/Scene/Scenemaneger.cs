using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class scenemaneger : MonoBehaviour
{
    public static scenemaneger Inc { get; private set; }
    [SerializeField] Scriptobj_S statusu;
    [SerializeField] public GameObject UIobj;
    [SerializeField] private Slider LodoSliber;
    [SerializeField] float time;

    public bool isAraszi;


    Coroutine coroutine; 
   
    // Start is called before the first frame update
    void Start()
    {
            UIobj.SetActive(false);
        
          
    }
    private void Awake()
    {
        if (Inc == null)
        {
            Inc = this;
           
        }
      
    }

    // Update is called once per frame
    void Update()
    {

        if (isAraszi) return;
       
        if (Gamemaneger.Instance.Die[1] == true) 
        {
            Gamemaneger.Instance.caracter = Who.Player;

        
            if (coroutine == null)
            {
                coroutine = StartCoroutine(Scene());
            }

           
          
                statusu.EnemyRandmu = 0;
                time = 0;
           

        }
        if (Gamemaneger.Instance.Die[0] == true)
        {
            Gamemaneger.Instance.caracter = Who.Enemy;

            if (coroutine == null)
            {
                coroutine = StartCoroutine(Scene());
            }
            statusu.EnemyRandmu = 0;
            time = 0;

        }
        if (Gamemaneger.Instance.Die[2]==true)
        {
            time += Time.deltaTime;
            if (time >= 4)
            {
                UIobj.SetActive(true);
                StartCoroutine(LoadScene(1));
                statusu.EnemyRandmu = 0;
                time = 0;
            }
        }
        if (Gamemaneger.Instance.Bossfaite)
        {
            UIobj.SetActive(true);
            StartCoroutine(LoadScene(2));
        }




    }

    private IEnumerator Scene()
    {
        yield return new WaitForSeconds(4f);
       StartCoroutine(LoadScene(1));
        UIobj.SetActive(true);
    }
 
    public IEnumerator LoadScene(int num)
    {
        AsyncOperation async = SceneManager.LoadSceneAsync(num);
        while (!async.isDone)
        {
            LodoSliber.value = async.progress;
           
            Gamemaneger.Instance.atack = 0;
            Gamemaneger.Instance.atacknum = 0;
            Gamemaneger.Instance.caracter = Who.Empty;
            Gamemaneger.Instance.Select = false;
            Gamemaneger.Instance.startzanken = false;
            Gamemaneger.Instance.isaction = false;
            Gamemaneger.Instance.isaction2 = false;
            Gamemaneger.Instance.Atack_selection = false;
            Gamemaneger.Instance.magic_selection = false;
            Gamemaneger.Instance.Turn = false;
            Gamemaneger.Instance.isdamage = false;
            for (int i = 0; i < Gamemaneger.Instance.maingame_bools.Length; i++)
            {
                Gamemaneger.Instance.maingame_bools[i] = false;
            }
            for (int i = 0; i < Gamemaneger.Instance.Die.Length; i++)
            {
                Gamemaneger.Instance.Die[i] = false;
            }
            for (int i = 0; i < Gamemaneger.Instance.ismagic.Length; i++)
            {
                Gamemaneger.Instance.ismagic[i] = false;
            }
            statusu.EnemyRandmu = 0;
            Gamemaneger.Instance.Bossfaite = false;
     　   Gamemaneger.Instance.SentouFinisyu = false;

            yield return null;
          
        }




    }
    public void NextScene(int num)
    {
        StartCoroutine(scene(num));
        UIobj.SetActive(true);
    }
   public IEnumerator scene(int num)
    {
        AsyncOperation ancy = SceneManager.LoadSceneAsync(num);
        {
            while (!ancy.isDone)
            {
                LodoSliber.value = ancy.progress;
                yield return null;
            }
        }
    }
}
