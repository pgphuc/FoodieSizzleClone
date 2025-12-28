using System;
using DG.Tweening;
using UnityEngine;

public class InGameButton : MonoBehaviour
{
    [SerializeField] private Collider2D coll;
    public event Action OnClick;

    private void OnMouseUp()
    {
        if (UserController.Instance.IsUIsOpen()) return;
        SoundManager.Instance.PlayFX(ESound.UIButton);
        Vibration.VibrateAndroid(20);
        OnClick?.Invoke();
    }

    public void Register(Action onClick)
    {
        OnClick += onClick;
    }

    public void Unregister(Action onClick)
    {
        OnClick -= onClick;
    }

    public void SetActive(bool isActive)
    {
        coll.enabled = isActive;
    }
    

    
}
