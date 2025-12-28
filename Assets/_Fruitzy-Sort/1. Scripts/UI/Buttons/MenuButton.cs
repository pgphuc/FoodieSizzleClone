using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuButton : MonoBehaviour, IPointerDownHandler, IPointerClickHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform iconRect;
    [SerializeField] private Image textImage, chosenImage;
    [SerializeField] private float startY, midY, finishY;
    [SerializeField] private float scaleMid, scaleFinish;
    [SerializeField] private MenuButton[] otherBtn;
    private bool isCanClick = true;
    private event Action onClickEvent;
    
    public void OnPointerDown(PointerEventData eventData)
    {
        
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        SoundManager.Instance.PlayFX(ESound.UIButton);
        Vibration.VibrateAndroid(20);
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!isCanClick) return;
        OnClick();
    }

    public void SetAnim(bool isOn)
    {
        if(isOn) OnAnim();
        else OffAnim();
    }

    private void OnAnim()
    {
        Utilities.UpdateImage(chosenImage, 0.8f);
        
        chosenImage.DOFade(1f, 0.3f);
        iconRect.DOAnchorPosY(midY, 0.15f);
        iconRect.DOScale(scaleMid, 0.15f).OnComplete(() =>
        {
            Utilities.UpdateImage(textImage, 0.8f);
        });
        textImage.DOFade(1f, 0.15f).SetDelay(0.15f);
        iconRect.DOAnchorPosY(finishY, 0.15f).SetDelay(0.15f);
        iconRect.DOScale(scaleFinish, 0.15f).SetDelay(0.15f);
    }
    private void OffAnim()
    {
        textImage.DOFade(0, 0.15f);
        chosenImage.DOFade(0f, 0.15f);
        iconRect.DOAnchorPosY(startY, 0.15f);
        iconRect.DOScale(1f, 0.15f);
    }
    
    protected virtual void OnClick()
    {
        onClickEvent?.Invoke();
        foreach (MenuButton btn in otherBtn)
        {
            btn.BlockBtn();
        }
    }

    public void Register(Action action)
    {
        onClickEvent += action;
    }

    public void Unregister(Action action)
    {
        onClickEvent -= action;
    }

    public void BlockBtn()
    {
        isCanClick = false;
        DOVirtual.DelayedCall(0.15f, () =>
        {
            isCanClick = true;
        });
    }
    
}

public enum EDirection
{
    Left,
    Right,
    None,
}
public enum EBtnPos
{
    Left,
    Right,
    Middle
}
