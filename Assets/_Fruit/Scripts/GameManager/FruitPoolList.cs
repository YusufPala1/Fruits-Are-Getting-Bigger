using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class FruitPoolList : MonoBehaviour
{
    public List<GameObject> Strawberry;
    public List<GameObject> LemonList;
    public List<GameObject> PearList;
    public List<GameObject> BananaList;
    public List<GameObject> DragonFruitList;
    public List<GameObject> PineAppleList;
    public List<GameObject> AppleList;
    public List<GameObject> BlueberryList;
    public List<GameObject> WaterMelonList;
    [System.NonSerialized] public List<List<GameObject>> droppableFruitList = new List<List<GameObject>>();
    [System.NonSerialized] public List<List<GameObject>> AllFruitListEXCSW = new List<List<GameObject>>();

    private void Awake()
    {
        droppableFruitList.Add(Strawberry);
        droppableFruitList.Add(PearList);
        droppableFruitList.Add(LemonList);
        AllFruitListEXCSW.Add(PearList);
        AllFruitListEXCSW.Add(LemonList);
        AllFruitListEXCSW.Add(BananaList);
        AllFruitListEXCSW.Add(DragonFruitList);
        AllFruitListEXCSW.Add(PineAppleList);
        AllFruitListEXCSW.Add(AppleList);
        AllFruitListEXCSW.Add(BlueberryList);
        AllFruitListEXCSW.Add(WaterMelonList);

    }
}
