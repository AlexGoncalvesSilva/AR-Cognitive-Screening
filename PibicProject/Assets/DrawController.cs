using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class DrawController : MonoBehaviour
{
    public GameObject panelCube;
    public GameObject panelConluido1;
    public GameObject panelConluido2;
    public GameObject panelClock;
    public GameObject panelTest;

    public GameObject drawObject;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void startButton()
    {
        panelCube.SetActive(true);
    }

    public void stopDraw()
    {
        drawObject.SetActive(false);
        panelTest.SetActive(true);
    }

    public void goDraw()
    {
       drawObject.SetActive(true );
       panelTest.SetActive(false);
    }

    public void nextButton()
    {
        panelConluido1.SetActive(true);
    }

    public void finishedButton()
    {
        panelConluido2.SetActive(true);
    }

    public void drawClockButton()
    {
        panelClock.SetActive(true);
    }

}
