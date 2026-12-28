using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [Header("Score")]
    [SerializeField] private int score = 0;

    [Header("Target")]
    [SerializeField] private int targetScore = 5000;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public int GetScore()
    {
        return score;
    }

    public int GetTargetScore()
    {
        return targetScore;
    }

    public void AddPositiveScore(int amount)
    {
        score += amount;

        if (HighScoreManager.Instance != null)
        {
            HighScoreManager.Instance.CheckHighScore(score);
        }

        Debug.Log(
            "POSITIVE SCORE: +" +
            amount +
            " | TOTAL: " +
            score
        );

        if (score >= targetScore)
        {
            if (GameEnding.Instance != null)
            {
                GameEnding.Instance.StartEnding();
            }
            else
            {
                Debug.LogError(
                    "Score reached target, but GameEnding was not found!"
                );
            }
        }
    }

    public void ApplyWrongPenalty(int amount)
    {
        score -= amount;

        Debug.Log(
            "WRONG DOOR PENALTY: -" +
            amount +
            " | TOTAL: " +
            score
        );
    }
}