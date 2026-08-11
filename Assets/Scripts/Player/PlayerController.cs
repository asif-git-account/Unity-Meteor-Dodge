using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 12f;
    [SerializeField] private float laneOffset = 3f;

    [Header("Lane Settings")]
    [SerializeField] private int startingLane = 2;

    [Header("Visual")]
    [SerializeField] private Transform characterModel;
    [SerializeField] private float leanAngle = 15f;
    [SerializeField] private float leanSpeed = 10f;

    [Header("Animation")]
    [SerializeField] private CharacterAnimator characterAnimator;

    [Header("References")]
    [SerializeField] private PlayerCamera playerCamera;


    private const int MinLane = 0;
    private const int MaxLane = 4;


    private int currentLane;

    private float targetX;
    private float targetLean;

    private bool isMoving;


    public int CurrentLane => currentLane;
    public bool IsMoving => isMoving;



    private void Awake()
    {
        currentLane = startingLane;
    }


    private void Start()
    {
        InitializePosition();
    }


    private void OnEnable()
    {
        SubscribeInputs();
    }


    private void OnDisable()
    {
        UnSubscribeInputs();
    }


    private void Update()
    {
        HandleMovement();

        HandleLean();
    }



    //---------------------------------
    // INITIALIZATION
    //---------------------------------


    private void InitializePosition()
    {
        targetX = GetLanePosition(currentLane);

        Vector3 position = transform.position;

        position.x = targetX;

        transform.position = position;
    }



    //---------------------------------
    // INPUTS
    //---------------------------------


    private void SubscribeInputs()
    {
        if (InputManager.Instance == null)
            return;


        InputManager.Instance.OnMoveLeft += MoveLeft;

        InputManager.Instance.OnMoveRight += MoveRight;
    }


    private void UnSubscribeInputs()
    {
        if (InputManager.Instance == null)
            return;


        InputManager.Instance.OnMoveLeft -= MoveLeft;

        InputManager.Instance.OnMoveRight -= MoveRight;
    }



    //---------------------------------
    // MOVEMENT
    //---------------------------------


    private void HandleMovement()
    {
        Vector3 targetPosition = new Vector3(
            targetX,
            transform.position.y,
            transform.position.z);


        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime);


        if (isMoving &&
            Mathf.Abs(transform.position.x - targetX) < 0.01f)
        {
            FinishMovement(targetPosition);
        }
    }


    private void FinishMovement(Vector3 targetPosition)
    {
        transform.position = targetPosition;

        isMoving = false;
    }



    //---------------------------------
    // LEAN
    //---------------------------------


    private void HandleLean()
    {
        if (characterModel == null)
            return;


        Quaternion targetRotation =
            Quaternion.Euler(
                0f,
                180f,
                -targetLean);


        characterModel.localRotation =
            Quaternion.Lerp(
            characterModel.localRotation,
            targetRotation,
            leanSpeed * Time.deltaTime);


        targetLean =
            Mathf.Lerp(
            targetLean,
            0f,
            leanSpeed * Time.deltaTime);
    }



    //---------------------------------
    // MOVEMENT INPUTS
    //---------------------------------


    private void MoveLeft()
    {
        if (!CanMove())
            return;


        if (currentLane <= MinLane)
        {
            PlayLeftBoundaryEffects();

            return;
        }


        currentLane--;

        targetX = GetLanePosition(currentLane);

        targetLean = leanAngle;

        isMoving = true;


        if (characterAnimator != null)
        {
            characterAnimator.PlayDodgeLeft();
        }
    }


    private void MoveRight()
    {
        if (!CanMove())
            return;


        if (currentLane >= MaxLane)
        {
            PlayRightBoundaryEffects();

            return;
        }


        currentLane++;

        targetX = GetLanePosition(currentLane);

        targetLean = -leanAngle;

        isMoving = true;


        if (characterAnimator != null)
        {
            characterAnimator.PlayDodgeRight();
        }
    }



    //---------------------------------
    // VALIDATION
    //---------------------------------


    private bool CanMove()
    {
        if (isMoving)
            return false;


        if (GameManager.Instance == null)
            return true;


        return GameManager.Instance.IsGameplay;
    }



    //---------------------------------
    // BOUNDARY EFFECTS
    //---------------------------------


    private void PlayLeftBoundaryEffects()
    {
        if (characterAnimator != null)
        {
            characterAnimator.PlayLeftStumble();
        }


        if (playerCamera != null)
        {
            playerCamera.Shake(0.15f, 0.08f);
        }
    }


    private void PlayRightBoundaryEffects()
    {
        if (characterAnimator != null)
        {
            characterAnimator.PlayRightStumble();
        }


        if (playerCamera != null)
        {
            playerCamera.Shake(0.15f, 0.08f);
        }
    }



    //---------------------------------
    // UTILITIES
    //---------------------------------


    private float GetLanePosition(int lane)
    {
        return (lane - 2) * laneOffset;
    }


    public void ResetPlayer()
    {
        currentLane = startingLane;

        targetLean = 0f;

        isMoving = false;

        InitializePosition();
    }

}