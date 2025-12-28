
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;

public class UIManager : Singleton<UIManager>
{
    [SerializeField]private RectTransform UIParent;
    [SerializeField]private CanvasScaler canvasScaler;
    Dictionary<Type, UIBase> CanvasPrefabs = new ();
    Dictionary<Type, UIBase> ActiveCanvases = new ();
    protected override void Awake()
    {
        base.Awake();
        //Load UI Canvas Prefab from Resources
        UIBase[] canvas = Resources.LoadAll<UIBase>("UIPrefabs/");
        for (int i = 0; i < canvas.Length; i++)
        {
            CanvasPrefabs.Add(canvas[i].GetType(), canvas[i]);
        }
    }
    
    public T OpenUI<T>() where T : UIBase//Open UI canvas, call open and setup function
    {
        T canvas = GetUI<T>();
        canvas.Setup();
        canvas.Open();
        return canvas;
    }

    

   
    public T GetUI<T>() where T : UIBase//only get UI canvas
    {
        if (!IsUILoaded<T>())//UI hasn't been created
        {
            T prefab = GetUIPrefab<T>();
            T canvas = Instantiate(prefab);
            canvas.transform.SetParent(UIParent, false);
            ActiveCanvases[typeof(T)] = canvas;
        }
        return ActiveCanvases[typeof(T)] as T;
    }
    
    public bool IsUILoaded<T>() where T : UIBase//Check if Canvas is Instantiated
    {
        return ActiveCanvases.ContainsKey(typeof(T)) && ActiveCanvases[typeof(T)] != null;
    }
     
    private T GetUIPrefab<T>() where T : UIBase//Get UI prefab
    {
        return CanvasPrefabs[typeof(T)] as T;
    }
    
    
    
    public void CloseUI<T>(float time) where T : UIBase//Canvas SetActive = false after an amount of time (second)
    {
        CancelInvoke(nameof(CloseUIDirectly));
        Invoke(nameof(CloseUIDirectly), time);
    }
    
    public void CloseUIDirectly<T>() where T : UIBase//Canvas SetActive = false immediately
    {
        if (IsUIOpened<T>())
        {
            ActiveCanvases[typeof(T)].Close();
        }
    }
    

    public bool IsUIOpened<T>() where T : UIBase//Check if Canvas is Active
    {
        return IsUILoaded<T>() && ActiveCanvases[typeof(T)].gameObject.activeSelf;
    }
    public void CloseAllUI()//SetActive = false for all canvases
    {
        foreach (var canvas in ActiveCanvases)
        {
            if (canvas.Value != null && canvas.Value.gameObject.activeSelf)
            {
                canvas.Value.Close();
            }
        }
    }
}
