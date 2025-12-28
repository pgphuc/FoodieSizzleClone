using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : Singleton<SoundManager>
{
    Dictionary<AudioClip, AudioSource> sources = new Dictionary<AudioClip, AudioSource>();
    [SerializeField] AudioClip[] audioClips;
    bool isTurnOn = true;
    float time;
    public bool IsEmpty => audioClips.Length == 0;

    public void SetSound(bool on)
    {
        isTurnOn = on;
    }
  
    public void PlayFX<T>(T t, bool loop = false) where T : System.Enum
    {
        if(IsEmpty) return;

        int index = (int)(object)t;
        PlayFX(audioClips[index], loop);
    }

    public void PlayFX<T>(T t, float delay) where T : System.Enum
    {
        if(IsEmpty) return;
        StartCoroutine(IEPlayFX(t, delay));
    }

    public bool IsPlaying<T>(T t)
    {
        if(IsEmpty) return false;
        int index = (int)(object)t;
        return sources.ContainsKey(audioClips[index]) && sources[audioClips[index]] != null && sources[audioClips[index]].isPlaying;
    }

    public void StopFX<T>(T t) where T : System.Enum
    {
        if(IsEmpty) return;
        if (isTurnOn)
        {
            int index = (int)(object)t;
            if (sources.ContainsKey(audioClips[index]) && sources[audioClips[index]] != null)
            {
                sources[audioClips[index]].Stop();
            }
        }
    }

    private IEnumerator IEPlayFX<T>(T t, float delay) where T : System.Enum
    {
        yield return new WaitForSeconds(delay);
        PlayFX(t);
    }

    public void PlayFX(AudioClip clip, bool loop = false)
    {
        if(IsEmpty) return;
        if (isTurnOn && time + 0.2f < Time.time)
        {
            if (!sources.ContainsKey(clip) || sources[clip] == null)
            {
                sources[clip] = gameObject.AddComponent<AudioSource>();
                sources[clip].clip = clip;
            }
            if (sources.ContainsKey(clip) && sources[clip] != null)
            {
                sources[clip].loop = loop;
                sources[clip].Play();
            }
        }
    }

    public void PlayFX(AudioClip clip, float delay)
    {
        if(IsEmpty) return;
        StartCoroutine(IEPlayFX(clip, delay));
    }

    private IEnumerator IEPlayFX(AudioClip t, float delay)
    {
        yield return new WaitForSeconds(delay);
        PlayFX(t);
    }

    public void StopFX(AudioClip clip)
    {
        if(IsEmpty) return;
        if (isTurnOn && sources.ContainsKey(clip) && sources[clip] != null)
        {
            sources[clip].Stop();
        }
    }
    
}

public enum ESound
{
    UIButton,
    FruitClickDown,
    SizzleSound,
    OnSort,
    WinSound,
    LoseSound,
    ShipperCome,
    ShipperOrder,
    ShipperDone,
    ScissorSound,
}
