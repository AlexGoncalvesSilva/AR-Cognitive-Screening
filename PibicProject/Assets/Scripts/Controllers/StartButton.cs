using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartButton : MonoBehaviour
{
    public GameObject[] panelsTests;

    public void startButton(int i)
    {
        panelsTests[i].SetActive(true);
    }
}
