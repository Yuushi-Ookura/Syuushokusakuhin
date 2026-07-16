using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Active : MonoBehaviour
{
    [SerializeField] Sprite[] GaidoRain;
    [SerializeField] Image Image;
 
    private void Update()
    {
        if (Gamemaneger.Instance.Contororar)
        {
            Image.sprite = GaidoRain[(int)ContorolType.Contollore];

        }
        else
        {
            Image.sprite = GaidoRain[(int)ContorolType.PC];

        }
    }

}
public enum ContorolType
{
    Contollore=0,
    PC=1,
}
