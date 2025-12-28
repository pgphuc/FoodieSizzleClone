using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using DG.Tweening;
using Sirenix.OdinInspector;
using Random = UnityEngine.Random;

public class LevelControl : MonoBehaviour
{
    [SerializeField] private PoolData[] poolData;
    [SerializeField] private BoosterContainer bag, box;
    [SerializeField] private BoosterScissor scissor;
    [SerializeField] private SpriteRenderer blackFilter, targetInstruction, scissorInstruction;
    [SerializeField] private Transform[] iceMasks;
    
    private LevelModelSO levelModel;
    private bool hasCombo, missOrder, isLost, isWon;
    
    #region MVVP
    private GamePresenter presenter;
    [SerializeField] private GameplayScene inGameView;
    private InGameModel inGameModel;
    #endregion
    
    #region data
    #region fruit

    private List<FruitBase> hiddenList = new();
    private List<FruitBase> displayList = new();
    #endregion

    #region tray
    private TrayBase[] trays;
    private List<TrayPosition> trayPosition;
    private List<FruitDataSO> collectibleOnStart = new();
    private List<EFruit> collectibleSetNeeded = new();
    private int hasFruitCount = 0;
    private int coverIndex = -1;
    #endregion
    
    #region order
    private OrderBase currentOrder;
    private int orderIndex = -1;
    public bool HasOrder => hasOrder;
    private bool hasOrder = false;
    #endregion
    #endregion
    
    #region Controller
    private bool isSetupDone = false;
    public bool IsSetupDone => isSetupDone;
    #endregion
    
    #region TimeCountRoutine
    private Coroutine countTimeRoutine;
    private Coroutine countComboRoutine;
    public bool IsCounting => countTimeRoutine != null;
    
    
    #endregion
    
    #region ice control
    private IceControl iceControl;
    
    #endregion
    
    #region smoke control

    private SmokeControl smokeControl;
    private float smokeTime = 0;
    private int smokeInterval = 15;
    [SerializeField] private PlayFX smokeFX;
    #endregion

    private List<FruitBase> shakeList = new ();
    private Dictionary<EFruit, int> tempDict = new();
    private List<Sequence> shakeSeq = new ();
    private bool isShaking = false;
    
    private void Update()
    {
        if (!isSetupDone) return;
        smokeTime += Time.deltaTime;
        if (smokeTime >= smokeInterval)
        {
            smokeInterval = Utilities.RandomInt(10, 16);
            smokeTime = 0;
            smokeControl.SmokeRandomly();
        }
        
        
        if (UserController.Instance.helpCountTime >= 5)
        {
            Helper();
        }
        else
        {
            CancelHelper();
        }
    }
    
    private void Helper()
    {
        if (isShaking) return;
        EFruit temp = EFruit.None;
        tempDict.Clear();
        for (int i = 0; i < displayList.Count; i++)
        {
            if (displayList[i].isIced || displayList[i].IsInactive) continue;
            if (!tempDict.TryAdd(displayList[i].data.type, 1))
            {
                tempDict[displayList[i].data.type]++;
                if (tempDict[displayList[i].data.type] >= 3)
                {
                    temp = displayList[i].data.type;
                    break;
                }
            }
        }
        if (temp == EFruit.None) return;
        isShaking = true;
        foreach (FruitBase fruit in displayList)
        {
            if (!fruit.isIced && !fruit.IsInactive && fruit.data.type == temp)
            {
                shakeList.Add(fruit);
            }
    
            if (shakeList.Count >= 3) break;
        }
        foreach (FruitBase fruit in shakeList)
        {
            shakeSeq.Add(ShakeFruit(fruit.transform, 0.05f, 0.25f, 0.25f, Ease.InOutSine));
        }
    }

    private Sequence ShakeFruit(Transform tf, float strength, float duration, float delay, Ease easeType)
    {
        float startX = tf.localPosition.x;
        return DOTween.Sequence()
            .Append(tf.DOLocalMoveX(startX + strength, duration * 0.25f).SetEase(easeType))
            .Append(tf.DOLocalMoveX(startX - strength, duration * 0.5f).SetEase(easeType))
            .Append(tf.DOLocalMoveX(startX, duration * 0.25f).SetEase(easeType))
            .AppendInterval(delay)
            .SetLoops(-1, LoopType.Yoyo);
    }
    
    private void CancelHelper()
    {
        if (!isShaking) return;
        isShaking = false;
        shakeList.Clear();
        foreach (Sequence seq in shakeSeq)
        {
            seq.Kill();
        }
        shakeSeq.Clear();
    }
    public void OnInit(LevelModelSO levelData)
    {
        levelModel = levelData;
        
        SetupLevelPool();
        #region MVVP
        SetupInGameModel();
        SetupInGameView();
        SetupPresenter();
        #endregion
        SetupLevel();

    }

    public void PauseGame()
    {
        StopCountTime();
        StopCountCombo();
        currentOrder?.StopCountOrderTime();
    }

    public void ResumeGame()
    {
        StartCounting();
        
        if (hasCombo && countComboRoutine == null) countComboRoutine = StartCoroutine(IECountDownComboTime());

        if (currentOrder && !currentOrder.isDone && currentOrder.IsCounting) currentOrder.StartOrderCountDown();
    }
    
    
    
    private void SetupLevelPool()
    {
        foreach (var pData in poolData)
        {
            GenericPool.PreLoad(pData.prefab, pData.amount, pData.parent);
        }
    }
    #region MVVP functions
    private void SetupInGameModel()
    {
        inGameModel = new InGameModel(levelModel.time, levelModel.numberOfCollectibleSet, GameConfig.Data.shuffleCount, GameConfig.Data.storageCount,
            GameConfig.Data.targetCount, GameConfig.Data.breakerCount);
    }

    private void SetupInGameView()
    {
        inGameView.onUsingBooster += OnUsingBooster;
        inGameView.onBuyingBooster += OnBuyingBooster;
    }
    private void SetupPresenter()
    {
        presenter = null;
        presenter = new GamePresenter(inGameModel, inGameView);
    }
    #endregion

    #region Level setup
    private void SetupLevel()
    {
        isSetupDone = false;
        isLost = false;
        isWon = false;
        StopCountTime();
        StopCountCombo();
        StartCoroutine(IESetupLevel());
    }

    private IEnumerator IESetupLevel()
    {
        yield return null;
        SetupFruits();
        SetupTrays();
        if (levelModel.hasIceFruit)
        {
            Invoke(nameof(SetupIceFruit), 1f);
        }
        yield return new WaitForSeconds(3f);
        smokeControl = new(trays, smokeFX);
        isSetupDone = true;
        UserController.Instance.SetControl(true);
    }
    #endregion
    
    #region Fruit setup
    private void SetupFruits()
    {
        hiddenList = GenerateFruit(levelModel.fruitData, levelModel.numberOfCollectibleSet);
    }
    private List<FruitBase> GenerateFruit(FruitDataSO[] inputData, int totalSets)
    {
        int totalInstances = totalSets * 3;
        List<FruitBase> result = new();
        //Each sprite has almost same amount of instances
        int[] setsPerSprite = new int[inputData.Length];
        int setPerSprite = Mathf.FloorToInt((float)totalSets / inputData.Length);
        for (int i = 0; i < inputData.Length; i++)
        {
            setsPerSprite[i] = setPerSprite;
        }
        int remainSets = totalSets - inputData.Length * setPerSprite;
        //Random for the remaining set
        for (int i = 0; i < remainSets; i++)
        {
            int index = Random.Range(0, inputData.Length);
            setsPerSprite[index]++;
        }
        //Build spriteList
        for (int i = 0; i < inputData.Length; i++)
        {
            int count = setsPerSprite[i] * 3;
            for (int t = 0; t < count; t++)
            {
                result.Add(SpawnFruit(inputData[i]));
            }
        }
        //check if all instance has sprite
        if (result.Count != totalInstances)
        {
            Debug.LogError($"Incorrect number of instance: {result.Count} != {totalInstances}");
            return null;
        }
        //Shuffle sprite order
        Utilities.ShuffleList(result);
        return result;
    }
    private FruitBase SpawnFruit(FruitDataSO data)
    {
        var result = GenericPool.Spawn<FruitBase>(EPool.Fruit);
        result.OnInit(data);
        return result;
    }
    #endregion
    
    #region Tray setup
    private void SetupTrays()
    {
        trays = new TrayBase[levelModel.trayData.Length];
        trayPosition = levelModel.trayPosition.ToList();
        SetupDisplayedFruits();
        SetupHiddenFruits();
    }

    private void SetupDisplayedFruits()
    {
        displayList.Clear();
        for (int i = 0; i < trays.Length; i++)
        {
            //register tray event
            TrayBase tray = GenericPool.Spawn<TrayBase>(EPool.Tray);
            tray.onEmptiedTray += OnEmptiedTray;
            tray.onSorted += OnSorted;
            //random tray position
            int posIndex = Utilities.RandomInt(0, trayPosition.Count);
            List<FruitBase> displayedList = GetDisplayedFruits(levelModel.trayData[i]);
            tray.OnInit(levelModel.trayData[i], trayPosition[posIndex],displayedList, levelModel.waitingFruitSpawnRate, levelModel.traySprite, levelModel.waitingPairRate);
            trays[i] = tray;
            SetCoverTray(tray, levelModel.trayData[i].trayType);
            trayPosition.RemoveAt(posIndex);
        }
    }

    private void SetupHiddenFruits()
    {
        int hiddenCount = Mathf.CeilToInt((float)hiddenList.Count/hasFruitCount);
        int coverCount = Mathf.FloorToInt((float)levelModel.coverData.totalCoverFruit/hasFruitCount);
        List<FruitBase> hiddenTemp = new List<FruitBase>(hiddenList);
        List<FruitBase> extracted = new();
        for (int i = 0;i < trays.Length; i++)
        {
            if (!trays[i].hasFruit) continue;
            extracted.Clear();
            if (!trays[i].collectible && levelModel.trayData[i].isPair)
            {
                FruitBase tempFr = trays[i].GetCollectible();
                extracted = Utilities.ExtractListWithCond(hiddenTemp, hiddenCount, a => a.data.type == tempFr.data.type);
            }
            else
            {
                extracted = Utilities.ExtractList(hiddenTemp, hiddenCount);
            }

            if (levelModel.hasCoveredFruit)
            {
                SetCoverFruit(extracted, coverCount);
            }
            trays[i].SetHiddenList(extracted);
        }
    }
    private List<FruitBase> GetDisplayedFruits(TrayDataSO trayData)
    {
        List<FruitBase> result = new ();
        if (!trayData.hasFruit) return result;
        hasFruitCount++;
        int displayCount = trayData.numberOfDisplayedFruit;
        
        if (trayData.isPair)
        {
            FruitBase f;
            result = Utilities.ExtractListWithPair(hiddenList, displayCount, (a,b) => a.data.type == b.data.type, out f);
            collectibleOnStart.Add(f.data);
            if(trayData.isCollectibleOnStart) collectibleSetNeeded.Add(f.data.type);
        }
        else if (collectibleSetNeeded.Count > 0)
        {
            EFruit temp = Utilities.ExtractInstance(collectibleSetNeeded, 0);
            result = Utilities.ExtractListWithCond(hiddenList, displayCount, a => a.data.type == temp);
        }
        else
        {
            result = Utilities.ExtractList(hiddenList, displayCount);
        }
        displayList.AddRange(result);
        return result;
    }
    private List<FruitBase> GetDisplayedFruits(TrayDataSO trayData, int displayCount)
    {
        List<FruitBase> result = new ();
        if (displayCount <= 0) return result;
        
        if (trayData.isPair)
        {
            FruitBase f;
            result = Utilities.ExtractListWithPair(hiddenList, displayCount, (a,b) => a.data.type == b.data.type, out f);
            collectibleOnStart.Add(f.data);
            if(trayData.isCollectibleOnStart) collectibleSetNeeded.Add(f.data.type);
        }
        else if (collectibleSetNeeded.Count > 0)
        {
            EFruit temp = Utilities.ExtractInstance(collectibleSetNeeded, 0);
            result = Utilities.ExtractListWithCond(hiddenList, displayCount, a => a.data.type == temp);
        }
        else
        {
            result = Utilities.ExtractList(hiddenList, displayCount);
        }
        displayList.AddRange(result);
        return result;
    }
    
    
    #endregion
    
    #region cover tray
    private void SetCoverTray(TrayBase tray, ETray type)
    {
        if (tray.IsUncovered) return;
        switch (type)
        {
            case ETray.HasAd:
                tray.SetCoverTray();
                break;
            case ETray.IsCovered:
            {
                coverIndex++;
                Sprite fruitSr;
                if (tray.RandomCoverCond)
                {
                    int rand = Utilities.RandomInt(0, hiddenList.Count);
                    fruitSr = hiddenList[rand].data.fruitSr;
                }
                else
                {
                    fruitSr = collectibleOnStart[coverIndex].fruitSr;
                }
            
                tray.SetCoverTray(fruitSr, collectibleOnStart[coverIndex].type);
                break;
            }
        }
    }
    #endregion

    #region cover fruit
    private void SetCoverFruit(List<FruitBase> fruits, int count)
    {
        bool temp = true;
        int intervalMax = Mathf.FloorToInt((float)fruits.Count / count);
        int interval = intervalMax > 2 ? Utilities.RandomInt(2, intervalMax) : intervalMax;
        int usedInterval = interval;
        for (int i = 0; i < fruits.Count; i += usedInterval)
        {
            fruits[i].CoverFruit();
            count--;
            if (!temp)
            {
                temp = true;
            }
            else
            {
                int t = Utilities.RandomInt(1, 101);
                if (t < levelModel.coverData.coverPairRate)
                {
                    temp = false;
                }
            }
            usedInterval = temp ? interval  : 1;
        }

        if (count > 0)
        {
            Debug.Log("KO cover dc toan bo");
        }
    }

    #endregion
    
    #region ice fruit
    private void SetupIceFruit()
    {
        iceControl = new IceControl();
        SetupDisplayIceFruit();
        SetupHiddenIceFruit();
    }

    private void SetupDisplayIceFruit()
    {
        int temp = -1;
        int counter = 0;
        for (int i = 0; i < 1000; i++)
        {
            temp = Utilities.RandomInt(0, displayList.Count);
            if (!displayList[temp].isCovered && !displayList[temp].isIced && !displayList[temp].IsInactive)
            {
                counter++;
                displayList[temp].OnIce();
                iceControl.AddIceFruit(displayList[temp], true);
            }

            if (counter == levelModel.iceData.iceDisplayOnStart)
                break;
        }
    }

    private void SetupHiddenIceFruit()
    {
        int iceFruit = Mathf.FloorToInt((float)levelModel.iceData.iceHidden/hasFruitCount);
        for (int i = 0; i < trays.Length; i++)
        {
            if (!trays[i].hasFruit) break;
            
            trays[i].SetIceFruit(iceFruit, levelModel.iceData.icePairRate, iceControl.AddIceFruit);
        }
    }
    #endregion
    
    #region coroutine functions
    
    private IEnumerator IECountDownTime()
    {
        while (inGameModel.countDownTime.Value > 0)
        {
            yield return new WaitForSeconds(1);
            inGameModel.countDownTime.Value--;
        }

        OnLose(ELose.TimeOut);
    }

    public void StartCounting()
    {
        countTimeRoutine = StartCoroutine(IECountDownTime());
    }

    private IEnumerator IECountDownComboTime()
    {
        while (inGameModel.comboTime.Value > 0)
        {
            yield return null; 
            inGameModel.comboTime.Value -= Time.deltaTime;
        }
        inGameModel.comboCount.Value = 0;
        hasCombo = false;
    }

    
    private void StopCountTime()
    {
        if (countTimeRoutine != null)
        {
            StopCoroutine(countTimeRoutine);
            countTimeRoutine = null;
        }
    }

    private void StopCountCombo()
    {
        if (countComboRoutine != null)
        {
            StopCoroutine(countComboRoutine);
            countComboRoutine = null;
        }
    }
    
    #endregion
    
    #region booster function

    private Action finishUsingBooster;

    private void OnBuyingBooster(EBooster booster)
    {
        inGameModel.boosterCount[booster].Value++;
        GameManager.Instance.SaveGameData();
    }
    
    private void OnUsingBooster(EBooster booster, Action FinishUsingBooster)
    {
        currentOrder?.SetActiveBtn(false);
        finishUsingBooster = FinishUsingBooster;
        switch (booster)
        {
            case EBooster.Storage:
                StorageBooster();
                break;
            case EBooster.Shuffle:
                ShuffleBooster();
                break;
            case EBooster.Target:
                TargetBooster();
                break;
            case EBooster.Ice:
                IceBooster();
                break;
        }
    }

    private void StorageBooster()
    {
        int temp = -1;
        EFruit chosenFruit = EFruit.None;
        List<FruitBase> sortedFruits = new ();
        //Get display fruit
        while (true)
        {
            temp = Utilities.RandomInt(0, displayList.Count);
            if (!displayList[temp].isIced)
            {
                chosenFruit = displayList[temp].data.type;
                sortedFruits.Add(displayList[temp]);
                break;
            }
        }
        if (sortedFruits.Count == 0) return;
        //Get hidden fruit
        foreach (FruitBase fruit in hiddenList)
        {
            if (fruit.data.type == chosenFruit)
            {
                sortedFruits.Add(fruit);
                fruit.OnRemovedFromWaitPlate();
                if(fruit.isIced) fruit.RemoveIce();
            }
            if (sortedFruits.Count >= 3) break;
        }
        
        
        //if hidden fruit dont have, find in display
        if (sortedFruits.Count < 3)
        {
            foreach (var fruit in displayList)
            {
                if (!fruit.Equals(sortedFruits[0]) && fruit.data.type == chosenFruit)
                {
                    sortedFruits.Add(fruit);
                    if(fruit.isIced) fruit.RemoveIce();
                }
                if (sortedFruits.Count >= 3) break;
            }
        }
        if (sortedFruits.Count < 3) return;
        
        inGameModel.boosterCount[EBooster.Storage].Value--;
        
        UserController.Instance.BlockControl(2f);
        
        foreach (FruitBase fruit in sortedFruits)
        {
            fruit.DeactivateFruit();
            if(hiddenList.Contains(fruit)) hiddenList.Remove(fruit);
            if(fruit.isCovered) fruit.UncoverFruit();
        }
        
        //Sort
        bag.OnAction(sortedFruits, finishUsingBooster);
        DOVirtual.DelayedCall(2f, () =>
        {
            currentOrder?.SetActiveBtn(true);
            OnSorted(sortedFruits, ETray.None);
        });
    }

    private void ShuffleBooster()
    {
        currentOrder?.SetActiveBtn(false);
        inGameModel.boosterCount[EBooster.Shuffle].Value--;
        UserController.Instance.BlockControl(1f);//block user to prevent bug
        hasFruitCount = 0;//reset field
        coverIndex = -1;//reset field
        hiddenList.AddRange(displayList);
        foreach (FruitBase fruit in hiddenList)
        {
            fruit.OnShuffle();//remove event subcribers
        }
        Utilities.ShuffleList(hiddenList);
        GenericPool.Collect(EPool.WaitPlate);
        displayList.Clear();//reset list
        collectibleOnStart.Clear();//reset list
        collectibleSetNeeded.Clear();//reset list
        //display
        for (int i = 0; i < trays.Length; i++)
        {
            List<FruitBase> displayedList = GetDisplayedFruits(levelModel.trayData[i], trays[i].GetDisplayCount());
            trays[i].OnShuffle(displayedList);
            SetCoverTray(trays[i], levelModel.trayData[i].trayType);
        }
        //hidden
        List<FruitBase> hiddenTemp = new(hiddenList);
        List<FruitBase> extracted = new();
        int hiddenCount = -1;
        foreach (var tray in trays)
        {
            hiddenCount = tray.GetHiddenCount();
            if (hiddenCount <= 0) continue;
            extracted.Clear();
            extracted = Utilities.ExtractList(hiddenTemp, hiddenCount);
            tray.SetHiddenList(extracted);
        }
        iceControl?.OnShuffle(displayList, hiddenList);
        DOVirtual.DelayedCall(1f, () =>
        {
            finishUsingBooster.Invoke();
            currentOrder?.SetActiveBtn(true);
        });
    }
    

    private void TargetBooster()
    {
        Debug.Log("on using targetBooster");
        currentOrder?.SetActiveBtn(false);
        targetInstruction.DOFade(1f, 1f);
        inGameModel.boosterCount[EBooster.Target].Value--;
        UserController.Instance.OnUsingTargetBooster(0, TargetSort, FinishTargetBoosterAnim);
        blackFilter.DOFade(.6f, 1f);
        blackFilter.maskInteraction = SpriteMaskInteraction.None;
        foreach (FruitBase fruit in displayList)
        {
            if (fruit.isIced || fruit.IsInactive) continue;
            fruit.SetLayer(50);
            fruit.SetTargetLayer(50);
        }
    }

    private void TargetSort(FruitBase chosenFr)
    {
        List<FruitBase> sortedFruits = new ();
        EFruit chosenFruit = chosenFr.data.type;
        sortedFruits.Add(chosenFr);
        //Get hidden fruit
        foreach (FruitBase fruit in hiddenList)
        {
            if (fruit.data.type == chosenFruit)
            {
                sortedFruits.Add(fruit);
                fruit.OnRemovedFromWaitPlate();
                if(fruit.isIced) fruit.RemoveIce();
            }
            if (sortedFruits.Count >= 3) break;
        }
        //if hidden fruit don't have, find in display
        if (sortedFruits.Count < 3)
        {
            foreach (var fruit in displayList)
            {
                if (!fruit.Equals(sortedFruits[0]) && fruit.data.type == chosenFruit)
                {
                    sortedFruits.Add(fruit);
                    if(fruit.isIced) fruit.RemoveIce();
                }
                if (sortedFruits.Count >= 3) break;
            }
        }
        foreach (FruitBase fruit in sortedFruits)
        {
            fruit.DeactivateFruit();
            if(hiddenList.Contains(fruit)) hiddenList.Remove(fruit);
            if(fruit.isCovered) fruit.UncoverFruit();
        }
        
        //Sort
        box.OnAction(sortedFruits, finishUsingBooster);
        
        DOVirtual.DelayedCall(1f, () =>
        {
            UserController.Instance.SetControl(true);
            currentOrder?.SetActiveBtn(true);
            OnSorted(sortedFruits, ETray.None);
        });
    }
    private void IceBooster()
    {
        if (iceControl is not { HasDisplayedFruits: true })
        {
            Debug.Log("No ice");
            finishUsingBooster.Invoke();
            return;
        }
        Debug.Log("on using iceBooster");
        //PauseGame();
        inGameModel.boosterCount[EBooster.Ice].Value--;
        scissorInstruction.DOFade(1f, .5f);
        currentOrder?.SetActiveBtn(false);
        UserController.Instance.OnUsingIceBooster(.5f,IceBoosterAction, FinishIceBoosterAnim);
        blackFilter.maskInteraction = SpriteMaskInteraction.VisibleOutsideMask;
        List<FruitBase> temp = iceControl.GetIceList();
        blackFilter.DOFade(.6f, .5f).OnComplete(() =>
        {
            for (int i = 0; i < temp.Count; i++)
            {
                iceMasks[i].transform.position = temp[i].transform.position;
                iceMasks[i].transform.DOScaleY(.6f, 0.25f);
            }
        });
    }

    private void IceBoosterAction(FruitBase fruit)
    {
        Vector3 scissorPoint = fruit.transform.position + Vector3.down;
        scissor.OnAction(scissorPoint);
        fruit.BreakIce();
        Debug.Log("on break ice");
        DOVirtual.DelayedCall(1.5f, () =>
        {
            iceControl.OnScissor(fruit, trays);
            finishUsingBooster.Invoke();
            currentOrder?.SetActiveBtn(true);
        });
    }
    private void FinishIceBoosterAnim()
    {
        //ResumeGame();
        Debug.Log("on finish iceBooster");
        scissorInstruction.DOFade(0f, 1f);
        foreach (Transform tf in iceMasks)
        {
            tf.DOScaleY(0, 0.5f);
        }
        blackFilter.DOFade(0, 1f).SetDelay(0.5f);
    }

    private void FinishTargetBoosterAnim()
    {
        //ResumeGame();
        Debug.Log("on finish targetBooster");
        targetInstruction.DOFade(0f, 1f);
        blackFilter.DOFade(0f, 1f).OnComplete(() =>
        {
            foreach (FruitBase fruit in displayList)
            {
                if (fruit.isIced || fruit.IsInactive) continue;
                fruit.SetLayer(10);
                fruit.SetTargetLayer(-1000);
            }
        });
    }
    

    

    #endregion
    
    #region control function
    private void OnEmptiedTray(List<FruitBase> nextFruits)
    {
        foreach (FruitBase f in nextFruits)
        {
            if(f.isCovered) f.UncoverFruit();
            if (f.isIced) iceControl.AddIceFruit(f, true);
            if(hiddenList.Contains(f)) hiddenList.Remove(f);
            displayList.Add(f);
        }
    }
    private void OnSorted(List<FruitBase> input, ETray trayType)
    {
        SoundManager.Instance.PlayFX(ESound.OnSort);
        Vibration.VibrateAndroid(20);
        
        inGameModel.sortedSetCount.Value += 1;
        int comboTimeReduce = Mathf.Clamp(inGameModel.comboCount.Value * 1, 0, 10);
        inGameModel.comboCount.Value += 1;
        float comboTime = 15f - comboTimeReduce;
        inGameModel.maxComboTime.Value = comboTime;
        inGameModel.comboTime.Value = comboTime;
        foreach (FruitBase f in input)
        {
            if (displayList.Contains(f))
            {
                displayList.Remove(f);
            }
        }
        StopCountCombo();
        countComboRoutine = StartCoroutine(nameof(IECountDownComboTime));
        hasCombo = true;
        CheckCoverTray(input[0].data.type);
        CheckOrderSpawn();
        iceControl?.CheckIce(trays);
        if(currentOrder && currentOrder.CheckOrder(input[0].data.type, trayType))
        {
            hasOrder = true;
        }
        else
        {
            hasOrder = false;
        }
        if (inGameModel.sortedSetCount.Value == inGameModel.maxSetCount.Value)
        {
            OnWin();
        }
    }

    private void CheckCoverTray(EFruit type)
    {
        foreach (TrayBase tray in trays)
        {
            if (!tray.IsUncovered && type == tray.GetCorverCondition())
            {
                tray.UncoverTray();
            }
        }
    }
    private void CheckOrderSpawn()
    {
        if (IsOrderReady())
        {
            orderIndex++; 
            currentOrder = GenericPool.Spawn<OrderBase>(EPool.Order);
            currentOrder.OnInit(levelModel.orderData[orderIndex], GetFruitData);
            currentOrder.onTimeOut += OnLose;
        }
    }

    private bool IsOrderReady()
    {
        return (!currentOrder || currentOrder.isDone)
               && inGameModel.sortedSetCount.Value <= inGameModel.maxSetCount.Value - 6 
               && levelModel.hasOrder 
               && inGameModel.sortedSetCount.Value >= levelModel.orderSpawnRate[orderIndex + 1] * inGameModel.maxSetCount.Value / 10;
    }
    
        #region GetFruitData

    private Dictionary<FruitDataSO, bool> GetFruitData()
    {
        Dictionary<FruitDataSO, bool> result = new();
        List<FruitDataSO> temp = new();
        switch (levelModel.orderData[orderIndex].type)
        {
            case EOrder.Random:
                temp = GetRandom(levelModel.orderData[orderIndex].fruitCount, displayList, hiddenList);
                break;
            case EOrder.VisibleOnly:
                temp = GetVisible(levelModel.orderData[orderIndex].fruitCount, displayList);
                break;
            case EOrder.HiddenOnly:
                temp = GetHidden(levelModel.orderData[orderIndex].fruitCount, hiddenList);
                break;
            case EOrder.OneEach:
                temp = GetOneEach(displayList, hiddenList);
                break;
        }

        for (int i = 0; i < temp.Count; i++)
        {
            if (levelModel.orderData[orderIndex].hasChocolate && i < levelModel.orderData[orderIndex].chocolateCount)
            {
                result[temp[i]] = true;
            }
            else
            {
                result[temp[i]] = false;
            }
        }

        return result;
    }

    private List<FruitDataSO> GetRandom(int count, List<FruitBase> visibleList, List<FruitBase> hiddenList)
    {
        List<FruitDataSO> result = new();
        List<FruitBase> temp = new();
        foreach (FruitBase fruit in visibleList)
            temp.Add(fruit);
        foreach (FruitBase fruit in hiddenList)
            temp.Add(fruit);
        int random;
        while (result.Count < count)
        {
            random = Utilities.RandomInt(0, temp.Count);
            if (!result.Contains(temp[random].data))
            {
                result.Add(temp[random].data);
            }
        }

        return result;
    }

    private List<FruitDataSO> GetVisible(int count, List<FruitBase> visibleList)
    {
        List<FruitDataSO> result = new();
        int random;
        while (result.Count < count)
        {
            random = Utilities.RandomInt(0, visibleList.Count);
            if (!result.Contains(visibleList[random].data))
            {
                result.Add(visibleList[random].data);
            }
        }

        return result;
    }

    private List<FruitDataSO> GetHidden(int count, List<FruitBase> hiddenList)
    {
        List<FruitDataSO> result = new();
        int random;
        while (result.Count < count)
        {
            random = Utilities.RandomInt(0, hiddenList.Count);
            if (!result.Contains(hiddenList[random].data))
            {
                result.Add(hiddenList[random].data);
            }
        }

        return result;
    }

    private List<FruitDataSO> GetOneEach(List<FruitBase> visibleList, List<FruitBase> hiddenList)
    {
        List<FruitDataSO> result = new();
        int random = Utilities.RandomInt(0, visibleList.Count);
        result.Add(visibleList[random].data);
        while (result.Count < 2)
        {
            random = Utilities.RandomInt(0, hiddenList.Count);
            if (!result.Contains(hiddenList[random].data))
            {
                result.Add(hiddenList[random].data);
            }
        }

        return result;
    }

    #endregion
    
    
    public void OnLose(ELose loseType)
    {
        if (isWon) return;
        PauseGame();
        isLost = true;
        switch (loseType)
        {
            case ELose.MissOrder:
                missOrder = true;
                UIManager.Instance.OpenUI<UIMissOrder>().SkipOrderAction += SkipOrder;
                break;
            case ELose.TimeOut:
                UIManager.Instance.OpenUI<UITimeOut>().ExtendTimeAction += ExtendTime;
                break;
        }
        SoundManager.Instance.PlayFX(ESound.LoseSound);
    }

    public void OnWin()
    {
        if (isLost) return;
        if (currentOrder && !currentOrder.isDone)
        {
            OnLose(ELose.MissOrder);
            return;
        }
        PauseGame();
        isWon = true;
        GameConfig.Data.currentLevel++;
        DOVirtual.DelayedCall(1f, () =>
        {
            UIManager.Instance.OpenUI<UIVictory>();
            SoundManager.Instance.PlayFX(ESound.WinSound);
        });
    }
    
    #endregion
    
    #region Reset and Revive
    public void ClearLevel()
    {
        isSetupDone = false;
        GenericPool.ReleaseAll();
        UIManager.Instance.CloseAllUI();
        
        hasFruitCount = 0;//reset field
        trays = null;//reset trayArray
        hiddenList.Clear();//reset list
        displayList.Clear();//reset list
        collectibleOnStart.Clear();//reset list
        collectibleSetNeeded.Clear();//reset list

        blackFilter.DOFade(0, 0.1f);
        targetInstruction.DOFade(0, 0.1f);
        scissorInstruction.DOFade(0, 0.1f);
        hasCombo = false;
        currentOrder = null;
        coverIndex = -1;
        orderIndex = -1;
        iceControl = null;

        StopCountTime();
        StopCountCombo();
        StopAllCoroutines();
        
        presenter.OnFinishLevel();
        //Destroy(inGameView.gameObject);
        inGameModel = null;
    }

    private void SkipOrder()
    {
        if (currentOrder != null && !currentOrder.isDone)
        {
            currentOrder.SkipOrder();
            ResumeGame();
            isLost = false;
        }
        if (inGameModel.sortedSetCount.Value == inGameModel.maxSetCount.Value)
        {
            OnWin();
        }
    }

    private void ExtendTime()
    {
        inGameModel.countDownTime.Value = 45;
        ResumeGame();
        isLost = false;
    }
   
    #endregion
    
}

public enum EBooster
{
    Storage,
    Shuffle,
    Target,
    Ice,
    None,
}

public enum ELose
{
    MissOrder,
    TimeOut
}
