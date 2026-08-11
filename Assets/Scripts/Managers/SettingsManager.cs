using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance;


    //---------------------------------
    // PLAYER PREF KEYS
    //---------------------------------

    private const string MUSIC_KEY = "MusicVolume";

    private const string SFX_KEY = "SFXVolume";

    private const string FPS_KEY = "TargetFPS";

    private const string QUALITY_KEY = "GraphicsQuality";

    private const string CONTROL_KEY = "ControlType";

    private const string VIBRATION_KEY = "Vibration";

    private const string SENSITIVITY_KEY = "Sensitivity";



    //---------------------------------
    // PROPERTIES
    //---------------------------------

    public float MusicVolume
    { get; private set; }


    public float SFXVolume
    { get; private set; }


    public int TargetFPS
    { get; private set; }


    public int GraphicsQuality
    { get; private set; }


    public int ControlType
    { get; private set; }


    public bool VibrationEnabled
    { get; private set; }


    public float Sensitivity
    { get; private set; }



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

        DontDestroyOnLoad(
            gameObject);


        LoadSettings();

        ApplySettings();
    }



    //---------------------------------
    // AUDIO
    //---------------------------------

    public void SetMusicVolume(
        float volume)
    {
        MusicVolume =
            Mathf.Clamp01(volume);


        AudioManager.Instance?.
            SetMusicVolume(
            MusicVolume);


        SaveSettings();
    }


    public void SetSFXVolume(
        float volume)
    {
        SFXVolume =
            Mathf.Clamp01(volume);


        AudioManager.Instance?.
            SetSFXVolume(
            SFXVolume);


        SaveSettings();
    }



    //---------------------------------
    // GRAPHICS
    //---------------------------------

    public void SetGraphicsQuality(
        int quality)
    {
        GraphicsQuality =
            quality;


        QualitySettings
            .SetQualityLevel(
            GraphicsQuality);


        SaveSettings();
    }



    //---------------------------------
    // FPS
    //---------------------------------

    public void SetTargetFPS(
        int fps)
    {
        TargetFPS = fps;


        Application
            .targetFrameRate =
            TargetFPS;


        SaveSettings();
    }



    //---------------------------------
    // CONTROLS
    //---------------------------------

    public void SetControlType(
        int type)
    {
        ControlType = type;

        SaveSettings();
    }



    //---------------------------------
    // VIBRATION
    //---------------------------------

    public void SetVibration(
        bool enabled)
    {
        VibrationEnabled =
            enabled;

        SaveSettings();
    }



    //---------------------------------
    // SENSITIVITY
    //---------------------------------

    public void SetSensitivity(
        float value)
    {
        Sensitivity =
            Mathf.Clamp(
            value,
            0.5f,
            2f);


        SaveSettings();
    }



    //---------------------------------
    // SAVE
    //---------------------------------

    public void SaveSettings()
    {
        PlayerPrefs
            .SetFloat(
            MUSIC_KEY,
            MusicVolume);


        PlayerPrefs
            .SetFloat(
            SFX_KEY,
            SFXVolume);


        PlayerPrefs
            .SetInt(
            FPS_KEY,
            TargetFPS);


        PlayerPrefs
            .SetInt(
            QUALITY_KEY,
            GraphicsQuality);


        PlayerPrefs
            .SetInt(
            CONTROL_KEY,
            ControlType);


        PlayerPrefs
            .SetInt(
            VIBRATION_KEY,
            VibrationEnabled
            ? 1 : 0);


        PlayerPrefs
            .SetFloat(
            SENSITIVITY_KEY,
            Sensitivity);


        PlayerPrefs.Save();
    }



    //---------------------------------
    // LOAD
    //---------------------------------

    public void LoadSettings()
    {
        MusicVolume =
            PlayerPrefs.GetFloat(
            MUSIC_KEY,
            1f);


        SFXVolume =
            PlayerPrefs.GetFloat(
            SFX_KEY,
            1f);


        TargetFPS =
            PlayerPrefs.GetInt(
            FPS_KEY,
            60);


        GraphicsQuality =
            PlayerPrefs.GetInt(
            QUALITY_KEY,
            2);


        ControlType =
            PlayerPrefs.GetInt(
            CONTROL_KEY,
            0);


        VibrationEnabled =

            PlayerPrefs.GetInt(
            VIBRATION_KEY,
            1) == 1;


        Sensitivity =
            PlayerPrefs.GetFloat(
            SENSITIVITY_KEY,
            1f);
    }



    //---------------------------------
    // APPLY
    //---------------------------------

    public void ApplySettings()
    {
        Application
            .targetFrameRate =
            TargetFPS;


        QualitySettings
            .SetQualityLevel(
            GraphicsQuality);


        AudioManager.Instance?.
            SetMusicVolume(
            MusicVolume);


        AudioManager.Instance?.
            SetSFXVolume(
            SFXVolume);
    }



    //---------------------------------
    // RESET
    //---------------------------------

    public void ResetSettings()
    {
        PlayerPrefs
            .DeleteKey(
            MUSIC_KEY);


        PlayerPrefs
            .DeleteKey(
            SFX_KEY);


        PlayerPrefs
            .DeleteKey(
            FPS_KEY);


        PlayerPrefs
            .DeleteKey(
            QUALITY_KEY);


        PlayerPrefs
            .DeleteKey(
            CONTROL_KEY);


        PlayerPrefs
            .DeleteKey(
            VIBRATION_KEY);


        PlayerPrefs
            .DeleteKey(
            SENSITIVITY_KEY);


        LoadSettings();

        ApplySettings();

        SaveSettings();
    }



    //---------------------------------
    // UTILITIES
    //---------------------------------

    public bool IsVibrationEnabled()
    {
        return VibrationEnabled;
    }


    public bool IsMobileControls()
    {
        return ControlType == 1;
    }
}