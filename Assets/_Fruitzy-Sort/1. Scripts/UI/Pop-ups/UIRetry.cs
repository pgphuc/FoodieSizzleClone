using UnityEngine;
using UnityEngine.UI;

public class UIRetry : UIBase
{
    [SerializeField] private CustomButton retryBtn, closeBtn;
    [SerializeField] private RectTransform rect;
    [SerializeField] private Image[] images;
    private PopupAnimation anim;
   
    public override void Setup()
    {
        base.Setup();
        anim = new PopupAnimation(rect, images);
        closeBtn.Register(CloseButton);
        retryBtn.Register(Retry);
        
    }

    public override void Open()
    {
        base.Open();
        //anim.Show(1.1f, 0.9f);
        anim.Show();
    }

    public override void Close()
    {
        closeBtn.Unregister(CloseButton);
        retryBtn.Unregister(Retry);
        base.Close();
    }
    

    private void Retry()
    {
        GameManager.Instance.Replay();
    }
    
    private void CloseButton()
    {
        StartCoroutine(anim.IEHide(() =>
        {
            if(GameManager.Instance.SetupDone) GameManager.Instance.ResumeGame();
            Close();
        }));
    }
}