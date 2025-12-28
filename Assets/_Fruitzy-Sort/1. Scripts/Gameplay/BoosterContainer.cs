using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class BoosterContainer : MonoBehaviour
{
    [SerializeField] private Transform[] fruitTfs;
    [SerializeField] private Vector3 mid, finish, hidePoint, jumpPoint, shipperPoint;
    [SerializeField] private float moveDuration;
    [SerializeField] private float jumpDuration, jumpInterval;
    private Action FinishAction;
    public void OnAction(List<FruitBase> fruits, Action _FinishAction)
    {
        FinishAction = _FinishAction;
        transform.DOMove(Vector3.zero, 0.2f).OnComplete(() =>
        {
            StartCoroutine(MoveFruit(fruits));
        });
    }

    private IEnumerator MoveFruit(List<FruitBase> fruits)
    {
        yield return new WaitForSeconds(0.1f);
        int fruitIndex = -1;
        foreach (FruitBase fruit in fruits)
        {
            fruitIndex++;
            fruit.OnReveal();
            fruit.SetLayer(20);
            fruit.transform.SetParent(fruitTfs[fruitIndex]);
            Vector3 startPoint = fruit.transform.localPosition;
            Vector3[] path = new Vector3[] {startPoint, jumpPoint, Vector3.zero};
            fruit.transform.DOScale(1, jumpDuration / 3).OnComplete(() =>
            {
                fruit.SetLayer(5);
            });
            fruit.transform.DOLocalRotate(Vector3.forward * 30, jumpDuration/3);
            fruit.transform.DOLocalRotate(Vector3.zero, 2 * jumpDuration/3).SetDelay(jumpDuration/3).SetEase(Ease.OutBack);
            fruit.transform.DOLocalPath(path, jumpDuration, PathType.CatmullRom).OnComplete(OnTakeFruit);
            yield return new WaitForSeconds(jumpInterval);
            fruit.OnRemovedFromTray();
        }
        yield return new WaitForSeconds(jumpDuration);
        OnFinish(fruits);
    }

    private void OnTakeFruit()
    {
        transform.DOKill();
        transform.DOScaleX(1.05f, 0.1f);
        transform.DOScaleY(0.95f, 0.1f);
        transform.DOScaleX(0.95f, 0.2f).SetDelay(0.1f);
        transform.DOScaleY(1.05f, 0.2f).SetDelay(0.1f);
        transform.DOScale(1, 0.2f).SetDelay(0.3f);
    }
    private void OnFinish(List<FruitBase> fruits)
    {
        Vector3 point_0 = transform.position;
        Vector3 point_1 = new Vector3(transform.position.x + mid.x, mid.y, 0);
        Vector3 point_2 = GameManager.Instance.ForShipper ? shipperPoint : finish;
        Vector3[] path = { point_0, point_1, point_2 };
        transform.DOPath(path, moveDuration, PathType.CatmullRom)
            .SetEase(Ease.InCubic).OnComplete(() =>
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
        transform.position = hidePoint;
        
        FinishAction.Invoke();
    }
}
