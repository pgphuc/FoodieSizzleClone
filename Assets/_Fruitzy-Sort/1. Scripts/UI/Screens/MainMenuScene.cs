using System;
using TMPro;
using UnityEngine;

public class MainMenuScene : SceneBase
{
    [SerializeField] private CustomButton settingButton, moreCoin, moreHeart;
    [SerializeField] private PlayButton playButton;
    [SerializeField] private MenuButton shopBtn, homeBtn, lockBtn;
    [SerializeField] private GameObject homeScreen, shopScreen, lockScreen;
    [SerializeField] private RectTransform shopContent;
    [SerializeField] private TextMeshProUGUI heartText, coinText, heartTimeText;
    private MenuButton currentBtn;
    public event Action onStartGameEvent;
    protected override void Setup()
    {
        base.Setup();
        playButton.Register(StartGame);
        settingButton.Register(OpenSetting);
        moreCoin.Register(ShopButton);
        moreHeart.Register(BuyHeartButton);
        shopBtn.Register(ShopButton);
        homeBtn.Register(HomeButton);
        lockBtn.Register(LockButton);
    }
    
    protected override void Open()
    {
        base.Open();
        TurnOffCurrentScreen();
        playButton.OnInit();
        currentBtn = homeBtn;
        currentBtn.SetAnim(true);
        homeScreen.SetActive(true);
    }
    
    public override void Close()
    {
        playButton.Unregister(StartGame);
        settingButton.Unregister(OpenSetting);
        moreCoin.Unregister(ShopButton);
        moreHeart.Unregister(BuyHeartButton);
        shopBtn.Unregister(ShopButton);
        homeBtn.Unregister(HomeButton);
        lockBtn.Unregister(LockButton);
        onStartGameEvent = null;
        base.Close();
    }

    private void StartGame()
    {
        onStartGameEvent?.Invoke();
    }

    private void OpenSetting()
    {
        UIManager.Instance.OpenUI<UISetting>();
    }

    private void ShopButton()
    {
        TurnOffCurrentScreen();
        currentBtn.SetAnim(false);
        currentBtn = shopBtn;
        currentBtn.SetAnim(true);
        shopScreen.SetActive(true);
        shopContent.anchoredPosition += Vector2.down * 3000;
    }

    private void HomeButton()
    {
        TurnOffCurrentScreen();
        currentBtn.SetAnim(false);
        currentBtn = homeBtn;
        currentBtn.SetAnim(true);
        homeScreen.SetActive(true);
    }

    private void LockButton()
    {
        TurnOffCurrentScreen();
        currentBtn.SetAnim(false);
        currentBtn = lockBtn;
        currentBtn.SetAnim(true);
        lockScreen.SetActive(true);
    }

    private void TurnOffCurrentScreen()
    {
        homeScreen.SetActive(false);
        shopScreen.SetActive(false);
        lockScreen.SetActive(false);
    }

    private void BuyHeartButton()
    {
        UIManager.Instance.OpenUI<UIBuyHeart>();
    }
    public void UpdateHeart(int count)
    {
        moreHeart.gameObject.SetActive(count < 5);
        heartText.text = count.ToString();
        //GameConfig.Data.heart = count;
    }
    public void UpdateCoin(int count)
    {
        coinText.text = count.ToString();
        GameConfig.Data.coin = count;
    }
    public void UpdateHeartTime(int count)
    {
        if (GameConfig.Data.heart >= 5)
        {
            heartTimeText.text = "Full";
        }
        else
        {
            int minutes = count / 60;
            int seconds = count % 60;
            heartTimeText.text = minutes.ToString("00") + ":" + seconds.ToString("00");
        }
    }
}
