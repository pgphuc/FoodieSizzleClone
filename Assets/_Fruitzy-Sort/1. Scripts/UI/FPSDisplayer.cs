using TMPro;
using UnityEngine;

public class FPSDisplayer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI fpsText;
    [SerializeField] private float updateRate = 0.01f;

    private float timer, fps;
    private int frameCount;

    void Update()
    {
        frameCount++;
        timer += Time.unscaledDeltaTime;

        if (timer >= updateRate)
        {
            fps = frameCount / timer;
            fpsText.text = $"FPS: {Mathf.RoundToInt(fps)}";

            frameCount = 0;
            timer = 0f;
        }
    }
}
