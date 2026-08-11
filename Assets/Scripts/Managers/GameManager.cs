using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;


    [Header("Game State")]
    [SerializeField]
    private GameState currentState =
        GameState.MainMenu;


    [Header("Scenes")]
    [SerializeField]
    private string mainMenuScene =
        "MainMenu";

    [SerializeField]
    private string gameplayScene =
        "Gameplay";



    //---------------------------------
    // PROPERTIES
    //---------------------------------


    public GameState CurrentState =>
        currentState;


    public bool IsGameplay =>
        currentState ==
        GameState.Gameplay;


    public bool IsPaused =>
        currentState ==
        GameState.Pause;


    public bool IsGameOver =>
        currentState ==
        GameState.GameOver;


    public bool IsVictory =>
        currentState ==
        GameState.Victory;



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
        InitializeGameState();



        ApplyState();
    }


    private void OnEnable()
    {
        SubscribeInputs();
    }


    private void OnDisable()
    {
        UnSubscribeInputs();
    }



    //---------------------------------
    // INITIALIZATION
    //---------------------------------


    private void InitializeGameState()
    {
        string currentScene =
            SceneManager
            .GetActiveScene()
            .name;


        if (currentScene ==
            gameplayScene)
        {
            currentState =
                GameState.Gameplay;
        }

        else if (currentScene ==
                 mainMenuScene)
        {
            currentState =
                GameState.MainMenu;
        }
    }



    //---------------------------------
    // INPUTS
    //---------------------------------


    private void SubscribeInputs()
    {
        if (InputManager.Instance == null)
            return;


        InputManager.Instance
            .OnPause +=
            HandlePauseInput;
    }


    private void UnSubscribeInputs()
    {
        if (InputManager.Instance == null)
            return;


        InputManager.Instance
            .OnPause -=
            HandlePauseInput;
    }



    //---------------------------------
    // STATES
    //---------------------------------


    public void ChangeState(
        GameState newState)
    {
        currentState = newState;

        ApplyState();
    }


    private void ApplyState()
    {
        switch (currentState)
        {
            case GameState.MainMenu:

                Time.timeScale = 1f;

                AudioManager.Instance?.
                PlayMenuMusic();

                break;


            case GameState.Loading:

                Time.timeScale = 1f;

                break;


            case GameState.Gameplay:

                HandleGameplay();

                break;


            case GameState.Pause:

                HandlePause();

                break;


            case GameState.GameOver:

                HandleGameOver();

                break;


            case GameState.Victory:

                HandleVictory();

                break;
        }
    }



    //---------------------------------
    // GAMEPLAY
    //---------------------------------


    private void HandleGameplay()
    {
        Time.timeScale = 1f;


        if (UIManager.Instance != null)
        {
            UIManager.Instance
                .HidePause();
        }


        if (InputManager.Instance != null)
        {
            InputManager.Instance
                .EnableGameplay();
        }


        // NEW

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance
                .ResumeMusic();

            AudioManager.Instance
                .PlayGameplayMusic();
        }
    }



    //---------------------------------
    // PAUSE
    //---------------------------------


    private void HandlePause()
    {
        Time.timeScale = 0f;


        if (InputManager.Instance != null)
        {
            InputManager.Instance
                .DisableGameplay();
        }


        if (UIManager.Instance != null)
        {
            UIManager.Instance
                .ShowPause();
        }


        // NEW

        AudioManager.Instance?.
            PauseMusic();
    }



    //---------------------------------
    // GAME OVER
    //---------------------------------


    private void HandleGameOver()
    {
        Time.timeScale = 0f;


        if (InputManager.Instance != null)
        {
            InputManager.Instance
                .DisableGameplay();
        }


        if (UIManager.Instance != null)
        {
            UIManager.Instance
                .ShowGameOver();
        }


        // NEW

        AudioManager.Instance?.
            StopMusic();


        AudioManager.Instance?.
            PlayGameOver();
    }



    //---------------------------------
    // VICTORY
    //---------------------------------


    private void HandleVictory()
    {
        Time.timeScale = 0f;


        if (InputManager.Instance != null)
        {
            InputManager.Instance
                .DisableGameplay();
        }


        if (UIManager.Instance != null)
        {
            UIManager.Instance
                .ShowVictory();
        }


        // NEW

        AudioManager.Instance?.
            StopMusic();


        AudioManager.Instance?.
            PlayVictory();
    }



    //---------------------------------
    // PAUSE INPUT
    //---------------------------------


    private void HandlePauseInput()
    {
        if (currentState ==
            GameState.Gameplay)
        {
            PauseGame();
        }

        else if (currentState ==
                 GameState.Pause)
        {
            ResumeGame();
        }
    }



    //---------------------------------
    // GAME FLOW
    //---------------------------------


    public void StartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            gameplayScene);
    }


    public void PauseGame()
    {
        if (!IsGameplay)
            return;


        ChangeState(
            GameState.Pause);
    }


    public void ResumeGame()
    {
        if (!IsPaused)
            return;


        ChangeState(
            GameState.Gameplay);
    }


    public void GameOver()
    {
        if (IsGameOver)
            return;


        ScoreManager.Instance
            ?.SaveBestScore();


        ChangeState(
            GameState.GameOver);
    }


    public void Victory()
    {
        if (IsVictory)
            return;


        ChangeState(
            GameState.Victory);
    }



    //---------------------------------
    // SCENE MANAGEMENT
    //---------------------------------


    public void RestartGame()
    {
        Time.timeScale = 1f;

        ResetSystems();


        SceneManager.LoadScene(

            SceneManager
            .GetActiveScene()
            .buildIndex);
    }


    public void LoadGameplay()
    {
        Time.timeScale = 1f;


        SceneManager.LoadScene(
            gameplayScene);
    }


    public void LoadMainMenu()
    {
        Time.timeScale = 1f;


        SceneManager.LoadScene(
            mainMenuScene);
    }



    //---------------------------------
    // RESET SYSTEMS
    //---------------------------------


    private void ResetSystems()
    {
        ScoreManager.Instance
            ?.ResetScore();


        PowerUpManager.Instance
            ?.ResetPowerUps();


        PlayerCamera.Instance
            ?.ResetShake();


        UIManager.Instance
            ?.ResetUI();
    }



    //---------------------------------
    // APPLICATION
    //---------------------------------


    private void OnApplicationPause(
        bool pause)
    {
        if (!pause)
            return;


        if (IsGameplay)
        {
            PauseGame();
        }
    }



    //---------------------------------
    // QUIT
    //---------------------------------


    public void QuitGame()
    {
        Application.Quit();
    }
}