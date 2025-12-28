using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class TrayBase : GameUnit
{
    [SerializeField] private BoxCollider2D coll;
    [SerializeField] private float waitPlateY, finishPlateY;
    [SerializeField] private FruitPosData[] fruitPosData = new FruitPosData[3];
    
    [SerializeField] private SpriteRenderer fruitCoverSr, coverCondSr, traySr;
    [SerializeField] private SpriteRenderer[] adCoverSrs;
    [SerializeField] private Transform coverTf, adCoverTf;
    [SerializeField] private InGameButton watchAdBtn;
    [SerializeField] private Animation chocoAnim;
    private TrayDataSO data;
    //
    private List<FruitBase> displayedFruits = new();
    private List<List<FruitBase>> hiddenFruits = new();
    private List<WaitPlate> waitPlates = new();
    private int waitingPairRate;
    private WaitingFruitDataSO waitingFruitData;

    private int adCoverCount = 0;
    private bool isUncoveringAd = false;
    private EFruit uncoverCond;
    //private WaitForSeconds waitOneSecond = new WaitForSeconds(0.1f);
    private bool isUsingShuffleBooster;
    public bool RandomCoverCond => data.uncoverConditionIsRandom;
    
    private bool isUncovered = false;
    private bool isSorting = false;
    public bool IsUncovered => isUncovered;
    [HideInInspector] public bool collectible;
    [HideInInspector] public bool hasFruit;
    public event Action<List<FruitBase>, ETray> onSorted;
    public event Action<List<FruitBase>> onEmptiedTray;
    
    
    
    #region Setup function
    public void OnInit(TrayDataSO trayData, TrayPosition position, List<FruitBase> displayedList, WaitingFruitDataSO wData, TraySpriteSO sprites, int waitingPairRate)
    {
        data = trayData;
        waitingFruitData =  wData;
        this.waitingPairRate = waitingPairRate;
        switch (trayData.trayType)
        {
            case ETray.Normal:
                traySr.sprite = sprites.normal;
                break;
            case ETray.IsCovered:
                traySr.sprite = sprites.normal;
                fruitCoverSr.sprite = sprites.coverWithCond;
                break;
            case ETray.HasAd:
                traySr.sprite = sprites.adTray;
                for (int i = 0; i < 2; i++)
                {
                    adCoverSrs[i].sprite = sprites.adCovers[i];
                }
                break;
            case ETray.OneSlotOnly:
                //TODO: later
                break;
            case ETray.Chocolate:
                traySr.sprite = sprites.chocolate;
                break;
            case ETray.StorageOnly:
                traySr.sprite = sprites.storageOnly;
                break;
            case ETray.None:
                Debug.LogError("TrayType is incorrect!");
                break;
        }
        InitFruitPos();
        StartCoroutine(OnDisplay(displayedList));
        hasFruit = data.hasFruit;
        collectible = data.isCollectibleOnStart;
        transform.position = new Vector3(position.x, position.y, 0);
    }

    public bool IsType(ETray type)
    {
        return data.trayType == type;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        onSorted = null;
        onEmptiedTray = null;
        foreach (FruitPosData fp in fruitPosData)
        {
            fp.fruit = null;
            fp.isOccupied = false;
        }
    }

    #region ice setup
    public void SetIceFruit(int iceCount, int icePairRate, Action<FruitBase, bool> callback)
    {
        int temp = -1;
        int counter = 0;
        int basicInterval = Mathf.CeilToInt((float)hiddenFruits.Count / iceCount);
        int interval = basicInterval;
        int pairRate = -1;
        for (int i = 4; i < hiddenFruits.Count; i += interval)
        {
            pairRate = Utilities.RandomInt(1, 101);
            if (pairRate <= icePairRate && CanIcePair(hiddenFruits[i]))
            {
                for (int j = 0; j < 2; j++)
                {
                    for (int t = 0; t < 1000; t++)
                    {
                        temp = Utilities.RandomInt(0, hiddenFruits[i].Count);
                        if (!hiddenFruits[i][temp].isCovered && !hiddenFruits[i][temp].isIced)
                        {
                            OnIceFruit(ref counter, hiddenFruits[i][temp], callback);
                            break;
                        }
                    }
                }
            }
            else if(CanIceSingle(hiddenFruits[i]))
            {
                for (int t = 0; t < 1000; t++)
                {
                    temp = Utilities.RandomInt(0, hiddenFruits[i].Count);
                    if (!hiddenFruits[i][temp].isCovered)
                    {
                        OnIceFruit(ref counter, hiddenFruits[i][temp], callback);
                        break;
                    }
                }
            }
            interval = CanIceSingle(hiddenFruits[i]) ? basicInterval : 1;

            if (counter >= iceCount) break;
        }
    }

    private bool CanIcePair(List<FruitBase> fruits)
    {
        if(fruits.Count < 2) return false;
        int coverCount = 0;
        foreach (FruitBase fruit in fruits)
        {
            if (fruit.isCovered) coverCount++;
        }
        return coverCount < fruits.Count - 1;
    }

    private bool CanIceSingle(List<FruitBase> fruits)
    {
        int coverCount = 0;
        foreach (FruitBase fruit in fruits)
        {
            if(fruit.isCovered) coverCount++;
        }
        return coverCount < fruits.Count;
    }

    private void OnIceFruit(ref int counter, FruitBase fruit, Action<FruitBase, bool> callback)
    {
        fruit.OnIce();
        callback.Invoke(fruit, false);
        counter++;
    }
    #endregion
    
    #region cover tray setup
    public void SetCoverTray(Sprite sr = null, EFruit uncoverCond = EFruit.None)
    {
        coll.enabled = false;
        isUncovered = false;
        if (data.trayType == ETray.IsCovered)
        {
            coverCondSr.sprite = sr;
            this.uncoverCond = uncoverCond;
        }
        else if (data.trayType == ETray.HasAd)
        {
            watchAdBtn.gameObject.SetActive(true);
            watchAdBtn.Register(OpenAdPopup);
        }
        if (hasFruit)
        {
            //DeActiveFruit();
            Invoke(nameof(DeActiveFruit), 1f);
        }
    }

    private void DeActiveFruit()
    {
        foreach (FruitBase fruit in displayedFruits)
        {
            fruit.DeactivateFruit();
        }
    }

    public EFruit GetCorverCondition()
    {
        EFruit type = EFruit.None;
        if (data.trayType == ETray.IsCovered)
        {
            type = uncoverCond;
        }
        return type;
    }

    public void UncoverTray()
    {
        coll.enabled = true;
        isUncovered = true;
        coverTf.DOLocalMoveY(-0.05f, 0.3f);
        coverTf.DOLocalMoveY(0.5f, 0.3f).SetDelay(0.3f);
        fruitCoverSr.DOFade(0, 0.4f).SetDelay(0.2f);
        coverCondSr.DOFade(0, 0.4f).SetDelay(0.2f).OnComplete(() =>
        {
            if (!hasFruit) return;
            foreach (FruitBase fruit in displayedFruits)
            {
                fruit.ActivateFruit();
            }
        });
    }

    private void OpenAdPopup()
    {
        GameManager.Instance.PauseGame();
        UIManager.Instance.OpenUI<UIUnlockTray>().onUncoverAd += UncoverAdTray;
    }
    
    private void UncoverAdTray(bool input)
    {
        if (isUncoveringAd) return;
        if (input)
        {
            adCoverCount++;
        }
        else
        {
            adCoverCount = 2;
        }
        
        isUncovered = true;
        isUncoveringAd = true;
        if (adCoverCount == 1)
        {
            adCoverTf.DOLocalMoveX(.05f, .3f);
            adCoverTf.DOLocalMoveX(-.6f, .3f).SetDelay(.3f).OnComplete(() =>
            {
                coll.size = new Vector2(0.7f, 1.2f);
                coll.offset = new Vector2(0.53f, 0);
                coll.enabled = true;
                isUncoveringAd = false;
            });
        }
        else if (adCoverCount == 2)
        {
            watchAdBtn.Unregister(OpenAdPopup);
            coverTf.DOLocalMoveY(-0.05f, 0.3f);
            coverTf.DOLocalMoveY(0.5f, 0.3f).SetDelay(0.3f);
            coverCondSr.DOFade(0, 0.4f).SetDelay(0.2f);
            adCoverSrs[0].DOFade(0, 0.4f).SetDelay(0.2f);
            adCoverSrs[1].DOFade(0, 0.4f).SetDelay(0.2f).OnComplete(() =>
            {
                coll.size = new Vector2(1.7f, 1.2f);
                coll.offset = Vector2.zero;
                isUncoveringAd = false;
                coll.enabled = true;
                watchAdBtn.gameObject.SetActive(false);
            });
        }
    }
    #endregion
    
    #region Display function
    private void InitFruitPos()
    {
        foreach (FruitPosData fp in fruitPosData)
        {
            fp.fruit = null;
            fp.isOccupied = false;
        }
    }

    private void OnDisplayShuffle(List<FruitBase> displayed)
    {
        displayedFruits.Clear();
        displayedFruits.AddRange(displayed);
        if (data.trayType == ETray.OneSlotOnly)
        {
            fruitPosData[1].fruit = displayed[0];
            fruitPosData[1].isOccupied = true;
            displayed[0].OnDisplayShuffle(transform, fruitPosData[1].posX, OnRemoveFruit);
            return;
        }

        int index = -1;
        foreach(FruitBase fruit in displayed)
        {
            while (true)
            {
                index = Utilities.RandomInt(0, fruitPosData.Length);
                if (!fruitPosData[index].isOccupied)
                {
                    fruitPosData[index].fruit = fruit;
                    fruitPosData[index].isOccupied = true;
                    fruit.OnDisplayShuffle(transform, fruitPosData[index].posX, OnRemoveFruit);
                    break;
                }
            }
        }
    }
    private IEnumerator OnDisplay(List<FruitBase> displayed)
    {
        displayedFruits.Clear();
        displayedFruits.AddRange(displayed);
        if (data.trayType == ETray.OneSlotOnly)
        {
            fruitPosData[1].fruit = displayed[0];
            fruitPosData[1].isOccupied = true;
            displayed[0].OnDisplay(transform, fruitPosData[1].posX, OnRemoveFruit);
            yield break;
        }

        int index = -1;
        foreach(FruitBase fruit in displayed)
        {
            while (true)
            {
                index = Utilities.RandomInt(0, fruitPosData.Length);
                if (!fruitPosData[index].isOccupied)
                {
                    fruitPosData[index].fruit = fruit;
                    fruitPosData[index].isOccupied = true;
                    fruit.OnDisplay(transform, fruitPosData[index].posX, OnRemoveFruit);
                    break;
                }
            }
            yield return null;
        }
    }

    private IEnumerator OnDisplay(FruitPosData[] waitFruitData)
    {
        displayedFruits.Clear();

        if (data.trayType == ETray.OneSlotOnly)
        {
            fruitPosData[1].fruit = waitFruitData[1].fruit;
            fruitPosData[1].isOccupied = waitFruitData[1].isOccupied;
            displayedFruits.Add(fruitPosData[1].fruit);
            fruitPosData[1].fruit.OnDisplay(transform, fruitPosData[1].posX, OnRemoveFruit, true);
            yield break;
        }
        
        for (int i = 0; i < waitFruitData.Length; i++)
        {
            fruitPosData[i].fruit = waitFruitData[i].fruit;
            fruitPosData[i].isOccupied = waitFruitData[i].isOccupied;
        }
        for (int i = 0; i < fruitPosData.Length; i++)
        {
            if (fruitPosData[i].isOccupied)
            {
                displayedFruits.Add(fruitPosData[i].fruit);
                fruitPosData[i].fruit.OnDisplay(transform, fruitPosData[i].posX, OnRemoveFruit, true);
                yield return new WaitForSeconds(0.15f);
            }
        }
        CheckSort();
    }
    #endregion
    
    #region Hidden function
    public void SetHiddenList(List<FruitBase> hiddenList)
    {
        if (hiddenList.Count <= 0) return;
        List<FruitBase> temp = new();
        int tempRate;
        hiddenFruits.Clear();
        int count = 0;
        for (int i = 0; i < 1000; i++)
        {
            count = GetWaitingCount(waitingFruitData);
            if (!collectible && data.isPair)
            {
                collectible = true;
                temp = Utilities.ExtractListWithCond(hiddenList, count, a => a.data.type == GetCollectible().data.type);
            }
            else
            {
                tempRate = Utilities.RandomInt(1, 101);
                if (tempRate <= waitingPairRate && count >= 2)
                {
                    temp = Utilities.ExtractListWithPair(hiddenList, count, (a, b) => a.data.type == b.data.type,
                        out FruitBase tempFr);
                }
                else
                {
                    temp = Utilities.ExtractList(hiddenList, count);
                }
            }

            foreach (FruitBase tempFr in temp)
            {
                tempFr.onRemovedFromWaitPlate += OnRemoveFruitFromWaitPlate;
            }
            
            
            hiddenFruits.Add(temp);
            if (hiddenList.Count == 0) break;
        }
        hiddenFruits.Reverse();
        SetHiddenPos();
    }
    public FruitBase GetCollectible()
    {
        FruitBase fb = null;
        if (!collectible && data.isPair)
        {
            for (int i = 0; i < displayedFruits.Count - 1; i++)
            {
                if (displayedFruits[i].data.type == displayedFruits[i + 1].data.type)
                {
                    fb = displayedFruits[i];
                    break;
                }
            }
        }
        return fb;
    }
    private int GetWaitingCount(WaitingFruitDataSO rate)
    {
        if (data.trayType == ETray.OneSlotOnly) return 1;
        int result = 0;
        int rand = Utilities.RandomInt(1, 101);
        if (rand <= rate.spawn3Rate)
        {
            result = 3;
        }
        else if (rand <= rate.spawn2Rate + rate.spawn3Rate)
        {
            result = 2;
        }
        else
        {
            result = 1;
        }
        return result;
    }
    private void SetHiddenPos()
    {
        int wPlateCount = 0;
        float offset = .062f;
        float posY = waitPlateY;
        waitPlates.Clear();
        for (int i = 0; i < hiddenFruits.Count; i++)
        {
            wPlateCount++;
            if (wPlateCount <= 3)
            {
                posY += offset;
            }
            WaitPlate plate = GenericPool.Spawn<WaitPlate>(EPool.WaitPlate);
            plate.OnInit(transform, posY, i);
            plate.onFinishAction += OnFinishWaitPlateWithBooster;
            waitPlates.Add(plate);
            foreach (FruitBase fruit in hiddenFruits[i])
            {
                fruit.OnHidden(plate.transform, plate.SetTransformData(fruit));
                if(i == hiddenFruits.Count - 1) fruit.OnReveal();
            }
        }
    }
    #endregion
    
    #endregion

    

    #region control function
    private void OnRemoveFruit(FruitBase fruit)
    {
        fruit.onRemovedFromTray -= OnRemoveFruit;
        if(displayedFruits.Contains(fruit)) displayedFruits.Remove(fruit);
        FruitPosData fpTemp = FindFruitPos(fruit.GetSavePoint().x);
        
        fpTemp.isOccupied = false;
        fpTemp.fruit = null;
        CheckEmpty(0.2f);
    }
    private void CheckEmpty()
    {
        if (isUsingShuffleBooster || isSorting) return;
        if (IsEmpty())
        {
            NextPlate();
        }
    }

    private void CheckEmpty(float delay)
    {
        CancelInvoke(nameof(CheckEmpty));
        Invoke(nameof(CheckEmpty), delay);
    }
    private bool IsEmpty()
    {
        return displayedFruits.Count == 0;
    }
    private FruitPosData FindFruitPos(float fruitPosX)
    {
        FruitPosData result = null;
        foreach (FruitPosData fp in fruitPosData)
        {
            if (Mathf.Approximately(fp.posX,fruitPosX))
            {
                return fp;
            }
        }
        Debug.LogError("Cant find fruit position!!!");
        return result;
    }
    
    
    public bool OnTakeItem(FruitBase fruit, Vector3 checkPoint)
    {
        if (IsCanTakeFruit())
        {
            FruitPosData temp = GetClosestFruitPos(checkPoint);
            fruit.OnRemovedFromTray();
            fruit.OnDisplay(transform, temp.posX * Vector3.right, OnRemoveFruit);
            temp.isOccupied = true;
            temp.fruit = fruit;
            displayedFruits.Add(fruit);
            CheckSort();
            return true;
        }
        return false;
    }

    private bool IsCanTakeFruit()
    {
        if (isSorting) return false;
        if (data.trayType == ETray.OneSlotOnly && !fruitPosData[1].isOccupied) return true;
        
        foreach (FruitPosData fp in fruitPosData)
        {
            if (!fp.isOccupied) return true;
        }
        
        return false;
    }

    private FruitPosData GetClosestFruitPos(Vector3 pos)
    {
        switch (data.trayType)
        {
            case ETray.OneSlotOnly:
                return fruitPosData[1];
            case ETray.HasAd when adCoverCount == 1:
                return fruitPosData[2];
            default:
                FruitPosData result = null;
                float min = Mathf.Infinity;
                float checkDist;
                foreach (FruitPosData fp in fruitPosData)
                {
                    if (fp.isOccupied) continue;
                    checkDist = Mathf.Abs(fp.posX + transform.position.x - pos.x);
                    if (checkDist < min)
                    {
                        min = checkDist;
                        result = fp;
                    }
                }
                return result;
        }
    }

    
    private void CheckSort()
    {
        if (data.trayType is ETray.StorageOnly or ETray.OneSlotOnly or ETray.HasAd) return;
        if (IsMatch())
        {
            StartCoroutine(nameof(OnSort));
        }
    }

    private void CheckSort(float delay)
    {
        CancelInvoke(nameof(CheckSort));
        Invoke(nameof(CheckSort), delay);
    }
    private bool IsMatch()
    {
        if(displayedFruits.Count < 3 || isSorting) return false;
        EFruit temp = displayedFruits[0].data.type;
        
        foreach (FruitPosData fp in fruitPosData)
        {
            if (!fp.fruit || !fp.isOccupied) return false;
            if (fp.fruit.isIced) return false;
            if (fp.fruit.data.type != temp) return false;
        }
        foreach (FruitPosData fp in fruitPosData)
        {
            fp.fruit.DeactivateFruit(true);
        }
        return true;
    }

    private IEnumerator OnSort()
    {
        isSorting = true;
        List<FruitBase> tempFr = new();
        tempFr.AddRange(displayedFruits);
        FruitPosData[] tempData = fruitPosData;
        if (data.trayType == ETray.Chocolate)
        {
            chocoAnim.Play();
            foreach (FruitPosData fp in tempData)
            {
                fp.fruit.OnChocolated();
                yield return new WaitForSeconds(0.4f);
            }
        }
        
        
        
        FinishPlate fPlate = GenericPool.Spawn<FinishPlate>(EPool.FinishPlate);
        fPlate.OnInit(transform, finishPlateY);
        yield return new WaitForSeconds(0.2f);
        for (int i = tempData.Length - 1; i >= 0; i--)
        {
            tempData[i].fruit.OnFinish(fPlate.GetTransform(i));
            yield return new WaitForSeconds(0.05f);
        }
        onSorted?.Invoke(tempFr, data.trayType);
        yield return new WaitForSeconds(0.2f);
        fPlate.OnFinish(tempFr);
        NextPlate();
        yield return new WaitForSeconds(0.2f);
        isSorting = false;
    }
    private void NextPlate()
    {
        if (hiddenFruits.Count <= 0) return;
        List<FruitBase> temp = Utilities.ExtractLastInstance(hiddenFruits);
        WaitPlate wPlate = Utilities.ExtractLastInstance(waitPlates);
        StartCoroutine(OnDisplay(wPlate.GetWaitData()));
        onEmptiedTray?.Invoke(temp);
        wPlate.OnFinish();
        if (hiddenFruits.Count <= 0) return;
        foreach (FruitPosData wFruitData in waitPlates[^1].GetWaitData())
        {
            if (wFruitData.isOccupied)
            {
                wFruitData.fruit.OnReveal();
            }
        }
    }
    
    #endregion

    private void OnRemoveFruitFromWaitPlate(FruitBase fruit)
    {
        for (int i = 0; i < hiddenFruits.Count; i++)
        {
            for (int j = hiddenFruits[i].Count - 1; j >= 0; j--)
            {
                if (hiddenFruits[i][j].Equals(fruit))
                {
                    hiddenFruits[i].Remove(fruit);
                    waitPlates[i].RemoveFruit(fruit);
                }
            }
        }
    }
    

    public void CheckIce(FruitBase fruit)
    {
        if (displayedFruits.Contains(fruit))
        {
            CheckSort(0.6f);
        }
    }

    public int GetDisplayCount()
    {
        return displayedFruits.Count;
    }

    public int GetHiddenCount()
    {
        int result = 0;
        foreach (List<FruitBase> list in hiddenFruits)
        {
            result += list.Count;
        }
        hiddenFruits.Clear();
        return result;
    }
    public void OnShuffle(List<FruitBase> displayedList)
    {
        StopAllCoroutines();
        waitPlates.Clear();
        InitFruitPos();
        collectible = data.isCollectibleOnStart;
        OnDisplayShuffle(displayedList);
        foreach (FruitBase fruit in displayedList)
        {
            fruit.OnReveal();
            if(fruit.isCovered)
                fruit.UncoverFruit();
        }
    }

    private void OnFinishWaitPlateWithBooster(WaitPlate wPlate)
    {
        int temp = -1;
        for (int i = 0; i < waitPlates.Count; i++)
        {
            if (waitPlates[i].Equals(wPlate))
            {
                temp = i;
                waitPlates.RemoveAt(temp);
                break;
            }
        }
        if (temp != -1)
        {
            hiddenFruits.RemoveAt(temp);
        }

        if (temp == waitPlates.Count && waitPlates.Count > 0)
        {
            waitPlates[^1].OnReveal();
        }
        
    }

    public Vector3 GetRandomPosition()
    {
        Vector3 result = Vector3.zero;
        int index = Utilities.RandomInt(0, 3);
        float temp = fruitPosData[index].posX;
        Vector3 localPos = Vector3.right * temp;
        result = transform.TransformPoint(localPos);
        return result;
    }
}
