using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UISlider : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private RectTransform buttonRect;
    [SerializeField] private Image filler;
    
    private ESliderState state = ESliderState.Off;
    private event Action<bool> onSlideEvent;
    
    
    public void OnPointerClick(PointerEventData eventData)
    {
        SoundManager.Instance.PlayFX(ESound.UIButton);
        Vibration.VibrateAndroid(20);
        
        switch (state)
        {
            case ESliderState.On:
                SetState(false);
                break;
            case ESliderState.Off:
                SetState(true);
                break;
        }
    }

    public void SetState(bool isOn)
    {
        if (isOn)
        {
            filler.fillAmount = 1;
            state = ESliderState.On;
            buttonRect.anchoredPosition = Vector3.right * 60;
        }
        else
        {
            filler.fillAmount = 0;
            state = ESliderState.Off;
            buttonRect.anchoredPosition = Vector3.zero;
        }
        onSlideEvent?.Invoke(isOn);
    }
    public void Register(Action<bool> action)
    {
        onSlideEvent += action;
    }

    public void Unregister(Action<bool> action)
    {
        onSlideEvent -= action;
    }
}

public enum ESliderState
{
    On,
    Off
}
