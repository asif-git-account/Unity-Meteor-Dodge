using System.Collections;
using UnityEngine;

public class LaneWarningManager : MonoBehaviour
{
    public static LaneWarningManager Instance;


    [Header("Lane Warnings")]
    [SerializeField]
    private GameObject[] laneWarnings;


    [Header("Blink Settings")]
    [SerializeField]
    private float blinkInterval = 0.15f;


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


        HideAllWarnings();
    }



    //---------------------------------
    // PUBLIC METHODS
    //---------------------------------


    public void ShowWarning(
        int lane,
        float duration)
    {
        if (!IsValidLane(lane))
            return;


        StartCoroutine(
            WarningRoutine(
                lane,
                duration));
    }



    public void HideWarning(int lane)
    {
        if (!IsValidLane(lane))
            return;


        laneWarnings[lane]
            .SetActive(false);
    }



    public void HideAllWarnings()
    {
        foreach (GameObject warning
            in laneWarnings)
        {
            if (warning != null)
            {
                warning.SetActive(false);
            }
        }
    }



    //---------------------------------
    // WARNING EFFECT
    //---------------------------------


    private IEnumerator WarningRoutine(
        int lane,
        float duration)
    {
        GameObject warning =
            laneWarnings[lane];


        if (warning == null)
            yield break;


        float timer = 0f;


        while (timer < duration)
        {
            warning.SetActive(
                !warning.activeSelf);


            yield return new WaitForSeconds(
                blinkInterval);


            timer += blinkInterval;
        }


        warning.SetActive(false);
    }



    //---------------------------------
    // VALIDATION
    //---------------------------------


    private bool IsValidLane(
        int lane)
    {
        if (laneWarnings == null)
            return false;


        if (lane < 0)
            return false;


        if (lane >= laneWarnings.Length)
            return false;


        return true;
    }



    //---------------------------------
    // UTILITIES
    //---------------------------------


    public int GetLaneCount()
    {
        if (laneWarnings == null)
            return 0;


        return laneWarnings.Length;
    }

}