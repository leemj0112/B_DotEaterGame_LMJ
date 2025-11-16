using TMPro;
using UnityEngine;

public class FinalScoreUI : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    void Start()
    {
        int finalScore = (GameManager.Instance != null) ? GameManager.Instance.score : 0;
        //(A) ? B : C; (A)가 참이라면 B, 거짓이라면 C

        scoreText.text = "FinalScore: " + finalScore;
    }

    void Update()
    {

    }
}
