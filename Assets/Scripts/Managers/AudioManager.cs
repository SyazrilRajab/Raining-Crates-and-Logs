using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource musicSource;
    public AudioSource sfxSource;

    void Start()
    {
        
    }

    // ========================
    // Event Subscriptions
    // ========================
    void OnEnable()
    {
        GameEvents.OnGameStart += PlayMusic;
        GameEvents.OnGameOver += StopMusic;
        GameEvents.OnRestart += StopMusic;
        GameEvents.OnPlayerHit += PlayCrashSound;
    }

    void OnDisable()
    {
        GameEvents.OnGameStart -= PlayMusic;
        GameEvents.OnGameOver -= StopMusic;
        GameEvents.OnRestart -= StopMusic;
        GameEvents.OnPlayerHit -= PlayCrashSound;
    }

    void PlayMusic()
    {
        musicSource.Play();
        musicSource.loop = true;
    }

    void StopMusic()
    {
        musicSource.Stop();
    }
    void PlayCrashSound()
    {
        sfxSource.Play();
    }
}