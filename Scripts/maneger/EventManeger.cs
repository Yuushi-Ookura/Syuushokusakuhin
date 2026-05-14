using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EventManeger : MonoBehaviour
{
    [SerializeField] Animator Animator;
    [SerializeField] Slider Slider;
    // Update is called once per frame
    void Update()
    {
        Animator.SetBool("RanAnimu", Gamemaneger.Instance.PlayerRan);
    }
    public void Animu(int num)
    {
        switch (num) 
        {
            case 0:
                     Gamemaneger.Instance.PlayerRan = true;
                break;
            case 1:
               Gamemaneger.Instance.PlayerRan = false;
                break;
            case 2:
                Animator.SetTrigger("AtackAnimu");
                break;
           
        }

    }
    public void Scene()
    {
        StartCoroutine(LoadScene(3));
    }
    IEnumerator LoadScene(int num)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(num);
        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            Slider.value = progress;

            yield return null;
        }
    }

}
