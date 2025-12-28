using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "WaitingFruitData", menuName = "Levels/WaitingFruitData")]
public class WaitingFruitDataSO : ScriptableObject
{
    [OnValueChanged("ValidateTotal")] public int spawn3Rate;
    [OnValueChanged("ValidateTotal")] public int spawn2Rate;
    [OnValueChanged("ValidateTotal")] public int spawn1Rate;
    [ValidateInput("IsTotalValid", "Total of rates must equal 100")]
    [ReadOnly] public int totalCheck;
    private bool IsTotalValid()
    {
        int total = spawn1Rate + spawn2Rate + spawn3Rate;
        return total == 100;
    }
    private void ValidateTotal()
    {
        totalCheck = spawn1Rate + spawn2Rate + spawn3Rate;
    }
}
