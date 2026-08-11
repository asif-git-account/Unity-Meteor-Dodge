using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField]
    private GameObject settingsPanel;


    [SerializeField]
    private GameObject creditsPanel;


    [SerializeField]
    private GameObject tutorialPanel;



    //---------------------------------
    // UNITY
    //---------------------------------


    private void Start()
    {
        InitializeUI();
    }


    private void InitializeUI()
    {
        HideAllPanels();
    }



    //---------------------------------
    // SETTINGS
    //---------------------------------


    public void ShowSettings()
    {
        SetPanelState(
            settingsPanel,
            true);
    }


    public void HideSettings()
    {
        SetPanelState(
            settingsPanel,
            false);
    }



    //---------------------------------
    // CREDITS
    //---------------------------------


    public void ShowCredits()
    {
        SetPanelState(
            creditsPanel,
            true);
    }


    public void HideCredits()
    {
        SetPanelState(
            creditsPanel,
            false);
    }



    //---------------------------------
    // TUTORIAL
    //---------------------------------


    public void ShowTutorial()
    {
        SetPanelState(
            tutorialPanel,
            true);
    }


    public void HideTutorial()
    {
        SetPanelState(
            tutorialPanel,
            false);
    }



    //---------------------------------
    // PANELS
    //---------------------------------


    public void HideAllPanels()
    {
        HideSettings();

        HideCredits();

        HideTutorial();
    }



    //---------------------------------
    // GAME FLOW
    //---------------------------------


    public void PlayGame()
    {
        if (GameManager.Instance == null)
            return;


        AudioManager.Instance?.
            PlayButtonSound();


        GameManager.Instance
            .StartGame();
    }


    public void QuitGame()
    {
        if (GameManager.Instance == null)
            return;


        AudioManager.Instance?.
            PlayButtonSound();


        GameManager.Instance
            .QuitGame();
    }



    //---------------------------------
    // FUTURE FEATURES
    //---------------------------------


    public void ShowLeaderboard()
    {

    }


    public void ShowAchievements()
    {

    }


    public void ShowShop()
    {

    }


    public void ShowDailyRewards()
    {

    }



    //---------------------------------
    // UTILITIES
    //---------------------------------


    private void SetPanelState(
        GameObject panel,
        bool state)
    {
        if (panel != null)
        {
            panel.SetActive(state);
        }
    }

}