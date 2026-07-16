using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
/// <summary>
/// 説明panelの表示　非表示
/// </summary>
public class Help : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI HorizontalHelp, VerticalHelp;
    [SerializeField] GameObject HelpPanel;
    [SerializeField] InputActionAsset actions;
    [SerializeField] Image Image;
    [SerializeField] Sprite[] Sprites;

    private InputAction setumeiaction;
    private string Setumeibun_H,Setumeibunn_V;
    // Start is called before the first frame update
    void Start()
    {
        setumeiaction = actions.FindAction("Help/HelpKey");
        setumeiaction.Enable();
      
    }

// Update is called once per frame
void Update()
    {
        if (setumeiaction.WasPressedThisFrame())
        {
            if (HelpPanel.activeSelf)
            {
                HelpPanel.SetActive(false);
            }
            else
            {
                HelpPanel.SetActive(true);

            }
        }
        if (Gamepad.current != null)
        {
            Setumeibunn_V = "<color=#FF0000>十字キーの上下</color>でカーソルを動かせます";
            Setumeibun_H = "<color=#FF0000>十字キーの左右</color>でカーソルを動かせます";
            Image.sprite = Sprites[(int)ContorolType.Contollore];

        }
        else
        {
            Setumeibunn_V = "<color=#FF0000>上下キー</color>でカーソルを動かせます";
            Setumeibun_H = "<color=#FF0000>左右キー</color>でカーソルを動かせます";
            Image.sprite = Sprites[(int)ContorolType.PC];

        }
        HorizontalHelp.text = Setumeibun_H;
        VerticalHelp.text=Setumeibunn_V;
    }
}

