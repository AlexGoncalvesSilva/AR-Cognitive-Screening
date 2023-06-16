using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public GameObject panelAbout;
    public GameObject panel2;
    public GameObject panel3;

    public static Menu instance;

    private void Awake()
    {
        instance = this;
    }

    public void startTest()
    {
        SceneManager.LoadScene("ArScene");
    }

    public void about()
    {
        panelAbout.SetActive(true);
    }

    public void closeAbout()
    {
        panelAbout.SetActive(false);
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
