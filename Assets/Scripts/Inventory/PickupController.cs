using UnityEngine;

public class PickupController : MonoBehaviour
{
    public enum PickupType
    {
        Weapon,
        Ammunition
    }

    [Header("Pickup Settings")]
    [SerializeField] private PickupType pickupType;
    [SerializeField] private WeaponController weapon;
    [SerializeField] private int ammunitionAmount = 30;

    private bool collected;

    public bool TryCollect(InventoryController inventory)
    {
        if (collected || inventory == null)
            return false;

        bool success = false;

        switch (pickupType)
        {
            case PickupType.Weapon:
                if (weapon == null || weapon.gameObject == gameObject)
                {
                    Debug.LogError(
                        "PickupController : l'arme doit être sur un objet distinct."
                    );
                    return false;
                }

                Transform originalParent = weapon.transform.parent;

                weapon.transform.SetParent(inventory.transform, true);
                success = inventory.AddWeapon(weapon);

                if (!success)
                    weapon.transform.SetParent(originalParent, true);
                break;

            case PickupType.Ammunition:
                if (ammunitionAmount <= 0 ||
                    inventory.CurrentWeapon == null)
                    return false;

                inventory.AddAmmoToCurrentWeapon(ammunitionAmount);
                success = true;
                break;
        }

        if (!success)
            return false;

        collected = true;

        Debug.Log("Objet ramassé : " + gameObject.name);

        Destroy(gameObject);
        return true;
    }

    private void OnTriggerEnter(Collider other)
    {
        InventoryController inventory =
            other.GetComponentInParent<InventoryController>();

        if (inventory != null)
            TryCollect(inventory);
    }
}
