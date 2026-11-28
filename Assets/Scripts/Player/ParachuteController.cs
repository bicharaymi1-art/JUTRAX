using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerController))]
public class ParachuteController : MonoBehaviour
{
    [Header("Drop Settings")]
    [SerializeField] private float dropAltitude = 180f;
    [SerializeField] private float freeFallSpeed = 28f;
    [SerializeField] private float parachuteFallSpeed = 7f;
    [SerializeField] private float glideHorizontalSpeed = 16f;
    [SerializeField] private float autoDeployHeight = 45f;
    [SerializeField] private LayerMask groundLayers = ~0;

    [Header("Visuals (Optionnel)")]
    [SerializeField] private GameObject parachuteCanopy;

    private CharacterController controller;
    private PlayerController playerController;
    private Vector2 glideInput;
    private bool isDropping;
    private bool parachuteDeployed;

    public bool IsDropping => isDropping;
    public bool IsParachuteDeployed => parachuteDeployed;

    public event Action<bool> OnDropStateChanged;
    public event Action<bool> OnParachuteStateChanged;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        playerController = GetComponent<PlayerController>();

        if (parachuteCanopy != null)
            parachuteCanopy.SetActive(false);
    }

    public void StartAirDrop(Vector3 dropZoneCenter, float randomRadius = 40f)
    {
        Vector2 offset = UnityEngine.Random.insideUnitCircle * randomRadius;
        Vector3 startPos = new Vector3(
            dropZoneCenter.x + offset.x,
            dropAltitude,
            dropZoneCenter.z + offset.y
        );

        controller.enabled = false;
        transform.position = startPos;
        controller.enabled = true;

        isDropping = true;
        parachuteDeployed = false;
        playerController.enabled = false;

        if (parachuteCanopy != null)
            parachuteCanopy.SetActive(false);

        OnDropStateChanged?.Invoke(true);
    }

    public void DeployParachute()
    {
        if (!isDropping || parachuteDeployed)
            return;

        parachuteDeployed = true;

        if (parachuteCanopy != null)
            parachuteCanopy.SetActive(true);

        OnParachuteStateChanged?.Invoke(true);
    }

    public void SetGlideInput(Vector2 input)
    {
        glideInput = Vector2.ClampMagnitude(input, 1f);
    }

    private void Update()
    {
        if (!isDropping)
            return;

        float groundDistance = GetHeightAboveGround();

        if (!parachuteDeployed && groundDistance <= autoDeployHeight)
            DeployParachute();

        float fallSpeed = parachuteDeployed ? parachuteFallSpeed : freeFallSpeed;
        Vector3 horizontalDir = transform.right * glideInput.x + transform.forward * glideInput.y;
        Vector3 motion = (horizontalDir.normalized * glideHorizontalSpeed + Vector3.down * fallSpeed) * Time.deltaTime;

        controller.Move(motion);

        if (controller.isGrounded || groundDistance <= 0.35f)
            Land();
    }

    private float GetHeightAboveGround()
    {
        if (Physics.Raycast(transform.position + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 500f, groundLayers, QueryTriggerInteraction.Ignore))
            return Mathf.Max(0f, hit.distance - 0.5f);

        return transform.position.y;
    }

    private void Land()
    {
        isDropping = false;
        parachuteDeployed = false;
        glideInput = Vector2.zero;

        if (parachuteCanopy != null)
            parachuteCanopy.SetActive(false);

        playerController.enabled = true;

        OnParachuteStateChanged?.Invoke(false);
        OnDropStateChanged?.Invoke(false);
    }
}
