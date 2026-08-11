using UnityEngine;


[System.Serializable]
public class PoolData
{
    [SerializeField]
    private string poolName;


    [SerializeField]
    private ObjectPool pool;


    public string PoolName => poolName;

    public ObjectPool Pool => pool;
}