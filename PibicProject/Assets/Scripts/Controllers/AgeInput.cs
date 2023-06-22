using UnityEngine;
using UnityEngine.UI;

public class AgeInput : MonoBehaviour
{
    public Text displayText;
    public InputField inputField;

    public void OnButtonClick()
    {
        inputField.ActivateInputField();
    }

    public void OnEndEdit()
    {
        string age = inputField.text;
        displayText.text = "Idade: " + age;
    }
}