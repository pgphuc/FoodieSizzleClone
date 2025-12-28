using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIBuyBooster : UIBase
{
    [SerializeField] private CustomButton closeBtn, watchAdBtn, useCoinBtn, moreCoinBtn;
    [SerializeField] private RectTransform rect;
    [SerializeField] private GameObject storageGO, shuffleGO, targetGO, scissorsGO;
    [SerializeField] private Image[] images;
    [SerializeField] private TextMeshProUGUI coinTxt, heartTxt;
    private PopupAnimation anim;
  
    
    
    private EBooster showBooster;
    public event Action<EBooster> onBuyingBooster;
    
    public void OnInit(EBooster booster, Action<EBooster> buyingBooster)
    {
        showBooster = booster;
        onBuyingBooster += buyingBooster;
        switch (booster)
        {
            case EBooster.Storage:
                storageGO.SetActive(true);
                break;
            case EBooster.Shuffle:
                shuffleGO.SetActive(true);
                break;
            case EBooster.Target:
                targetGO.SetActive(true);
                break;
            case EBooster.Ice:
                scissorsGO.SetActive(true);
                break;
        }
    }
    
    public override void Setup()
    {
        base.Setup();
        anim = new PopupAnimation(rect, images);
        storageGO.SetActive(false);
        shuffleGO.SetActive(false);
        targetGO.SetActive(false);
        scissorsGO.SetActive(false);
        showBooster = EBooster.None;
        
        closeBtn.Register(CloseBtn);
        watchAdBtn.Register(WatchAd);
        useCoinBtn.Register(UseCoin);
        moreCoinBtn.Register(MoreCoin);
        GameManager.Instance.PauseGame();
        
        coinTxt.text = GameConfig.Data.coin.ToString();
        heartTxt.text = GameConfig.Data.heart.ToString();
        
    }

    public override void Open()
    {
        base.Open();
        
        anim.Show(1.1f, 0.9f);
    }

    public override void Close()
    {
        closeBtn.Unregister(CloseBtn);
        watchAdBtn.Unregister(WatchAd);
        useCoinBtn.Unregister(UseCoin);
        moreCoinBtn.Unregister(MoreCoin);
        onBuyingBooster = null;
        StartCoroutine(anim.IEHide(() =>
        {
            base.Close();
        }));
    }

    private void CloseBtn()
    {
        GameManager.Instance.ResumeGame();
        Close();
    }
    private void WatchAd()
    {
        GameManager.Instance.ResumeGame();
        onBuyingBooster?.Invoke(showBooster);
        Close();
    }

    private void UseCoin()
    {
        if (GameConfig.Data.coin < 250)
        {
            MoreCoin();
            return;
        }
        GameManager.Instance.ResumeGame();
        GameConfig.Data.coin -= 250;
        onBuyingBooster?.Invoke(showBooster);
        Close();
    }
    private void MoreCoin()
    {
        UIManager.Instance.OpenUI<UIShop>();
    }
}
