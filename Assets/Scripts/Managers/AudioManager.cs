using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;


    //---------------------------------
    // AUDIO SOURCES
    //---------------------------------

    [Header("Audio Sources")]

    [SerializeField]
    private AudioSource musicSource;

    [SerializeField]
    private AudioSource sfxSource;



    //---------------------------------
    // PLAYER
    //---------------------------------

    [Header("Player")]

    [SerializeField]
    private AudioClip playerHit;

    [SerializeField]
    private AudioClip swipeSound;

    [SerializeField]
    private AudioClip boostSound;



    //---------------------------------
    // METEORS
    //---------------------------------

    [Header("Meteor")]

    [SerializeField]
    private AudioClip normalMeteorImpact;

    [SerializeField]
    private AudioClip fastMeteorImpact;

    [SerializeField]
    private AudioClip giantMeteorImpact;

    [SerializeField]
    private AudioClip splitMeteorImpact;

    [SerializeField]
    private AudioClip warning;



    //---------------------------------
    // POWER UPS
    //---------------------------------

    [Header("Power Ups")]

    [SerializeField]
    private AudioClip powerUp;



    //---------------------------------
    // UI
    //---------------------------------

    [Header("UI")]

    [SerializeField]
    private AudioClip buttonClick;

    [SerializeField]
    private AudioClip gameOver;

    [SerializeField]
    private AudioClip victory;



    //---------------------------------
    // MUSIC
    //---------------------------------

    [Header("Music")]

    [SerializeField]
    private AudioClip gameplayMusic;

    [SerializeField]
    private AudioClip menuMusic;



    //---------------------------------
    // UNITY
    //---------------------------------

    private void Awake()
    {
        if (Instance != null &&
            Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }



    //---------------------------------
    // SFX
    //---------------------------------

    public void PlaySound(
        AudioClip clip)
    {
        if (clip == null)
            return;

        if (sfxSource == null)
            return;

        if (!gameObject.activeInHierarchy)
            return;

        sfxSource.PlayOneShot(clip);
    }



    //---------------------------------
    // MUSIC
    //---------------------------------

    public void PlayMusic(
        AudioClip clip,
        bool loop = true)
    {
        if (clip == null)
            return;

        if (musicSource == null)
            return;

        if (musicSource.clip == clip &&
            musicSource.isPlaying)
        {
            return;
        }

        musicSource.Stop();

        musicSource.clip = clip;

        musicSource.loop = loop;

        musicSource.Play();
    }


    public void StopMusic()
    {
        if (musicSource == null)
            return;

        musicSource.Stop();
    }


    public void PauseMusic()
    {
        if (musicSource == null)
            return;

        musicSource.Pause();
    }


    public void ResumeMusic()
    {
        if (musicSource == null)
            return;

        musicSource.UnPause();
    }



    //---------------------------------
    // VOLUME
    //---------------------------------

    public void SetMusicVolume(
        float volume)
    {
        if (musicSource == null)
            return;

        musicSource.volume =
            Mathf.Clamp01(volume);
    }


    public void SetSFXVolume(
        float volume)
    {
        if (sfxSource == null)
            return;

        sfxSource.volume =
            Mathf.Clamp01(volume);
    }



    //---------------------------------
    // PLAYER
    //---------------------------------

    public void PlayPlayerHit()
    {
        PlaySound(playerHit);
    }


    public void PlaySwipe()
    {
        PlaySound(swipeSound);
    }


    public void PlayBoost()
    {
        PlaySound(boostSound);
    }



    //---------------------------------
    // METEORS
    //---------------------------------

    public void PlayNormalMeteor()
    {
        PlaySound(normalMeteorImpact);
    }


    public void PlayFastMeteor()
    {
        PlaySound(fastMeteorImpact);
    }


    public void PlayGiantMeteor()
    {
        PlaySound(giantMeteorImpact);
    }


    public void PlaySplitMeteor()
    {
        PlaySound(splitMeteorImpact);
    }


    public void PlayWarning()
    {
        PlaySound(warning);
    }



    //---------------------------------
    // POWER UPS
    //---------------------------------

    public void PlayPowerUp()
    {
        PlaySound(powerUp);
    }



    //---------------------------------
    // UI
    //---------------------------------

    public void PlayButtonSound()
    {
        PlaySound(buttonClick);
    }


    public void PlayGameOver()
    {
        PlaySound(gameOver);
    }


    public void PlayVictory()
    {
        PlaySound(victory);
    }



    //---------------------------------
    // DEFAULT MUSIC
    //---------------------------------

    public void PlayGameplayMusic()
    {
        PlayMusic(
            gameplayMusic);
    }


    public void PlayMenuMusic()
    {
        PlayMusic(
            menuMusic);
    }
}