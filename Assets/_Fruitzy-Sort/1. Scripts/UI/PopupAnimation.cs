using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class PopupAnimation 
{
    private RectTransform[] rects;
    private Image[] images;
    private Image background;
    public PopupAnimation(RectTransform _rect, Image[] _images)
    {
        rects = new RectTransform[1];
        rects[0] = _rect;
        images = _images;
    }

    public PopupAnimation(RectTransform[] _rects, Image[] _images)
    {
        rects = _rects;
        images = _images;
    }
    

    public void Show()
    {
        ShowPopup(rects[0]);
    }
    
    public void Show(float scale, float alpha)
    {
        ShowPopup(rects[0], scale, alpha);
    }

    public void ShowWinUI()
    {
        UpdateImage(0f);
        FadeImage(images[2], 1,0.15f);
        rects[0].localScale = Vector3.one;
        rects[1].localScale = new Vector3(0, 1f, 1f);
        FadeImage(images[0], 0.9f,0.25f);
        FadeImage(images[1], 0.9f,0.25f);
        rects[1].DOScaleX(1.1f, 0.25f).OnComplete(() =>
        {
            FadeImage(images[0], 1f,0.15f);
            FadeImage(images[1], 1f,0.15f);
            rects[1].DOScaleX(1f, 0.15f).SetEase(Ease.InBack);
        });
    }

    public void ShowLoseUI()
    {
        UpdateImage(0f);
        FadeImage(images[2], 1,0.15f);
        rects[0].localScale = Vector3.one;
        rects[1].localScale = Vector3.one;
        FadeImage(images[0], 0.9f,0.25f);
        FadeImage(images[1], 0.9f,0.25f);
        rects[1].DOScale(1.1f, 0.25f).OnComplete(() =>
        {
            
            FadeImage(images[0], 1f,0.15f);
            FadeImage(images[1], 1f,0.15f);
            rects[1].DOScale(1f, 0.15f).SetEase(Ease.InBack);
        });
    }
    

    private void ShowPopup(RectTransform rect)
    {
        rect.localScale = Vector3.one;
        UpdateImage(1f);
    }
    private void ShowPopup(RectTransform rect, float scale, float alpha)
    {
        rect.localScale = Vector3.one;
        for (int i = 0; i < images.Length - 1; i++)
        {
            Utilities.UpdateImage(images[i], 1f);
        }
        Utilities.UpdateImage(images[^1], 0);
        rect.DOScale(scale, 0.35f).OnComplete(()=>
        {
            images[^1].DOFade(1, 0.2f);
            rect.DOScale(1, 0.2f);
        });
    }
    
    
    public IEnumerator IEHide(Action finishAction)
    {
        rects[0].DOScale(0.8f, 0.35f).SetEase(Ease.InBack);
        yield return new WaitForSeconds(0.355f);
        images[^1].DOFade(0, 0.2f);
        rects[0].localScale = Vector3.zero;
        yield return new WaitForSeconds(0.25f);
        finishAction.Invoke();
    }
    
    
    private void FadeImage(float rate, float time)
    {
        foreach (Image image in images)
        {
            image.DOKill();
            image.DOFade(rate, time).SetEase(Ease.InBack);
        }
    }

    private void FadeImage(Image image, float rate, float time)
    {
        image.DOKill();
        image.DOFade(rate, time).SetEase(Ease.InBack);
    }
    private void UpdateImage(float rate)
    {
        foreach (Image image in images)
        {
            Utilities.UpdateImage(image, rate);
        }
    }
}
