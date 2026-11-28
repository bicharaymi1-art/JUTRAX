using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(PlayerController))]
public class MobileInputBridge : MonoBehaviour
{
    [Header("Auto-Detected UI References")]
    [SerializeField] private MobileJoystick moveJoystick;
    [SerializeField] private MobileLookJoystick lookJoystick;
    [SerializeField] private CameraController cameraController;

    private PlayerController playerController;
    private InventoryController inventoryController;
    private MedkitInventory medkitInventory;
    private GrenadeController grenadeController;
    private ParachuteController parachuteController;
    private PeekController peekController;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        inventoryController = GetComponent<InventoryController>();
        medkitInventory = GetComponent<MedkitInventory>();
        grenadeController = GetComponent<GrenadeController>();
        parachuteController = GetComponent<ParachuteController>();
        peekController = GetComponent<PeekController>();
    }

    private void Start()
    {
        if (cameraController == null)
            cameraController = FindFirstObjectByType<CameraController>();

        if (moveJoystick == null)
            moveJoystick = FindFirstObjectByType<MobileJoystick>();

        if (lookJoystick == null)
            lookJoystick = FindFirstObjectByType<MobileLookJoystick>();

        BindUIButtons();
    }

    private void BindUIButtons()
    {
        GameObject hud = GameObject.Find("JUTRAX_MobileHUD");
        if (hud == null)
            return;

        BindButton(hud.transform, "Btn_Fire", OnFirePressed);
        BindButton(hud.transform, "Btn_Jump", OnJumpPressed);
        BindButton(hud.transform, "Btn_Crouch", OnCrouchPressed);
        BindButton(hud.transform, "Btn_Grenade", OnGrenadePressed);
        BindButton(hud.transform, "Btn_Medkit", OnMedkitPressed);
        BindButton(hud.transform, "Btn_Camera", OnCameraSwitchPressed);
        BindButton(hud.transform, "Btn_PeekLeft", OnPeekLeftPressed);
        BindButton(hud.transform, "Btn_PeekRight", OnPeekRightPressed);
    }

    private void BindButton(Transform root, string buttonName, UnityEngine.Events.UnityAction action)
    {
        Transform child = root.Find(buttonName);
        if (child == null)
            return;

        Button btn = child.GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.RemoveListener(action);
            btn.onClick.AddListener(action);
        }
    }

    private void Update()
    {
        Vector2 move = Vector2.zero;

        if (moveJoystick != null)
            move = moveJoystick.InputDirection;

        if (move.sqrMagnitude < 0.01f)
        {
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            move = Vector2.ClampMagnitude(new Vector2(h, v), 1f);
        }

        if (parachuteController != null && parachuteController.IsDropping)
        {
            parachuteController.SetGlideInput(move);
            return;
        }

        playerController.SetMoveInput(move);
        playerController.SetSprint(move.magnitude > 0.85f || Input.GetKey(KeyCode.LeftShift));

        if (cameraController != null && lookJoystick != null)
            cameraController.SetLookInput(lookJoystick.LookDirection);

        HandleKeyboardShortcuts();
    }

    private void HandleKeyboardShortcuts()
    {
        if (Input.GetKeyDown(KeyCode.Space)) OnJumpPressed();
        if (Input.GetKeyDown(KeyCode.C)) OnCrouchPressed();
        if (Input.GetKeyDown(KeyCode.G)) OnGrenadePressed();
        if (Input.GetKeyDown(KeyCode.H)) OnMedkitPressed();
        if (Input.GetKeyDown(KeyCode.V)) OnCameraSwitchPressed();
        if (Input.GetMouseButton(0)) OnFirePressed();
    }

    public void OnFirePressed()
    {
        if (inventoryController != null && inventoryController.CurrentWeapon != null)
            inventoryController.CurrentWeapon.TryShoot();
    }

    public void OnJumpPressed()
    {
        if (parachuteController != null && parachuteController.IsDropping)
        {
            parachuteController.DeployParachute();
            return;
        }

        if (playerController != null)
            playerController.RequestJump();
    }

    public void OnCrouchPressed()
    {
        if (playerController != null)
            playerController.ToggleCrouch();
    }

    public void OnGrenadePressed()
    {
        if (grenadeController != null)
            grenadeController.TryThrowGrenade();
    }

    public void OnMedkitPressed()
    {
        if (medkitInventory != null)
            medkitInventory.TryUseMedkit();
    }

    public void OnPeekLeftPressed() { if (peekController != null) peekController.TogglePeekLeft(); }
    public void OnPeekRightPressed() { if (peekController != null) peekController.TogglePeekRight(); }

    public void OnCameraSwitchPressed()
    {
        if (cameraController != null)
            cameraController.SwitchCamera();
    }
}
