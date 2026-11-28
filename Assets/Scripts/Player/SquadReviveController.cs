using System;
using UnityEngine;

public class SquadReviveController : MonoBehaviour
{
    [Header("Squad & Knockdown Settings")]
    [SerializeField] private int squadId = 1;
    [SerializeField] private float bleedOutDuration = 30f;
    [SerializeField] private float reviveDuration = 5f;
    [SerializeField] private float reviveRadius = 3f;

    private HealthController health;
    private bool isKnockedDown;
    private float bleedTimer;
    private float reviveProgress;

    public int SquadId => squadId;
    public bool IsKnockedDown => isKnockedDown;
    public float ReviveProgressNormalized => Mathf.Clamp01(reviveProgress / reviveDuration);

    public event Action<bool> OnKnockdownChanged;

    private void Awake() => health = GetComponent<HealthController>();
    public void SetSquadId(int id) => squadId = id;

    public bool TryEnterKnockdown()
    {
        if (isKnockedDown || !HasStandingTeammate()) return false;
        isKnockedDown = true;
        bleedTimer = bleedOutDuration;
        reviveProgress = 0f;
        OnKnockdownChanged?.Invoke(true);
        return true;
    }

    private bool HasStandingTeammate()
    {
        foreach (SquadReviveController m in FindObjectsByType<SquadReviveController>(FindObjectsSortMode.None))
        {
            if (m != this && m.squadId == squadId && !m.isKnockedDown)
            {
                HealthController h = m.GetComponent<HealthController>();
                if (h != null && !h.IsDead) return true;
            }
        }
        return false;
    }

    public bool TryReviveNearbyTeammate(float dt)
    {
        if (isKnockedDown) return false;
        foreach (SquadReviveController m in FindObjectsByType<SquadReviveController>(FindObjectsSortMode.None))
        {
            if (m != this && m.squadId == squadId && m.isKnockedDown && Vector3.Distance(transform.position, m.transform.position) <= reviveRadius)
            {
                m.AdvanceRevive(dt);
                return true;
            }
        }
        return false;
    }

    public void AdvanceRevive(float dt)
    {
        if (!isKnockedDown) return;
        reviveProgress += dt;
        if (reviveProgress >= reviveDuration)
        {
            isKnockedDown = false;
            reviveProgress = 0f;
            if (health != null) health.Heal(35f);
            OnKnockdownChanged?.Invoke(false);
        }
    }

    private void Update()
    {
        if (!isKnockedDown) return;
        bleedTimer -= Time.deltaTime;
        if (bleedTimer <= 0f)
        {
            isKnockedDown = false;
            if (health != null && !health.IsDead) health.TakeDamage(9999f);
        }
    }
}
