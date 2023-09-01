using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutTest : MonoBehaviour
{
    public GameObject panelTut;
    public GameObject panel2;
    public GameObject panel3;

    public void closeTut()
    {
        panelTut.SetActive(false);
        panel2.SetActive(false);
        panel3.SetActive(false);
    }

    public void next(int i)
    {
        if (i == 1)
        {
            panel2.SetActive(true);
        }
        if (i == 2)
        {
            panel3.SetActive(true);
        }
    }
}
