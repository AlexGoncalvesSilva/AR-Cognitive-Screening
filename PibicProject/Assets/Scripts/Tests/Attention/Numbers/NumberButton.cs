using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NumberButton : MonoBehaviour
{
    public int number;
    public int order;
    public Crescente crescente;

    public void OnClick()
    {
        crescente.AddNumber(number, order);
    }
}
