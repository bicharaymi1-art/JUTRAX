using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    [Header("Game References")]
    [SerializeField] private HealthController healthController;
    [SerializeField] private InventoryController inventoryController;

    [Header("Health UI")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Text healthText;

    [Header("Weapon UI")]
    [SerializeField] private Text ammoText;
    [SerializeField] private Button reloadButton;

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

        if (reloadButton != null)
            reloadButton.onClick.AddListener(ReloadCurrentWeapon);
    }

    private void OnDisable()
    {
        if (healthController != null)
            healthController.OnHealthChanged -= UpdateHealth;

        if (inventoryController != null)
            inventoryController.OnCurrentWeaponChanged -= BindWeapon;

        if (currentWeapon != null)
            currentWeapon.OnWeaponStateChanged -= UpdateAmmo;

        if (reloadButton != null)
            reloadButton.onClick.RemoveListener(ReloadCurrentWeapon);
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

        if (healthText != null)
        {
            healthText.text =
                Mathf.CeilToInt(current) + " / " +
                Mathf.CeilToInt(maximum);
        }
    }

    private void BindWeapon(WeaponController weapon)
    {
        if (currentWeapon != null)
            currentWeapon.OnWeaponStateChanged -= UpdateAmmo;

        currentWeapon = weapon;

        if (currentWeapon != null)
            currentWeapon.OnWeaponStateChanged += UpdateAmmo;

        UpdateAmmo(currentWeapon);
    }

    private void UpdateAmmo(WeaponController weapon)
    {
        if (weapon == null)
        {
            if (ammoText != null)
                ammoText.text = "AUCUNE ARME";

            if (reloadButton != null)
                reloadButton.interactable = false;

            return;
        }

        if (ammoText != null)
        {
            ammoText.text = weapon.IsReloading
                ? "RECHARGEMENT..."
                : weapon.CurrentAmmo + " / " + weapon.ReserveAmmo;
        }

        if (reloadButton != null)
            reloadButton.interactable = !weapon.IsReloading;
    }

    public void ReloadCurrentWeapon()
    {
        if (currentWeapon != null)
            currentWeapon.Reload();
    }
}
