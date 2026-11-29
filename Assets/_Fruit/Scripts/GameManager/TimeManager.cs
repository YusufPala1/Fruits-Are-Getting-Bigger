using TMPro;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public float gameTime = 0f;
    public TextMeshProUGUI timer;
    
    void Update()
    {
        gameTime += Time.deltaTime;
        timer.text = gameTime.ToString("F1");
    }
}
