using UnityEngine;

public class MainMenuModel
{
    public readonly IntReactive heartCount = new();
    public readonly IntReactive coinCount = new();
    public readonly IntReactive heartRefillTime = new();
    
    public MainMenuModel()
    {
        heartCount.Value = GameConfig.Data.heart;
        coinCount.Value = GameConfig.Data.coin;
        heartRefillTime.Value = 60 * 20;//20 minutes
    }
}
