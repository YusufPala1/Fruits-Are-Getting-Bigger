using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartGame : MonoBehaviour
{
    
    public void Restart()
    {
        // Eğer Game Over olunca Time.timeScale = 0 yaptıysan önce zamanı aç
        Time.timeScale = 1f;

        // Aktif sahneyi baştan yükle
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1f;
    }
}