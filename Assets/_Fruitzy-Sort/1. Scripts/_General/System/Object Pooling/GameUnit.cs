using UnityEngine;

public class GameUnit : MonoBehaviour
{
    [SerializeField] protected EPool poolType;

    public EPool GetPoolType()
    {
        return poolType;
    }
}
