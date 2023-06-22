using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Memory : MonoBehaviour
{
    public GameObject panelMemoryTest;
    public GameObject panelMemoryTest2;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void start1()
    {
        panelMemoryTest.SetActive(true);
    }

    public void start2()
    {
        panelMemoryTest2.SetActive(true);
    }
}
