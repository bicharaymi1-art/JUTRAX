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

    private WeaponController currentWeapon;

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

        RefreshDynamicUI();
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
