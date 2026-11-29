using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameOverController : MonoBehaviour
{
    [Header("UI")]
    public GameObject GameOverScreenPanel; 
    [Header("Settings")]
    public float timeToGameOver = 3f;

    [Header("State")]
    public bool isGameOver = false;

    public static Action OnGameOver;

    // Çizgiye değen aktif meyveleri takip eden liste
    private HashSet<Collider2D> overflowingFruits = new HashSet<Collider2D>();
    private Coroutine gameOverCoroutine;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isGameOver) return;

        if (collision.CompareTag("Fruit"))
        {
            overflowingFruits.Add(collision);

            // Eğer ilk meyve girdiyse ve sayaç henüz çalışmıyorsa başlat
            if (gameOverCoroutine == null)
            {
                gameOverCoroutine = StartCoroutine(CountDownRoutine());
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (isGameOver) return;

        if (collision.CompareTag("Fruit"))
        {
            overflowingFruits.Remove(collision);

            // Çizgide hiç meyve kalmadıysa sayacı sıfırla ve durdur
            if (overflowingFruits.Count == 0 && gameOverCoroutine != null)
            {
                StopCoroutine(gameOverCoroutine);
                gameOverCoroutine = null;
            }
        }
    }

    private IEnumerator CountDownRoutine()
    {
        float timer = 0f;

        while (timer < timeToGameOver)
        {
            // Liste içindeki meyveler birleşip yok olduysa (null/pasif) listeden temizle
            overflowingFruits.RemoveWhere(fruit => fruit == null || !fruit.gameObject.activeInHierarchy);

            // Tüm meyveler temizlendiyse sayacı bitir
            if (overflowingFruits.Count == 0)
            {
                gameOverCoroutine = null;
                yield break;
            }

            timer += Time.deltaTime;
            yield return null;
        }

        // Süre doldu ve çizgide hâlâ meyve var
        TriggerGameOver();
    }

    private void TriggerGameOver()
    {
        isGameOver = true;
        gameOverCoroutine = null;
        Debug.Log("GAME OVER!");
        GameOverScreenPanel.SetActive(true);
        Time.timeScale = 0f;
        // UI veya GameManager'a haber ver
        OnGameOver?.Invoke();
    }
}