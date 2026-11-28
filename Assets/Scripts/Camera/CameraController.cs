using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform cameraTransform;

    [Header("Camera Positions")]
    [SerializeField] private Vector3 fpsOffset = new Vector3(0f, 1.65f, 0.05f);
    [SerializeField] private Vector3 tpsOffset = new Vector3(0f, 1.7f, -4f);

    [Header("Collision Settings (Section 3)")]
    [SerializeField] private LayerMask collisionLayers = ~0;
    [SerializeField] private float collisionRadius = 0.2f;
    [SerializeField] private float minWallDistance = 0.3f;

    [Header("Camera Settings")]
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float minVerticalAngle = -40f;
    [SerializeField] private float maxVerticalAngle = 75f;
    [SerializeField] private float transitionSpeed = 12f;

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
        Vector3 pivotPosition = player.position + Vector3.up * fpsOffset.y;

        if (isFirstPerson)
        {
            Vector3 fpsTarget = player.position + player.rotation * fpsOffset;
            cameraTransform.position = Vector3.Lerp(
                cameraTransform.position,
                fpsTarget,
                transitionSpeed * Time.deltaTime
            );
            return;
        }

        // Mode TPS avec détection d'obstacles (empêche de voir à travers les murs)
        Vector3 desiredPosition = player.position + cameraTransform.rotation * new Vector3(tpsOffset.x, 0f, tpsOffset.z);
        Vector3 direction = desiredPosition - pivotPosition;
        float distance = direction.magnitude;

        if (distance > 0.001f)
        {
            if (Physics.SphereCast(
                pivotPosition,
                collisionRadius,
                direction.normalized,
                out RaycastHit hit,
                distance,
                collisionLayers,
                QueryTriggerInteraction.Ignore))
            {
                float safeDistance = Mathf.Max(minWallDistance, hit.distance - collisionRadius);
                desiredPosition = pivotPosition + direction.normalized * safeDistance;
            }
        }

        cameraTransform.position = Vector3.Lerp(
            cameraTransform.position,
            desiredPosition,
            transitionSpeed * Time.deltaTime
        );
    }

    public void SetLookInput(Vector2 input)
    {
        lookInput = Vector2.ClampMagnitude(input, 1f);
    }

    public void StopLookInput()
    {
        lookInput = Vector2.zero;
    }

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
