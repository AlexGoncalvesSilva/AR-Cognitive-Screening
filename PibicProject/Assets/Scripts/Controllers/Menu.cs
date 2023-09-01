using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    public GameObject panelAbout;
    public GameObject panel2;
    public GameObject panel3;

    public GameObject panelDados1;
    public GameObject panelDados2;

    public GameObject panelIdioma;

    public static Menu instance;


    private void Awake()
    {
        instance = this;
    }

    public void startTest()
    {
        SceneManager.LoadScene("ArScenePort");
    }

    public void startEnglishTest()
    {
        SceneManager.LoadScene("ArSceneIng");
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

    public void closeDados()
    {
        panelDados1.SetActive(false);
        panelDados2.SetActive(false);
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

    public void nextDado(int i) 
    {
        if (i == 1)
        {
            panelDados2.SetActive(true);
        }
    }

    public void closeLanguage()
    {
        panelIdioma.SetActive(false);
    }

    public void englishChosed()
    {
        SceneManager.LoadScene("MenuIng");
    }

}
