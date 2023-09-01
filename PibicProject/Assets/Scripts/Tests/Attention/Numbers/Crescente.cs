using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Crescente : MonoBehaviour
{
    public NumberButton[] numberButtons;
    public int[] correctOrder = { 1, 2, 3, 4, 5, 6, 7, 8 };
    private List<int> playerOrder = new List<int>();

    public GameObject[] numberImagePrefabs;
    public GameObject localNumbers;
    public GameObject buttonNext;
    public GameObject decrescentPanel;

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
                Debug.Log("Sequência correta em ordem crescente!");
                buttonNext.SetActive(true);
                Score.instance.AddScore(1);
            }
            else
            {
                Debug.Log("Sequência incorreta em ordem crescente!");
                buttonNext.SetActive(true);
            }
        }
    }

    public void NextButton()
    {
        decrescentPanel.SetActive(true);
    }
}
