using UnityEngine;

[CreateAssetMenu(fileName = "FruitData", menuName = "Fruit/FruitData")]
public class FruitData : ScriptableObject
{
    public string name;
    public int typeNumber;
    public int GainScore;
}
