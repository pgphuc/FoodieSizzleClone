using System;
using System.Collections;
using UnityEngine;

public class UserController : Singleton<UserController>
{
    public float helpCountTime = -1;
    private FruitBase selectedFruit;
    private TrayBase selectedTray;
    private Vector3 clickPoint, mousePoint, velocity, offset;
    private bool isHolding = false, isDragging = false;
    private bool isCanControl = false;
    private bool isUsingIceBooster = false;
    private bool isUsingTargetBooster = false;
    private Action<FruitBase> BoosterAction;
    private Action FinishBoosterAction;
    private void Update()
    {
        if (!GameManager.Instance.SetupDone) return;
        if (IsUIsOpen()) return;
        if (isUsingIceBooster)
        {
            if (Input.GetMouseButtonDown(0))
            {
                FruitBase fruit = GetIcedFruit();
                if (fruit)
                {
                    selectedFruit = fruit;
                }
            }

            if (Input.GetMouseButtonUp(0) && selectedFruit)
            {
                BoosterAction.Invoke(selectedFruit);
                selectedFruit = null;
                isUsingIceBooster = false;
                FinishBoosterAction.Invoke();
            }
        }
        else if (isUsingTargetBooster)
        {
            if (Input.GetMouseButtonDown(0))
            {
                FruitBase fruit = GetSelectedFruit();
                if (fruit)
                {
                    selectedFruit = fruit;
                }
            }
            if (Input.GetMouseButtonUp(0) && selectedFruit)
            {
                BoosterAction.Invoke(selectedFruit);
                selectedFruit = null;
                isUsingTargetBooster = false;
                FinishBoosterAction.Invoke();
            }
        }
        else if (isCanControl)
        {
            if(!isHolding && !isDragging && helpCountTime >= 0) helpCountTime += Time.deltaTime;
            if (Input.GetMouseButtonDown(0))
            {
                OnClickDown();
                helpCountTime = 0;
            }
            if (Input.GetMouseButton(0) && selectedFruit)
            {
                mousePoint = GetPoint();
                OnDragging();
            }
            if (Input.GetMouseButtonUp(0))
            {
                OnClickUp();
                helpCountTime = 0;
            }
        }
    }
    

    public bool IsUIsOpen()
    {
        if (UIManager.Instance.IsUIOpened<UISetting>()) return true;
        if (UIManager.Instance.IsUIOpened<UIMissOrder>()) return true;
        if (UIManager.Instance.IsUIOpened<UITimeOut>()) return true;
        if (UIManager.Instance.IsUIOpened<UIDefeated>()) return true;
        if (UIManager.Instance.IsUIOpened<UIVictory>()) return true;
        if (!GameManager.Instance.IsState(EGameState.Gameplay)) return true;
        return false;
    }
    private void OnClickDown()
    {
        FruitBase fruitCheck = GetSelectedFruit();
        if (fruitCheck)
        {
            if (!selectedFruit)
            {
                OnSelectFruit(fruitCheck);
                if (!GameManager.Instance.IsCounting)
                {
                    GameManager.Instance.StartCounting();
                }
                
            }
            else if (selectedFruit.Equals(fruitCheck))
            {
                selectedFruit.OnDrop();
                selectedFruit = null;
            }
            else
            {
                selectedFruit.OnDrop();
                OnSelectFruit(fruitCheck);
            }
        }
        else
        {
            TryMoveFruit();
            selectedTray = null;
            selectedFruit = null;
        }
    }

    private void OnSelectFruit(FruitBase fruit)
    {
        offset = fruit.transform.position - GetPoint();
        isHolding = true;
        selectedFruit = fruit;
        clickPoint = GetPoint();
        selectedFruit.OnClickDown();
    }

    private void OnDragging()
    {
        if (!isHolding) return;
        if (Vector3.Distance(mousePoint, clickPoint) <= 0.1f) return;
        if (!isDragging)
        {
            isDragging = true;
            selectedFruit.OnDragging();
        }
        //selectedFruit.OnClickDown();
        selectedFruit.transform.position = Vector3.SmoothDamp(
            selectedFruit.transform.position, 
            mousePoint + offset, 
            ref velocity, 
            0.005f, 
            Mathf.Infinity);
    }
    private void OnClickUp()
    {
        if (!isHolding) return;
        isHolding = false;
        if (!isDragging) return;
        if (selectedFruit.IsNearSavePoint)
        {
            selectedFruit.OnDrop();
        }
        else
        {
            TryMoveFruit();
        }
        isDragging = false;
        selectedTray = null;
        selectedFruit = null;
    }
    private void TryMoveFruit()
    {
        if (!selectedFruit) return;
        selectedTray = GetSelectedTray();
        if (selectedTray && selectedTray.OnTakeItem(selectedFruit, GetPoint()))
        {
            selectedFruit.OnClickTake();
        }
        else
        {
            selectedFruit.OnDrop();
        }
    }
    private Vector3 GetPoint()
    {
        Vector3 mousePoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePoint.z = 0;
        return mousePoint;
    }

    private FruitBase GetSelectedFruit()
    {
        FruitBase checkFruit = null;
        FruitBase fruitResult = null;
        RaycastHit2D[] hits = Physics2D.RaycastAll(GetPoint(), Vector2.zero);
        foreach (var hit in hits)
        {
            checkFruit = hit.collider.GetComponent<FruitBase>();
            if (checkFruit && !checkFruit.isIced)
            {
                fruitResult = checkFruit;
                break;
            }
        }
        return fruitResult;
    }

    private TrayBase GetSelectedTray()
    {
        TrayBase checkTray = null;
        TrayBase trayResult = null;
        RaycastHit2D[] hits = Physics2D.RaycastAll(GetPoint(), Vector2.zero);
        for (int i = 0; i < hits.Length; i++)
        {
            checkTray = hits[i].collider.GetComponent<TrayBase>();
            if (checkTray && selectedFruit)
            {
                trayResult = checkTray;
                break;
            }
        }
        return trayResult;
    }
    private FruitBase GetIcedFruit()
    {
        FruitBase checkFruit = null;
        FruitBase fruitResult = null;
        RaycastHit2D[] hits = Physics2D.RaycastAll(GetPoint(), Vector2.zero);
        foreach (var hit in hits)
        {
            checkFruit = hit.collider.GetComponent<FruitBase>();
            if (checkFruit && checkFruit.isIced)
            {
                fruitResult =  checkFruit;
                break;
            }
        }
        return fruitResult;
    }
    public void SetControl(bool control)
    {
        isCanControl = control;
    }
    private IEnumerator BlockControlRoutine(float duration)
    {
        SetControl(false);
        yield return new WaitForSeconds(duration);
        SetControl(true);
    }
    public void BlockControl(float duration)
    {
        StartCoroutine(BlockControlRoutine(duration));
    }

    public void OnUsingIceBooster(float delay, Action<FruitBase> scissorAction, Action finishBoosterAction)
    {
        selectedFruit?.OnDrop();
        selectedFruit = null;
        BoosterAction = scissorAction;
        FinishBoosterAction = finishBoosterAction;
        StartCoroutine(UsingIceBooster(delay));
    }

    private IEnumerator UsingIceBooster(float delay)
    {
        SetControl(false);
        yield return new WaitForSeconds(delay);
        isUsingIceBooster = true;
        
    }

    public void OnUsingTargetBooster(float delay, Action<FruitBase> sortAction, Action finishBoosterAction)
    {
        selectedFruit?.OnDrop();
        selectedFruit = null;
        BoosterAction = sortAction;
        FinishBoosterAction = finishBoosterAction;
        StartCoroutine(UsingTargetBooster(delay));
    }
    private IEnumerator UsingTargetBooster(float delay)
    {
        SetControl(false);
        yield return new WaitForSeconds(delay);
        isUsingTargetBooster = true;
        
    }
}
