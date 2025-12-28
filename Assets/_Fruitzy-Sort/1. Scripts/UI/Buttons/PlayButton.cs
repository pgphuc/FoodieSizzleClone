using UnityEngine;

public class PlayButton : CustomButton
{
    [SerializeField] private GameObject normal, hard, superHard;

    public void OnInit()
    {
        normal.SetActive(false);
        hard.SetActive(false);
        superHard.SetActive(false);
        switch (GameConfig.Data.levelDifficulty)
        {
            case 1:
                normal.SetActive(true);
                break;
            case 2:
                hard.SetActive(true);
                break;
            case 3:
                superHard.SetActive(true);
                break;
        }
        text.text = "Level " + GameConfig.Data.currentLevel;
    }
}
