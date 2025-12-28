using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class UISkipOrder : UIBase
{
    [SerializeField] private CustomButton closeBtn, watchAdBtn, useCoinBtn, moreCoinBtn;
    [SerializeField] private RectTransform rect;
    [SerializeField] private Image[] images;
    [SerializeField] private TextMeshProUGUI coinTxt, heartTxt;
    private PopupAnimation anim;
   
    public event Action onSkipOrder;
    
   
    public override void Setup()
    {
        base.Setup();
        anim = new PopupAnimation(rect, images);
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
        onSkipOrder = null;
        base.Close();
    }

    private void CloseBtn()
    {
        GameManager.Instance.ResumeGame();
        Close();
    }
    private void WatchAd()
    {
        GameManager.Instance.ResumeGame();
        StartCoroutine(anim.IEHide(() =>
        {
            onSkipOrder?.Invoke();
            Close();
        }));
    }

    private void UseCoin()
    {
        if (GameConfig.Data.coin < 450)
        {
            MoreCoin();
            return;
        }
        GameManager.Instance.ResumeGame();
        GameConfig.Data.coin -= 450;
        StartCoroutine(anim.IEHide(() =>
        {
            onSkipOrder?.Invoke();
            Close();
        }));
    }
    private void MoreCoin()
    {
        UIManager.Instance.OpenUI<UIShop>();
    }
}
