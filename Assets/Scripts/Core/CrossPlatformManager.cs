using UnityEngine;

public enum TargetDevicePlatform
{
    AndroidMobile,
    AppleIOS,
    WindowsPC,
    AppleMacOS
}

public class CrossPlatformManager : MonoBehaviour
{
    public static CrossPlatformManager Instance { get; private set; }

    [Header("Platform Detection")]
    [SerializeField] private TargetDevicePlatform activePlatform;
    [SerializeField] private bool forceMobileUIInEditor = false;

    [Header("UI & Input References")]
    [SerializeField] private GameObject mobileTouchControlsRoot;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private WeaponController weaponController;

    public TargetDevicePlatform ActivePlatform => activePlatform;
    public bool IsMobileDevice =>
        activePlatform == TargetDevicePlatform.AndroidMobile ||
        activePlatform == TargetDevicePlatform.AppleIOS;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        DetectPlatform();
    }

    private void Start()
    {
        ConfigureControlsForPlatform();
    }

    private void DetectPlatform()
    {
#if UNITY_ANDROID
        activePlatform = TargetDevicePlatform.AndroidMobile;
#elif UNITY_IOS
        activePlatform = TargetDevicePlatform.AppleIOS;
#elif UNITY_STANDALONE_OSX
        activePlatform = TargetDevicePlatform.AppleMacOS;
#else
        activePlatform = TargetDevicePlatform.WindowsPC;
#endif

#if UNITY_EDITOR
        if (forceMobileUIInEditor)
            activePlatform = TargetDevicePlatform.AndroidMobile;
#endif
        Debug.Log("JUTRAX Cross-Platform détecté : " + activePlatform);
    }

    public void ConfigureControlsForPlatform()
    {
        bool useMobile = IsMobileDevice;

        if (mobileTouchControlsRoot != null)
            mobileTouchControlsRoot.SetActive(useMobile);

        if (!useMobile)
        {
            // Configuration PC / Mac (Clavier + Souris)
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void Update()
    {
        // Gestion native Clavier / Souris pour PC (Windows) et Apple (macOS)
        if (IsMobileDevice)
            return;

        HandleDesktopInputs();
    }

    private void HandleDesktopInputs()
    {
        if (playerController != null)
        {
            Vector2 move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            playerController.SetMoveInput(move);
            playerController.SetSprint(Input.GetKey(KeyCode.LeftShift));

            if (Input.GetButtonDown("Jump"))
                playerController.RequestJump();

            if (Input.GetKeyDown(KeyCode.C))
                playerController.ToggleCrouch();

            if (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.LeftControl))
                playerController.ToggleProne();
        }

        if (cameraController != null)
        {
            Vector2 mouseDelta = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
            cameraController.AddLookDelta(mouseDelta);

            if (Input.GetKeyDown(KeyCode.V))
                cameraController.SwitchCamera();
        }

        if (weaponController != null)
        {
            if (Input.GetMouseButton(0))
                weaponController.TryShoot();

            if (Input.GetKeyDown(KeyCode.R))
                weaponController.Reload();
        }

        // Déverrouiller la souris avec Échap sur PC/Mac
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool locked = Cursor.lockState == CursorLockMode.Locked;
            Cursor.lockState = locked ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = locked;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

}
