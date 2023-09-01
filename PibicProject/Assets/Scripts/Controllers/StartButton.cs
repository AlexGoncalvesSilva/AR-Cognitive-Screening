using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartButton : MonoBehaviour
{
    public GameObject[] panelsTests;

    public void startButton(int i)
    {
        if (i <= 6) { panelsTests[i].SetActive(true); }
        if (i >= 7) { SceneManager.LoadScene("DrawCubeScenePt"); }

        TimerManager.instance.StartTimer(i);
    }

    public void startButtonIng(int i)
    {
        if (i <= 6) { panelsTests[i].SetActive(true); }
        if (i >= 7) { SceneManager.LoadScene("DrawCubeSceneIng"); }

        TimerManager.instance.StartTimer(i);
    }
}
