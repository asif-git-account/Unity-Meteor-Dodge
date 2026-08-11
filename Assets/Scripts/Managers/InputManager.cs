using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;


    //---------------------------------
    // INPUT
    //---------------------------------

    [Header("Input")]

    [SerializeField]
    private bool gameplayEnabled = true;

    [SerializeField]
    private bool uiEnabled = true;



    //---------------------------------
    // SWIPE SETTINGS
    //---------------------------------

    [Header("Swipe Settings")]

    [SerializeField]
    private bool enableTouchControls = true;

    [SerializeField]
    private float minimumSwipeDistance = 100f;

    [SerializeField]
    private float swipeCooldown = 0.1f;



    private float lastSwipeTime;

    private Vector2 startTouchPosition;

    private Vector2 endTouchPosition;



    //---------------------------------
    // INPUT ACTIONS
    //---------------------------------

    private PlayerInputControls inputActions;



    //---------------------------------
    // GAMEPLAY EVENTS
    //---------------------------------

    public event Action OnMoveLeft;

    public event Action OnMoveRight;

    public event Action OnPause;



    //---------------------------------
    // UI EVENTS
    //---------------------------------

    public event Action OnConfirm;

    public event Action OnBack;



    //---------------------------------
    // UNITY
    //---------------------------------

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


        inputActions =
            new PlayerInputControls();
    }


    private void OnEnable()
    {
        RegisterInputs();

        InitializeInputMaps();
    }


    private void OnDisable()
    {
        UnRegisterInputs();

        inputActions.Disable();
    }


    private void Update()
    {
        if (!enableTouchControls)
            return;


        DetectSwipe();
    }



    //---------------------------------
    // INITIALIZATION
    //---------------------------------

    private void InitializeInputMaps()
    {
        if (gameplayEnabled)
        {
            EnableGameplay();
        }


        if (uiEnabled)
        {
            EnableUI();
        }
    }



    //---------------------------------
    // REGISTRATION
    //---------------------------------

    private void RegisterInputs()
    {
        // Gameplay

        inputActions
            .Gameplay
            .MoveLeft
            .performed += MoveLeft;


        inputActions
            .Gameplay
            .MoveRight
            .performed += MoveRight;


        inputActions
            .Gameplay
            .Pause
            .performed += Pause;



        // UI

        inputActions
            .UI
            .Submit
            .performed += Confirm;


        inputActions
            .UI
            .Back
            .performed += Back;
    }


    private void UnRegisterInputs()
    {
        if (inputActions == null)
            return;


        // Gameplay

        inputActions
            .Gameplay
            .MoveLeft
            .performed -= MoveLeft;


        inputActions
            .Gameplay
            .MoveRight
            .performed -= MoveRight;


        inputActions
            .Gameplay
            .Pause
            .performed -= Pause;



        // UI

        inputActions
            .UI
            .Submit
            .performed -= Confirm;


        inputActions
            .UI
            .Back
            .performed -= Back;
    }



    //---------------------------------
    // TOUCH CONTROLS
    //---------------------------------

    private void DetectSwipe()
    {
        if (!gameplayEnabled)
            return;


        if (Touchscreen.current == null)
            return;


        if (Touchscreen.current
            .primaryTouch
            .press
            .wasPressedThisFrame)
        {
            startTouchPosition =

                Touchscreen.current
                .primaryTouch
                .position
                .ReadValue();
        }


        if (Touchscreen.current
            .primaryTouch
            .press
            .wasReleasedThisFrame)
        {
            endTouchPosition =

                Touchscreen.current
                .primaryTouch
                .position
                .ReadValue();


            ProcessSwipe();
        }
    }


    private void ProcessSwipe()
    {
        if (Time.time -
            lastSwipeTime <
            swipeCooldown)
        {
            return;
        }


        Vector2 swipeDirection =

            endTouchPosition -

            startTouchPosition;


        if (Mathf.Abs(
            swipeDirection.x)
            < minimumSwipeDistance)
        {
            return;
        }


        // Ignore vertical swipes

        if (Mathf.Abs(
            swipeDirection.y)
            >
            Mathf.Abs(
            swipeDirection.x))
        {
            return;
        }


        lastSwipeTime =
            Time.time;


        if (swipeDirection.x > 0)
        {
            MoveRightButton();
        }

        else
        {
            MoveLeftButton();
        }
    }



    //---------------------------------
    // GAMEPLAY INPUTS
    //---------------------------------

    private void MoveLeft(
        InputAction.CallbackContext context)
    {
        if (!gameplayEnabled)
            return;


        OnMoveLeft?.Invoke();
    }


    private void MoveRight(
        InputAction.CallbackContext context)
    {
        if (!gameplayEnabled)
            return;


        OnMoveRight?.Invoke();
    }


    private void Pause(
        InputAction.CallbackContext context)
    {
        OnPause?.Invoke();
    }



    //---------------------------------
    // UI INPUTS
    //---------------------------------

    private void Confirm(
        InputAction.CallbackContext context)
    {
        if (!uiEnabled)
            return;


        OnConfirm?.Invoke();
    }


    private void Back(
        InputAction.CallbackContext context)
    {
        if (!uiEnabled)
            return;


        OnBack?.Invoke();
    }



    //---------------------------------
    // INPUT MAPS
    //---------------------------------

    public void EnableGameplay()
    {
        gameplayEnabled = true;

        inputActions
            .Gameplay
            .Enable();
    }


    public void DisableGameplay()
    {
        gameplayEnabled = false;

        inputActions
            .Gameplay
            .Disable();
    }


    public void EnableUI()
    {
        uiEnabled = true;

        inputActions
            .UI
            .Enable();
    }


    public void DisableUI()
    {
        uiEnabled = false;

        inputActions
            .UI
            .Disable();
    }


    public void EnableAll()
    {
        EnableGameplay();

        EnableUI();
    }


    public void DisableAll()
    {
        DisableGameplay();

        DisableUI();
    }



    //---------------------------------
    // ANDROID BUTTON SUPPORT
    //---------------------------------

    public void MoveLeftButton()
    {
        if (!gameplayEnabled)
            return;


        OnMoveLeft?.Invoke();
    }


    public void MoveRightButton()
    {
        if (!gameplayEnabled)
            return;


        OnMoveRight?.Invoke();
    }


    public void PauseButton()
    {
        OnPause?.Invoke();
    }



    //---------------------------------
    // UTILITIES
    //---------------------------------

    public bool IsGameplayEnabled()
    {
        return gameplayEnabled;
    }


    public bool IsUIEnabled()
    {
        return uiEnabled;
    }
}