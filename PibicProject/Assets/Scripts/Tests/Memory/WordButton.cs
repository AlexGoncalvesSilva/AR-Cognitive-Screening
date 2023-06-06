using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WordButton : MonoBehaviour
{
    public string word;
    public int order;
    public WordGame wordGame;

    public void OnClick()
    {
        wordGame.AddWord(word, order);
    }
}