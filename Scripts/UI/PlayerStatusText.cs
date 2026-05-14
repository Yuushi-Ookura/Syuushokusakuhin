using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerStatusText : MonoBehaviour
{
    [SerializeField] Scriptobj_S Status;
    [SerializeField] TextMeshProUGUI StatusText;
    [SerializeField] TextMeshProUGUI[] UPStatus;
    [SerializeField] TextMeshProUGUI PlayerHP, PlayerHPUP;
    [SerializeField] int goukeiti;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        goukeiti = Gamemaneger.Instance.atackUP - Gamemaneger.Instance.atackdown+Status.Atack_Player;
        StatusText.text = goukeiti.ToString();

       
        switch (Gamemaneger.Instance.StatusUPnum)
        {
           
                case StatusType.DefenseUP:
                UPStatus[0].text="+"+Gamemaneger.Instance.bougozouka.ToString();
                break;
           case StatusType.Defolt:
               for(int i = 0; i < UPStatus.Length; i++)
                {
                    UPStatus[i].text = "0";
                }
                break;
        }
        PlayerHP.text = Gamemaneger.Instance.PlayerHP.ToString();
        PlayerHPUP.text=" + "+Status.HPup.ToString();

    }
   
}
public enum StatusType
{
    AttackUP = 1,
    AttackDown = 3,
    DefenseUP = 2,
    Defolt = 0,
}
