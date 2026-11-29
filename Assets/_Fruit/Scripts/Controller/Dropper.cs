using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class Dropper : MonoBehaviour
{
    [Header("Settings")]
    public float coolDown;
    [Header("UI")]
    public Image currentFruitImage;
    public Image nextFruitImage;
    [Header("Booleans")]
    public bool canDrop;
    [Header("General")]
    public GameObject GameManager;
    FruitPoolList ListHolder;
    private int nextFruitIndex;
    private int currentFruitIndex;
    private void Awake()
    {
        ListHolder = GameManager.GetComponent<FruitPoolList>();
    }
    private void Start()
    {
        canDrop = true;
        currentFruitIndex = GetRandomListIndex();
        nextFruitIndex = GetRandomListIndex();
        RefreshUI();

    }
    private void Update()
    {
        Vector2 ScreenPos = Mouse.current.position.ReadValue();

        Vector3 WorldPos = Camera.main.ScreenToWorldPoint(ScreenPos);

        Vector2 MousePos = new Vector2(Mathf.Clamp(WorldPos.x, -3.3f, 3.3f), WorldPos.y);

        if (Mouse.current.leftButton.wasPressedThisFrame && canDrop)
        {
            DropFruit(MousePos);
            canDrop = false;
            StartCoroutine(ResetCoolDown());

        }

    }
    private IEnumerator ResetCoolDown()
    {
        yield return new WaitForSeconds(coolDown);
        canDrop = true;
    }
    private void DropFruit(Vector2 position)
    {
        List<GameObject> currentPool = ListHolder.droppableFruitList[currentFruitIndex];
        GameObject Fruit = GetAvailableFruit(currentPool);
        if (Fruit == null) return;
        Fruit.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        Fruit.GetComponent<Rigidbody2D>().angularVelocity = 0f;
        Fruit.transform.rotation = Quaternion.Euler(0, 0, UnityEngine.Random.Range(-30, 30));
        Fruit.transform.position = new Vector2(position.x, 3);
        Fruit.SetActive(true);
        currentFruitIndex = nextFruitIndex;
        nextFruitIndex = GetRandomListIndex();
        RefreshUI();

    }
    private GameObject GetAvailableFruit(List<GameObject> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (!list[i].activeInHierarchy)
                return list[i];
        }
        return null;
    }
    private int GetRandomListIndex()
    {
        return UnityEngine.Random.Range(0, ListHolder.droppableFruitList.Count);
    }
    private void RefreshUI()
    {
        currentFruitImage.sprite = ListHolder.droppableFruitList[currentFruitIndex][0].GetComponent<SpriteRenderer>().sprite;
        nextFruitImage.sprite = ListHolder.droppableFruitList[nextFruitIndex][0].GetComponent<SpriteRenderer>().sprite;


    }
}