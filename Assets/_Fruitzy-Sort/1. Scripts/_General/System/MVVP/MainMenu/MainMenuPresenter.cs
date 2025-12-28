using System;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuPresenter
{
    private MainMenuModel model;
    private MainMenuScene view;
    
    public MainMenuPresenter(MainMenuModel model, MainMenuScene view)
    {
        this.model = model;
        this.view = view;
        
        model.heartCount.Register(UpdateHeart);
        model.coinCount.Register(UpdateCoin);
        model.heartRefillTime.Register(UpdateHeartTime);
    }

    public void OnFinish()
    {
        model.heartCount.Unregister(UpdateHeart);
        model.coinCount.Unregister(UpdateCoin);
        model.heartRefillTime.Unregister(UpdateHeartTime);
    }
    
    private void UpdateHeart(int count)
    {
        view.UpdateHeart(count);
    }
    private void UpdateCoin(int count)
    {
        view.UpdateCoin(count);
    }
    private void UpdateHeartTime(int count)
    {
        view.UpdateHeartTime(count);
    }
    
}
