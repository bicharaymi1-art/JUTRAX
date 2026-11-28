using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    private enum MovementPosture
    {
        Standing,
        Crouching,
        Prone
    }

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float sprintSpeed = 7f;
    [SerializeField] private float crouchSpeed = 2f;
    [SerializeField] private float proneSpeed = 1f;

    [Header("Jump and Gravity")]
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -20f;

    [Header("Postures")]
    [SerializeField] private float standingHeight = 2f;
    [SerializeField] private float crouchingHeight = 1.3f;
    [SerializeField] private float proneHeight = 1f;
    [SerializeField] private float postureTransitionSpeed = 10f;

    [Header("Mixamo Animator (Optionnel)")]
    [SerializeField] private Animator animator;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
    private static readonly int IsCrouchingHash = Animator.StringToHash("IsCrouching");
    private static readonly int IsProneHash = Animator.StringToHash("IsProne");
    private static readonly int JumpHash = Animator.StringToHash("Jump");

    private CharacterController controller;
    private Vector2 moveInput;
    private Vector3 verticalVelocity;
    private Vector3 standingCenter;

    private bool isSprinting;
    private bool jumpRequested;

    private MovementPosture posture = MovementPosture.Standing;

    public bool IsGrounded => controller != null && controller.isGrounded;
    public bool IsCrouching => posture == MovementPosture.Crouching;
    public bool IsProne => posture == MovementPosture.Prone;
    public bool IsStanding => posture == MovementPosture.Standing;

    private bool IsFullyStanding =>
        controller != null && controller.height >= standingHeight - 0.01f;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        standingHeight = Mathf.Max(standingHeight, controller.radius * 2f);
        standingCenter = controller.center;
        controller.height = standingHeight;
    }

    private void Update()
    {
        HandlePosture();
        HandleMovementAndGravity();
        UpdateAnimator();
    }

    private void HandleMovementAndGravity()
    {
        bool grounded = controller.isGrounded;

        if (grounded && verticalVelocity.y < 0f)
            verticalVelocity.y = -2f;

        if (jumpRequested && grounded && posture == MovementPosture.Standing && IsFullyStanding)
        {
            verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            if (animator != null)
                animator.SetTrigger(JumpHash);
        }

        jumpRequested = false;

        Vector3 direction = transform.right * moveInput.x + transform.forward * moveInput.y;
        float speed;

        if (posture == MovementPosture.Crouching)
            speed = crouchSpeed;
        else if (posture == MovementPosture.Prone)
            speed = proneSpeed;
        else if (!IsFullyStanding)
            speed = crouchSpeed;
        else
            speed = isSprinting ? sprintSpeed : walkSpeed;

        verticalVelocity.y += gravity * Time.deltaTime;

        Vector3 totalMotion = (direction.normalized * speed + verticalVelocity) * Time.deltaTime;
        controller.Move(totalMotion);
    }

    private void UpdateAnimator()
    {
        if (animator == null)
            return;

        float currentSpeed = moveInput.magnitude * (isSprinting ? 1f : 0.5f);
        animator.SetFloat(SpeedHash, currentSpeed, 0.1f, Time.deltaTime);
        animator.SetBool(IsGroundedHash, controller.isGrounded);
        animator.SetBool(IsCrouchingHash, posture == MovementPosture.Crouching);
        animator.SetBool(IsProneHash, posture == MovementPosture.Prone);
    }

    private void HandlePosture()
    {
        float targetHeight;

        if (posture == MovementPosture.Crouching)
            targetHeight = crouchingHeight;
        else if (posture == MovementPosture.Prone)
            targetHeight = proneHeight;
        else
            targetHeight = standingHeight;

        targetHeight = Mathf.Max(targetHeight, controller.radius * 2f);

        if (targetHeight > controller.height && !CanFitHeight(targetHeight))
            return;

        float newHeight = Mathf.MoveTowards(
            controller.height,
            targetHeight,
            postureTransitionSpeed * Time.deltaTime
        );

        controller.height = newHeight;
        controller.center = standingCenter - Vector3.up * ((standingHeight - newHeight) * 0.5f);
    }

    private bool CanFitHeight(float height)
    {
        float radius = controller.radius * 0.95f;
        Vector3 center = standingCenter - Vector3.up * ((standingHeight - height) * 0.5f);
        Vector3 worldCenter = transform.TransformPoint(center);
        float halfSegment = Mathf.Max(0f, height * 0.5f - radius);

        Vector3 top = worldCenter + transform.up * halfSegment;
        Vector3 bottom = worldCenter - transform.up * halfSegment;

        Collider[] overlaps = Physics.OverlapCapsule(
            bottom,
            top,
            radius,
            Physics.AllLayers,
            QueryTriggerInteraction.Ignore
        );

        foreach (Collider other in overlaps)
        {
            if (other != controller && !other.transform.IsChildOf(transform))
                return false;
        }

        return true;
    }

    public void SetMoveInput(Vector2 input) => moveInput = Vector2.ClampMagnitude(input, 1f);

    public void SetSprint(bool active)
    {
        isSprinting = active && posture == MovementPosture.Standing && IsFullyStanding;
    }

    public void RequestJump()
    {
        if (posture == MovementPosture.Standing && IsFullyStanding)
            jumpRequested = true;
    }

    public void SetCrouch(bool active)
    {
        if (active)
            SetPosture(MovementPosture.Crouching);
        else if (posture == MovementPosture.Crouching)
            SetPosture(MovementPosture.Standing);
    }

    public void SetProne(bool active)
    {
        if (active)
            SetPosture(MovementPosture.Prone);
        else if (posture == MovementPosture.Prone)
            SetPosture(MovementPosture.Standing);
    }

    public void ToggleCrouch()
    {
        SetPosture(posture == MovementPosture.Crouching ? MovementPosture.Standing : MovementPosture.Crouching);
    }

    public void ToggleProne()
    {
        SetPosture(posture == MovementPosture.Prone ? MovementPosture.Standing : MovementPosture.Prone);
    }

    private void SetPosture(MovementPosture newPosture)
    {
        if (posture == newPosture)
            return;

        posture = newPosture;
        isSprinting = false;
        jumpRequested = false;
    }
}
