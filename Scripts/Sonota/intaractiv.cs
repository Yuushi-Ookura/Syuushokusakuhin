using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class intaractiv : MonoBehaviour
{
    public static intaractiv Inc {  get; private set; }
    [SerializeField] public Image Intaractiv;

    [SerializeField] public float Maxtimer;
  

    [SerializeField] public GameObject panell;
    [SerializeField] public TextMeshProUGUI text;
    // Start is called before the first frame update
    private void Start()
    {
        panell.SetActive(false);
       
    }
    private void Awake()
    {
        if (Inc == null)
        {
            Inc = this;
        }
    }
    // Update is called once per frame
    private void Update()
    {
        
    }
    public  void Timer(float timer)
    {

        //timer += Time.deltaTime; 
        float answar = timer / Maxtimer;
        Intaractiv.fillAmount = answar;
        

    }
}
