using DG.Tweening;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class UIVictory : UIBase
{
    [SerializeField] private CustomButton claimBtn, doubleCoinBtn;
    [SerializeField] private SkeletonGraphic bearAnim;
    [SerializeField] private RectTransform[] rects;
    [SerializeField] private Image[] images;
    private PopupAnimation anim;
    
    public override void Setup()
    {
        base.Setup();
        claimBtn.Register(ClaimCoin);
        doubleCoinBtn.Register(ClaimDoubleCoin);
        anim = new(rects, images);
    }

    public override void Open()
    {
        base.Open();
        bearAnim.gameObject.SetActive(true);
        anim.ShowWinUI();
        doubleCoinBtn.OnDisplay(1f);
        claimBtn.OnDisplay(1.1f);
    }
    
    public override void Close()
    {
        claimBtn.Unregister(ClaimCoin);
        doubleCoinBtn.Unregister(ClaimDoubleCoin);
        bearAnim.gameObject.SetActive(false);
        base.Close();
    }

    private void ClaimCoin()
    {
        StartCoroutine(anim.IEHide(() =>
        {
            Close();
            GameManager.Instance.ReturnHome(true);
        }));
    }

    private void ClaimDoubleCoin()
    {
        StartCoroutine(anim.IEHide(() =>
        {
            Close();
            GameManager.Instance.ReturnHome(true, true);
        }));
    }
    
}
