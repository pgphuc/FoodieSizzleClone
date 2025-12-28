using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "OrderDataSO", menuName = "Levels/OrderDataSO")]
public class OrderDataSO : ScriptableObject
{
    public EOrder type;
    [Range(1, 3)]
    public int fruitCount;
    public bool hasChocolate;
    [ShowIf("hasChocolate")]
    [Range(1, 3)]
    public int chocolateCount;
}
