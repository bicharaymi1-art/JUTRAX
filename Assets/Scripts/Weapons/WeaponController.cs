using System;
using System.Collections;
using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [Header("Weapon Settings")]
    [SerializeField] private float damage = 25f;
    [SerializeField] private float fireRate = 8f;
    [SerializeField] private float range = 200f;

    [Header("Ammunition")]
    [SerializeField] private int magazineSize = 30;
    [SerializeField] private int currentAmmo = 30;
    [SerializeField] private int reserveAmmo = 120;
    [SerializeField] private float reloadDuration = 2f;

    [Header("Shooting")]
    [SerializeField] private Camera aimCamera;
    [SerializeField] private LayerMask hitLayers = ~0;
    [SerializeField] private bool requireMatchInProgress = true;

    private float nextFireTime;
    private bool isReloading;
    private bool isEquipped = true;
    private Transform ownerRoot;

    public int CurrentAmmo => currentAmmo;
    public int ReserveAmmo => reserveAmmo;
    public bool IsReloading => isReloading;
    public bool CanReload =>
        isEquipped &&
        !isReloading &&
        currentAmmo < magazineSize &&
        reserveAmmo > 0;

    public event Action<WeaponController> OnWeaponStateChanged;

    private void Awake()
    {
        ownerRoot = transform.root;
    }

    public void TryShoot()
    {
        if (!isEquipped || isReloading)
            return;

        if (requireMatchInProgress &&
            MatchManager.Instance != null &&
            MatchManager.Instance.State != MatchState.InProgress)
        {
            return;
        }

        if (Time.time < nextFireTime)
            return;

        if (currentAmmo <= 0)
        {
            Debug.Log("Chargeur vide !");
            return;
        }

        if (aimCamera == null)
        {
            Debug.LogError("WeaponController : caméra de visée manquante.");
            return;
        }

        nextFireTime = Time.time + 1f / Mathf.Max(0.01f, fireRate);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayGunshot(transform.position);
        if (JutraxSoundEffects.Instance != null) JutraxSoundEffects.Instance.PlayShoot(transform.position);
        currentAmmo--;
        OnWeaponStateChanged?.Invoke(this);

        // En TPS, on décale l'origine du rayon devant la caméra pour éviter de toucher le joueur
        float cameraOffset = Vector3.Distance(aimCamera.transform.position, ownerRoot.position);
        Vector3 rayOrigin = aimCamera.transform.position + aimCamera.transform.forward * Mathf.Max(0.2f, cameraOffset * 0.5f);
        Ray ray = new Ray(rayOrigin, aimCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, range, hitLayers, QueryTriggerInteraction.Ignore))
        {
            // Sécurité supplémentaire : ignorer ses propres colliders
            if (ownerRoot != null && hit.collider.transform.IsChildOf(ownerRoot))
                return;

            Debug.Log("Impact : " + hit.collider.name);

            IDamageable target = hit.collider.GetComponentInParent<IDamageable>();

            if (target != null) { if (AudioManager.Instance != null) AudioManager.Instance.PlayHitMarker(hit.point);
                target.TakeDamage(damage); }
        }

        Debug.Log("Tir effectué. Munitions : " + currentAmmo);
    }

    public void Reload()
    {
        if (!isEquipped || isReloading)
            return;

        if (currentAmmo >= magazineSize || reserveAmmo <= 0)
            return;

        StartCoroutine(ReloadRoutine());
    }

    private IEnumerator ReloadRoutine()
    {
        isReloading = true;

        Debug.Log("Rechargement en cours...");
        if (AudioManager.Instance != null) AudioManager.Instance.PlayReload(transform.position);
        if (JutraxSoundEffects.Instance != null) JutraxSoundEffects.Instance.PlayReload();
        OnWeaponStateChanged?.Invoke(this);

        yield return new WaitForSeconds(reloadDuration);

        int neededAmmo = magazineSize - currentAmmo;
        int ammoToLoad = Mathf.Min(neededAmmo, reserveAmmo);

        currentAmmo += ammoToLoad;
        reserveAmmo -= ammoToLoad;

        isReloading = false;
        OnWeaponStateChanged?.Invoke(this);

        Debug.Log("Rechargement terminé. Munitions : " + currentAmmo);
    }

    public void Equip()
    {
        isEquipped = true;
        gameObject.SetActive(true);
    }

    public void Unequip()
    {
        isEquipped = false;
        StopAllCoroutines();
        isReloading = false;
        gameObject.SetActive(false);
    }

    public void AddAmmo(int amount)
    {
        if (amount > 0)
        {
            reserveAmmo += amount;
            OnWeaponStateChanged?.Invoke(this);
        }
    }
}
