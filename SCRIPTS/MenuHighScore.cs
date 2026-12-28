using UnityEngine;
using TMPro;

public class MenuHighScore : MonoBehaviour
{
    [SerializeField] private TMP_Text highScoreText;

    private void Start()
    {
        if (highScoreText == null)
        {
            Debug.LogError("MenuHighScore: High Score Text is NOT assigned!");
            return;
        }

        int highScore = PlayerPrefs.GetInt("HighScore", 0);

        highScoreText.text = "HIGH SCORE: " + highScore;
    }
}