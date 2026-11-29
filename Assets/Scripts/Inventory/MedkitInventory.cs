using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(HealthController))]
public class MedkitInventory : MonoBehaviour
{
    [Header("Medkit Settings")]
    [SerializeField] private int maxMedkits = 5;
    [SerializeField] private int currentMedkits = 1;
    [SerializeField] private float healAmount = 50f;
    [SerializeField] private float useDuration = 3f;

    private HealthController healthController;
    private bool isHealing;

    public int CurrentMedkits => currentMedkits;
    public int MaxMedkits => maxMedkits;
    public bool IsHealing => isHealing;
    public bool CanUseMedkit =>
        !isHealing &&
        currentMedkits > 0 &&
        healthController != null &&
        !healthController.IsDead &&
        healthController.CurrentHealth < healthController.MaxHealth;

    public event Action<int, int> OnMedkitCountChanged;
    public event Action<bool> OnHealingStateChanged;

    private void Awake()
    {
        healthController = GetComponent<HealthController>();
        currentMedkits = Mathf.Clamp(currentMedkits, 0, maxMedkits);
    }

    public bool AddMedkit(int amount = 1)
    {
        if (amount <= 0 || currentMedkits >= maxMedkits)
            return false;

        currentMedkits = Mathf.Min(maxMedkits, currentMedkits + amount);
        OnMedkitCountChanged?.Invoke(currentMedkits, maxMedkits);
        return true;
    }

    public bool TryUseMedkit()
    {
        if (!CanUseMedkit)
            return false;

        StartCoroutine(HealRoutine());
        return true;
    }

    public void CancelHealing()
    {
        if (!isHealing)
            return;

        StopAllCoroutines();
        isHealing = false;
        OnHealingStateChanged?.Invoke(false);
    }

    private IEnumerator HealRoutine()
    {
        isHealing = true;
        OnHealingStateChanged?.Invoke(true);

        yield return new WaitForSeconds(useDuration);

        if (healthController != null && !healthController.IsDead && currentMedkits > 0)
        {
            currentMedkits--;
            healthController.Heal(healAmount);
            if (AudioManager.Instance != null) AudioManager.Instance.PlayHeal(transform.position);
            if (AudioManager.Instance != null) AudioManager.Instance.PlayHeal(transform.position);
            OnMedkitCountChanged?.Invoke(currentMedkits, maxMedkits);
        }

        isHealing = false;
        OnHealingStateChanged?.Invoke(false);
    }
}
