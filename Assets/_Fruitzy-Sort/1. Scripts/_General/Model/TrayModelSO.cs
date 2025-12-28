using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "TrayDataSO", menuName = "Levels/TrayDataSO")]
public class TrayDataSO : ScriptableObject
{
    public ETray trayType;
    [ShowIf("@trayType != ETray.HasAd")]
    public bool hasFruit;
    [ShowIf("@trayType == ETray.IsCovered")]
    public bool uncoverConditionIsRandom;
    [ShowIf(nameof(hasFruit))]
    [Range(1, 3)]
    public int numberOfDisplayedFruit;
    [ShowIf("@numberOfDisplayedFruit >= 2")]
    public bool isPair;
    [ShowIf(nameof(isPair))]
    public bool isCollectibleOnStart;
}
