using UnityEngine;

[CreateAssetMenu(fileName = "FruitDataSO", menuName = "Levels/FruitDataSO")]
public class FruitDataSO : ScriptableObject
{
    public EFruit type;
    public Sprite fruitSr, outlineSr;
}
