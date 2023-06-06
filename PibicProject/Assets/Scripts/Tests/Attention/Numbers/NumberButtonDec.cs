using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NumberButtonDec : MonoBehaviour
{
    public int number;
    public int order;
    public Decrescente decrescente;

    public void OnClick()
    {
        decrescente.AddNumber(number, order);
    }
}
