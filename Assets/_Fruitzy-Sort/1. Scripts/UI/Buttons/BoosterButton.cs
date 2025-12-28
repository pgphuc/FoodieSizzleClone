using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BoosterButton : CustomButton
{
    [SerializeField] private EBooster boosterType;
    [SerializeField] private Image btnImage, countImage, lockedFilter;
    private bool isOutOfOrder = false, isLocked = false;
    public event Action<EBooster> onUsingBoosterEvent;

   

    public override void OnPointerDown(PointerEventData data)
    {
        if (isOutOfOrder || isLocked) return;
        base.OnPointerDown(data);
    }

    public override void OnPointerUp(PointerEventData data)
    {
        if (isOutOfOrder || isLocked) return;
        base.OnPointerUp(data);
    }
    public override void OnPointerClick(PointerEventData data)
    {
        if (isOutOfOrder || isLocked) return;
        base.OnPointerClick(data);
    }
    protected override void OnClick()
    {
        onUsingBoosterEvent?.Invoke(boosterType);
    }
    public void SetState(bool _isOutOfOrder)
    {
        if (isLocked) return;
        isOutOfOrder = _isOutOfOrder;
        if (isOutOfOrder)
        {
            btnImage.DOColor(new Color(0.8f, 0.8f, 0.8f, 1f), 0.1f);
            countImage.DOColor(new Color(0.8f, 0.8f, 0.8f, 1f), 0.1f);
        }
        else
        {
            btnImage.DOColor(new Color(1f, 1f, 1f, 1f), 0.1f);
            countImage.DOColor(new Color(1f, 1f, 1f, 1f), 0.1f);
        }
    }

    public void SetLock(bool _isLocked)
    {
        isLocked = _isLocked;
        if (isLocked)
        {
            countImage.gameObject.SetActive(false);
            lockedFilter.DOFade(1f, 0.1f);
        }
        else
        {
            countImage.gameObject.SetActive(true);
            lockedFilter.DOFade(0, 0.1f);
        }
    }
    
}
