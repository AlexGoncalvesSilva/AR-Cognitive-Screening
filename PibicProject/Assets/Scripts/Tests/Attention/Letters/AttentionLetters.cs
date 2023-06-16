using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AttentionLetters : MonoBehaviour
{
    public Text letterText;
    public Button answerButton;
    public int score = 0;

    private List<char> letterSequence = new List<char> { 'F', 'B', 'A', 'C', 'M', 'N', 'A', 'A', 'J', 'K', 'L', 'B', 'A', 'F', 'A', 'K', 'D', 'E', 'A', 'A', 'A', 'J', 'A', 'M', 'O', 'F', 'A', 'A', 'B' };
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
            score += 10;
        }
        else
        {
            score -= 10;
        }
       // ShowNextLetter();
    }
}