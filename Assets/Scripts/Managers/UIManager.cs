using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;


    [Header("HUD")]
    [SerializeField] private GameObject gameplayHUD;


    [Header("Health")]
    [SerializeField] private Image[] hearts;


    [Header("Score")]
    [SerializeField] private TextMeshProUGUI scoreText;



    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;

    [SerializeField] private GameObject settingsPanel;

    [SerializeField] private GameObject gameOverPanel;

    [SerializeField] private GameObject victoryPanel;



    [Header("Game Over")]

    [SerializeField]
    private TextMeshProUGUI currentScoreText;

    [SerializeField]
    private TextMeshProUGUI bestScoreText;

    [SerializeField]
    private GameObject newBestObject;

    //---------------------------------
    // UNITY
    //---------------------------------


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        else
        {
            Destroy(gameObject);
            return;
        }
    }


    private void Start()
    {
        InitializeUI();
    }


    private void InitializeUI()
    {
        HideAllPanels();

        ShowHUD();
    }



    //---------------------------------
    // SCORE
    //---------------------------------


    public void UpdateScore(
        int score)
    {
        if (scoreText == null)
            return;


        scoreText.text =
            score.ToString();
    }



    //---------------------------------
    // HEALTH
    //---------------------------------


    public void UpdateHearts(
        int health)
    {
        if (hearts == null)
            return;


        for (int i = 0;
             i < hearts.Length;
             i++)
        {
            if (hearts[i] == null)
                continue;


            hearts[i].enabled =
                i < health;
        }
    }



    //---------------------------------
    // HUD
    //---------------------------------


    public void ShowHUD()
    {
        SetActive(
            gameplayHUD,
            true);
    }


    public void HideHUD()
    {
        SetActive(
            gameplayHUD,
            false);
    }



    //---------------------------------
    // PAUSE
    //---------------------------------


    public void ShowPause()
    {
        HideHUD();

        SetActive(
            pausePanel,
            true);
    }


    public void HidePause()
    {
        SetActive(
            pausePanel,
            false);

        ShowHUD();
    }



    //---------------------------------
    // SETTINGS
    //---------------------------------


    public void ShowSettings()
    {
        HidePause();

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }


    public void HideSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        if (GameManager.Instance != null &&
           GameManager.Instance.IsPaused)
        {
            ShowPause();
        }
    }



    //---------------------------------
    // GAME OVER
    //---------------------------------


    public void ShowGameOver()
    {
        HideHUD();


        UpdateGameOverUI();


        if (gameOverPanel != null)
        {
            gameOverPanel
            .SetActive(true);
        }
    }


    public void HideGameOver()
    {
        SetActive(
            gameOverPanel,
            false);
    }



    //---------------------------------
    // VICTORY
    //---------------------------------


    public void ShowVictory()
    {
        HideHUD();

        SetActive(
            victoryPanel,
            true);
    }


    public void HideVictory()
    {
        SetActive(
            victoryPanel,
            false);
    }



    //---------------------------------
    // PANELS
    //---------------------------------


    public void HideAllPanels()
    {
        SetActive(
            pausePanel,
            false);

        SetActive(
            settingsPanel,
            false);

        SetActive(
            gameOverPanel,
            false);

        SetActive(
            victoryPanel,
            false);
    }


    public void HideEverything()
    {
        HideHUD();

        HideAllPanels();
    }



    //---------------------------------
    // UTILITIES
    //---------------------------------


    private void SetActive(
        GameObject panel,
        bool value)
    {
        if (panel != null)
        {
            panel.SetActive(
                value);
        }
    }


    public void UpdateGameOverUI()
    {
        if (ScoreManager.Instance == null)
            return;


        currentScoreText.text =
        ScoreManager.Instance
        .CurrentScore.ToString();


        bestScoreText.text =
        ScoreManager.Instance
        .BestScore.ToString();
    }

    public void ResetUI()
    {
        HideAllPanels();

        ShowHUD();

        UpdateScore(0);
    }

}