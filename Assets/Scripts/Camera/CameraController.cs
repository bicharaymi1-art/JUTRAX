using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform cameraTransform;

    [Header("Camera Positions")]
    [SerializeField] private Vector3 fpsOffset = new Vector3(0f, 1.65f, 0.05f);
    [SerializeField] private Vector3 tpsOffset = new Vector3(0f, 1.7f, -4f);

    [Header("Camera Settings")]
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float minVerticalAngle = -40f;
    [SerializeField] private float maxVerticalAngle = 75f;
    [SerializeField] private float transitionSpeed = 8f;

    private bool isFirstPerson;
    private float horizontalRotation;
    private float verticalRotation;

    private Vector2 lookInput;
    private Vector2 lookDelta;
    private bool switchRequested;

    private void Start()
    {
        if (cameraTransform == null)
        {
            Camera mainCamera = Camera.main;

            if (mainCamera != null)
                cameraTransform = mainCamera.transform;
        }

        if (player == null || cameraTransform == null)
        {
            Debug.LogError("CameraController: références manquantes.");
            enabled = false;
            return;
        }

        horizontalRotation = player.eulerAngles.y;
    }

    private void LateUpdate()
    {
        if (switchRequested)
        {
            isFirstPerson = !isFirstPerson;
            switchRequested = false;
        }

        UpdateRotation();
        UpdateCameraPosition();
    }

    private void UpdateRotation()
    {
        horizontalRotation +=
            lookInput.x * mouseSensitivity * 100f * Time.deltaTime
            + lookDelta.x * mouseSensitivity;

        verticalRotation -=
            lookInput.y * mouseSensitivity * 100f * Time.deltaTime
            + lookDelta.y * mouseSensitivity;

        lookDelta = Vector2.zero;

        verticalRotation = Mathf.Clamp(
            verticalRotation,
            minVerticalAngle,
            maxVerticalAngle
        );

        player.rotation = Quaternion.Euler(0f, horizontalRotation, 0f);

        cameraTransform.rotation = Quaternion.Euler(
            verticalRotation,
            horizontalRotation,
            0f
        );
    }

    private void UpdateCameraPosition()
    {
        Vector3 offset = isFirstPerson ? fpsOffset : tpsOffset;

        Vector3 targetPosition = player.position +
            player.rotation * offset;

        cameraTransform.position = Vector3.Lerp(
            cameraTransform.position,
            targetPosition,
            transitionSpeed * Time.deltaTime
        );
    }

    // Continuous mobile look joystick.
    public void SetLookInput(Vector2 input)
    {
        lookInput = Vector2.ClampMagnitude(input, 1f);
    }

    // Call with zero when the look joystick is released.
    public void StopLookInput()
    {
        lookInput = Vector2.zero;
    }

    // One-time finger swipe movement.
    public void AddLookDelta(Vector2 delta)
    {
        lookDelta += delta;
    }

    public void SwitchCamera()
    {
        switchRequested = true;
    }

    public void SetFirstPerson(bool active)
    {
        isFirstPerson = active;
    }

    public bool IsFirstPerson()
    {
        return isFirstPerson;
    }
}
