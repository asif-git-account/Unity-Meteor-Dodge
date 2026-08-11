using System.Collections.Generic;
using UnityEngine;


public class PowerUpManager : MonoBehaviour
{
    public static PowerUpManager Instance;



    private readonly Dictionary<
        PowerUpType,
        float> activePowerUps =

        new Dictionary<
        PowerUpType,
        float>();



    //---------------------------------
    // SINGLETON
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



    //---------------------------------
    // UPDATE
    //---------------------------------


    private void Update()
    {
        if (!CanUpdate())
            return;


        UpdateTimers();
    }



    private bool CanUpdate()
    {
        if (GameManager.Instance == null)
            return true;


        return GameManager.Instance
            .IsGameplay;
    }



    //---------------------------------
    // ACTIVATION
    //---------------------------------


    public void Activate(
        PowerUpData data)
    {
        if (data == null)
            return;


        activePowerUps
        [data.Type] =

        data.Duration;


        ApplyEffect(data);
    }



    //---------------------------------
    // TIMERS
    //---------------------------------


    private void UpdateTimers()
    {
        List<PowerUpType> expired =
            new List<PowerUpType>();


        foreach (var powerUp
            in activePowerUps)
        {
            activePowerUps
            [powerUp.Key]

            -= Time.deltaTime;


            if (activePowerUps
                [powerUp.Key] <= 0f)
            {
                expired.Add(
                    powerUp.Key);
            }
        }


        foreach (var type
            in expired)
        {
            RemoveEffect(type);

            activePowerUps
            .Remove(type);
        }
    }



    //---------------------------------
    // APPLY EFFECTS
    //---------------------------------


    private void ApplyEffect(
        PowerUpData data)
    {
        switch (data.Type)
        {
            case PowerUpType.Shield:

                break;



            case PowerUpType.Heal:

                ApplyHeal(data);

                break;



            case PowerUpType.Magnet:

                break;



            case PowerUpType.DoubleScore:

                ApplyDoubleScore(
                    data);

                break;



            case PowerUpType.SlowMotion:

                ApplySlowMotion();

                break;



            case PowerUpType.Invincible:

                break;
        }
    }



    //---------------------------------
    // REMOVE EFFECTS
    //---------------------------------


    private void RemoveEffect(
        PowerUpType type)
    {
        switch (type)
        {
            case PowerUpType.DoubleScore:

                ResetScore();

                break;



            case PowerUpType.SlowMotion:

                ResetTimeScale();

                break;
        }
    }



    //---------------------------------
    // HEAL
    //---------------------------------


    private void ApplyHeal(
        PowerUpData data)
    {
        PlayerHealth health =

            FindFirstObjectByType
            <PlayerHealth>();


        if (health == null)
            return;


        health.Heal(
            Mathf.RoundToInt(
            data.Value));
    }



    //---------------------------------
    // DOUBLE SCORE
    //---------------------------------


    private void ApplyDoubleScore(
        PowerUpData data)
    {
        if (ScoreManager.Instance
            == null)
            return;


        ScoreManager.Instance
            .SetMultiplier(

            Mathf.RoundToInt(
            data.Value));
    }


    private void ResetScore()
    {
        if (ScoreManager.Instance
            == null)
            return;


        ScoreManager.Instance
            .SetMultiplier(1);
    }



    //---------------------------------
    // SLOW MOTION
    //---------------------------------


    private void ApplySlowMotion()
    {
        Time.timeScale = 0.5f;
    }


    private void ResetTimeScale()
    {
        Time.timeScale = 1f;
    }



    //---------------------------------
    // UTILITIES
    //---------------------------------


    public bool IsActive(
        PowerUpType type)
    {
        return activePowerUps
            .ContainsKey(type);
    }


    public void ResetPowerUps()
    {
        activePowerUps.Clear();

        Time.timeScale = 1f;


        if (ScoreManager.Instance
            != null)
        {
            ScoreManager.Instance
                .SetMultiplier(1);
        }
    }

}