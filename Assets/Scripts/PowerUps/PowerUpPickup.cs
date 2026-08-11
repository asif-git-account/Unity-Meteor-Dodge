using UnityEngine;

public class PowerUpPickup :
    MonoBehaviour, IPoolable
{
    [Header("Power Up")]
    [SerializeField]
    private PowerUpData powerUpData;


    private bool collected;



    //---------------------------------
    // COLLISION
    //---------------------------------


    private void OnTriggerEnter(
        Collider other)
    {
        if (collected)
            return;


        if (!CanCollect())
            return;


        if (!other.CompareTag(
            "Player"))
        {
            return;
        }


        CollectPowerup();
    }



    //---------------------------------
    // VALIDATION
    //---------------------------------


    private bool CanCollect()
    {
        if (GameManager.Instance == null)
            return true;


        return GameManager.Instance
            .IsGameplay;
    }



    //---------------------------------
    // COLLECTION
    //---------------------------------


    private void CollectPowerup()
    {
        collected = true;


        if (PowerUpManager.Instance
            != null)
        {
            PowerUpManager.Instance
                .Activate(
                powerUpData);
        }


        ReturnToPool();
    }



    //---------------------------------
    // POOLING
    //---------------------------------


    private void ReturnToPool()
    {
        if (PoolManager.Instance
            == null)
        {
            gameObject.SetActive(false);

            return;
        }


        PoolManager.Instance
            .Return(
            "Powerups",
            gameObject);
    }



    //---------------------------------
    // IPOOLABLE
    //---------------------------------


    public void OnSpawn()
    {

    }


    public void OnReturn()
    {

    }


    public void ResetObject()
    {
        collected = false;
    }

}