using UnityEngine;

public class UIShop : UIBase
{
    [SerializeField] private CustomButton closeBtn;
    [SerializeField] private RectTransform shopContent;

    public override void Setup()
    {
        base.Setup();
        closeBtn.Register(Close);
    }

    public override void Open()
    {
        base.Open();
        shopContent.anchoredPosition += Vector2.down * 3000;
    }

    public override void Close()
    {
        base.Close();
        closeBtn.Unregister(Close);
    }
}
