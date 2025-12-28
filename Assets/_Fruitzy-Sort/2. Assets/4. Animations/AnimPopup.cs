using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class AnimPopup : MonoBehaviour
{
    Image img;
    float alpha;
    Color color;
    [SerializeField] GameObject Popup;
    
    private void Awake()
    {
        img = GetComponent<Image>();
        color = img.color;
        alpha = img.color.a;
    }
    private void OnEnable()
    {
        Color _color = color;
        _color.a = 0;
        img.color = _color;
        Popup.SetActive(true);
        Popup.transform.localScale = Vector3.one;
        Popup.transform.DOScale(1.1f, 0.35f).OnComplete(()=> {
            img.DOFade(alpha, 0.2f);
            Popup.transform.DOScale(1, 0.2f);
        });
    }
    public void Off(System.Action _ac)
    {
       
        Popup.transform.DOScale(0.8f, 0.35f).SetEase(Ease.InBack).OnComplete(()=> {
            Popup.SetActive(false);
            img.DOFade(0, 0.2f).OnComplete(()=> {
                _ac?.Invoke();
            });
           
        });
    }
 
}
