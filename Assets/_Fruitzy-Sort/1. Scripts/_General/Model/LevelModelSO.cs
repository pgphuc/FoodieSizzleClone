using System.Collections.Generic;
using UnityEngine;
using Sirenix;
using Sirenix.OdinInspector;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "LevelModelSO", menuName = "Levels/LevelModelSO")]
public class LevelModelSO : ScriptableObject
{
    public int id;
    public int levelDifficulty;
    public int time;
    public int numberOfCollectibleSet;
    public int waitingPairRate;
    public FruitDataSO[] fruitData;
    public TrayDataSO[] trayData;
    public TraySpriteSO traySprite;
    public TrayPosition[] trayPosition;

    public WaitingFruitDataSO waitingFruitSpawnRate;
    //public bool hasConveyor;
    
    public bool hasOrder;
    [ShowIf(nameof(hasOrder))]
    [Range(1, 10)]
    public int[] orderSpawnRate;
    [ShowIf(nameof(hasOrder))]
    public OrderDataSO[] orderData;

    public bool hasCoveredFruit;
    [ShowIf(nameof(hasCoveredFruit))]
    public CoverData coverData;
    
    public bool hasIceFruit;
    [ShowIf(nameof(hasIceFruit))]
    public IceData iceData;
}
#region Datas

[System.Serializable]
public class PoolData//TODO: check lai sau khi hoan thien data
{
    public GameUnit prefab;
    public Transform parent;
    public int amount;
}




[System.Serializable]
public class TrayPosition
{
    public float x;
    public float y;
    
}






[System.Serializable]
public class CoverData
{
    public int totalCoverFruit;
    [Range(1,100)]
    public int coverPairRate;
}

[System.Serializable]
public class IceData
{
    public int iceDisplayOnStart;
    public int iceHidden;
    [Range(1,100)]
    public int icePairRate;
}

public class InGameModel
{
    public readonly Dictionary<EBooster, IntReactive> boosterCount = new();
    public readonly IntReactive countDownTime = new();
    public readonly IntReactive sortedSetCount = new();
    public readonly IntReactive maxSetCount = new();
    public readonly IntReactive comboCount = new();
    public readonly FloatReactive comboTime = new();
    public readonly FloatReactive maxComboTime = new();
    public InGameModel(int countDownTime, int maxSetCount, int shuffleCount, int storageCount, int targetCount,
        int breakerCount)
    {
        this.countDownTime.Value = countDownTime;
        sortedSetCount.Value = 0;
        comboCount.Value = 0;
        comboTime.Value = 15f;
        maxComboTime.Value = 15f;
        this.maxSetCount.Value = maxSetCount;
        GetBooster(EBooster.Storage).Value = storageCount;
        GetBooster(EBooster.Shuffle).Value = shuffleCount;
        GetBooster(EBooster.Target).Value = targetCount;
        GetBooster(EBooster.Ice).Value = breakerCount;
    }
    private IntReactive GetBooster(EBooster type, int defaultValue = 0)
    {
        if (!boosterCount.TryGetValue(type, out var value))
        {
            value = new IntReactive();
            value.Value = defaultValue;
            boosterCount[type] = value;
        }
        return value;
    }
}


#endregion
#region enums
public enum EPool
{
    None,
    Tray,
    Fruit,
    WaitPlate,
    FinishPlate,
    Order,
    IceSmokeVfx,
}
public enum ETray
{
    None,
    Normal,
    HasAd,
    IsCovered,
    StorageOnly,
    Chocolate,
    OneSlotOnly,
}

public enum EOrder
{
    Random,
    VisibleOnly,
    HiddenOnly,
    OneEach,
}

public enum EFruit
{
    None,
    Type1,
    Type2,
    Type3,
    Type4,
    Type5,
    Type6,
    Type7,
    Type8,
    Type9,
    Type10,
    Type11,
    Type12,
    Type13,
    Type14,
    Type15,
    Type16,
    Type17,
    Type18,
    Type19,
    Type20,
    Type21,
    Type22,
    Type23,
    Type24,
    Type25,
    Type26,
    Type27,
    Type28,
    Type29,
    Type30,
    Type31,
    Type32,
    Type33,
    Type34,
    Type35,
    Type36,
    Type37,
    Type38,
    Type39,
    Type40,
    Type41,
    Type42,
    Type43,
    Type44,
    Type45,
    Type46,
    Type47,
    Type48,
    Type49,
    Type50,
}
#endregion