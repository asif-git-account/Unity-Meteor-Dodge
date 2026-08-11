using UnityEngine;
using System.Collections;

public class MeteorSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 1f;

    [SerializeField] private float spawnHeight = 15f;

    [SerializeField] private float horizontalOffset = 4f;


    [Header("Warning Meteors")]
    [SerializeField] private float warningDuration = 1f;


    [Header("Lane Positions")]
    [SerializeField]
    private float[] lanes =
    {
        -6f,
        -3f,
         0f,
         3f,
         6f
    };


    private float spawnTimer;



    private void Update()
    {
        if (!CanSpawn())
            return;


        spawnTimer += Time.deltaTime;


        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;

            SpawnMeteor();
        }
    }



    //--------------------------------
    // VALIDATION
    //--------------------------------


    private bool CanSpawn()
    {
        if (GameManager.Instance == null)
            return true;


        return GameManager.Instance.IsGameplay;
    }



    //--------------------------------
    // SPAWNING
    //--------------------------------


    private void SpawnMeteor()
    {
        int laneIndex =
            Random.Range(
            0,
            lanes.Length);


        float laneX =
            lanes[laneIndex];


        MeteorType meteorType =
            GetRandomMeteorType();


        if (meteorType ==
            MeteorType.Warning)
        {
            StartCoroutine(
                SpawnWarningMeteor(
                laneIndex,
                laneX));

            return;
        }


        Vector3 spawnPosition =
            new Vector3(

            laneX +

            Random.Range(
            -horizontalOffset,
             horizontalOffset),

            spawnHeight,

            0f);


        SpawnMeteorInstance(
            spawnPosition,
            meteorType);
    }



    //--------------------------------
    // WARNING METEORS
    //--------------------------------


    private IEnumerator SpawnWarningMeteor(
        int laneIndex,
        float laneX)
    {
        if (LaneWarningManager.Instance
            != null)
        {
            LaneWarningManager
                .Instance
                .ShowWarning(

                laneIndex,

                warningDuration);
        }


        yield return new WaitForSeconds(
            warningDuration);


        if (!CanSpawn())
            yield break;


        Vector3 spawnPosition =
            new Vector3(

            laneX,

            spawnHeight,

            0f);


        SpawnMeteorInstance(

            spawnPosition,

            MeteorType.Fast);
    }



    //--------------------------------
    // METEOR INITIALIZATION
    //--------------------------------


    private void SpawnMeteorInstance(
        Vector3 position,
        MeteorType meteorType)
    {
        if (PoolManager.Instance == null)
            return;


        GameObject meteor =

            PoolManager.Instance
            .Get("Obstacle");


        if (meteor == null)
            return;


        meteor.transform.position =
            position;


        meteor.transform.rotation =
            Quaternion.identity;


        Meteor obstacle =
            meteor.GetComponent<Meteor>();


        if (obstacle != null)
        {
            obstacle.Initialize(
                meteorType);
        }
    }



    //--------------------------------
    // METEOR TYPES
    //--------------------------------


    private MeteorType GetRandomMeteorType()
    {
        int roll =
            Random.Range(0, 100);


        if (roll < 50)
            return MeteorType.Normal;


        if (roll < 70)
            return MeteorType.Fast;


        if (roll < 85)
            return MeteorType.Giant;


        if (roll < 95)
            return MeteorType.Split;


        return MeteorType.Warning;
    }



    //--------------------------------
    // UTILITIES
    //--------------------------------


    public void ResetSpawner()
    {
        spawnTimer = 0f;
    }

}