using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class AttentionNumbers : MonoBehaviour
{
    public Text[] numberButtons;
    public Text answerText;
    public Text resultText;
    public Button resetButton;
    public Button checkButton;

    private int[] numbers = { 4, 2, 8, 1, 7, 5 };
    private List<int> selectedNumbers = new List<int>();
    private bool isChecking = false;

    void Start()
    {
        // Adiciona listeners aos botões
        foreach (Text button in numberButtons)
        {
            button.GetComponent<Button>().onClick.AddListener(() => OnNumberButtonClick(button));
        }
        resetButton.onClick.AddListener(Reset);
        checkButton.onClick.AddListener(CheckAnswer);
    }

    void OnNumberButtonClick(Text button)
    {
        // Verifica se o número já foi selecionado
        int number = int.Parse(button.text);
        if (selectedNumbers.Contains(number))
        {
            return;
        }

        // Adiciona o número aos selecionados e atualiza o gabarito
        selectedNumbers.Add(number);
        answerText.text = string.Join(" ", selectedNumbers);

        // Desabilita o botão e verifica se todos os números foram selecionados
        button.GetComponent<Button>().interactable = false;
        if (selectedNumbers.Count == numbers.Length)
        {
            isChecking = true;
        }
    }

    void Reset()
    {
        // Limpa a seleção e habilita todos os botões
        selectedNumbers.Clear();
        answerText.text = "";
        foreach (Text button in numberButtons)
        {
            button.GetComponent<Button>().interactable = true;
        }
        isChecking = false;
        resultText.text = "";
    }

    void CheckAnswer()
    {
        // Verifica a ordem crescente e decrescente dos números selecionados
        if (!isChecking)
        {
            return;
        }
        bool isAscending = selectedNumbers.SequenceEqual(numbers.OrderBy(n => n));
        bool isDescending = selectedNumbers.SequenceEqual(numbers.OrderByDescending(n => n));

        // Mostra o resultado na tela
        if (isAscending && isDescending)
        {
            resultText.text = "Parabéns, você acertou a ordem crescente e decrescente!";
        }
        else if (isAscending)
        {
            resultText.text = "Você acertou a ordem crescente, mas errou a decrescente.";
        }
        else if (isDescending)
        {
            resultText.text = "Você acertou a ordem decrescente, mas errou a crescente.";
        }
        else
        {
            resultText.text = "Você errou a ordem crescente e decrescente.";
        }
    }
}