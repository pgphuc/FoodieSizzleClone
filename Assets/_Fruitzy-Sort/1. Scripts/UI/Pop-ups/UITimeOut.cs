using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UITimeOut : UIBase
{
    [SerializeField] private CustomButton payCoin, watchAds, closeBtn, moreCoinBtn;
    [SerializeField] private RectTransform rect;
    [SerializeField] private Image[] images;
    [SerializeField] private TextMeshProUGUI coinTxt, heartTxt;
    private PopupAnimation anim;
    public event Action ExtendTimeAction;
    
    public override void Setup()
    {
        base.Setup();
        anim = new PopupAnimation(rect, images);
        payCoin.Register(ExtendTime);
        watchAds.Register(WatchAd);
        closeBtn.Register(Lose);
        moreCoinBtn.Register(MoreCoin);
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
        payCoin.Unregister(ExtendTime);
        watchAds.Unregister(WatchAd);
        closeBtn.Unregister(Lose);
        moreCoinBtn.Unregister(MoreCoin);
        UIManager.Instance.OpenUI<UIDefeated>();
        base.Close();
    }

    private void ExtendTime()
    {
        if (GameConfig.Data.coin < 600)
        {
            MoreCoin();
            return;
        }
        GameConfig.Data.coin -= 600;
        StartCoroutine(anim.IEHide(() =>
        {
            Close();
            ExtendTimeAction?.Invoke();
        }));
    }

    private void WatchAd()
    {
        StartCoroutine(anim.IEHide(() =>
        {
            Close();
            ExtendTimeAction?.Invoke();
        }));
    }
    private void Lose()
    {
        StartCoroutine(anim.IEHide(Close));
    }
    private void MoreCoin()
    {
        UIManager.Instance.OpenUI<UIShop>();
    }
}
