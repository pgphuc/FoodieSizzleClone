using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameplayScene : SceneBase
{
    [SerializeField] private TextMeshProUGUI timeCountDown, pointCounter, storageCount, shuffleCount, targetCount, breakerCount, comboCount, levelCount;
    [SerializeField] private CustomButton settingButton, winGame, loseGame;
    [SerializeField] private BoosterButton storageButton, shuffleButton, targetButton, scissorButton;
    [SerializeField] private Image comboBarFiller;
    [SerializeField] private RectTransform comboBarTf;
    private int total, sorted;
    private float maxComboTime;
    public event Action<EBooster, Action> onUsingBooster;
    public event Action<EBooster> onBuyingBooster;
    protected override void Setup()
    {
        base.Setup();
        comboBarFiller.fillAmount = 0;
        levelCount.text = "Level " + GameConfig.Data.currentLevel;
        SetUpBoosterButton();
        ShowBoosterButton();
        winGame.Register(WinBtn);
        loseGame.Register(LoseBtn);
        settingButton.Register(SettingBtn);
    }

    protected override void Open()
    {
        base.Open();
    }
    
    public override void Close()
    {
        storageButton.onUsingBoosterEvent -= ForwardUsingBoosterEvent;
        shuffleButton.onUsingBoosterEvent -= ForwardUsingBoosterEvent;
        targetButton.onUsingBoosterEvent -= ForwardUsingBoosterEvent;
        scissorButton.onUsingBoosterEvent -= ForwardUsingBoosterEvent;
        onUsingBooster = null;
        onBuyingBooster = null;
        winGame.Unregister(WinBtn);
        loseGame.Unregister(LoseBtn);
        settingButton.Unregister(SettingBtn);
        base.Close();
    }

    private void SettingBtn()
    {
        UIManager.Instance.OpenUI<UISetting>();
    }

    private void WinBtn()
    {
        GameManager.Instance.WinGame();
    }

    private void LoseBtn()
    {
        GameManager.Instance.LoseGame();
    }
    

    private void SetUpBoosterButton()
    {
        storageButton.onUsingBoosterEvent += ForwardUsingBoosterEvent;
        shuffleButton.onUsingBoosterEvent += ForwardUsingBoosterEvent;
        targetButton.onUsingBoosterEvent += ForwardUsingBoosterEvent;
        scissorButton.onUsingBoosterEvent += ForwardUsingBoosterEvent;
    }
    private void ShowBoosterButton()
    {
        // int levelIndex = GameConfig.Data.currentLevel;
        // switch (levelIndex)
        // {
        //     case >= 20:
        //         storageButton.SetLock(false);
        //         shuffleButton.SetLock(false);
        //         targetButton.SetLock(false);
        //         scissorButton.SetLock(false);
        //         break;
        //     case >= 8:
        //         storageButton.SetLock(false);
        //         shuffleButton.SetLock(false);
        //         targetButton.SetLock(false);
        //         scissorButton.SetLock(true);
        //         break;
        //     case >= 6:
        //         storageButton.SetLock(false);
        //         shuffleButton.SetLock(false);
        //         targetButton.SetLock(true);
        //         scissorButton.SetLock(true);
        //         break;
        //     default:
        //         storageButton.SetLock(false);
        //         shuffleButton.SetLock(true);
        //         targetButton.SetLock(true);
        //         scissorButton.SetLock(true);
        //         break;
        // }
    }
    

    public void UpdateTime(int seconds)
    {
        timeCountDown.text = Utilities.SecondToMinute(seconds);
    }
    
    
    public void UpdateComboCount(int count)
    {
        if (count > 0)
        {
            comboCount.text = "x" + count.ToString();
            comboBarTf.DOScale(1.2f, 0.2f);
            comboBarTf.DOScale(1, 0.2f).SetDelay(0.2f);

        }
        else
        {
            comboCount.text = "";
        }
        
    }

    public void UpdateComboTime(float time)
    {
        comboBarFiller.fillAmount = time / maxComboTime;
    }

    public void UpdateMaxComboTime(float time)
    {
        maxComboTime = time;
    }
    

    public void UpdateBoosterCount(EBooster booster, int count)
    {
        string txt = count > 99 ? "99+" : count.ToString();
        int scaleRate = 1;
        switch (count)
        {
            case > 99:
                txt = "99+";
                break;
            case > 0:
                txt = count.ToString();
                break;
            default:
                txt = "+";
                scaleRate = 2;
                break;
        }
        switch (booster)
        {
            case EBooster.Storage:
                storageCount.text = txt;
                GameConfig.Data.storageCount = count;
                storageCount.rectTransform.localScale = Vector3.one * scaleRate;
                break;
            case EBooster.Shuffle:
                shuffleCount.text = txt;
                GameConfig.Data.shuffleCount = count;
                shuffleCount.rectTransform.localScale = Vector3.one * scaleRate;
                break;
            case EBooster.Target:
                targetCount.text = txt;
                GameConfig.Data.targetCount = count;
                targetCount.rectTransform.localScale = Vector3.one * scaleRate;
                break;
            case EBooster.Ice:
                breakerCount.text = txt;
                GameConfig.Data.breakerCount = count;
                breakerCount.rectTransform.localScale = Vector3.one * scaleRate;
                break;
        }
    }

    public void UpdateMaxSetCount(int count)
    {
        total = count;
        UpdatePointCounter();
    }

    public void UpdateSortedSetCount(int count)
    {
        sorted = count;
        UpdatePointCounter();
    }

    private void UpdatePointCounter()
    {
        pointCounter.text = sorted.ToString("00") + "/" +  total.ToString("00");
    }

    private void ForwardUsingBoosterEvent(EBooster booster)
    {
        switch (booster)
        {
            case EBooster.Storage:
                if (GameConfig.Data.storageCount <= 0)
                {
                    UIManager.Instance.OpenUI<UIBuyBooster>().OnInit(EBooster.Storage,OnBuyingBooster);
                    return;
                }
                break;
            case EBooster.Shuffle:
                if (GameConfig.Data.shuffleCount <= 0)
                {
                    UIManager.Instance.OpenUI<UIBuyBooster>().OnInit(EBooster.Shuffle, OnBuyingBooster);
                    return;
                }
                break;
            case EBooster.Target:
                if (GameConfig.Data.targetCount <= 0)
                {
                    UIManager.Instance.OpenUI<UIBuyBooster>().OnInit(EBooster.Target, OnBuyingBooster);
                    return;
                }
                break;
            case EBooster.Ice:
                if (GameConfig.Data.breakerCount <= 0)
                {
                    UIManager.Instance.OpenUI<UIBuyBooster>().OnInit(EBooster.Ice, OnBuyingBooster);
                    return;
                }
                break;
        }
        
        storageButton.SetState(true);
        shuffleButton.SetState(true);
        targetButton.SetState(true);
        scissorButton.SetState(true);
        Debug.Log("invoke event");
        onUsingBooster?.Invoke(booster, FinishBooster);
    }

    private void FinishBooster()
    {
        storageButton.SetState(false);
        shuffleButton.SetState(false);
        targetButton.SetState(false);
        scissorButton.SetState(false);
    }

    private void OnBuyingBooster(EBooster booster)
    {
        onBuyingBooster?.Invoke(booster);
    }
}
