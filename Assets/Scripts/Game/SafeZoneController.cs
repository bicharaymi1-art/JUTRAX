using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class SafeZoneController : MonoBehaviour
{
    [Header("Zone Settings")]
    [SerializeField] private float initialRadius = 1000f;
    [SerializeField] private float finalRadius = 25f;
    [SerializeField, Range(0.1f, 0.9f)]
    private float shrinkFactor = 0.65f;

    [Header("Phase Settings")]
    [SerializeField] private float waitBetweenPhases = 30f;
    [SerializeField] private float shrinkDuration = 60f;

    [Header("Damage Settings")]
    [SerializeField] private float damagePerSecond = 5f;
    [SerializeField] private float damageInterval = 1f;

    private readonly List<HealthController> participants =
        new List<HealthController>();

    private MatchManager matchManager;
    private Coroutine zoneRoutine;

    private Vector3 safeCenter;
    private float currentRadius;
    private float damageTimer;

    public Vector3 SafeCenter => safeCenter;
    public float CurrentRadius => currentRadius;
    public bool IsActive => zoneRoutine != null;

    private void Awake()
    {
        initialRadius = Mathf.Max(1f, initialRadius);
        finalRadius = Mathf.Clamp(finalRadius, 1f, initialRadius);
        shrinkFactor = Mathf.Clamp(shrinkFactor, 0.1f, 0.9f);
        waitBetweenPhases = Mathf.Max(0f, waitBetweenPhases);
        shrinkDuration = Mathf.Max(0.1f, shrinkDuration);
        damagePerSecond = Mathf.Max(0f, damagePerSecond);
        damageInterval = Mathf.Max(0.1f, damageInterval);

        safeCenter = transform.position;
        currentRadius = initialRadius;
    }

    private void OnEnable()
    {
        BindMatchManager();
    }

    private void Start()
    {
        BindMatchManager();
    }

    private void BindMatchManager()
    {
        MatchManager manager = MatchManager.Instance;

        if (manager == null || manager == matchManager)
            return;

        UnbindMatchManager();

        matchManager = manager;
        matchManager.OnStateChanged += HandleMatchStateChanged;

        if (matchManager.State == MatchState.InProgress)
            StartZone();
    }

    private void UnbindMatchManager()
    {
        if (matchManager == null)
            return;

        matchManager.OnStateChanged -= HandleMatchStateChanged;
        matchManager = null;
    }

    private void HandleMatchStateChanged(MatchState state)
    {
        if (state == MatchState.InProgress)
        {
            StartZone();
        }
        else
        {
            StopZone();
        }
    }

    private void StartZone()
    {
        if (zoneRoutine != null)
            return;

        participants.Clear();

        MatchParticipant[] foundParticipants =
            FindObjectsOfType<MatchParticipant>();

        foreach (MatchParticipant participant in foundParticipants)
        {
            if (participant == null)
                continue;

            HealthController health =
                participant.GetComponent<HealthController>();

            if (health != null && !health.IsDead)
                participants.Add(health);
        }

        safeCenter = transform.position;
        currentRadius = initialRadius;
        damageTimer = 0f;

        zoneRoutine = StartCoroutine(ZoneRoutine());

        Debug.Log("JUTRAX : zone de sécurité activée.");
    }

    private IEnumerator ZoneRoutine()
    {
        while (matchManager != null &&
               matchManager.State == MatchState.InProgress &&
               currentRadius > finalRadius)
        {
            float waitTimer = 0f;

            while (waitTimer < waitBetweenPhases)
            {
                ApplyZoneDamage(Time.deltaTime);
                waitTimer += Time.deltaTime;
                yield return null;
            }

            float targetRadius = Mathf.Max(
                finalRadius,
                currentRadius * shrinkFactor
            );

            float maxOffset = currentRadius - targetRadius;

            Vector2 randomOffset =
                Random.insideUnitCircle * maxOffset;

            Vector3 targetCenter = safeCenter +
                new Vector3(randomOffset.x, 0f, randomOffset.y);

            Vector3 startCenter = safeCenter;
            float startRadius = currentRadius;
            float elapsed = 0f;

            Debug.Log("JUTRAX : rétrécissement de la zone.");

            while (elapsed < shrinkDuration)
            {
                if (matchManager == null ||
                    matchManager.State != MatchState.InProgress)
                    break;

                elapsed += Time.deltaTime;

                float progress = Mathf.Clamp01(
                    elapsed / shrinkDuration
                );

                safeCenter = Vector3.Lerp(
                    startCenter,
                    targetCenter,
                    progress
                );

                currentRadius = Mathf.Lerp(
                    startRadius,
                    targetRadius,
                    progress
                );

                ApplyZoneDamage(Time.deltaTime);

                yield return null;
            }

            if (matchManager == null ||
                matchManager.State != MatchState.InProgress)
                break;

            safeCenter = targetCenter;
            currentRadius = targetRadius;
        }

        while (matchManager != null &&
               matchManager.State == MatchState.InProgress)
        {
            ApplyZoneDamage(Time.deltaTime);
            yield return null;
        }

        zoneRoutine = null;
    }

    private void ApplyZoneDamage(float deltaTime)
    {
        if (matchManager == null ||
            matchManager.State != MatchState.InProgress)
            return;

        damageTimer += deltaTime;

        if (damageTimer < damageInterval)
            return;

        float damage = damagePerSecond * damageTimer;
        damageTimer = 0f;

        // Copie de sécurité : StopZone peut vider la liste
        // pendant l'élimination d'un participant.
        HealthController[] snapshot = participants.ToArray();

        foreach (HealthController participant in snapshot)
        {
            // Le match peut se terminer pendant l'application des dégâts.
            if (matchManager == null ||
                matchManager.State != MatchState.InProgress)
                break;

            if (participant == null || participant.IsDead)
                continue;

            Vector3 position = participant.transform.position;

            float distance = Vector2.Distance(
                new Vector2(position.x, position.z),
                new Vector2(safeCenter.x, safeCenter.z)
            );

            if (distance > currentRadius)
                participant.TakeDamage(damage);
        }
    }

    private void StopZone()
    {
        if (zoneRoutine != null)
        {
            StopCoroutine(zoneRoutine);
            zoneRoutine = null;
        }

        participants.Clear();
        damageTimer = 0f;
    }

    private void OnDisable()
    {
        UnbindMatchManager();
        StopZone();
    }

    private void OnDrawGizmosSelected()
    {
        float radius = Application.isPlaying
            ? currentRadius
            : initialRadius;

        Vector3 center = Application.isPlaying
            ? safeCenter
            : transform.position;

        Gizmos.color = Color.green;

        const int segments = 64;
        Vector3 previous = center +
            new Vector3(radius, 0f, 0f);

        for (int i = 1; i <= segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;

            Vector3 next = center + new Vector3(
                Mathf.Cos(angle) * radius,
                0f,
                Mathf.Sin(angle) * radius
            );

            Gizmos.DrawLine(previous, next);
            previous = next;
        }
    }
}
