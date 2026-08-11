using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [Header("Pool Settings")]
    [SerializeField] private GameObject prefab;

    [SerializeField] private int initialSize = 20;

    [SerializeField] private bool canExpand = true;

    [SerializeField] private int maximumSize = 100;


    private readonly Queue<GameObject> pool =
        new Queue<GameObject>();


    private int currentSize;



    private void Awake()
    {
        InitializePool();
    }



    //---------------------------------
    // INITIALIZATION
    //---------------------------------


    private void InitializePool()
    {
        for (int i = 0; i < initialSize; i++)
        {
            CreateObject();
        }
    }



    //---------------------------------
    // CREATE
    //---------------------------------


    private GameObject CreateObject()
    {
        if (prefab == null)
        {
            Debug.LogError(
                $"{name} : Pool Prefab Missing.");

            return null;
        }


        GameObject obj =
            Instantiate(
            prefab,
            transform);


        obj.SetActive(false);

        pool.Enqueue(obj);

        currentSize++;

        return obj;
    }



    //---------------------------------
    // GET
    //---------------------------------


    public GameObject Get()
    {
        if (pool.Count == 0)
        {
            if (canExpand &&
                currentSize < maximumSize)
            {
                CreateObject();
            }

            else
            {
                Debug.LogWarning(
                    $"{name} Pool reached maximum size.");

                return null;
            }
        }


        GameObject obj =
            pool.Dequeue();


        obj.SetActive(true);


        IPoolable poolable =
            obj.GetComponent<IPoolable>();


        poolable?.OnSpawn();


        return obj;
    }



    //---------------------------------
    // RETURN
    //---------------------------------


    public void Return(GameObject obj)
    {
        if (obj == null)
            return;


        IPoolable poolable =
            obj.GetComponent<IPoolable>();


        poolable?.OnReturn();

        poolable?.ResetObject();


        obj.SetActive(false);

        pool.Enqueue(obj);
    }



    //---------------------------------
    // UTILITIES
    //---------------------------------


    public int GetAvailableObjects()
    {
        return pool.Count;
    }


    public int GetCurrentPoolSize()
    {
        return currentSize;
    }


    public bool IsPoolEmpty()
    {
        return pool.Count <= 0;
    }

}