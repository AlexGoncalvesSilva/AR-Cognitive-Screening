using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Abstraction : MonoBehaviour
{
    // Referências aos elementos da interface do usuário
    public Image image1;
    public Image image2;
    public Image image3; 
    public Image image4;
    public GameObject panel1;
    public GameObject panel2;
    public GameObject panelConcluido;

    // Armazenar a pontuação atual do jogador
    private int score = 0;

    // Controlar a fase atual
    private int stageAtual = 0;

    void Start()
    {

    }

    // Assimilar ao botão correto
    public void correctAnswer(Button button)
    {
        score++;
        Score.instance.AddScore(1);

        // Atualizar a interface
        nextStage();
    }
    // Assimilar aos botões errados
    public void wrongAnswer(Button button)
    {
        // atualizar a interface
        nextStage();
    }

    void nextStage()
    {
        if (stageAtual <= 1)
        {
            panel1.SetActive(false);
            panel2.SetActive(true);
            stageAtual++;
        }
        if(stageAtual >= 2)
        {
            panel1.SetActive(false);
            panel2.SetActive(false);
            panelConcluido.SetActive(true);
            Debug.Log("Acertou " +score);
        }
    }
}