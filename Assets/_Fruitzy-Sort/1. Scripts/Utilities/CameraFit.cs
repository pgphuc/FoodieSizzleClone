using System.Collections;
using UnityEngine;

public class CameraFit : MonoBehaviour
{
    [SerializeField] Camera cam;
    [SerializeField] float min = 5f, max = 6.25f;
    private void Start()
    {
        float target = Utilities.GetMapValue((float)Screen.height/ (float)Screen.width, 1920f/1080f , 1600f/720f, min, max);
        StartCoroutine(IEFixCamera(5, target));
    }
    private IEnumerator IEFixCamera(float start, float target)
    {
        yield return null;
        float time = 0;
        while (time < 0.2f)
        {
            time += Time.deltaTime;
            if (time >= 0.2f) time = 0.2f;
            cam.orthographicSize = Mathf.Lerp(start, target, time / 0.2f);
        }
    }


    
}
