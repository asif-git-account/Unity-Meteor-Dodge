using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 3;

    private int currentHealth;


    public int CurrentHealth => currentHealth;

    public int MaxHealth => maxHealth;

    public bool IsDead => currentHealth <= 0;



    private void Start()
    {
        InitializeHealth();
    }



    //---------------------------------
    // INITIALIZATION
    //---------------------------------


    private void InitializeHealth()
    {
        currentHealth = maxHealth;

        UpdateHealthUI();
    }



    //---------------------------------
    // DAMAGE
    //---------------------------------


    public void TakeDamage(int damage)
    {
        if (IsDead)
            return;


        currentHealth -= damage;

        currentHealth =
            Mathf.Clamp(
            currentHealth,
            0,
            maxHealth);


        UpdateHealthUI();


        if (currentHealth <= 0)
        {
            Die();
        }
    }



    //---------------------------------
    // HEAL
    //---------------------------------


    public void Heal(int amount)
    {
        if (IsDead)
            return;


        currentHealth += amount;

        currentHealth =
            Mathf.Clamp(
            currentHealth,
            0,
            maxHealth);


        UpdateHealthUI();
    }



    //---------------------------------
    // DEATH
    //---------------------------------


    private void Die()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
    }



    //---------------------------------
    // RESET
    //---------------------------------


    public void ResetHealth()
    {
        currentHealth = maxHealth;

        UpdateHealthUI();
    }



    //---------------------------------
    // UI
    //---------------------------------


    private void UpdateHealthUI()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateHearts(
                currentHealth);
        }
    }

}