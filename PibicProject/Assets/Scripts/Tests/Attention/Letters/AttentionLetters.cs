using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AttentionLetters : MonoBehaviour
{
    public Text letterText;
    public Button answerButton;
    public int score = 0;

    private List<char> letterSequence = new List<char> { 'F', 'B', 'A', 'C', 'M', 'N', 'A', 'J', 'A', 'K', 'L', 'B', 'A', 'F', 'A', 'K', 'A', 'E', 'A', 'D', 'A', 'J', 'A', 'M', 'O', 'F', 'A', 'B', 'A'};
    private int currentLetterIndex = 0;

    public GameObject panelConcluido;

    void Start()
    {
        ShowNextLetter();
    }

    private void Update()
    {

    }

    void ShowNextLetter()
    {
        if (currentLetterIndex < letterSequence.Count)
        {
            letterText.text = letterSequence[currentLetterIndex].ToString();
            currentLetterIndex++;
            StartCoroutine(WaitBeforeNextLetter());
        }
        else
        {
            Debug.Log("Game over. Final score: " + score);
            panelConcluido.SetActive(true);
            if(score >= 9) 
            {
                Debug.Log("Acertou o suficiente");
                Score.instance.AddScore(1);
            }
        }
    }

    IEnumerator WaitBeforeNextLetter()
    {
        yield return new WaitForSeconds(2f);
        answerButton.interactable = true;
        ShowNextLetter();
    }

    public void OnAnswerButtonClick()
    {
        answerButton.interactable = false;
        if (letterSequence[currentLetterIndex - 1] == 'A')
        {
            score += 1;
        }
        else
        {
            score -= 1;
        }
       // ShowNextLetter();
    }
}