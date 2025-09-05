using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class scoreManager : MonoBehaviour
{
    public static scoreManager instance;
    public Text scoreText;
    private int score = 0;

    void Awake()
    {
        instance = this;
     
    }
   


    void Start()
    {
        ResetScore();
    }

    public void AddScore(int value)
    {
        if (scoreText == null)
        {
            Debug.LogError("?? Score Text missing! Canvas se assign karo.");
            return;
        }
        score += value;
        UpdateScore();
    }

    public void ResetScore()
    {
        score = 0;
        UpdateScore();
    }

    private void UpdateScore()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score.ToString();
    }
}

