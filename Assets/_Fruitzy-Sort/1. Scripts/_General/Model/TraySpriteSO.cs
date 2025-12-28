using UnityEngine;

[CreateAssetMenu(fileName = "TraySpriteSO", menuName = "Levels/TraySpriteSO")]
public class TraySpriteSO : ScriptableObject
{
    public Sprite normal;
    public Sprite adTray;
    public Sprite chocolate;
    public Sprite storageOnly;
    public Sprite coverWithCond;
    public Sprite[] adCovers;
}
