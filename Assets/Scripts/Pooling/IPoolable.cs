public interface IPoolable
{
    void OnSpawn();

    void OnReturn();

    void ResetObject();
}