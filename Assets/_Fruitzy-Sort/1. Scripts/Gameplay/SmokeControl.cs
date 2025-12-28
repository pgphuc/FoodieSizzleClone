using UnityEngine;

public class SmokeControl
{
    private TrayBase[] trays;
    private PlayFX smokeFX;
    public SmokeControl(TrayBase[] trays, PlayFX smokeFX)
    {
        this.trays = trays;
        this.smokeFX = smokeFX;
    }

    public void SmokeRandomly()
    {
        int index = -1;
        Vector3 vfxPoint = Vector3.zero;
        while (true)
        {
            index = Utilities.RandomInt(0, trays.Length);
            if (trays[index].IsType(ETray.Normal) || trays[index].IsType(ETray.IsCovered) ||
                trays[index].IsType(ETray.Chocolate))
            {
                vfxPoint = trays[index].GetRandomPosition();
                break;
            }
        }
        smokeFX.transform.position = vfxPoint;
        smokeFX.Play();
    }
}
