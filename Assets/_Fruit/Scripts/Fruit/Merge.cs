using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class Merge : MonoBehaviour
{
    private int nextFruitTypeNumber;
    private bool isMerged = false;
    [Header("Data")]
    public FruitData fruitData;
    [Header("Game Manager")]
    public GameObject GameManager;
    [Header("Lists")]
    List<List<GameObject>> AllLists = new List<List<GameObject>>();
    public static Action<int> OnMerged;
    private void OnEnable()
    {
        isMerged = false;
    }
    private void Start()
    {
        FruitPoolList Lists = GameManager.GetComponent<FruitPoolList>();
        AllLists = Lists.AllFruitListEXCSW;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isMerged) return;
        if(collision.gameObject.TryGetComponent<Merge>(out Merge otherFruit))
        {
            if (otherFruit.isMerged) return;
            if(otherFruit.fruitData.typeNumber == fruitData.typeNumber)
            {
                if (gameObject.GetEntityId() > otherFruit.gameObject.GetEntityId())
                {
                    isMerged = true;
                    otherFruit.isMerged = true;

                    int nextType = fruitData.typeNumber + 1;
                    Vector2 spawnPos = (transform.position + otherFruit.transform.position) / 2f;

                    gameObject.SetActive(false);
                    otherFruit.gameObject.SetActive(false);

                    // Yeni üst kademe meyveyi havuzdan çağır
                    SpawnMergedFruit(nextType, spawnPos);
                    
                }
            } 
        }
    }
    private void SpawnMergedFruit(int TypeNumber,Vector2 SpawnPosition)
    {
        if (AllLists == null) return;
        foreach (List<GameObject> currentPool in AllLists)
        {
            foreach (GameObject fruit in currentPool)
            {
                if(fruit.GetComponent<Merge>().fruitData.typeNumber == TypeNumber && !fruit.activeInHierarchy)
                {
                    fruit.transform.position = SpawnPosition;
                    fruit.transform.rotation = Quaternion.identity;
                    fruit.SetActive(true);
                    OnMerged?.Invoke(fruit.GetComponent<Merge>().fruitData.GainScore);
                    return;
                }
            }
        }
    }
}
