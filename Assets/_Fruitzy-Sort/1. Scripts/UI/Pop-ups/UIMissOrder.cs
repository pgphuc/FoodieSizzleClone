using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class UIMissOrder : UIBase
{
    [SerializeField] private CustomButton payCoin, watchAds, closeBtn, moreCoin;
    [SerializeField] private RectTransform rect;
    [SerializeField] private Image[] images;
    [SerializeField] private TextMeshProUGUI coinTxt, heartTxt;
    private PopupAnimation anim;

   
    
    public event Action SkipOrderAction;
    public override void Setup()
    {
        base.Setup();
        anim = new PopupAnimation(rect, images);
        payCoin.Register(SkipOrder);
        watchAds.Register(WatchAd);
        closeBtn.Register(Lose);
        moreCoin.Register(MoreCoin);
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
        payCoin.Unregister(SkipOrder);
        watchAds.Unregister(WatchAd);
        closeBtn.Unregister(Lose);
        moreCoin.Unregister(MoreCoin);
        base.Close();
    }

    private void SkipOrder()
    {
        if (GameConfig.Data.coin < 450)
        {
            MoreCoin();
            return;
        }
        GameConfig.Data.coin -= 450;
        StartCoroutine(anim.IEHide(() =>
        {
            SkipOrderAction?.Invoke();
            Close();
        }));
    }

    private void WatchAd()
    {
        StartCoroutine(anim.IEHide(() =>
        {
            SkipOrderAction?.Invoke();
            Close();
        }));
    }

    private void Lose()
    {
        StartCoroutine(anim.IEHide(() =>
        {
            UIManager.Instance.OpenUI<UIDefeated>();
            Close();
        }));
    }

    private void MoreCoin()
    {
        UIManager.Instance.OpenUI<UIShop>();
    }
    
}
