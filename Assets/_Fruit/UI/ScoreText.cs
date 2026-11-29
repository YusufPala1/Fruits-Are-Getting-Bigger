using TMPro;
using UnityEngine;

public class ScoreText : MonoBehaviour
{
    public TextMeshProUGUI ScoreUI;

    private void OnEnable()
    {
        Merge.OnMerged += UpdateColor;
    }
    private void OnDisable()
    {
        Merge.OnMerged -= UpdateColor;

    }
    private void UpdateColor(int score)
    {
        return;
    }
}
