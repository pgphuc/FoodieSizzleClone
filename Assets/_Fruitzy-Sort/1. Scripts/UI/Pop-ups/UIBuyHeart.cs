using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIBuyHeart : UIBase
{
    [SerializeField] private CustomButton useCoinBtn, watchAdBtn, closeBtn, moreCoinBtn;
    [SerializeField] private RectTransform rect;
    [SerializeField] private Image[] images;
    [SerializeField] private GameObject topPanel;
    [SerializeField] private TextMeshProUGUI coinTxt, heartTxt, heartRefillTime;
    private PopupAnimation anim;
    public override void Setup()
    {
        base.Setup();
        anim = new(rect, images);
        useCoinBtn.Register(UseCoin);
        watchAdBtn.Register(WatchAd);
        closeBtn.Register(Close);
        moreCoinBtn.Register(MoreCoin);
        coinTxt.text = GameConfig.Data.coin.ToString();
        heartTxt.text = GameConfig.Data.heart.ToString();
        GetHeartRefillTime();
    }

    public override void Open()
    {
        base.Open();
        anim.Show(1.1f, 0.9f);
        if (GameManager.Instance.IsState(EGameState.Gameplay))
        {
            topPanel.gameObject.SetActive(true);
        }
        else if (GameManager.Instance.IsState(EGameState.MainMenu))
        {
            topPanel.gameObject.SetActive(false);
        }
    }

    public override void Close()
    {
        useCoinBtn.Unregister(UseCoin);
        watchAdBtn.Unregister(WatchAd);
        closeBtn.Unregister(Close);
        moreCoinBtn.Unregister(MoreCoin);
        StartCoroutine(anim.IEHide(() =>
        {
            base.Close();
        }));
    }

    private void UseCoin()
    {
        if (GameConfig.Data.coin < 800)
        {
            return;
        }
        GameConfig.Data.coin -= 800;
        GameManager.Instance.RestoreAllHeart();
        Close();
    }
    private void WatchAd()
    {
        GameManager.Instance.RestoreOneHeart();
        Close();
    }

    private void GetHeartRefillTime()
    {
        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        long passed = now - GameConfig.Data.lastHeartUpdatedTime;
        int remain = 1200 - (int)passed;
        StartCoroutine(UpdateHeartTime(remain));
    }

    private IEnumerator UpdateHeartTime(int count)
    {
        while (count > 0)
        {
            count--;
            UpdateHeartRefillTime(count);
            yield return new WaitForSeconds(1);
        }
        heartTxt.text = (int.Parse(heartTxt.text) + 1).ToString();
        StartCoroutine(UpdateHeartTime(1200));
    }
    private void UpdateHeartRefillTime(int count)
    {
        int minutes = count / 60;
        int seconds = count % 60;

        heartRefillTime.text = minutes.ToString("00") + "m" + seconds.ToString("00") + "s";
    }
    private void MoreCoin()
    {
        UIManager.Instance.OpenUI<UIShop>();
    }
}
