using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OrderingTest : MonoBehaviour
{
    public Button[] numberButtons;
    public Button[] letterButtons;
    public string[] correctSequence = { "1", "A", "2", "B", "3", "C", "4", "D", "5", "E" };
    private List<string> playerSequence = new List<string>();

    public TextMeshProUGUI selectedSequenceText;

    public GameObject panelConcluido;

    private void Start()
    {
        // Configurar os botões para chamar os métodos AddNumber e AddLetter quando clicados
        for (int i = 0; i < numberButtons.Length; i++)
        {
            int number = i + 1;
            numberButtons[i].onClick.AddListener(() => AddNumber(number));
        }

        for (int i = 0; i < letterButtons.Length; i++)
        {
            char letter = (char)(i + 65); // 65 é o valor ASCII para 'A'
            letterButtons[i].onClick.AddListener(() => AddLetter(letter));
        }
    }


    public void AddNumber(int number)
    {
        string numberString = number.ToString();
        playerSequence.Add(numberString);

        // Atualizar a sequência selecionada exibida na tela
        UpdateSelectedSequence();

        // Desativar o botão do número selecionado
        numberButtons[number - 1].interactable = false;

        // Verificar se a sequência está correta
        CheckSequence();
    }

    public void AddLetter(char letter)
    {
        string letterString = letter.ToString();
        playerSequence.Add(letterString);

        // Atualizar a sequência selecionada exibida na tela
        UpdateSelectedSequence();

        // Desativar o botão da letra selecionada
        int letterIndex = letter - 65; // Converter a letra para um índice correspondente ao botão
        letterButtons[letterIndex].interactable = false;

        // Verificar se a sequência está correta
        CheckSequence();
    }

    private void UpdateSelectedSequence()
    {
        string sequenceText = "";
        foreach (string element in playerSequence)
        {
            sequenceText += element + " ";
        }

        selectedSequenceText.text = sequenceText;
    }

    private void CheckSequence()
    {
        if (playerSequence.Count == correctSequence.Length)
        {
            bool isCorrect = true;
            for (int i = 0; i < playerSequence.Count; i++)
            {
                if (playerSequence[i] != correctSequence[i])
                {
                    isCorrect = false;
                    break;
                }
            }

            if (isCorrect)
            {
                Debug.Log("Sequência correta!");
                panelConcluido.SetActive(true);
                Score.instance.AddScore(2);
            }
            else
            {
                Debug.Log("Sequência incorreta!");
                panelConcluido.SetActive(true);
            }
        }
    }
}