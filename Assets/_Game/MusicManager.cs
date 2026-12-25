using UnityEngine;

public sealed class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;
    public float GetTime => GetComponent<AudioSource>().time;
    
    [SerializeField]
    private AudioSource _soundSFX;
    
    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void Play(AudioClip clip)
    {
        if (Stats.Instance.Data[99] == 1)
        {
            clip = Resources.Load<AudioClip>("Speedrun");
        }
        
        if (GetComponent<AudioSource>().clip ==  clip)
            return;

        if (clip == null)
        {
            Stop();
            return;
        }
        
        GetComponent<AudioSource>().clip = clip;
        GetComponent<AudioSource>().Play();
    }

    public void Stop()
    {
        GetComponent<AudioSource>().Stop();
        GetComponent<AudioSource>().clip = null;
    }
    
    public void SetTime(float time)
    {
        GetComponent<AudioSource>().time = time;
    }

    public void PlaySound(AudioClip sfx)
    {
        _soundSFX.clip = sfx;
        _soundSFX.Play();
    }
}
