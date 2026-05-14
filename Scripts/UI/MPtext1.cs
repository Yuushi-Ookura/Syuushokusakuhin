using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MPtext1 : MonoBehaviour
{
    [SerializeField] Scriptobj_S statadu;

    private int maxMp;
    // Start is called before the first frame update
    void Start()
    {
        maxMp = 100 + statadu.HPup;
    }

    // Update is called once per frame
    void Update()
    {
        this.GetComponent<TextMeshProUGUI>().text = "残りのMP：" + Gamemaneger.Instance.Mp.ToString() + "/" + maxMp;
    }
}
