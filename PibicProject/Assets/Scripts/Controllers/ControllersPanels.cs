using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ControllersPanels : MonoBehaviour
{

    public GameObject[] panelsTests;

    public static ControllersPanels instance;

    public int testCount = -1;

    private void Awake()
    {
        instance = this;
    }

    public void openPanel()
    {
        testCount++;
        panelsTests[testCount].SetActive(true);
        if (testCount >= 7)
        {
            SceneManager.LoadScene(2);
        }
    }
}
