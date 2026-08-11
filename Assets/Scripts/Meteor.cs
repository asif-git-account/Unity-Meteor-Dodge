using UnityEngine;

public enum MeteorType
{
    Normal,
    Fast,
    Giant,
    Split,
    Warning
}

public class Meteor : MonoBehaviour, IPoolable
{
    [Header("Movement")]
    [SerializeField] private float baseSpeed = 12f;

    [SerializeField] private float horizontalDrift = 2f;


    [Header("Damage")]
    [SerializeField] private int damage = 1;


    [Header("Split Settings")]
    [SerializeField] private bool canSplit = true;


    [Header("Effects")]
    [SerializeField] private GameObject normalImpactEffect;
    [SerializeField] private GameObject fastImpactEffect;
    [SerializeField] private GameObject giantImpactEffect;
    [SerializeField] private GameObject playerHitEffect;


    private Vector3 velocity;

    private float moveSpeed;


    private bool hasSplit;

    private bool hasImpacted;


    private Quaternion startRotation;


    private MeteorType meteorType;



    private void Awake()
    {
        startRotation = Quaternion.identity;
    }



    private void Update()
    {
        if (!CanMove())
            return;


        transform.rotation = startRotation;


        MoveMeteor();

        HandleSplit();

        HandleGroundImpact();
    }



    //--------------------------------
    // INITIALIZATION
    //--------------------------------


    public void Initialize(MeteorType type)
    {
        meteorType = type;

        hasSplit = false;

        hasImpacted = false;

        transform.rotation =
            Quaternion.identity;


        SetupMeteor();


        velocity = new Vector3(

            Random.Range(
            -horizontalDrift,
             horizontalDrift),

            -moveSpeed,

            0f);
    }



    private void SetupMeteor()
    {
        moveSpeed = baseSpeed;


        switch (meteorType)
        {
            case MeteorType.Normal:

                transform.localScale =
                    Vector3.one *
                    Random.Range(
                    0.8f,
                    1.2f);

                damage = 1;

                break;



            case MeteorType.Fast:

                transform.localScale =
                    Vector3.one * 0.7f;

                moveSpeed *= 1.8f;

                damage = 1;

                break;



            case MeteorType.Giant:

                transform.localScale =
                    Vector3.one * 2.5f;

                moveSpeed *= 0.7f;

                damage = 2;

                break;



            case MeteorType.Split:

                transform.localScale =
                    Vector3.one * 1.5f;

                moveSpeed *= 1.2f;

                damage = 1;

                break;
        }
    }



    //--------------------------------
    // MOVEMENT
    //--------------------------------


    private bool CanMove()
    {
        if (GameManager.Instance == null)
            return true;


        return GameManager.Instance
            .IsGameplay;
    }


    private void MoveMeteor()
    {
        transform.position +=
            velocity *
            Time.deltaTime;
    }



    //--------------------------------
    // SPLIT
    //--------------------------------


    private void HandleSplit()
    {
        if (meteorType !=
            MeteorType.Split)
            return;


        if (!canSplit)
            return;


        if (hasSplit)
            return;


        if (transform.position.y > 5f)
            return;


        hasSplit = true;


        SpawnChildMeteor(-1.5f);

        SpawnChildMeteor(1.5f);


        ReturnToPool();
    }



    private void SpawnChildMeteor(
        float offsetX)
    {
        if (PoolManager.Instance == null)
            return;


        GameObject meteor =

            PoolManager.Instance
            .Get("Obstacle");


        if (meteor == null)
            return;


        meteor.transform.position =

            transform.position +

            new Vector3(
            offsetX,
            0f,
            0f);


        Meteor obstacle =
            meteor.GetComponent<Meteor>();


        if (obstacle != null)
        {
            obstacle.canSplit = false;

            obstacle.Initialize(
                MeteorType.Fast);
        }
    }



    //--------------------------------
    // IMPACT
    //--------------------------------


    private void HandleGroundImpact()
    {
        if (hasImpacted)
            return;


        if (transform.position.y > 0f)
            return;


        PlayGroundImpactEffect();

        Impact(false);
    }

    private void PlayGroundImpactEffect()
    {
        GameObject effect = null;


        switch (meteorType)
        {
            case MeteorType.Normal:

                effect = normalImpactEffect;
                break;


            case MeteorType.Fast:

                effect = fastImpactEffect;
                break;


            case MeteorType.Giant:

                effect = giantImpactEffect;
                break;


            case MeteorType.Split:

                effect = fastImpactEffect;
                break;
        }


        if (effect != null)
        {
            Instantiate(
                effect,
                transform.position,
                Quaternion.identity);
        }

    }


    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;


        PlayerHealth health =
            other.GetComponentInParent<PlayerHealth>();


        if (health != null)
        {
            health.TakeDamage(damage);
        }


        PlayPlayerHitEffect();

        Impact(true);
    }

    private void PlayPlayerHitEffect()
    {
        if (playerHitEffect != null)
        {
            Instantiate(
                playerHitEffect,
                transform.position,
                Quaternion.identity);
        }
    }



    private void Impact(bool hitPlayer)
    {
        if (hasImpacted)
            return;


        hasImpacted = true;


        PlayCameraShake(
            hitPlayer);


        ReturnToPool();
    }



    //--------------------------------
    // CAMERA
    //--------------------------------


    private void PlayCameraShake(
        bool hitPlayer)
    {
        float duration = 0.15f;

        float strength = 0.1f;


        switch (meteorType)
        {
            case MeteorType.Fast:

                duration = 0.2f;

                strength = 0.15f;

                break;


            case MeteorType.Split:

                duration = 0.25f;

                strength = 0.2f;

                break;


            case MeteorType.Giant:

                duration = 0.6f;

                strength = 0.4f;

                break;
        }


        if (hitPlayer)
        {
            duration *= 1.3f;

            strength *= 1.3f;
        }


        if (PlayerCamera.Instance != null)
        {
            PlayerCamera.Instance
                .Shake(
                duration,
                strength);
        }
    }



    //--------------------------------
    // POOLING
    //--------------------------------


    private void ReturnToPool()
    {
        if (PoolManager.Instance ==
            null)
        {
            gameObject.SetActive(false);

            return;
        }


        PoolManager.Instance
            .Return(
            "Obstacle",
            gameObject);
    }



    public void OnSpawn()
    {

    }


    public void OnReturn()
    {

    }


    public void ResetObject()
    {
        hasSplit = false;

        hasImpacted = false;

        velocity = Vector3.zero;

        transform.rotation =
            Quaternion.identity;
    }

}