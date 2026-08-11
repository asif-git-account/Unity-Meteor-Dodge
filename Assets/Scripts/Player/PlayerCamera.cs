using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    public static PlayerCamera Instance;


    [Header("Target")]
    [SerializeField] private Transform target;


    [Header("Follow")]
    [SerializeField]
    private Vector3 offset =
        new Vector3(0f, 7f, -10f);

    [SerializeField] private float followSpeed = 8f;



    [Header("Tilt")]
    [SerializeField] private float tiltAmount = 3f;

    [SerializeField] private float tiltSpeed = 10f;



    [Header("Shake")]
    [SerializeField] private float shakeDamping = 25f;



    private Quaternion baseRotation;

    private float shakeDuration;

    private float shakeStrength;

    private Vector3 shakeOffset;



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



    private void Start()
    {
        baseRotation = transform.rotation;
    }



    private void LateUpdate()
    {
        if (!CanUpdate())
            return;


        HandleShake();

        HandleFollow();

        HandleTilt();
    }



    //---------------------------------
    // VALIDATION
    //---------------------------------


    private bool CanUpdate()
    {
        if (target == null)
            return false;


        return true;
    }



    //---------------------------------
    // FOLLOW
    //---------------------------------


    private void HandleFollow()
    {
        Vector3 targetPosition =

            new Vector3(

            target.position.x,

            offset.y,

            offset.z)

            + shakeOffset;


        transform.position =
            Vector3.Lerp(

            transform.position,

            targetPosition,

            followSpeed *
            Time.deltaTime);
    }



    //---------------------------------
    // TILT
    //---------------------------------


    private void HandleTilt()
    {
        float tilt =
            -target.position.x *
            tiltAmount;


        Quaternion targetRotation =

            baseRotation *

            Quaternion.Euler(
            0f,
            0f,
            tilt);


        transform.rotation =
            Quaternion.Lerp(

            transform.rotation,

            targetRotation,

            tiltSpeed *
            Time.deltaTime);
    }



    //---------------------------------
    // SHAKE
    //---------------------------------


    private void HandleShake()
    {
        if (shakeDuration > 0f)
        {
            shakeDuration -=
                Time.deltaTime;


            shakeOffset =

                new Vector3(

                Random.Range(-1f, 1f),

                Random.Range(-1f, 1f),

                0f)

                * shakeStrength;
        }

        else
        {
            shakeOffset =
                Vector3.Lerp(

                shakeOffset,

                Vector3.zero,

                shakeDamping *
                Time.deltaTime);
        }
    }



    public void Shake(
        float duration,
        float strength)
    {
        if (duration > shakeDuration)
        {
            shakeDuration = duration;
        }


        if (strength > shakeStrength)
        {
            shakeStrength = strength;
        }
    }



    //---------------------------------
    // UTILITIES
    //---------------------------------


    public void ResetShake()
    {
        shakeDuration = 0f;

        shakeStrength = 0f;

        shakeOffset = Vector3.zero;
    }


    public void SetTarget(
        Transform newTarget)
    {
        target = newTarget;
    }

}