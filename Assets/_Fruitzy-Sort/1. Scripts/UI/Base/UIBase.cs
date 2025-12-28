using UnityEngine;

public class UIBase : MonoBehaviour
{
    [SerializeField] bool isDestroyOnClose = false;

    
    public virtual void Setup()//Before active canvas
    {
        transform.SetAsLastSibling();
        gameObject.SetActive(true);
    }
    public virtual void Open()//Active canvas
    {
    }

    public void Close(float time)//De-active canvas after an amount of time (second)
    {
        CancelInvoke(nameof(Close));
        Invoke(nameof(Close), time);
    }

    public virtual void Close()//De-active canvas immediately
    {
        if (isDestroyOnClose)
        {
            Destroy(gameObject);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
