using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DesableButton : MonoBehaviour
{
    public Button thisButton;
    
    
    public void desableButton()
    {
        thisButton.interactable = false;
    }
}
