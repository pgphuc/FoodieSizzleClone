using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class FinishPlate : GameUnit
{
    [SerializeField] private Transform[] posTfs;
    [SerializeField] private float duration;
    [SerializeField] private Vector3 mid, finish, shipperPoint;
    public void OnInit(Transform parent, float posY)
    {
        transform.SetParent(parent);
        transform.localPosition = new Vector3(0, posY, 0);
    }
    
    public Transform GetTransform(int index)
    {
        return posTfs[index];
    }

    public void OnFinish(List<FruitBase> fruits)
    {
        Vector3 point_0 = transform.position;
        Vector3 point_1 = new Vector3(transform.position.x + mid.x, mid.y, 0);
        Vector3 point_2 = GameManager.Instance.ForShipper ? shipperPoint : finish;
        Vector3[] path = { point_0, point_1, point_2 };
        transform.DOPath(path, duration, PathType.CatmullRom)
            .OnComplete(() =>
            {
                OnDespawn();
                foreach (FruitBase fruit in fruits)
                {
                    GenericPool.Despawn(fruit);
                }
            });
    }
    

    private void OnDespawn()
    {
        GenericPool.Despawn(this);
    }

}
