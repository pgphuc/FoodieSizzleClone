using System.Collections.Generic;
using UnityEngine;

public class IceControl
{
    private List<FruitBase> fruits = new();
    private List<FruitBase> displayFruits = new();
    public bool HasDisplayedFruits => displayFruits.Count > 0;
    public void AddIceFruit(FruitBase fruit, bool isDisplayed = false)
    {
        if (isDisplayed)
        {
            displayFruits.Add(fruit);
            if (fruits.Contains(fruit))
            {
                fruits.Remove(fruit);
            }
        }
        else
        {
            fruits.Add(fruit);
        }
    }

    public void CheckIce(TrayBase[] trayArray)
    {
        List<FruitBase> checkFruit = new();
        for (int i = displayFruits.Count - 1; i >= 0; i--)
        {
            displayFruits[i].OnCheckIce();
            if (!displayFruits[i].isIced)
            {
                checkFruit.Add(displayFruits[i]);
                displayFruits.RemoveAt(i);
            }
        }

        

        if (checkFruit.Count <= 0) return;
        foreach (TrayBase tray in trayArray)
            foreach(FruitBase fruit in checkFruit)
                tray.CheckIce(fruit);
    }

    public void OnShuffle(List<FruitBase> displayed, List<FruitBase> hidden)
    {
        fruits.Clear();
        displayFruits.Clear();
        foreach (FruitBase fruit in displayed)
        {
            if (fruit.isIced)
            {
                displayFruits.Add(fruit);
            }
        }

        foreach (FruitBase fruit in hidden)
        {
            if (fruit.isIced)
            {
                fruits.Add(fruit);
            }
        }
    }

    public List<FruitBase> GetIceList()
    {
        return displayFruits;
    }
    public void OnScissor(FruitBase fruit, TrayBase[] trayArray)
    {
        if (displayFruits.Contains(fruit))
        {
            displayFruits.Remove(fruit);
        }
        foreach (TrayBase tray in trayArray)
            tray.CheckIce(fruit);
    }

    
}
