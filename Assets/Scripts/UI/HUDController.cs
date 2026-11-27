using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    [Header("Game References")]
    [SerializeField] private HealthController healthController;
    [SerializeField] private InventoryController inventoryController;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PickupInteractor pickupInteractor;

    [Header("Health UI")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Text healthText;

    [Header("Weapon UI")]
    [SerializeField] private Text ammoText;
    [SerializeField] private Text weaponNameText;
    [SerializeField] private Text weaponCountText;
    [SerializeField] private Button reloadButton;

    [Header("Player UI")]
    [SerializeField] private Text postureText;

    [Header("Pickup UI")]
    [SerializeField] private Text pickupText;

    [Header("Match UI")]
    [SerializeField] private Text aliveCountText;
    [SerializeField] private Text matchStateText;
    [SerializeField] private Text countdownText;
    [SerializeField] private Text matchResultText;

    private WeaponController currentWeapon;
    private MatchManager matchManager;

    private void OnEnable()
    {
        if (healthController != null)
        {
            healthController.OnHealthChanged += UpdateHealth;
            RefreshHealth();
        }

        if (inventoryController != null)
        {
            inventoryController.OnCurrentWeaponChanged += BindWeapon;
            BindWeapon(inventoryController.CurrentWeapon);
        }

        if (pickupInteractor != null)
            pickupInteractor.OnPickupAvailabilityChanged += UpdatePickupAvailability;

        if (reloadButton != null)
            reloadButton.onClick.AddListener(ReloadCurrentWeapon);

        BindMatchManager();
        RefreshDynamicUI();
    }

    private void Start()
    {
        // Nouvelle tentative après l'initialisation de tous les objets.
        BindMatchManager();
    }

    private void OnDisable()
    {
        if (healthController != null)
            healthController.OnHealthChanged -= UpdateHealth;

        if (inventoryController != null)
            inventoryController.OnCurrentWeaponChanged -= BindWeapon;

        if (pickupInteractor != null)
            pickupInteractor.OnPickupAvailabilityChanged -= UpdatePickupAvailability;

        if (currentWeapon != null)
            currentWeapon.OnWeaponStateChanged -= UpdateAmmo;

        if (reloadButton != null)
            reloadButton.onClick.RemoveListener(ReloadCurrentWeapon);

        UnbindMatchManager();
    }

    private void Update()
    {
        RefreshDynamicUI();
    }

    private void RefreshDynamicUI()
    {
        UpdateWeaponInfo();
        UpdatePosture();
        UpdatePickup();
    }

    private void RefreshHealth()
    {
        if (healthController == null)
            return;

        UpdateHealth(
            healthController.CurrentHealth,
            healthController.MaxHealth
        );
    }

    private void UpdateHealth(float current, float maximum)
    {
        if (healthSlider != null)
        {
            healthSlider.minValue = 0f;
            healthSlider.maxValue = maximum;
            healthSlider.value = current;
        }

        SetText(
            healthText,
            Mathf.CeilToInt(current) + " / " +
            Mathf.CeilToInt(maximum)
        );
    }

    private void BindWeapon(WeaponController weapon)
    {
        if (currentWeapon != null)
            currentWeapon.OnWeaponStateChanged -= UpdateAmmo;

        currentWeapon = weapon;

        if (currentWeapon != null)
            currentWeapon.OnWeaponStateChanged += UpdateAmmo;

        UpdateAmmo(currentWeapon);
        UpdateWeaponInfo();
    }

    private void UpdateAmmo(WeaponController weapon)
    {
        if (weapon == null)
        {
            SetText(ammoText, "AUCUNE ARME");

            if (reloadButton != null)
                reloadButton.interactable = false;

            return;
        }

        SetText(
            ammoText,
            weapon.IsReloading
                ? "RECHARGEMENT..."
                : weapon.CurrentAmmo + " / " + weapon.ReserveAmmo
        );

        if (reloadButton != null)
            reloadButton.interactable = weapon.CanReload;
    }

    private void UpdateWeaponInfo()
    {
        SetText(
            weaponNameText,
            currentWeapon != null ? currentWeapon.name : "AUCUNE ARME"
        );

        if (inventoryController != null)
        {
            SetText(
                weaponCountText,
                "ARMES : " + inventoryController.WeaponCount
            );
        }
    }

    private void UpdatePosture()
    {
        if (playerController == null)
            return;

        string posture = "DEBOUT";

        if (playerController.IsProne)
            posture = "ALLONGÉ";
        else if (playerController.IsCrouching)
            posture = "ACCROUPI";

        SetText(postureText, posture);
    }

    private void UpdatePickupAvailability(bool available)
    {
        UpdatePickup();
    }

    private void UpdatePickup()
    {
        if (pickupInteractor == null)
            return;

        string message = "";

        if (pickupInteractor.HasNearbyPickup &&
            pickupInteractor.NearbyPickup != null)
        {
            message = "RAMASSER : " +
                pickupInteractor.NearbyPickup.name;
        }

        SetText(pickupText, message);
    }

    private void BindMatchManager()
    {
        if (matchManager != null || MatchManager.Instance == null)
            return;

        matchManager = MatchManager.Instance;

        matchManager.OnAliveCountChanged += UpdateAliveCount;
        matchManager.OnStateChanged += UpdateMatchState;
        matchManager.OnCountdownTick += UpdateCountdown;
        matchManager.OnWinnerDeclared += UpdateWinner;

        RefreshMatchUI();
    }

    private void UnbindMatchManager()
    {
        if (matchManager == null)
            return;

        matchManager.OnAliveCountChanged -= UpdateAliveCount;
        matchManager.OnStateChanged -= UpdateMatchState;
        matchManager.OnCountdownTick -= UpdateCountdown;
        matchManager.OnWinnerDeclared -= UpdateWinner;

        matchManager = null;
    }

    private void RefreshMatchUI()
    {
        if (matchManager == null)
            return;

        UpdateAliveCount(matchManager.AliveCount);
        UpdateMatchState(matchManager.State);
        UpdateCountdown(
            matchManager.State == MatchState.Countdown
                ? matchManager.CountdownRemaining
                : 0f
        );
    }

    private void UpdateAliveCount(int count)
    {
        SetText(
            aliveCountText,
            "SURVIVANTS : " + count
        );
    }

    private void UpdateMatchState(MatchState state)
    {
        string label;

        switch (state)
        {
            case MatchState.Countdown:
                label = "PRÉPARATION";
                break;

            case MatchState.InProgress:
                label = "EN COMBAT";
                break;

            case MatchState.Finished:
                label = "PARTIE TERMINÉE";
                break;

            default:
                label = "EN ATTENTE";
                break;
        }

        SetText(matchStateText, label);

        if (state != MatchState.Countdown)
            SetText(countdownText, "");
        else if (matchManager != null)
            UpdateCountdown(matchManager.CountdownRemaining);

        if (state == MatchState.Finished)
        {
            SetText(
                matchResultText,
                matchManager != null && matchManager.Winner != null
                    ? "VICTOIRE : " + matchManager.Winner.name
                    : "PARTIE TERMINÉE SANS VAINQUEUR"
            );
        }
        else
        {
            SetText(matchResultText, "");
        }
    }

    private void UpdateCountdown(float remaining)
    {
        if (matchManager == null || matchManager.State != MatchState.Countdown)
        {
            SetText(countdownText, "");
            return;
        }

        SetText(
            countdownText,
            "DÉBUT DANS : " + Mathf.CeilToInt(remaining)
        );
    }

    private void UpdateWinner(HealthController winner)
    {
        SetText(
            matchResultText,
            winner != null
                ? "VICTOIRE : " + winner.name
                : "PARTIE TERMINÉE SANS VAINQUEUR"
        );
    }

    private void SetText(Text target, string value)
    {
        if (target != null && target.text != value)
            target.text = value;
    }

    public void ReloadCurrentWeapon()
    {
        if (currentWeapon != null)
            currentWeapon.Reload();
    }
}
