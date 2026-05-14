using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class audioMixser : MonoBehaviour
{
    [SerializeField] AudioMixer audiomixer;

    [SerializeField] InputActionAsset inputActions;

    [SerializeField] Slider BGM, SE;
    [SerializeField] Image BGM_Imge, SE_Imge;
    private InputAction SettingsAction;
    private InputAction SliderValue;

  [SerializeField]  private Setting setting;

   
    // Start is called before the first frame update
    void Start()
    {
        this.gameObject.SetActive(false);

        SettingsAction = inputActions.FindAction("settingInput/Settings");
        SliderValue = inputActions.FindAction("settingInput/SliderValue");

        SettingsAction.Enable();
        SliderValue.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if (SettingsAction.WasPressedThisFrame())
        {
            if (setting == Setting.BGM)
            {
                setting = Setting.SE;
            }
            else if (setting == Setting.SE)
            {
                setting = Setting.BGM;
            }   
        }



        SwitchSlider(setting);
    }

    private void SwitchSlider(Setting setting)
    {
        Vector2 value = SliderValue.ReadValue<Vector2>();

        float sliderValue = value.x; // Y軸の値を使用
        switch (setting) 
        {
            case Setting.BGM:
               
                BGM.value += sliderValue/100;
                BGM_Imge.color = Color.yellow;
                SE_Imge.color = Color.white;
                break;
                case Setting.SE:
              
                SE.value += sliderValue/100;
                SE_Imge.color = Color.yellow;
                BGM_Imge.color = Color.white;
                break;
        }

    }

    public void BGMChange(float volune)
    {
        if (volune <= 0f)
        {
            audiomixer.SetFloat("BGM", -80f); // 無音扱い
        }
        else
        {
            audiomixer.SetFloat("BGM", Mathf.Log10(volune) * 20);
        }
    }
    public void SEChange(float volune)
    {
        if (volune <= 0f)
        {
            audiomixer.SetFloat("SE", -80f); // 無音扱い
        }
        else
        {
            audiomixer.SetFloat("SE", Mathf.Log10(volune) * 20);
        }
    }
}

public enum  Setting
{
    BGM,
    SE
}
