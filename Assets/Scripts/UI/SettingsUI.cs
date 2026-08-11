using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    //---------------------------------
    // AUDIO
    //---------------------------------

    [Header("Audio")]

    [SerializeField]
    private Slider musicSlider;

    [SerializeField]
    private Slider sfxSlider;



    //---------------------------------
    // GRAPHICS
    //---------------------------------

    [Header("Graphics")]

    [SerializeField]
    private TMP_Dropdown graphicsDropdown;

    [SerializeField]
    private TMP_Dropdown fpsDropdown;



    //---------------------------------
    // CONTROLS
    //---------------------------------

    [Header("Controls")]

    [SerializeField]
    private TMP_Dropdown controlDropdown;

    [SerializeField]
    private Slider sensitivitySlider;

    [SerializeField]
    private Toggle vibrationToggle;



    //---------------------------------
    // VARIABLES
    //---------------------------------

    private bool isLoading;



    //---------------------------------
    // UNITY
    //---------------------------------

    private void Start()
    {
        LoadSettings();
    }



    //---------------------------------
    // LOAD SETTINGS
    //---------------------------------

    public void LoadSettings()
    {
        if (SettingsManager.Instance == null)
            return;


        isLoading = true;


        if (musicSlider != null)
        {
            musicSlider.value =
                SettingsManager.Instance
                .MusicVolume;
        }


        if (sfxSlider != null)
        {
            sfxSlider.value =
                SettingsManager.Instance
                .SFXVolume;
        }


        if (graphicsDropdown != null)
        {
            graphicsDropdown.value =
                SettingsManager.Instance
                .GraphicsQuality;
        }


        if (controlDropdown != null)
        {
            controlDropdown.value =
                SettingsManager.Instance
                .ControlType;
        }


        if (sensitivitySlider != null)
        {
            sensitivitySlider.value =
                SettingsManager.Instance
                .Sensitivity;
        }


        if (vibrationToggle != null)
        {
            vibrationToggle.isOn =
                SettingsManager.Instance
                .VibrationEnabled;
        }


        SetFPSDropdown();


        isLoading = false;
    }



    //---------------------------------
    // AUDIO
    //---------------------------------

    public void SetMusicVolume(
        float value)
    {
        if (isLoading)
            return;


        SettingsManager.Instance?.
            SetMusicVolume(value);
    }


    public void SetSFXVolume(
        float value)
    {
        if (isLoading)
            return;


        SettingsManager.Instance?.
            SetSFXVolume(value);
    }



    //---------------------------------
    // GRAPHICS
    //---------------------------------

    public void SetGraphicsQuality(
        int value)
    {
        if (isLoading)
            return;


        SettingsManager.Instance?.
            SetGraphicsQuality(value);
    }


    public void SetTargetFPS(
        int value)
    {
        if (isLoading)
            return;


        int fps = 60;


        switch (value)
        {
            case 0:

                fps = 30;
                break;


            case 1:

                fps = 60;
                break;


            case 2:

                fps = 120;
                break;


            default:

                fps = 60;
                break;
        }


        SettingsManager.Instance?.
            SetTargetFPS(fps);
    }



    //---------------------------------
    // CONTROLS
    //---------------------------------

    public void SetControlType(
        int value)
    {
        if (isLoading)
            return;


        SettingsManager.Instance?.
            SetControlType(value);
    }


    public void SetSensitivity(
        float value)
    {
        if (isLoading)
            return;


        SettingsManager.Instance?.
            SetSensitivity(value);
    }


    public void SetVibration(
        bool value)
    {
        if (isLoading)
            return;


        SettingsManager.Instance?.
            SetVibration(value);
    }



    //---------------------------------
    // RESET
    //---------------------------------

    public void ResetSettings()
    {
        SettingsManager.Instance?.
            ResetSettings();


        LoadSettings();
    }



    //---------------------------------
    // CLOSE
    //---------------------------------

    public void CloseSettings()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance
                .HideSettings();
        }
    }



    //---------------------------------
    // FPS
    //---------------------------------

    private void SetFPSDropdown()
    {
        if (fpsDropdown == null)
            return;


        int fps =
            SettingsManager.Instance
            .TargetFPS;


        switch (fps)
        {
            case 30:

                fpsDropdown.value = 0;
                break;


            case 60:

                fpsDropdown.value = 1;
                break;


            case 120:

                fpsDropdown.value = 2;
                break;


            default:

                fpsDropdown.value = 1;
                break;
        }
    }



    //---------------------------------
    // UTILITIES
    //---------------------------------

    public void ReloadSettings()
    {
        LoadSettings();
    }
}