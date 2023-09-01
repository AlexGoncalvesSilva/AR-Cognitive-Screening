using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimerManager : MonoBehaviour
{
    public static TimerManager instance;

    private float startTime;
    private float currentTime;
    private bool isTimerRunning;

    // Variáveis para armazenar os tempos individuais de cada minigame
    private float attentionLetterTime;
    private float abstractionTime;
    private float namingTime;
    private float memory1Time;
    private float attentionNumberTime;
    private float orderingTime;
    private float memory2Time;
    // Adicione outras variáveis para cada minigame, caso necessário

    public int currentTest;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartTimer(int i)
    {
        currentTest = i;
        if (!isTimerRunning)
        {
            startTime = Time.time;
            isTimerRunning = true;
        }
    }

    public void StopTimer()
    {
        if (isTimerRunning)
        {
            currentTime = Time.time - startTime;
            isTimerRunning = false;

            // Atualiza o tempo do minigame atual
            if (currentTest == 0)
            {
                attentionLetterTime = currentTime;
            }
            else if (currentTest == 1)
            {
                abstractionTime = currentTime;
            }
            else if (currentTest == 2)
            {
                namingTime = currentTime; 
            }
            else if (currentTest == 3) 
            {
                memory1Time = currentTime;
            }
            else if (currentTest == 4)
            {
                attentionNumberTime = currentTime;
            }
            else if (currentTest == 5)
            {
                orderingTime = currentTime;
            }
            else if (currentTest == 6)
            {
                memory2Time = currentTime;
            }
            Debug.Log("Tempo: " + currentTime);
            // Adicione outras verificações para cada minigame, caso necessário
        }
    }

    public float GetCurrentTimeInSeconds()
    {
        return currentTime;
    }

    // Métodos para obter os tempos individuais de cada minigame
    public float GetAttentionLetterTimeInSeconds()
    {
        return attentionLetterTime;
    }
    public float GetAbstractionTimeInSeconds()
    {
        return abstractionTime;
    }
    public float GetNamingTimeInSeconds()
    {
        return namingTime;
    }
    public float GetMemory1TimeInSeconds()
    {
        return memory1Time;
    }
    public float GetAttentionNumberTimeInSeconds()
    {
        return attentionNumberTime;
    }
    public float GetOrderingTimeInSeconds()
    {
        return orderingTime;
    }
    public float GetMemory2TimeInSeconds()
    {
        return memory2Time;
    }
}