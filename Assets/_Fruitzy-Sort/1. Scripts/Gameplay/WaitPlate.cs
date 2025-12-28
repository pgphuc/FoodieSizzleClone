using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

public class WaitPlate : GameUnit
{
    [SerializeField] private SortingGroup itemLayer;
    [SerializeField] private SpriteRenderer itemSrs;
    [SerializeField] private Quaternion rotation;
    [SerializeField] private Vector3 scale;
    [SerializeField] private FruitPosData[] fruitPosData = new FruitPosData[3];
    
    
    
    public event Action<WaitPlate> onFinishAction;
    public void OnInit(Transform parent, float posY, int order)
    {
        transform.SetParent(parent);
        transform.localPosition = new Vector3(0, posY, 0);
        itemLayer.sortingOrder = order + 5;
        Utilities.UpdateSprite(itemSrs, 1);
    }
    public (Vector3 pos, Quaternion rot, Vector3 scale) SetTransformData(FruitBase fruit)
    {
        return (SetPosition(fruit), rotation, scale);
    }

    private Vector3 SetPosition(FruitBase fruit)
    {
        int temp = -1;
        while (true)
        {
            temp = Utilities.RandomInt(0, 3);
            if (!fruitPosData[temp].isOccupied)
            {
                fruitPosData[temp].fruit = fruit;
                fruitPosData[temp].isOccupied = true;
                break;
            }
        }
        return Vector3.right * fruitPosData[temp].posX;
    }
    public FruitPosData[] GetWaitData()
    {
        return fruitPosData;
    }

    public void OnFinish()
    {
        itemSrs.DOFade(0, 0.8f).SetDelay(0.2f).OnComplete(OnDespawn);
    }

    public void RemoveFruit(FruitBase fruit)
    {
        bool isEmpty = true;
        foreach (FruitPosData data in fruitPosData)
        {
            if (data.fruit && data.fruit.Equals(fruit))
            {
                data.fruit = null;
                data.isOccupied = false;
            }
            if(data.isOccupied) isEmpty = false;
        }
        if (!isEmpty) return;
        OnFinish();
        onFinishAction?.Invoke(this);
    }

    public void OnReveal()
    {
        foreach (FruitPosData data in fruitPosData)
        {
            data.fruit?.OnReveal();
        }
    }
    private void OnDespawn()
    {
        GenericPool.Despawn(this);
    }
    
    
    private void OnDisable()
    {
        for (int i = 0; i < 3; i++)
        {
            fruitPosData[i].fruit = null;
            fruitPosData[i].isOccupied = false;
        }
    }
}
[Serializable]
public class FruitPosData
{
    public float posX;
    public FruitBase fruit;
    public bool isOccupied;
}