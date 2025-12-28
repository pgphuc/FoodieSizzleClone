using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
using UnityEditor;
using Sirenix.Serialization;

public class LevelDesign : SerializedMonoBehaviour
{
    [ValidateInput("IdCheck", "Level ID must be higher than 0")]
    [SerializeField] private int levelID;
    private bool IdCheck()
    {
        return levelID > 0;
    }
    
    [Tooltip("Seconds")]
    [SerializeField] private int levelTime;
    [SerializeField] private WaitingFruitDataSO wData;
    
    #region fruit config
    [FoldoutGroup("Fruit Config")]
    [ValidateInput("FruitCheck", "Total elements must be divisible by 3")]
    [SerializeField] private int totalFruits;
    private bool FruitCheck()
    {
        return totalFruits % 3 == 0;
    }
    [FoldoutGroup("Fruit Config")]
    [ValidateInput("DataCheck", "Total sets of elements must be smaller than total data")]
    [SerializeField] private FruitDataSO[] fruitData;
    private bool DataCheck()
    {
        return fruitData.Length <= totalFruits / 3;
    }
    #endregion
    
    #region tray config
    [FoldoutGroup("Tray Config")]
    [SerializeField] private TraySpriteSO traySrs;
    [FoldoutGroup("Tray Config")]
    [ValidateInput("TrayCheck", "Total tray and trayPosition must be equal")]
    [SerializeField] private TrayDataSO[] trayData;
    [FoldoutGroup("Tray Config")]
    [ValidateInput("TrayCheck", "Total tray and trayPosition must be equal")]
    [TableMatrix(SquareCells = true)]
    [OdinSerialize]
    public bool[,] gridPosition = new bool[3, 3];
    
    private bool TrayCheck()
    {
        int temp = 0;
        foreach (bool b in gridPosition)
        {
            if (b) temp++;
        }
        return trayData.Length == temp;
    }
    #endregion
    
    #region order config
    [FoldoutGroup("Order Config")]
    [SerializeField] private bool hasOrder;
    [FoldoutGroup("Order Config")]
    [ShowIf(nameof(hasOrder))]
    [Range(1, 10)]
    public int[] orderSpawnRate;
    [FoldoutGroup("Order Config")]
    [ShowIf(nameof(hasOrder))]
    [SerializeField] private OrderDataSO[] orderData;
    #endregion

    #region cover config
    [FoldoutGroup("Cover Config")]
    [SerializeField] private bool hasCoveredFruit;
    [FoldoutGroup("Cover Config")]
    [ShowIf(nameof(hasCoveredFruit))]
    [SerializeField] private CoverData coverData;
    #endregion

    #region ice config
    [FoldoutGroup("Ice Config")]
    public bool hasIceFruit;
    [FoldoutGroup("Ice Config")]
    [ShowIf(nameof(hasIceFruit))]
    [SerializeField] private IceData iceData;

    #endregion
    
    //TODO: add conveyor later



    private LevelModelSO model;

    [Button]
    protected void LoadLevelSo(int levelIndex)
    {
        if (levelIndex <= 0)
        {
            Debug.LogError("Input level is incorrect!!!");
            return;
        }
        string resPath = "LevelModels/Level_" + levelID;
        model = null;
        model = Resources.Load<LevelModelSO>(resPath);
        if (model == null)
        {
            Debug.LogError("LevelIndex is not found!!!");
            return;
        }

        WriteToInspector();
        Debug.Log($"Level {levelIndex} is loaded!");
    }

    private void WriteToInspector()
    {
        levelID = model.id;
        levelTime = model.time;
        totalFruits = model.numberOfCollectibleSet * 3;
        fruitData = model.fruitData;
        wData = model.waitingFruitSpawnRate;
        
        traySrs = model.traySprite;
        trayData = model.trayData;
        gridPosition = ReverseTrayPositions(model.trayPosition);
        
        hasOrder = model.hasOrder;
        orderSpawnRate = model.orderSpawnRate;
        orderData = model.orderData;
        
        hasCoveredFruit = model.hasCoveredFruit;
        coverData = model.coverData;
        
        hasIceFruit = model.hasIceFruit;
        iceData = model.iceData;
    }

    private bool[,] ReverseTrayPositions(TrayPosition[] input)
    {
        bool[,] result = new bool[3, 3];
        return result;
    }
    
    [Button]
    protected void SaveLevelSo()
    {
        if (PreSaveCondition())
        {
            Debug.LogError("Soming is incorrect, check the inspector");
            return;
        }
        
        string path = "Assets/Resources/LevelModels/Level_" + levelID + ".asset";
        string resPath = "LevelModels/Level_" + levelID;
        model = null;
        model = Resources.Load<LevelModelSO>(resPath);
        if (model == null)
        {
            model = Utilities.CreateAsset<LevelModelSO>(path);
            Debug.Log($"[LevelDesign] Created new LevelModelSO at {path}");
        }

        WriteToAsset();
        
        EditorUtility.SetDirty(model);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"[LevelDesign] Saved Level_{levelID}");
    }

    private bool PreSaveCondition()
    {
        if (!IdCheck()) return true;
        if (!FruitCheck()) return true;
        if (!DataCheck()) return true;
        if (!TrayCheck()) return true;
        return false;
    }
    
    private void WriteToAsset()
    {
        model.id = levelID;
        model.time = levelTime;
        model.numberOfCollectibleSet =  totalFruits / 3;
        model.fruitData = fruitData;
        model.waitingFruitSpawnRate = wData;
        
        model.traySprite = traySrs;
        model.trayData = trayData;
        model.trayPosition = GetTrayPositions();
        
        model.hasOrder = hasOrder;
        model.orderSpawnRate = orderSpawnRate;
        model.orderData = orderData;
        
        model.hasCoveredFruit = hasCoveredFruit;
        model.coverData = coverData;
        
        model.hasIceFruit = hasIceFruit;
        model.iceData = iceData;
    }
    
    private TrayPosition[] GetTrayPositions()
    {
        TrayPosition[] result = new TrayPosition[totalFruits];
        int rows = gridPosition.GetLength(0); // số hàng (Y)
        int cols = gridPosition.GetLength(1); // số cột (X)

        float startX = 1.77f;
        float startY = 1.93f;
        
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (gridPosition[i, j])
                {
                    
                }
            }
        }
        
        
        
        return result;
    }
}   


#endif
