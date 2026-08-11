using UnityEngine;

public class CloudRotation : MonoBehaviour
{
    public float speed = 2f;

    void Update()
    {
        transform.Rotate(Vector3.up * speed * Time.deltaTime);
    }
}
