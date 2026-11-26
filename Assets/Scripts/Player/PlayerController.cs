using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float sprintSpeed = 7f;
    [SerializeField] private float crouchSpeed = 2f;

    [Header("Jump and Gravity")]
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -20f;

    [Header("Crouch")]
    [SerializeField] private float standingHeight = 2f;
    [SerializeField] private float crouchingHeight = 1f;

    private CharacterController controller;
    private Vector2 moveInput;
    private Vector3 verticalVelocity;

    private bool isSprinting;
    private bool isCrouching;
    private bool jumpRequested;

    public bool IsGrounded => controller != null && controller.isGrounded;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        controller.height = standingHeight;
    }

    private void Update()
    {
        HandleMovement();
        HandleJump();
        HandleGravity();
        HandleCrouch();
    }

    private void HandleMovement()
    {
        Vector3 direction =
            transform.right * moveInput.x +
            transform.forward * moveInput.y;

        float speed = isCrouching
            ? crouchSpeed
            : isSprinting ? sprintSpeed : walkSpeed;

        controller.Move(direction.normalized * speed * Time.deltaTime);
    }

    private void HandleJump()
    {
        if (jumpRequested && controller.isGrounded && !isCrouching)
        {
            verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        jumpRequested = false;
    }

    private void HandleGravity()
    {
        if (controller.isGrounded && verticalVelocity.y < 0)
        {
            verticalVelocity.y = -2f;
        }

        verticalVelocity.y += gravity * Time.deltaTime;

        controller.Move(verticalVelocity * Time.deltaTime);
    }

    private void HandleCrouch()
    {
        float targetHeight = isCrouching
            ? crouchingHeight
            : standingHeight;

        controller.height = Mathf.Lerp(
            controller.height,
            targetHeight,
            10f * Time.deltaTime
        );
    }

    // Methods reserved for mobile joystick and buttons.

    public void SetMoveInput(Vector2 input)
    {
        moveInput = Vector2.ClampMagnitude(input, 1f);
    }

    public void SetSprint(bool active)
    {
        isSprinting = active;
    }

    public void RequestJump()
    {
        jumpRequested = true;
    }

    public void SetCrouch(bool active)
    {
        isCrouching = active;
    }
}
