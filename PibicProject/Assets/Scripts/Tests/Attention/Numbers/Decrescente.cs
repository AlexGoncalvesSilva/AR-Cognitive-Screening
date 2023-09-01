using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Decrescente : MonoBehaviour
{
    public NumberButtonDec[] numberButtons;
    public int[] correctOrder = { 8, 7, 6, 5, 4, 3, 2, 1 };
    private List<int> playerOrder = new List<int>();

    public GameObject[] numberImagePrefabs;
    public GameObject localNumbers;
    public GameObject nextButton;
    public GameObject panelConcluido;

    public void AddNumber(int number, int order)
    {
        playerOrder.Add(number);

        // Desativar o botão do número selecionado
        GameObject numberImage = Instantiate(numberImagePrefabs[order], localNumbers.transform);

        // Verificar se a sequência está correta
        CheckOrder();
    }


    private void CheckOrder()
    {
        if (playerOrder.Count == correctOrder.Length)
        {
            bool isCorrect = true;
            for (int i = 0; i < playerOrder.Count; i++)
            {
                if (playerOrder[i] != correctOrder[i])
                {
                    isCorrect = false;
                    break;
                }
            }

            if (isCorrect)
            {
                Debug.Log("Sequência correta em ordem Decrescente!");
                nextButton.SetActive(true);
                Score.instance.AddScore(1);
            }
            else
            {
                Debug.Log("Sequência incorreta em ordem Decrescente!");
                nextButton.SetActive(true);
            }
        }
    }
    public void NextButton()
    {
        panelConcluido.SetActive(true);
    }
}
