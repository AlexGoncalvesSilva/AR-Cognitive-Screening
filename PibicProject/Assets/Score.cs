using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Score : MonoBehaviour
{
    public static Score instance;
    private int totalScore = 0;
    private const string totalScoreKey = "TotalScore";

    private void Awake()
    {
        instance = this;
    }

    // Função para adicionar score de cada minigame
    public void AddScore(int scoreToAdd)
    {
        totalScore += scoreToAdd;
        PlayerPrefs.SetInt(totalScoreKey, totalScore); // Salva o novo score final no PlayerPrefs
        Debug.Log("Score total = " + totalScore);

        //Score.instance.AddScore(scoreToAdd);
    }

    // Função para obter o score final do jogador
    public int GetTotalScore()
    {
        return totalScore;
    }
}
