using UnityEngine;

public class GameConfig
{
    public static DataConfig Data;
}
public class DataConfig
{
    public int heart = 1;
    public long lastHeartUpdatedTime;
    
    public int coin = 10000;
    
    
    public bool removeAds = false;
    
    
    public int currentLevel = 1;
    public int levelDifficulty;//1 - 2 - 3

    public bool musicOn = true;
    public bool soundOn = true;
    public bool vibrationOn = true;

    public int storageCount = 20;
    public int shuffleCount = 20;
    public int targetCount = 20;
    public int breakerCount = 20;
}