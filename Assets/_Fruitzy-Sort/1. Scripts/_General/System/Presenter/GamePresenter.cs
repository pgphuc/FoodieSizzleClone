using System;
using System.Collections.Generic;
using UnityEngine;

public class GamePresenter
{
    private InGameModel model;
    private GameplayScene view;
    
    private Dictionary<EBooster, Action<int>> boosterHandlers = new ();
    public GamePresenter(InGameModel model, GameplayScene view)
    {
        this.model = model;
        this.view = view;
        foreach (var item in model.boosterCount)
        {
            EBooster booster = item.Key;
            Action<int> handler = value => UpdateBoosterCount(booster, value);
            boosterHandlers[booster] = handler;
            item.Value.Register(handler);
        }
        model.countDownTime.Register(UpdateCountDownTime);
        model.sortedSetCount.Register(UpdateSortedSetCount);
        model.maxSetCount.Register(UpdateMaxSetCount);
        model.comboCount.Register(UpdateComboCount);
        model.comboTime.Register(UpdateComboTime);
        model.maxComboTime.Register(UpdateMaxComboTime);
    }

    public void OnFinishLevel()
    {
        foreach (var item in model.boosterCount)
        {
            EBooster booster = item.Key;
            if (boosterHandlers.TryGetValue(booster, out var handler))
            {
                item.Value.Unregister(handler);
            }
        }
        model.countDownTime.Unregister(UpdateCountDownTime);
        model.sortedSetCount.Unregister(UpdateSortedSetCount);
        model.maxSetCount.Unregister(UpdateMaxSetCount);
        model.comboCount.Unregister(UpdateComboCount);
        model.comboTime.Unregister(UpdateComboTime);
        model.maxComboTime.Unregister(UpdateMaxComboTime);
    }
    private void UpdateBoosterCount(EBooster booster, int count)
    {
        view.UpdateBoosterCount(booster, count);
    }
    private void UpdateCountDownTime(int seconds)
    {
        view.UpdateTime(seconds);
    }
    private void UpdateSortedSetCount(int count)
    {
        view.UpdateSortedSetCount(count);
    }

    private void UpdateMaxSetCount(int count)
    {
        view.UpdateMaxSetCount(count);
    }
    private void UpdateComboCount(int count)
    {
        view.UpdateComboCount(count);
    }

    private void UpdateComboTime(float time)
    {
        view.UpdateComboTime(time);
    }

    private void UpdateMaxComboTime(float time)
    {
        view.UpdateMaxComboTime(time);
    }
    
}
