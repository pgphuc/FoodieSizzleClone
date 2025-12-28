using DG.Tweening;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class UIDefeated : UIBase
{
    [SerializeField] private CustomButton homeBtn, replayBtn;
    [SerializeField] private SkeletonGraphic bearAnim;
    [SerializeField] private RectTransform[] rects;
    [SerializeField] private Image[] images;
    private PopupAnimation anim;
    public override void Setup()
    {
        base.Setup();
        homeBtn.Register(ReturnHome);
        replayBtn.Register(Replay);
        anim = new(rects, images);
    }

    public override void Open()
    {
        base.Open();
        SoundManager.Instance.PlayFX(ESound.LoseSound);
        bearAnim.gameObject.SetActive(true);
        anim.ShowLoseUI();
        replayBtn.OnDisplay(1f);
        homeBtn.OnDisplay(1.1f);
    }
    
    public override void Close()
    {
        homeBtn.Unregister(ReturnHome);
        replayBtn.Unregister(Replay);
        bearAnim.gameObject.SetActive(false);
        base.Close();
        
    }
    private void ReturnHome()
    {
        StartCoroutine(anim.IEHide(() =>
        {
            Close();
            GameManager.Instance.ReturnHome();
        }));
    }

    private void Replay()
    {
        StartCoroutine(anim.IEHide(() =>
        {
            Close();
            GameManager.Instance.Replay();
        }));
    }
}
