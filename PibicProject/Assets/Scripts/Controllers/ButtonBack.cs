using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonBack : MonoBehaviour
{
    public GameObject touchController;

    public GameObject[] panelsTests;

    public string nomeDoScriptParaDesativar;

    public void backButton(int i)
    {
        panelsTests[i].SetActive(false);
        TimerManager.instance.StopTimer();
        touchController.SetActive(true);
        AtivarScript();
    }

    public void AtivarScript()
    {
        MonoBehaviour[] scriptsEncontrados = FindObjectsOfType<MonoBehaviour>();
        foreach (MonoBehaviour script in scriptsEncontrados)
        {
            if (script.GetType().Name == nomeDoScriptParaDesativar)
            {
                script.enabled = true;
                break;
            }
        }
    }
}
