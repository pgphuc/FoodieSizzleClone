
using System;
using System.IO;
using Sirenix.OdinInspector;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class FruitDataGenerator : MonoBehaviour
{
#if UNITY_EDITOR
    [ValidateInput("IdCheck", "Level ID must be higher than 0")]
    [SerializeField] private int levelID;
    private bool IdCheck()
    {
        return levelID > 0;
    }
    [SerializeField] private Sprite[] fruitSrs;
    [SerializeField] private Sprite[] outlineSrs;
    private string parentPath = "Assets/_Fruitzy-Sort/2. Assets/8. Scriptable Objects/FruitDataSO";
    private string folderName => "Level_" + levelID;
    [ShowInInspector] private string fruitPath => parentPath + "/" + folderName + "/" + "FruitData_" + index +".asset";
    private int index = 0;

    [Button]
    protected void ClearSpriteList()
    {
        fruitSrs = Array.Empty<Sprite>();
        outlineSrs = Array.Empty<Sprite>();
    }
    
    [Button]
    protected void GenerateFruitData()
    {
        CreateFolderIfNotExists();
        FruitDataSO temp;
        for (int i = 0; i < fruitSrs.Length; i++)
        {
            index = i;
            temp = Utilities.CreateAsset<FruitDataSO>(fruitPath);
            temp.fruitSr = fruitSrs[i];
            temp.outlineSr = outlineSrs[i];
            temp.type = (EFruit)i + 1;
            
            EditorUtility.SetDirty(temp);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[FruitData] Saved {temp.type}");
        }
    }
    private void CreateFolderIfNotExists()
    {
        string fullPath = parentPath + "/" + folderName;

        if (!AssetDatabase.IsValidFolder(fullPath))
        {
            AssetDatabase.CreateFolder(parentPath, folderName);
            AssetDatabase.Refresh();
            Debug.Log("Created folder: " + fullPath);
        }
        else
        {
            Debug.Log("Folder already exists: " + fullPath);
        }
    }
    
#endif
}
