using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class WordGame : MonoBehaviour
{
    public WordButton[] wordButtons;
    public int[] correctOrder = { 0, 1, 2, 3, 4 };
    private List<int> playerOrder = new List<int>();

    public GameObject[] wordImagePrefabs;
    public GameObject localImages;

    public GameObject panelConcluido;

    public void AddWord(string word, int order)
    {
        playerOrder.Add(order);

        // Aqui você pode fazer algo com a palavra clicada pelo jogador (opcional)
       
        // Instanciar o prefab de imagem correspondente à palavra clicada
        GameObject wordImage = Instantiate(wordImagePrefabs[order], localImages.transform);

        CheckOrder();
    }

    public void CheckOrder()
    {
      
        if ((playerOrder.Count == correctOrder.Length))
        {
            Debug.Log("Sequecnia correta");
            panelConcluido.SetActive(true);
            Score.instance.AddScore(1);
        }

        for (int i = 0; i < playerOrder.Count; i++)
        {
            if (playerOrder[i] != correctOrder[i])
            {
                // O jogador cometeu um erro na ordem
                Debug.Log("Sequência incorreta!");

                return;
            }
        }

     
    }
}

