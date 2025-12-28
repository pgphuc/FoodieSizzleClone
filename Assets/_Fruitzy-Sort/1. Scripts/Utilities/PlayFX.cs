using UnityEngine;

public class PlayFX : MonoBehaviour
{
    [SerializeField] ParticleSystem vfx;
    [SerializeField] AudioClip audioClip;

    public void Play()
    {
        //Debug.Log("VFXPlay");
        
        vfx.Stop();
        vfx.Play();
        if(audioClip != null) SoundManager.Instance.PlayFX(audioClip);
    }

    public void Play(float time)
    {
        CancelInvoke(nameof(Play));
        Invoke(nameof(Play), time);
    }
    public void PlayLoop()
    {
        vfx.Stop();
        vfx.Play();
        if(audioClip != null) SoundManager.Instance.PlayFX(audioClip, true);
    }

    public void Stop()
    {
        vfx.Stop();
        if(audioClip != null) SoundManager.Instance.StopFX(audioClip);
    }
}
