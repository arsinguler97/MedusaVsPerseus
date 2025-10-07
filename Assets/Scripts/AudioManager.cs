using UnityEngine;

public class AudioManager : Singleton<AudioManager>
{
    private float _currentVolume = 1f;
    [SerializeField] private AudioSource bgMusic;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (bgMusic != null && !bgMusic.isPlaying)
        {
            bgMusic.loop = true;
            bgMusic.Play();
        }

        _currentVolume = PlayerPrefs.GetFloat("MasterVolumeValue", 1f);
        AudioListener.volume = _currentVolume;
    }

    public void SetMasterVolume(float value)
    {
        _currentVolume = Mathf.Clamp01(value);
        AudioListener.volume = _currentVolume;
    }

    public void ChangeMusic(AudioClip newClip)
    {
        if (bgMusic == null) return;
        if (bgMusic.clip == newClip) return;

        bgMusic.Stop();
        bgMusic.clip = newClip;
        bgMusic.Play();
    }
}