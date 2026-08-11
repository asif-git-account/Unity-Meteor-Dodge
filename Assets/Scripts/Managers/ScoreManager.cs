using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;


    //---------------------------------
    // PLAYER PREFS
    //---------------------------------


    private const string BEST_SCORE_KEY =
        "BestScore";



    //---------------------------------
    // SCORE SETTINGS
    //---------------------------------


    [Header("Score")]
    [SerializeField]
    private float scoreSpeed = 10f;



    private float score;

    private int scoreMultiplier = 1;



    //---------------------------------
    // PROPERTIES
    //---------------------------------


    public int CurrentScore =>
        Mathf.FloorToInt(score);


    public int BestScore =>

        PlayerPrefs.GetInt(
        BEST_SCORE_KEY,
        0);


    public int CurrentMultiplier =>
        scoreMultiplier;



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


    private void Update()
    {
        if (!CanUpdate())
            return;


        UpdateScore();
    }



    //---------------------------------
    // VALIDATION
    //---------------------------------


    private bool CanUpdate()
    {
        if (GameManager.Instance == null)
            return true;


        return GameManager.Instance
            .IsGameplay;
    }



    //---------------------------------
    // SCORE
    //---------------------------------


    private void UpdateScore()
    {
        score +=

            Time.deltaTime *

            scoreSpeed *

            scoreMultiplier;


        if (UIManager.Instance != null)
        {
            UIManager.Instance
                .UpdateScore(
                CurrentScore);
        }
    }


    public void AddScore(
        int value)
    {
        score += value;


        if (UIManager.Instance != null)
        {
            UIManager.Instance
                .UpdateScore(
                CurrentScore);
        }
    }



    //---------------------------------
    // MULTIPLIERS
    //---------------------------------


    public void SetMultiplier(
        int multiplier)
    {
        scoreMultiplier =

            Mathf.Max(
            1,
            multiplier);
    }


    public void ResetMultiplier()
    {
        scoreMultiplier = 1;
    }



    //---------------------------------
    // BEST SCORE
    //---------------------------------


    public void SaveBestScore()
    {
        if (CurrentScore <=
            BestScore)
        {
            return;
        }


        PlayerPrefs.SetInt(

            BEST_SCORE_KEY,

            CurrentScore);


        PlayerPrefs.Save();
    }



    //---------------------------------
    // RESET
    //---------------------------------


    public void ResetScore()
    {
        score = 0f;

        scoreMultiplier = 1;


        if (UIManager.Instance != null)
        {
            UIManager.Instance
                .UpdateScore(0);
        }
    }



    //---------------------------------
    // UTILITIES
    //---------------------------------


    public bool HasNewBestScore()
{
      return
      CurrentScore>=
      BestScore;
}


    public float GetRawScore()
    {
        return score;
    }



}