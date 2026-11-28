using System;
using UnityEngine;

[RequireComponent(typeof(HealthController))]
public class KillTracker : MonoBehaviour
{
    private HealthController health;
    private HealthController lastAttacker;
    private int kills;

    public int Kills => kills;
    public event Action<int> OnKillsChanged;

    private void Awake()
    {
        health = GetComponent<HealthController>();
    }

    private void OnEnable()
    {
        if (health != null)
            health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        if (health != null)
            health.OnDeath -= HandleDeath;
    }

    public void RegisterDamageFrom(HealthController attacker)
    {
        if (attacker != null && attacker != health)
            lastAttacker = attacker;
    }

    public void AddKill()
    {
        kills++;
        OnKillsChanged?.Invoke(kills);
    }

    private void HandleDeath(HealthController victim)
    {
        if (lastAttacker != null)
        {
            KillTracker killerTracker = lastAttacker.GetComponent<KillTracker>();
            if (killerTracker != null)
                killerTracker.AddKill();
        }
    }
}
