using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(HealthController))]
public class BotController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3.8f;
    [SerializeField] private float rotationSpeed = 6f;
    [SerializeField] private float gravity = -20f;

    [Header("Combat")]
    [SerializeField] private float detectionRange = 45f;
    [SerializeField] private float stopDistance = 12f;
    [SerializeField] private float fireRate = 2.5f;
    [SerializeField] private float damagePerShot = 12f;
    [SerializeField, Range(0f, 1f)] private float accuracy = 0.55f;
    [SerializeField] private LayerMask lineOfSightMask = ~0;

    [Header("Mixamo Animator (Optionnel)")]
    [SerializeField] private Animator animator;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");

    private CharacterController controller;
    private HealthController health;
    private SafeZoneController safeZone;
    private HealthController currentTarget;

    private Vector3 verticalVelocity;
    private Vector3 wanderPoint;
    private float nextWanderTime;
    private float nextFireTime;
    private float nextTargetScanTime;
    private bool isMovingThisFrame;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        health = GetComponent<HealthController>();
        safeZone = FindFirstObjectByType<SafeZoneController>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        PickNewWanderPoint();
    }

    private void Update()
    {
        if (health == null || health.IsDead)
            return;

        isMovingThisFrame = false;
        ApplyGravity();

        if (MatchManager.Instance != null &&
            MatchManager.Instance.State != MatchState.InProgress)
        {
            UpdateAnimator();
            return;
        }

        if (Time.time >= nextTargetScanTime)
        {
            ScanForTarget();
            nextTargetScanTime = Time.time + 0.5f;
        }

        if (IsOutsideSafeZone())
        {
            MoveTowards(safeZone.SafeCenter, moveSpeed);
            UpdateAnimator();
            return;
        }

        if (currentTarget != null && !currentTarget.IsDead)
            EngageTarget();
        else
            Wander();

        UpdateAnimator();
    }

    private void UpdateAnimator()
    {
        if (animator == null)
            return;

        animator.SetFloat(SpeedHash, isMovingThisFrame ? 1f : 0f, 0.1f, Time.deltaTime);
        animator.SetBool(IsGroundedHash, controller.isGrounded);
    }

    private bool IsOutsideSafeZone()
    {
        if (safeZone == null || !safeZone.IsActive)
            return false;

        Vector2 pos = new Vector2(transform.position.x, transform.position.z);
        Vector2 center = new Vector2(safeZone.SafeCenter.x, safeZone.SafeCenter.z);
        return Vector2.Distance(pos, center) > safeZone.CurrentRadius * 0.85f;
    }

    private void ScanForTarget()
    {
        if (MatchManager.Instance == null)
            return;

        HealthController best = null;
        float closest = detectionRange;

        foreach (HealthController candidate in MatchManager.Instance.Participants)
        {
            if (candidate == null || candidate == health || candidate.IsDead)
                continue;

            float dist = Vector3.Distance(transform.position, candidate.transform.position);
            if (dist < closest)
            {
                closest = dist;
                best = candidate;
            }
        }

        currentTarget = best;
    }

    private void EngageTarget()
    {
        Vector3 toTarget = currentTarget.transform.position - transform.position;
        float distance = toTarget.magnitude;

        if (distance > detectionRange * 1.2f)
        {
            currentTarget = null;
            return;
        }

        RotateTowards(toTarget);

        if (distance > stopDistance)
            MoveTowards(currentTarget.transform.position, moveSpeed);

        if (Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + 1f / Mathf.Max(0.1f, fireRate);
            TryShootTarget();
        }
    }

    private void TryShootTarget()
    {
        Vector3 eyePos = transform.position + Vector3.up * 1.5f;
        Vector3 targetPos = currentTarget.transform.position + Vector3.up * 1.2f;
        Vector3 dir = (targetPos - eyePos).normalized;

        if (Physics.Raycast(eyePos, dir, out RaycastHit hit, detectionRange, lineOfSightMask, QueryTriggerInteraction.Ignore))
        {
            if (hit.collider.transform.IsChildOf(currentTarget.transform) && Random.value <= accuracy)
                currentTarget.TakeDamage(damagePerShot);
        }
    }

    private void Wander()
    {
        if (Time.time >= nextWanderTime || Vector3.Distance(transform.position, wanderPoint) < 2f)
            PickNewWanderPoint();

        MoveTowards(wanderPoint, moveSpeed * 0.7f);
    }

    private void PickNewWanderPoint()
    {
        Vector2 rnd = Random.insideUnitCircle * 25f;
        Vector3 basePos = safeZone != null ? safeZone.SafeCenter : transform.position;
        wanderPoint = new Vector3(basePos.x + rnd.x, transform.position.y, basePos.z + rnd.y);
        nextWanderTime = Time.time + Random.Range(4f, 8f);
    }

    private void MoveTowards(Vector3 destination, float speed)
    {
        Vector3 dir = destination - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.01f)
            return;

        isMovingThisFrame = true;
        RotateTowards(dir);
        controller.Move(dir.normalized * speed * Time.deltaTime);
    }

    private void RotateTowards(Vector3 direction)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRot = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
    }

    private void ApplyGravity()
    {
        if (controller.isGrounded && verticalVelocity.y < 0f)
            verticalVelocity.y = -2f;

        verticalVelocity.y += gravity * Time.deltaTime;
        controller.Move(verticalVelocity * Time.deltaTime);
    }
}
