using System;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class CustomButton : MonoBehaviour, IPointerUpHandler, IPointerDownHandler, IPointerClickHandler
{
    [HideIf("scaleUp")]
    [SerializeField] private bool scaleDown;
    [HideIf("scaleDown")]
    [SerializeField] private bool scaleUp;
    
    [SerializeField] private bool isRotated;
    private bool IsScaled => scaleDown || scaleUp || isRotated;
    [ShowIf("IsScaled")]
    [SerializeField] protected RectTransform rectTransform;

    [SerializeField] private bool isFaded; 
    [ShowIf("isFaded")]
    [SerializeField] protected Image[] images;
    
    [SerializeField] private bool hasText; 
    [ShowIf("hasText")]
    [SerializeField] protected TextMeshProUGUI text;
    private event Action onClickEvent;

    
    public virtual void OnPointerDown(PointerEventData data)
    {
        if(scaleDown) ScaleButton(0.95f, 0.1f);
        if(scaleUp) ScaleButton(1.05f, 0.1f);
        RotateBtn(Vector3.one * 5f, 0.1f);
        FadeButton(0.9f, 0.1f);
        FadeText(0.9f, 0.1f);
        SoundManager.Instance.PlayFX(ESound.UIButton);
        Vibration.VibrateAndroid(20);
    }
    public virtual void OnPointerUp(PointerEventData data)
    {
        
        ScaleButton(1, 0.1f);
        FadeButton(1, 0.1f);
        FadeText(1, 0.1f);
        RotateBtn(Vector3.zero, 0.1f);
    }
    
    public virtual void OnPointerClick(PointerEventData data)
    {
        OnClick();
    }

    protected virtual void OnClick()
    {
        onClickEvent?.Invoke();
    }

    public void Register(Action action)
    {
        onClickEvent += action;
    }

    public void Unregister(Action action)
    {
        onClickEvent -= action;
    }

    public void OnDisplay(float delay)
    {
        CancelInvoke(nameof(OnDisplay));
        Invoke(nameof(OnDisplay), delay);
    }
    public virtual void OnDisplay()
    {
        if (IsScaled)
        {
            rectTransform.DOScale(1.1f, 0.2f);
            rectTransform.DOScale(1f, 0.1f).SetDelay(0.2f);
        }
        if (isFaded)
        {
            foreach (Image image in images)
            {
                image.DOFade(0.9f, 0.2f);
                image.DOFade(1, 0.1f).SetDelay(0.2f);
            }
        }
        if(hasText) text.DOFade(1, 0.1f).SetDelay(0.2f);
    }

    private void ScaleButton(float rate, float time)
    {
        if (!IsScaled) return;
        rectTransform.DOKill();
        rectTransform.DOScale(rate, time).SetEase(Ease.InBack);
    }
    
    private void FadeButton(float rate, float time)
    {
        if (!isFaded) return;
        foreach (Image image in images)
        {
            image.DOKill();
            image.DOColor(new Color(rate, rate, rate, 1), time).SetEase(Ease.InBack);
        }
    }

    private void FadeText(float rate, float time)
    {
        if (!hasText) return;
        text.DOKill();
        text.DOFade(rate, time).SetEase(Ease.InBack);
    }

    private void RotateBtn(Vector3 rotation, float time)
    {
        if (!isRotated) return;
        rectTransform.DOKill();
        rectTransform.DORotate(rotation, time).SetEase(Ease.InBack);
    }
    
    
    
    
    
    
}
