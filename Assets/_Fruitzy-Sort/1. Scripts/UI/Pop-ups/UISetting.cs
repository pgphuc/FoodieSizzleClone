using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class UISetting : UIBase
{
    private PopupAnimation anim;
    
    [SerializeField] private CustomButton privacyBtn, restoreBtn, homeBtn, replayBtn, closeBtn, outsideBtn, moreCoinBtn;
    [SerializeField] private UISlider musicSlider, soundSlider, vibrationSlider;
    [SerializeField] private RectTransform rect;
    [SerializeField] private Image[] images;
    [SerializeField] private GameObject topPanel;
    [SerializeField] private TextMeshProUGUI coinTxt, heartTxt;
    
    public override void Setup()
    {
        base.Setup();
        anim = new PopupAnimation(rect, images);
        
        homeBtn.gameObject.SetActive(false);
        replayBtn.gameObject.SetActive(false);
        privacyBtn.gameObject.SetActive(false);
        restoreBtn.gameObject.SetActive(false);
        
        GameManager.Instance.PauseGame();
        musicSlider.Register(UpdateMusicSlider);
        soundSlider.Register(UpdateSoundSlider);
        vibrationSlider.Register(UpdateVibrationSlider);
        closeBtn.Register(CloseButton);
        outsideBtn.Register(CloseButton);
        moreCoinBtn.Register(MoreCoin);
        
        if (GameManager.Instance.IsState(EGameState.Gameplay))
        {
            homeBtn.gameObject.SetActive(true);
            replayBtn.gameObject.SetActive(true);
            homeBtn.Register(ReturnHome);
            replayBtn.Register(Replay);
            topPanel.SetActive(true);
        }
        else if(GameManager.Instance.IsState(EGameState.MainMenu))
        {
             privacyBtn.gameObject.SetActive(true);
             restoreBtn.gameObject.SetActive(true);
             privacyBtn.Register(Privacy);
             restoreBtn.Register(Restore);
             topPanel.SetActive(false);
        }
        
        coinTxt.text = GameConfig.Data.coin.ToString();
        heartTxt.text = GameConfig.Data.heart.ToString();
    }

    public override void Open()
    {
        base.Open();
        musicSlider.SetState(GameConfig.Data.musicOn);
        soundSlider.SetState(GameConfig.Data.soundOn);
        vibrationSlider.SetState(GameConfig.Data.vibrationOn);

        anim.Show(1.1f, 0.9f);
        

    }
    
    public override void Close()
    {
        base.Close();
        closeBtn.Unregister(CloseButton);
        musicSlider.Unregister(UpdateMusicSlider);
        soundSlider.Unregister(UpdateSoundSlider);
        vibrationSlider.Unregister(UpdateVibrationSlider);
        
        
        homeBtn.Unregister(ReturnHome);
        replayBtn.Unregister(Replay);
        privacyBtn.Unregister(Privacy);
        restoreBtn.Unregister(Restore);
        moreCoinBtn.Unregister(MoreCoin);
        
    }
    private void UpdateMusicSlider(bool isOn)
    {
        GameConfig.Data.musicOn = isOn;
        //TODO: call soundManager
    }
    private void UpdateSoundSlider(bool isOn)
    {
        GameConfig.Data.soundOn = isOn;
        SoundManager.Instance.SetSound(isOn);
        //TODO: call soundManager
    }
    private void UpdateVibrationSlider(bool isOn)
    {
        GameConfig.Data.vibrationOn = isOn;
        Vibration.SetVibration(isOn);
    }

    private void CloseButton()
    {
        StartCoroutine(anim.IEHide(() =>
        {
            if(GameManager.Instance.SetupDone) GameManager.Instance.ResumeGame();
            Close();
        }));
    }
    private void ReturnHome()
    {
        UIManager.Instance.OpenUI<UILeaveGame>();
        Close();
    }
    private void Replay()
    {
        UIManager.Instance.OpenUI<UIRetry>();
        Close();
    }
    private void Privacy()
    {
        
    }
    private void Restore()
    {
        
    }
    private void MoreCoin()
    {
        UIManager.Instance.OpenUI<UIShop>();
    }
}
