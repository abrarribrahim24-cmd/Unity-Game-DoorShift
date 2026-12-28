using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;

    private void Start()
    {
        if (scoreText == null)
        {
            scoreText = GetComponent<TMP_Text>();
        }

        UpdateScoreText();
    }

    private void Update()
    {
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        if (ScoreManager.Instance == null)
            return;

        int currentScore = ScoreManager.Instance.GetScore();

        scoreText.text = "SCORE: " + currentScore;
    }
}