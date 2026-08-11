using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 10f;


    [Header("Lane Positions")]
    [SerializeField] private Transform[] lanePoints;


    private float timer;



    private void Update()
    {
        if (!CanSpawn())
            return;


        timer += Time.deltaTime;


        if (timer >= spawnInterval)
        {
            SpawnPowerUp();

            timer = 0f;
        }
    }



    //---------------------------------
    // VALIDATION
    //---------------------------------


    private bool CanSpawn()
    {
        if (GameManager.Instance == null)
            return true;


        return GameManager.Instance
            .IsGameplay;
    }



    //---------------------------------
    // SPAWNING
    //---------------------------------


    private void SpawnPowerUp()
    {
        if (PoolManager.Instance == null)
            return;


        GameObject powerup =

            PoolManager.Instance
            .Get("Powerups");


        if (powerup == null)
            return;


        powerup.transform.position =
            GetSpawnPosition();


        powerup.transform.rotation =
            Quaternion.identity;
    }



    private Vector3 GetSpawnPosition()
    {
        if (lanePoints == null ||
            lanePoints.Length == 0)
        {
            return Vector3.zero;
        }


        int lane = Random.Range(
            0,
            lanePoints.Length);


        return lanePoints[lane]
            .position;
    }



    //---------------------------------
    // UTILITIES
    //---------------------------------


    public void ResetSpawner()
    {
        timer = 0f;
    }


    public void SetSpawnInterval(
        float interval)
    {
        spawnInterval = interval;
    }

}