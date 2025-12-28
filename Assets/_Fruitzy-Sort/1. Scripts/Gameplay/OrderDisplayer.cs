using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

public class OrderDisplayer : MonoBehaviour
{
    [SerializeField] private SpriteRenderer fruitSr,doneSr;
    [SerializeField] private GameObject chocolate;
    public bool IsDone => isDone;
    private bool isDone = false;
    public void OnInit(Vector3 pos, FruitDataSO data, bool isChocolate)
    {
        transform.localPosition = pos;
        fruitSr.sprite = data.fruitSr;
        if(isChocolate) chocolate.SetActive(true);
        transform.DOScale(2f, 0.2f).SetEase(Ease.InOutCubic);
    }

    public void OnDone()
    {
        doneSr.DOFade(1f, 0.2f);
        isDone = true;
    }

    public void OnHide()
    {
        transform.localScale = Vector3.zero;
        chocolate.SetActive(false);
        Utilities.UpdateSprite(doneSr, 0);
    }

    // [Button]
    // protected void OnAppearAnim()
    // {
    //     transform.DOScale(1f, 0.2f).SetEase(Ease.InOutCubic);
    // }
    //
    // [Button]
    // protected void OnDoneAnim()
    // {
    //     doneSr.DOFade(1f, 0.2f);
    // }
    //
    //
    // [Button]
    // protected void OnHideAnim()
    // {
    //     transform.DOScale(0, 0.2f).SetEase(Ease.InOutCubic).OnComplete(() =>
    //     {
    //         chocolate.SetActive(false);
    //         //Utilities.UpdateAlpha(doneSr, 0);
    //     });
    // }
}
