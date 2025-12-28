using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class FruitBase : GameUnit
{
    [HideInInspector] public FruitDataSO data;
    [SerializeField] private Transform squareTf;
    [SerializeField] private SortingGroup layer;
    [SerializeField] private Collider2D coll;
    [SerializeField] private SpriteRenderer coverSr, chococlateSr;
    [SerializeField] private SpriteRenderer[] iceSrs;
    [SerializeField] private Transform iceTf;
    [SerializeField] private SpriteRenderer itemSr, outlineSr;
    [SerializeField] private PlayFX smokeFX;
    private Vector3 savePos;
    private bool isFinish = false;
    private int TARGET_LAYER = -1000;
    //private bool isHidden = false;

    [HideInInspector] public bool isCovered = false;
    [HideInInspector] public bool isIced = false;
    public bool IsNearSavePoint => Vector3.Distance(transform.localPosition, savePos) < 0.24f;
    public bool IsInactive => !coll.enabled;
    public event Action<FruitBase> onRemovedFromTray;
    public event Action<FruitBase> onRemovedFromWaitPlate;

    public void OnInit(FruitDataSO data)
    {
        isFinish = false;
        this.data = data;
        itemSr.sprite = data.fruitSr;
        outlineSr.sprite = data.outlineSr;
        Utilities.UpdateSprite(outlineSr, 0);
        Utilities.UpdateSprite(chococlateSr, 0);
        //CacheChildren(transform);
    }

    private void OnDisable()
    {
        //data = null;
        //itemSr.sprite = null;
        onRemovedFromTray = null;
        onRemovedFromWaitPlate = null;
    }

    public void DeactivateFruit(bool isFinished = false)
    {
        isFinish = isFinished;
        coll.enabled = false;
    }
    public void ActivateFruit()
    {
        if (isFinish) return;
        coll.enabled = true;
    }
    
    
    
    #region ice function

    private int iceIndex = 0;
    public void OnIce()
    {
        iceIndex = 0;
        isIced = true;
        for (int i = 0; i < iceSrs.Length; i++)
        {
            int temp = i <= 1 ? 1 : 0;
            Utilities.UpdateSprite(iceSrs[i], temp);
        }
    }

    public void OnCheckIce()
    {
        iceIndex++;
        if (iceIndex >= 3)
        {
            isIced = false;
            iceTf.DOLocalMoveY(-0.05f, 0.3f);
            iceTf.DOLocalMoveY(0.5f, 0.3f).SetDelay(0.3f);
            iceSrs[0].DOFade(0, 0.4f).SetDelay(0.2f);
            iceSrs[iceIndex].DOFade(0, 0.4f).SetDelay(0.2f);
        }
        else
        {
            iceSrs[iceIndex].DOFade(0, 0.6f);
            iceSrs[iceIndex + 1].DOFade(1, 0.6f);
        }
    }

    public void BreakIce()
    {
        iceSrs[1].DOFade(0, 0.2f).SetDelay(0.5f);
        iceSrs[2].DOFade(1, 0.2f).SetDelay(0.6f).OnComplete(() =>
        {
            iceSrs[2].DOFade(0, 0.2f);
        });
        iceSrs[3].DOFade(1, 0.2f).SetDelay(0.9f).OnComplete(() =>
        {
            iceSrs[3].DOFade(0, 0.2f);
        });
        iceSrs[4].DOFade(1, 0.2f).SetDelay(1.2f);
        
        iceTf.DOLocalMoveY(-0.05f, 0.3f).SetDelay(1.5f);
        iceTf.DOLocalMoveY(0.5f, 0.3f).SetDelay(1.8f);
        DOVirtual.DelayedCall(1.5f, () =>
        {
            foreach (SpriteRenderer sr in iceSrs)
            {
                sr.DOFade(0, 0.5f);
            }
        });
        isIced = false;
        DOVirtual.DelayedCall(2.5f, () =>
        {
            UserController.Instance.SetControl(true);
        });
    }

    public void RemoveIce()
    {
        iceTf.gameObject.SetActive(false);
        isIced = false;
    }
    #endregion
    
    #region cover function
    public void CoverFruit()
    {
        isCovered = true;
        Utilities.UpdateSprite(coverSr, 1);
    }

    public void UncoverFruit()
    {
        coverSr.DOFade(0, 0.2f);
        isCovered = false;
    }
    #endregion
    
    #region fruit animation

    public void OnDisplay(Transform tf, float posX, Action<FruitBase> onRemoveAction, bool playFx = false)
    {
        DeactivateFruit();
        transform.SetParent(tf);
        transform.DOLocalRotate(Vector3.zero,0.2f);
        transform.DOLocalMoveX(posX, 0.3f);
        transform.DOLocalMoveY(0.2f, 0.2f);
        transform.DOLocalMoveY(0, 0.1f).SetDelay(0.2f);
        transform.DOScale(1.1f, 0.2f);
        transform.DOScale(1, 0.1f).SetDelay(0.2f).OnComplete(() =>
        {
            OnSavePoint();
            ActivateFruit();
            onRemovedFromTray += onRemoveAction;
            if (playFx)
            {
                smokeFX.Play(0.5f);
            }
        });
    }
    
    public void OnDisplayShuffle(Transform tf, float posX, Action<FruitBase> onRemoveAction)
    {
        DeactivateFruit();
        transform.SetParent(tf);
        transform.localRotation = Quaternion.Euler(Vector3.zero);
        transform.localPosition = Vector3.right * posX;
        transform.localScale = Vector3.one;  
        onRemovedFromTray += onRemoveAction; 
        OnSavePoint();
        ActivateFruit();     
    }
    
    
    public void OnDisplay(Transform tf, Vector3 position, Action<FruitBase> onRemoveAction)
    {
        DeactivateFruit();
        transform.SetParent(tf);
        transform.DOLocalRotate(Vector3.zero,0.2f);
        transform.DOLocalMove(position, 0.2f);
        transform.DOScale(1, 0.2f).OnComplete(() =>
        {
            OnSavePoint();
            ActivateFruit();
            onRemovedFromTray += onRemoveAction;
        });
    }

    public void OnHidden(Transform parent, (Vector3 pos, Quaternion rot, Vector3 scale) data)
    {
        DeactivateFruit();
        transform.SetParent(parent);
        transform.localPosition = data.pos;
        transform.localRotation = data.rot;
        transform.localScale = data.scale;
        squareTf.gameObject.SetActive(false);
    }

    public void OnReveal()
    {
        squareTf.gameObject.SetActive(true);
    }

    public void OnFinish(Transform parent)
    {
        OnRemovedFromTray();
        transform.SetParent(parent);
        transform.DOLocalMove(Vector3.zero, 0.25f);
        transform.DOLocalRotate(Vector3.zero, 0.25f);
        transform.DOScale(1, 0.25f);
    }
    #endregion
    
    #region control function
    public void OnClickDown()
    {
        layer.sortingOrder = 60;
        transform.DOKill();
        transform.DOScale(1.3f, 0.15f);
        Utilities.UpdateSprite(outlineSr, 1);
        SoundManager.Instance.PlayFX(ESound.FruitClickDown);
    }

    public void OnDragging()
    {
        //StartCoroutine(IEDrag(0.1f, 0.15f));
    }

    private IEnumerator IEDrag(float offset, float duration)
    {
        float startY = squareTf.localPosition.y;
        float targetY = startY + offset;
        float t = 0;
        while (t <= duration)
        {
            t += Time.deltaTime;
            float y = Mathf.Lerp(startY, targetY, t/duration);
            squareTf.localPosition += Vector3.up * y;
            yield return null;
        }
    }
    public void OnClickTake()
    {
        Utilities.UpdateSprite(outlineSr, 0);
        transform.DOScale(1f, 0.15f).OnComplete(CheckLayer);
        squareTf.DOLocalMove(Vector3.zero, 0.15f);
        SoundManager.Instance.PlayFX(ESound.SizzleSound);
    }

    public void OnDrop()
    {
        Utilities.UpdateSprite(outlineSr, 0);
        transform.DOKill();
        transform.DOScale(1f, 0.15f);
        transform.DOLocalMove(savePos, 0.15f).OnComplete(CheckLayer);
        squareTf.DOKill();
        squareTf.DOLocalMove(Vector3.zero, 0.15f);
        SoundManager.Instance.PlayFX(ESound.SizzleSound);
    }

    public void OnRemovedFromTray()
    {
        onRemovedFromTray?.Invoke(this);
    }

    public void OnRemovedFromWaitPlate()
    {
        onRemovedFromWaitPlate?.Invoke(this);
    }

    private void OnSavePoint()
    {
        savePos = transform.localPosition;
    }

    public Vector3 GetSavePoint()
    {
        return savePos;
    }

    public void SetLayer(int input)
    {
        layer.sortingOrder = input;
    }

    public void SetTargetLayer(int input)
    {
        TARGET_LAYER = input;
    }

    private void CheckLayer()
    {
        if (TARGET_LAYER > 0)
        {
            layer.sortingOrder = TARGET_LAYER;
            TARGET_LAYER = -1000;
        }
        else
        {
            layer.sortingOrder = 10;
        }
    }
    public void OnShuffle()
    {
        onRemovedFromTray = null;
        onRemovedFromWaitPlate = null;
    }

    public void OnChocolated()
    {
        chococlateSr.DOFade(1f, 0.5f);
    }
    #endregion
    
    

}
