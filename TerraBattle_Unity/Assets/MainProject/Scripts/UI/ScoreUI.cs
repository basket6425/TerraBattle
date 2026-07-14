using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    private static ScoreUI Instance;

    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] int score;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    void Update()
    { 
        scoreText.text = "Score: " + score.ToString();
    }

    public static void setScore(int score)
    { 
        Instance.score = score;  
    }
}
