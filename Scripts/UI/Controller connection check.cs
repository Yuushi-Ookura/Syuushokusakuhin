using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;



public class Controllerconnectioncheck : MonoBehaviour
{
    private void Update()
    {
        if (Gamepad.current != null)
        {
            Gamemaneger.Instance.Contororar = true;
        }
        else
        {
            Gamemaneger.Instance.Contororar = false;
        }
    }
  
}
