using System;
using UnityEngine;

public class HealthController : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth = 100f;
    [SerializeField] private bool requireMatchInProgress = true;

    [Header("Mixamo Animator (Optionnel)")]
    [SerializeField] private Animator animator;

    private static readonly int DieHash = Animator.StringToHash("Die");
    private static readonly int IsDeadHash = Animator.StringToHash("IsDead");

    private bool isDead;
    private PlayerController playerController;

    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    public bool IsDead => isDead;

    public event Action<HealthController> OnDeath;
    public event Action<float, float> OnHealthChanged;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        playerController = GetComponent<PlayerController>();

        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        isDead = currentHealth <= 0f;
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        if (requireMatchInProgress &&
            MatchManager.Instance != null &&
            MatchManager.Instance.State != MatchState.InProgress)
        {
            return;
        }

        currentHealth = Mathf.Max(0f, currentHealth - damage);

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        Debug.Log(
            gameObject.name + " reçoit " + damage +
            " dégâts. Santé : " + currentHealth
        );

        if (currentHealth <= 0f)
            Die();
    }

    public void Heal(float amount)
    {
        if (isDead || amount <= 0f)
            return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void ResetHealth()
    {
        isDead = false;
        currentHealth = maxHealth;

        if (playerController != null)
            playerController.enabled = true;

        if (animator != null)
            animator.SetBool(IsDeadHash, false);

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (playerController != null)
            playerController.enabled = false;

        if (animator != null)
        {
            animator.SetBool(IsDeadHash, true);
            animator.SetTrigger(DieHash);
        }

        Debug.Log(gameObject.name + " est éliminé.");

        OnDeath?.Invoke(this);
    }
}
