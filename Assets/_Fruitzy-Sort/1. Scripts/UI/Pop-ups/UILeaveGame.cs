using UnityEngine;
using UnityEngine.UI;

public class UILeaveGame : UIBase
{
    [SerializeField] private CustomButton leaveBtn, closeBtn;
    [SerializeField] private RectTransform rect;
    [SerializeField] private Image[] images;
    private PopupAnimation anim;
  
    public override void Setup()
    {
        base.Setup();
        anim = new(rect, images);
        leaveBtn.Register(LeaveGame);
        closeBtn.Register(CloseButton);
        
       
    }

    public override void Open()
    {
        base.Open();
        //anim.Show(1.1f, 0.9f);
        anim.Show();
    }

    public override void Close()
    {
        leaveBtn.Unregister(LeaveGame);
        closeBtn.Unregister(CloseButton);
        base.Close();
    }

    private void LeaveGame()
    {
        GameManager.Instance.ReturnHome();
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
