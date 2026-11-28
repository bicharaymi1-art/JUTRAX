using System;
using UnityEngine;

public class GrenadeController : MonoBehaviour
{
    [Header("Grenade Inventory")]
    [SerializeField] private int maxGrenades = 4;
    [SerializeField] private int currentGrenades = 2;

    [Header("Throw & Explosion")]
    [SerializeField] private Transform throwOrigin;
    [SerializeField] private float throwForce = 18f;
    [SerializeField] private float fuseTime = 3f;
    [SerializeField] private float explosionRadius = 8f;
    [SerializeField] private float maxDamage = 110f;
    [SerializeField] private LayerMask damageLayers = ~0;

    private HealthController ownerHealth;

    public int CurrentGrenades => currentGrenades;
    public int MaxGrenades => maxGrenades;

    public event Action<int, int> OnGrenadeCountChanged;

    private void Awake()
    {
        ownerHealth = GetComponentInParent<HealthController>();
        currentGrenades = Mathf.Clamp(currentGrenades, 0, maxGrenades);
    }

    public bool AddGrenade(int amount = 1)
    {
        if (amount <= 0 || currentGrenades >= maxGrenades)
            return false;

        currentGrenades = Mathf.Min(maxGrenades, currentGrenades + amount);
        OnGrenadeCountChanged?.Invoke(currentGrenades, maxGrenades);
        return true;
    }

    public bool TryThrowGrenade()
    {
        if (currentGrenades <= 0)
            return false;

        if (MatchManager.Instance != null &&
            MatchManager.Instance.State != MatchState.InProgress)
        {
            return false;
        }

        currentGrenades--;
        OnGrenadeCountChanged?.Invoke(currentGrenades, maxGrenades);

        Transform origin = throwOrigin != null ? throwOrigin : transform;
        Vector3 spawnPos = origin.position + origin.forward * 0.6f + Vector3.up * 0.4f;

        GameObject grenadeObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        grenadeObj.name = "Jutrax_Grenade";
        grenadeObj.transform.position = spawnPos;
        grenadeObj.transform.localScale = Vector3.one * 0.22f;

        Rigidbody rb = grenadeObj.AddComponent<Rigidbody>();
        rb.mass = 0.5f;
        rb.AddForce((origin.forward + Vector3.up * 0.25f).normalized * throwForce, ForceMode.Impulse);

        GrenadeProjectile projectile = grenadeObj.AddComponent<GrenadeProjectile>();
        projectile.Initialize(fuseTime, explosionRadius, maxDamage, damageLayers, ownerHealth);

        return true;
    }
}

public class GrenadeProjectile : MonoBehaviour
{
    private float fuse;
    private float radius;
    private float damage;
    private LayerMask mask;
    private HealthController thrower;

    public void Initialize(float fuseTime, float explosionRadius, float maxDamage, LayerMask damageLayers, HealthController owner)
    {
        fuse = fuseTime;
        radius = explosionRadius;
        damage = maxDamage;
        mask = damageLayers;
        thrower = owner;
        Invoke(nameof(Explode), Mathf.Max(0.1f, fuse));
    }

    private void Explode()
    {
        if (JutraxSoundEffects.Instance != null) JutraxSoundEffects.Instance.PlayExplosion(transform.position);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayExplosion(transform.position);
        Collider[] hits = Physics.OverlapSphere(transform.position, radius, mask, QueryTriggerInteraction.Ignore);

        foreach (Collider hit in hits)
        {
            HealthController targetHealth = hit.GetComponentInParent<HealthController>();
            if (targetHealth == null || targetHealth.IsDead)
                continue;

            float dist = Vector3.Distance(transform.position, targetHealth.transform.position);
            float falloff = Mathf.Clamp01(1f - (dist / Mathf.Max(0.1f, radius)));
            float finalDamage = damage * falloff;

            if (finalDamage > 1f)
            {
                KillTracker tracker = targetHealth.GetComponent<KillTracker>();
                if (tracker != null && thrower != null)
                    tracker.RegisterDamageFrom(thrower);

                targetHealth.TakeDamage(finalDamage);
            }
        }

        Destroy(gameObject);
    }
}
