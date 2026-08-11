using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance;


    [Header("Pools")]
    [SerializeField]
    private List<PoolData> pools =
        new List<PoolData>();


    private readonly Dictionary<string, ObjectPool>
        registeredPools =
        new Dictionary<string, ObjectPool>();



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

        RegisterPools();
    }



    //---------------------------------
    // INITIALIZATION
    //---------------------------------


    private void RegisterPools()
    {
        foreach (PoolData pool in pools)
        {
            if (pool == null)
                continue;


            if (pool.Pool == null)
                continue;


            if (registeredPools.ContainsKey(
                pool.PoolName))
            {
                continue;
            }


            registeredPools.Add(
                pool.PoolName,
                pool.Pool);
        }
    }



    //---------------------------------
    // GET
    //---------------------------------


    public GameObject Get(string poolName)
    {
        if (!registeredPools.ContainsKey(
            poolName))
        {
            Debug.LogWarning(
                $"Pool {poolName} not found.");

            return null;
        }


        return registeredPools[poolName].Get();
    }



    //---------------------------------
    // RETURN
    //---------------------------------


    public void Return(
        string poolName,
        GameObject obj)
    {
        if (!registeredPools.ContainsKey(
            poolName))
        {
            Debug.LogWarning(
                $"Pool {poolName} not found.");

            return;
        }


        registeredPools[poolName]
            .Return(obj);
    }



    //---------------------------------
    // UTILITIES
    //---------------------------------


    public ObjectPool GetPool(
        string poolName)
    {
        if (!registeredPools.ContainsKey(
            poolName))
        {
            return null;
        }


        return registeredPools[poolName];
    }


    public bool HasPool(string poolName)
    {
        return registeredPools.ContainsKey(
            poolName);
    }

}