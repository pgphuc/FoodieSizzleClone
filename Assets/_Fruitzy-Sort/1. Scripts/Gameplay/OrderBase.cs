using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;
using Spine.Unity;
using TMPro;

public class OrderBase : GameUnit
{
    [SerializeField] private SkeletonAnimation anim;
    [SerializeField] private OrderDisplayer[] order;
    [SerializeField] private Vector3 displayPoint, startPoint, endPoint, bubbleDisplayPoint, bubbleHidePoint;
    [SerializeField] private float moveTime = 0.5f;

    [SerializeField] private Transform orderBubble;
    [SerializeField] private SpriteRenderer[] orderBubbleSprites;
    [SerializeField] private Image orderFiller, bgFiller;
    [SerializeField] private TextMeshProUGUI orderCountDownText;
    [SerializeField] private int orderTimeMax;
    [SerializeField] private Color green, red;
    [SerializeField] private InGameButton skipBtn;
    public bool isDone = false;
    private bool isRed = false;
    private bool isOrderReady = false;
    private OrderDataSO data;
    private Dictionary<FruitDataSO, bool> fruits;
    private Func<Dictionary<FruitDataSO, bool>> getFruitFunc;

    private float[][] srPosX = new float[][]
    {
        new float[] { 0.15f }, //1 order
        new float[] { -.75f, 1f }, //2 order
        new float[] { -1.35f, 0.15f, 1.65f } //3 order
    };

    private float orderTime;

    private float OrderTime
    {
        get => orderTime;
        set
        {
            if (!Equals(orderTime, value))
            {
                orderTime = value;
                UpdateOrderTime(value);
                UpdateOrderTimeCount(value);
            }
        }
    }

    private int count;
    public event Action<ELose> onTimeOut;

    public void OnInit(OrderDataSO _data, Func<Dictionary<FruitDataSO, bool>> func)
    {
        data = _data;
        getFruitFunc = func;
        transform.position = startPoint;
        orderFiller.color = green;
        MoveInAnim();
        count = 0;
        isRed = false;
        isDone = false;
        isOrderReady = false;
        isCounting = false;
        skipBtn.Register(OpenAdPopup);
    }

    private void OnDisable()
    {
        StopCountOrderTime();
    }


    #region Animation

    [Button]
    private void MoveInAnim()
    {
        SoundManager.Instance.PlayFX(ESound.ShipperCome);
        SoundManager.Instance.PlayFX(ESound.ShipperOrder, moveTime);
        anim.AnimationState.SetAnimation(0, "Walk", false);
        transform.DOMove(displayPoint, moveTime);
        orderCountDownText.DOFade(1f, 0.5f).SetEase(Ease.OutBack).SetDelay(moveTime);
        orderFiller.DOFade(1f, 0.5f).SetEase(Ease.OutBack).SetDelay(moveTime);
        bgFiller.DOFade(1f, 0.5f).SetEase(Ease.OutBack).SetDelay(moveTime);
        foreach (SpriteRenderer sr in orderBubbleSprites)
        {
            sr.DOFade(1f, 0.5f).SetEase(Ease.OutBack).SetDelay(moveTime);
        }
        
        orderBubble.DOLocalMove(bubbleDisplayPoint, 0.5f).SetEase(Ease.OutBack).SetDelay(moveTime);
        orderBubble.DOScale(1f, 0.5f).SetEase(Ease.OutBack).SetDelay(moveTime).OnComplete(() =>
        {
            fruits = getFruitFunc?.Invoke();
            anim.AnimationState.SetAnimation(0, "Order", true);
            StartCoroutine(nameof(DisplayOrder));
        });
    }

    private IEnumerator DisplayOrder()
    {
        int index = -1;
        float[] posX = GetPosX();
        foreach (var pair in fruits)
        {
            index++;
            order[index].OnInit(Vector3.right * posX[index], pair.Key, pair.Value);
            yield return null;
        }

        isCounting = true;
        isOrderReady = true;
        OrderTime = orderTimeMax;
        StartOrderCountDown();
    }

    private float[] GetPosX()
    {
        return srPosX[fruits.Count - 1];
    }

    [Button]
    private void MoveOutAnim()
    {
        orderBubble.DOScale(1.05f, 0.2f);
        orderBubble.DOLocalMove(bubbleHidePoint, 0.5f).SetDelay(0.2f);
        orderCountDownText.DOFade(0f, 0.5f).SetDelay(0.2f);
        orderFiller.DOFade(0f, 0.5f).SetDelay(0.2f);
        bgFiller.DOFade(0f, 0.5f).SetDelay(0.2f);
        foreach (SpriteRenderer sr in orderBubbleSprites)
        {
            sr.DOFade(0f, 0.5f).SetDelay(0.2f);
        }
        
        orderBubble.DOScale(0, 0.5f).SetDelay(0.2f).OnComplete(() =>
        {
            if (OrderTime <= (float)orderTimeMax / 4)
            {
                anim.AnimationState.SetAnimation(0, "Walk_Out_2", false);
            }
            else
            {
                anim.AnimationState.SetAnimation(0, "Walk_Out_1", false);
            }
        });
        transform.DOMove(endPoint, moveTime).SetDelay(0.7f).OnComplete(() =>
        {
            for (int i = 0; i < data.fruitCount; i++)
            {
                order[i].OnHide();
            }
        });

    }

    #endregion

    #region countdown

    private bool isCounting = false;
    public bool IsCounting => isCounting;
    private Coroutine countOrderTimeRoutine;

    private IEnumerator IECountDownOrderTime()
    {
        while (OrderTime > 0)
        {
            yield return null;
            OrderTime -= Time.deltaTime;
        }

        onTimeOut?.Invoke(ELose.MissOrder);
    }

    public void StartOrderCountDown()
    {
        countOrderTimeRoutine = StartCoroutine(nameof(IECountDownOrderTime));
    }

    public void StopCountOrderTime()
    {
        if (countOrderTimeRoutine != null)
        {
            StopCoroutine(countOrderTimeRoutine);
            countOrderTimeRoutine = null;
        }
    }

    private void UpdateOrderTime(float time)
    {
        orderFiller.fillAmount = time / orderTimeMax;
        if (time <= (float)orderTimeMax / 4 && !isRed)
        {
            isRed = true;
            orderFiller.color = red;
            anim.AnimationState.SetAnimation(0, "Angry", true);
        }
    }

    private void UpdateOrderTimeCount(float time)
    {
        orderCountDownText.text = Utilities.SecondToMinute(Mathf.CeilToInt(time));
    }

    #endregion



    public bool CheckOrder(EFruit fruitType, ETray trayType)
    {
        if (!isOrderReady || isDone) return false;
        int index = -1;
        foreach (var pair in fruits)
        {
            index++;
            if (pair.Key.type != fruitType) continue;
            if (!order[index].IsDone && ((pair.Value && trayType == ETray.Chocolate) ||
                                         (!pair.Value && trayType != ETray.Chocolate)))
            {
                count++;
                order[index].OnDone();
                if (count == fruits.Count)
                {
                    isDone = true;
                    onTimeOut = null;
                    StopCountOrderTime();
                    SoundManager.Instance.PlayFX(ESound.ShipperDone);
                    Invoke(nameof(MoveOutAnim), 0.3f);
                }

                return true;
            }
        }

        return false;

    }

    public void SetActiveBtn(bool isActive)
    {
        skipBtn.SetActive(isActive);
    }

    private void OpenAdPopup()
    {
        UIManager.Instance.OpenUI<UISkipOrder>().onSkipOrder += SkipOrder;
    }
    public void SkipOrder()
    {
        isDone = true;
        onTimeOut = null;
        StopCountOrderTime();
        Invoke(nameof(MoveOutAnim), 0.3f);
        skipBtn.Unregister(OpenAdPopup);
    }

}
