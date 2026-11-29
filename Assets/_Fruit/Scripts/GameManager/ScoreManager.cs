using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public int Score;
    public TextMeshProUGUI ScoreText;

    private void OnEnable()
    {
        Merge.OnMerged += UpdateScore;
    }
    private void OnDisable()
    {
        Merge.OnMerged -= UpdateScore;
    }
    private void Start()
    {
        Score = 0;
        UpdateScoreText();
    }
    private void UpdateScore(int addedScore)
    {
        Score += addedScore;
        UpdateScoreText();
    }
    private void UpdateScoreText()
    {
        if (ScoreText != null)
        {
            ScoreText.text = Score.ToString();
        }
    }
}
