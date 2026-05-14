using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using UnityEngine;

public class VolumeManeger : MonoBehaviour
{
    [SerializeField] Animation anim;
    [SerializeField] Scriptobj_S statusu;
    [SerializeField] GameObject[] Canvs;
    [SerializeField] AudioSource audio;
    // Start is called before the first frame update
    void Start()
    {
        foreach (var item in Canvs)
        {
            item.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (statusu.EnemyRandmu >= 90f)
        {

            anim.Play();
            audio.Play();
            statusu.EnemyRandmu = 0;
            Inputsystem.Ins.isstop = true;
        }
    }

    public void Animrasuto()
    {
       scenemaneger.Inc.UIobj.SetActive(true);
        StartCoroutine(scenemaneger.Inc.LoadScene(2));
    }
    public void CanvsSetactiv(VolumeState num)
    {
        bool numb = false;
        switch (num)
        {
            case VolumeState.Start: numb = false; break;

            case VolumeState.End: numb = true; break;
        }
        foreach (var item in Canvs)
        {
            item.SetActive(numb);
        }
    }

    public enum VolumeState
    {
        Start,
        End
    }
}
