using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    private int currentScore = 0;

    void Start()
    {
        if (GameManager.Instance != null)
        {
            currentScore = GameManager.Instance.score;
        }

        UpdateScoreText();
    }

    void Update()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        int targetScore = GameManager.Instance.score;

        if (targetScore != currentScore)
        {
            currentScore = targetScore;
            UpdateScoreText();
        }
    }

    void UpdateScoreText()
    {
        scoreText.text = "Score: " + currentScore;
    }
}