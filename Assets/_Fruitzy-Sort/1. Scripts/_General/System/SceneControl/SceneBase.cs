using UnityEngine;

public class SceneBase : MonoBehaviour
{
    protected virtual void Setup()//Before active scene
    {
        transform.SetAsLastSibling();
        gameObject.SetActive(true);
    }
    protected virtual void Open()//Active scene
    {
        
    }
    public virtual void Close()//De-active scene immediately
    {
        gameObject.SetActive(false);
    }
    
    
    public void OnInit()
    {
        Setup();
        Open();
    }
}
