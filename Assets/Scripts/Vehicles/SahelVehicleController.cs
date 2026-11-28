using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SahelVehicleController : MonoBehaviour
{
    [Header("Vehicle Settings")]
    [SerializeField] private float maxSpeed = 24f;
    [SerializeField] private float acceleration = 14f;
    [SerializeField] private float turnSpeed = 85f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private Transform driverSeat;
    [SerializeField] private Transform exitPoint;

    private CharacterController controller;
    private PlayerController currentDriver;
    private Vector2 driveInput;
    private float currentSpeed;
    private float verticalVelocity;

    public bool HasDriver => currentDriver != null;
    public PlayerController CurrentDriver => currentDriver;

    public event Action<bool> OnDriverStateChanged;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    public void SetDriveInput(Vector2 input)
    {
        driveInput = Vector2.ClampMagnitude(input, 1f);
    }

    public bool TryEnterVehicle(PlayerController player)
    {
        if (HasDriver || player == null) return false;

        currentDriver = player;
        CharacterController pcc = player.GetComponent<CharacterController>();
        if (pcc != null) pcc.enabled = false;
        player.enabled = false;

        Transform seat = driverSeat != null ? driverSeat : transform;
        player.transform.SetParent(seat);
        player.transform.localPosition = Vector3.zero;
        player.transform.localRotation = Quaternion.identity;

        OnDriverStateChanged?.Invoke(true);
        return true;
    }

    public void ExitVehicle()
    {
        if (!HasDriver) return;

        PlayerController exiting = currentDriver;
        currentDriver = null;
        driveInput = Vector2.zero;

        exiting.transform.SetParent(null);
        Vector3 dropPos = exitPoint != null
            ? exitPoint.position
            : transform.position - transform.right * 2.2f + Vector3.up * 0.5f;
        exiting.transform.position = dropPos;

        CharacterController pcc = exiting.GetComponent<CharacterController>();
        if (pcc != null) pcc.enabled = true;
        exiting.enabled = true;

        OnDriverStateChanged?.Invoke(false);
    }

    private void Update()
    {
        float targetSpeed = HasDriver ? driveInput.y * maxSpeed : 0f;
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.deltaTime);

        if (HasDriver && Mathf.Abs(currentSpeed) > 0.5f)
        {
            float steer = driveInput.x * turnSpeed * Mathf.Sign(currentSpeed) * Time.deltaTime;
            transform.Rotate(0f, steer, 0f);
        }

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        else
            verticalVelocity += gravity * Time.deltaTime;

        Vector3 move = transform.forward * currentSpeed + Vector3.up * verticalVelocity;
        controller.Move(move * Time.deltaTime);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (Mathf.Abs(currentSpeed) < 10f) return;

        HealthController targetHealth = hit.collider.GetComponentInParent<HealthController>();
        if (targetHealth != null && (currentDriver == null || targetHealth.gameObject != currentDriver.gameObject))
        {
            targetHealth.TakeDamage(Mathf.Abs(currentSpeed) * 4.5f);
        }
    }
}
