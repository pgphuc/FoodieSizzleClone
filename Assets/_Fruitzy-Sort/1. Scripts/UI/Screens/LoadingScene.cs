using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScene : SceneBase
{
    [SerializeField] private Image loadingFiller, nameImage;
    [SerializeField] private TextMeshProUGUI loadingText;

    public event Action onLoadDone;
    
    
    protected override void Setup()
    {
        base.Setup();
        loadingFiller.fillAmount = 0;
        Utilities.UpdateImage(nameImage, 0);
    }

    protected override void Open()
    {
        base.Open();
        nameImage.DOFade(1f, 0.5f).SetEase(Ease.InBack);
        loadingFiller.DOFillAmount(1f, 3f).SetEase(Ease.InOutQuad).SetDelay(0.5f).OnComplete(Close);
    }
    
    public override void Close()
    {
        onLoadDone?.Invoke();
        onLoadDone = null;
        base.Close();
    }

    private void LateUpdate()
    {
        loadingText.text = loadingFiller.fillAmount.ToString("P0");
    }
}
