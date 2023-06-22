using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WordButton2 : MonoBehaviour
{
    public string word;
    public int order;
    public WordGame2 wordGame2;

    public void OnClick()
    {
        wordGame2.AddWord(word, order);
    }
}