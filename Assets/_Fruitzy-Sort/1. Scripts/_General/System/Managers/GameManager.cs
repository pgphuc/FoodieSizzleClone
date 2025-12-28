using System;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private EGameState state;
    
    [SerializeField] private LevelControl levelControl;

    [SerializeField] private MainMenuScene menuScene;
    [SerializeField] private LoadingScene loadingScene;
    [SerializeField] private GameplayScene gameplayScene;
    
    #region Mainmenu MVVP
    private MainMenuPresenter menuPresenter;
    private MainMenuModel menuModel;
    #endregion

    private HeartControl heartControl;
    private Coroutine heartRoutine;

    private LevelModelSO levelData;
    public bool SetupDone => levelControl.IsSetupDone;
    public bool IsCounting => levelControl.IsCounting;
    public bool ForShipper => levelControl.HasOrder;

    
    
    protected override void Awake()
    {
        base.Awake();
        CloseAllScene();
        Application.targetFrameRate = 60;
    }
    
    private void Start()
    {
        LoadConfigData();
        ChangeState(EGameState.MainMenu);
        
    }
    public void ChangeState(EGameState _state)
    {
        state = _state;
        switch (state)
        {
            case EGameState.MainMenu:
                LoadLevelData();
                menuScene.OnInit();
                OnInit_Phase1();
                break;
            case EGameState.Loading:
                StopHeartRoutine();
                loadingScene.OnInit();
                loadingScene.onLoadDone += () =>
                {
                    ChangeState(EGameState.Gameplay);
                };
                DOVirtual.DelayedCall(0.1f, () =>
                {
                    levelControl.OnInit(levelData);
                });
                break;
            case EGameState.Gameplay:
                gameplayScene.OnInit();
                // OnStartGame();
                break;
        }
    }

    public bool IsState(EGameState _state)
    {
        return state == _state;
    }
    private void OnInit_Phase1()
    {
        menuScene.onStartGameEvent += OnStartGame;
        menuModel = new MainMenuModel();
        menuPresenter = null;
        menuPresenter = new (menuModel, menuScene);
        Vibration.Init(GameConfig.Data.vibrationOn);
        SoundManager.Instance.SetSound(GameConfig.Data.soundOn);
        SetupHeart(menuModel);
    }

    private void LoadConfigData()
    {
        GameConfig.Data = SaveLoadFile<DataConfig>.Load("ConfigData", "PlayerData") ?? new  DataConfig();
    }

    private void LoadLevelData()
    {
        if (levelData == null || levelData.id != GameConfig.Data.currentLevel)
        {
            levelData = Resources.Load<LevelModelSO>("LevelModels/Level_" + GameConfig.Data.currentLevel);
        }
        if (levelData == null)
        {
            levelData = Resources.Load<LevelModelSO>("LevelModels/Level_1");
            GameConfig.Data.currentLevel = 1;
        }
        
        GameConfig.Data.levelDifficulty = levelData.levelDifficulty;
    }
    private void OnStartGame()
    {
        if (heartControl.HasHeart())
        {
            ChangeState(EGameState.Loading);
            menuPresenter.OnFinish();
            menuScene.Close();
        }
        else
        {
            UIManager.Instance.OpenUI<UIBuyHeart>();
        }
    }
    
    private void SetupHeart(MainMenuModel menuModel)
    {
        heartControl = null;
        heartControl = new(menuModel);
        heartControl.OnLogIn();
        StartHeartRoutine();
    }

    private void StartHeartRoutine()
    {
        int temp = heartControl.GetRemainSeconds();
        if (temp > 0)
        {
            heartRoutine = StartCoroutine(heartControl.RecoveryHeart(temp, StartHeartRoutine));
        }
    }
    private void StopHeartRoutine()
    {
        if (heartRoutine != null)
        {
            StopCoroutine(heartRoutine);
            heartRoutine = null;
        }
    }

    public void RestoreAllHeart()
    {
        heartControl.RestoreAllHeart();
    }

    public void RestoreOneHeart()
    {
        heartControl.RestoreOneHeart();
    }
    public void StartCounting()
    {
        levelControl.StartCounting();
    }

    public void PauseGame()
    {
        levelControl.PauseGame();
    }

    public void ResumeGame()
    {
        levelControl.ResumeGame();
        
    }

    public void ReturnHome(bool isWon = false, bool doubleCoin = false)
    {
        if(!isWon) heartControl.UseHeart();
        else
        {
            if (doubleCoin)
            {
                menuModel.coinCount.Value += 80;
                GameConfig.Data.coin += 80;
            }
            else
            {
                menuModel.coinCount.Value += 40;
                GameConfig.Data.coin += 40;
            }
        }
        CloseAllScene();
        levelControl.ClearLevel();
        ChangeState(EGameState.MainMenu);
    }

    public void Replay()
    {
        if (heartControl.HasHeart())
        {
            heartControl.UseHeart();
            CloseAllScene();
            levelControl.ClearLevel();
            ChangeState(EGameState.Loading);
        }
        else
        {
            UIManager.Instance.OpenUI<UIBuyHeart>();
        }
    }

    
    public void WinGame()
    {
        levelControl.OnWin();
    }

    public void LoseGame()
    {
        levelControl.OnLose(ELose.MissOrder);
    }
    
    

    public void SaveGameData()
    {
        SaveLoadFile<DataConfig>.Save(GameConfig.Data, "ConfigData", "PlayerData");
    }
    private void OnApplicationQuit()
    {
        SaveGameData();
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            SaveGameData();
        }
        else
        {
        }
    }

    private void CloseAllScene()
    {
        menuScene.Close();
        loadingScene.Close();
        gameplayScene.Close();
    }
}

public enum EGameState
{
    None,
    MainMenu,
    Loading,
    Gameplay,
}
