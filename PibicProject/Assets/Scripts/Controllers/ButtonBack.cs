using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonBack : MonoBehaviour
{
    public GameObject touchController;

    public GameObject[] panelsTests;

    public void backButton(int i)
    {
        panelsTests[i].SetActive(false);
        touchController.SetActive(true);
    }
}
