using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class switchiStatsu : MonoBehaviour
{
    [SerializeField] InputActionAsset playerInput;
    private InputAction statasuAction;
    private InputAction QuestAction;
    [SerializeField] Inputsystem Inputsystem;


    [SerializeField] UnityEvent Statasu,Quest;

    private bool switchFlag = false;
    // Start is called before the first frame update
    void Start()
    {
        //入力アクションアセットからアクションを取得
        statasuAction = playerInput.FindAction("ActivInput/Parameter");
        QuestAction = playerInput.FindAction("ActivInput/Quest");

        //各アクションを有効化
        statasuAction.Enable();
        QuestAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if (!Inputsystem.active)
        {
            if (statasuAction.WasPressedThisFrame())
            {


                Statasu.Invoke();


            }

            if (QuestAction.WasPressedThisFrame())
            {

                Quest.Invoke();

            }
        }

       
    }
}
