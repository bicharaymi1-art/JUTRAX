using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    [Header("Weapon Inventory")]
    [SerializeField] private int maxWeapons = 3;
    [SerializeField] private List<WeaponController> weapons =
        new List<WeaponController>();

    [SerializeField] private int selectedWeaponIndex = -1;

    public int WeaponCount => weapons.Count;
    public int SelectedWeaponIndex => selectedWeaponIndex;
    public WeaponController CurrentWeapon =>
        selectedWeaponIndex >= 0 && selectedWeaponIndex < weapons.Count
            ? weapons[selectedWeaponIndex]
            : null;

    public event Action<WeaponController> OnCurrentWeaponChanged;

    public bool AddWeapon(WeaponController weapon)
    {
        if (weapon == null || weapons.Contains(weapon))
            return false;

        if (weapons.Count >= maxWeapons)
        {
            Debug.Log("Inventaire d'armes plein !");
            return false;
        }

        weapons.Add(weapon);
        weapon.Unequip();

        if (selectedWeaponIndex == -1)
            SelectWeapon(0);

        Debug.Log("Arme ajoutée : " + weapon.name);
        return true;
    }

    public bool RemoveWeapon(WeaponController weapon)
    {
        if (weapon == null || !weapons.Contains(weapon))
            return false;

        int removedIndex = weapons.IndexOf(weapon);

        weapon.Unequip();
        weapons.Remove(weapon);

        if (weapons.Count == 0)
        {
            selectedWeaponIndex = -1;
            OnCurrentWeaponChanged?.Invoke(null);
        }
        else if (removedIndex == selectedWeaponIndex)
        {
            selectedWeaponIndex = -1;
            SelectWeapon(Mathf.Min(removedIndex, weapons.Count - 1));
        }
        else if (removedIndex < selectedWeaponIndex)
        {
            selectedWeaponIndex--;
        }

        return true;
    }

    public void SelectWeapon(int index)
    {
        if (index < 0 || index >= weapons.Count)
            return;

        if (CurrentWeapon != null)
            CurrentWeapon.Unequip();

        selectedWeaponIndex = index;
        CurrentWeapon.Equip();
        OnCurrentWeaponChanged?.Invoke(CurrentWeapon);

        Debug.Log("Arme sélectionnée : " + CurrentWeapon.name);
    }

    public void NextWeapon()
    {
        if (weapons.Count <= 1)
            return;

        int nextIndex = (selectedWeaponIndex + 1) % weapons.Count;
        SelectWeapon(nextIndex);
    }

    public void PreviousWeapon()
    {
        if (weapons.Count <= 1)
            return;

        int previousIndex =
            (selectedWeaponIndex - 1 + weapons.Count) % weapons.Count;

        SelectWeapon(previousIndex);
    }

    public void AddAmmoToCurrentWeapon(int amount)
    {
        if (CurrentWeapon == null || amount <= 0)
            return;

        CurrentWeapon.AddAmmo(amount);
    }
}
