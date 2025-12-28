using System.Collections.Generic;
using UnityEngine;

public static class GenericPool
{
    private static Dictionary<EPool, Pool> poolInstance = new Dictionary<EPool, Pool>();
    //Load all pool before start game
    public static void PreLoad(GameUnit prefab, int amount, Transform parent)
    {
        EPool poolType = prefab.GetPoolType();
        if (prefab == null)
        {
            Debug.LogError($"POOL TYPE {poolType} IS NOT PRELOAD !!! ");
            return;
        }

        if (!poolInstance.ContainsKey(poolType) || poolInstance[poolType] == null)//Nếu pool chưa có hoặc bị null
        {
            Pool pool = new Pool();
            poolInstance[poolType] = pool;
            pool.PreLoad(prefab, amount, parent);
        }
    }
    //Spawn 1 Unit
    public static T Spawn<T>(EPool poolType) where T : GameUnit
    {
        if (!poolInstance.ContainsKey(poolType) || poolInstance[poolType] == null)
        {
            Debug.LogError($"POOL TYPE {poolType} IS NOT SPAWN !!! ");
            return null;
        }
        return poolInstance[poolType].Spawn() as T;
    }
    //Despawn 1 Unit
    public static void Despawn(GameUnit unit)
    {
        EPool poolType = unit.GetPoolType();
        if (!poolInstance.ContainsKey(poolType))
        {
            Debug.LogError($"POOL TYPE {poolType} IS NOT DESPAWN !!! ");
        }
        poolInstance[poolType].Despawn(unit);
    }
    //Despawn 1 pool type
    public static void Collect(EPool poolType)
    {
        if (!poolInstance.ContainsKey(poolType))
        {
            Debug.LogError($"POOL TYPE {poolType} IS NOT COLLECT !!! ");
        }
        poolInstance[poolType].Collect();
    }
    //Despawn ALL pool type
    public static void CollectAll()
    {
        foreach (var pool in poolInstance.Values)
        {
            pool.Collect();
        }
    }
    
    //Destroy 1 pool type
    public static void Release(EPool poolType)
    {
        if (!poolInstance.ContainsKey(poolType))
        {
            Debug.LogError($"POOL TYPE {poolType} IS NOT RELEASE !!! ");
        }
        poolInstance[poolType].Release();
    }
    
    //Destroy ALL pool type
    public static void ReleaseAll()
    {
        foreach (var pool in poolInstance.Values)
        {
            pool.Release();
        }
    }
}

public class Pool
{
    private Transform parent;
    private GameUnit prefab;
    Queue<GameUnit> inactives = new Queue<GameUnit>();
    List<GameUnit> actives = new List<GameUnit>();
    //Khởi tạo pool mới
    public void PreLoad(GameUnit prefab, int amount, Transform parent)
    {
        this.parent = parent;
        this.prefab = prefab;
        for (int i = 0; i < amount; i++)
        {
            Despawn(GameObject.Instantiate(prefab, parent, true));
        }
    }
    public GameUnit Spawn()
    {
        GameUnit unit;
        if (inactives.Count <= 0)
        {
            Despawn(GameObject.Instantiate(prefab, parent, true));
        }
        unit = inactives.Dequeue();
        actives.Add(unit);
        unit.gameObject.SetActive(true);
        return unit;
    }
    public void Despawn(GameUnit unit)
    {
        if (unit != null && unit.gameObject.activeSelf)
        {
            if (actives.Count > 0)
            {
                actives.Remove(unit);
            }
            inactives.Enqueue(unit);
            unit.gameObject.SetActive(false);
        }
    }
    public void Collect()
    {
        while (actives.Count > 0)
        {
            Despawn(actives[0]);
        }
    }
    public void Release()
    {
        Collect();
        while (inactives.Count > 0)
        {
            GameObject.Destroy(inactives.Dequeue().gameObject);
        }
        inactives.Clear();
    }
}

