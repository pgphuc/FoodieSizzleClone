using System;
using System.Collections;
using UnityEngine;

public class HeartControl
{
    private MainMenuModel model;
    private const int MAX_HEART_COUNT = 5;
    private const int RECOVER_SECONDS = 1200;

    public HeartControl(MainMenuModel model)
    {
        this.model = model;
    }

    public bool HasHeart()
    {
        return model.heartCount.Value > 0;
    }

    public void OnLogIn()
    {
        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        long deltaTime = now - GameConfig.Data.lastHeartUpdatedTime;
        
        if (deltaTime <= 0)
        {
            // User tua ngược thời gian
            GameConfig.Data.lastHeartUpdatedTime = now;
            return;
        }

        int recovered = (int)(deltaTime / RECOVER_SECONDS);

        if (recovered > 0)
        {
            int heartTemp = Mathf.Min(MAX_HEART_COUNT, model.heartCount.Value + recovered);
            model.heartCount.Value = heartTemp;
            GameConfig.Data.heart = heartTemp;
            GameConfig.Data.lastHeartUpdatedTime += recovered * RECOVER_SECONDS;
        }

        if (model.heartCount.Value == MAX_HEART_COUNT)
        {
            model.heartRefillTime.Value = -1;
        }
    }
    
    public int GetRemainSeconds()
    {
        if (model.heartCount.Value >= MAX_HEART_COUNT)
            return 0;

        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        long passed = now - GameConfig.Data.lastHeartUpdatedTime;

        int remain = RECOVER_SECONDS - (int)passed;
        return Mathf.Max(remain, 0);
    }
    
    public IEnumerator RecoveryHeart(int remainSeconds, Action finishAction)
    {
        remainSeconds = Mathf.Clamp(remainSeconds, 0, RECOVER_SECONDS);
        model.heartRefillTime.Value = remainSeconds;
        while (model.heartRefillTime.Value > 0)
        {
            model.heartRefillTime.Value--;
            yield return new WaitForSeconds(1);
        }

        RestoreOneHeart();
        if (model.heartCount.Value < MAX_HEART_COUNT)
        {
            finishAction?.Invoke();
        }
    }
    
    public void UseHeart()
    {
        if(model.heartCount.Value <= 0) return;
        if (model.heartCount.Value == MAX_HEART_COUNT)
        {
            GameConfig.Data.lastHeartUpdatedTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }
        model.heartCount.Value--;
        GameConfig.Data.heart = model.heartCount.Value;
    }
    
    public void RestoreAllHeart()
    {
        model.heartCount.Value = MAX_HEART_COUNT;
        GameConfig.Data.heart = model.heartCount.Value;
    }
    public void RestoreOneHeart()
    {
        model.heartCount.Value++;
        GameConfig.Data.heart = model.heartCount.Value;
    }
}
