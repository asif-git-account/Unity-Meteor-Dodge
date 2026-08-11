using UnityEngine;

public class CharacterAnimator : MonoBehaviour
{
    [Header("Animator")]
    [SerializeField] private Animator animator;


    [Header("Idle Settings")]
    [SerializeField] private float idle2Delay = 5f;

    [SerializeField] private float relaxedDelay = 10f;


    private float idleTimer;


    private void Update()
    {
        UpdateIdleState();
    }


    //---------------------------------
    // IDLE SYSTEM
    //---------------------------------


    private void UpdateIdleState()
    {
        idleTimer += Time.deltaTime;


        if (animator == null)
            return;


        if (idleTimer >= relaxedDelay)
        {
            animator.SetInteger("IdleState", 2);
        }

        else if (idleTimer >= idle2Delay)
        {
            animator.SetInteger("IdleState", 1);
        }

        else
        {
            animator.SetInteger("IdleState", 0);
        }
    }


    public void ResetIdle()
    {
        idleTimer = 0f;

        if (animator != null)
        {
            animator.SetInteger("IdleState", 0);
        }
    }



    //---------------------------------
    // MOVEMENT
    //---------------------------------


    public void PlayDodgeLeft()
    {
        ResetIdle();

        PlayTrigger("MoveLeft");

        AudioManager.Instance?.PlaySwipe();
    }


    public void PlayDodgeRight()
    {
        ResetIdle();

        PlayTrigger("MoveRight");

        AudioManager.Instance?.PlaySwipe();

    }



    //---------------------------------
    // STUMBLES
    //---------------------------------


    public void PlayLeftStumble()
    {
        PlayTrigger("StumbleLeft");
    }


    public void PlayRightStumble()
    {
        PlayTrigger("StumbleRight");
    }



    //---------------------------------
    // DAMAGE
    //---------------------------------


    public void PlayHit()
    {
        PlayTrigger("Hit");
    }


    public void PlayDeath()
    {
        PlayTrigger("Death");
    }



    //---------------------------------
    // FUTURE SUPPORT
    //---------------------------------


    public void PlayVictory()
    {
        PlayTrigger("Victory");
    }



    //---------------------------------
    // HELPERS
    //---------------------------------


    private void PlayTrigger(string triggerName)
    {
        if (animator == null)
            return;


        animator.ResetTrigger(triggerName);

        animator.SetTrigger(triggerName);
    }


    public void ResetAnimationState()
    {
        ResetIdle();
    }

}