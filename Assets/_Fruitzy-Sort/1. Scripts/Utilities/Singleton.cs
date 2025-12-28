using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    protected static T _instance;
    public static T Instance
    {
        get
        {
            InitInstance();

            return _instance;
        }
    }

    public bool InstanceExists => _instance != null;
    
    protected virtual void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
    
    public static void InitInstance()
    {
        if (_instance != null) return;

        // if null, finds an existing one
        if (_instance == null) _instance = (T)FindFirstObjectByType(typeof(T));
        
        // if still null, instantiates
        if (_instance == null)
        {
            Debug.Log(">> Instantiating Singleton: " + typeof(T).Name + "\n" + System.Environment.StackTrace);
            GameObject singleton = new GameObject();
            _instance = singleton.AddComponent<T>();
            singleton.name = "(singleton)" + typeof(T).ToString();
        }

       
    }
}