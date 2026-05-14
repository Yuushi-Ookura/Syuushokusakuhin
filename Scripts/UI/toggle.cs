using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class toggle : MonoBehaviour
{
   [SerializeField] Toggle toggle1;
    [SerializeField] TextMeshProUGUI Text;

    private void Start()
    {
        toggle1.isOn = false;
        
        Text.text = "OFF";
        //Text.color = Color.blue;

      Cursor.visible = true;
        Cursor.lockState = CursorLockMode.Confined;
    }
    public  void OnToggleValueChanged()
    {
       
      Gamemaneger.Instance.Contororar= toggle1.isOn;
        Text.text = toggle1.isOn ? "ON" : "OFF";
        Text.color = toggle1.isOn ? Color.red : Color.blue;
       //Text.colorGradient= toggle1.isOn ? new VertexGradient(Color.green, Color.blue, Color.red, Color.white) : new VertexGradient(Color.blue, Color.blue, Color.blue, Color.blue);


    }
}
