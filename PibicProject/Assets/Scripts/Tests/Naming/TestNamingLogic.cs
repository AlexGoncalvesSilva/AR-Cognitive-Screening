using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestNamingLogic : MonoBehaviour
{
    public static TestNamingLogic instance;

    public GameObject panelTestComplete;
    public int scoreNaming;
    public int matchsNaming;

    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void makeAMatch()
    {
        matchsNaming++;
        if (matchsNaming >= 3)
        {
            panelTestComplete.SetActive(true);
        }
    }

    public void correctMatch () 
    {
        matchsNaming++; 
        scoreNaming++;
        Score.instance.AddScore(1);
        if (matchsNaming >= 3)
        {
            panelTestComplete.SetActive(true);
        }
    }
   
}
