using System;
using UnityEngine;

public enum NetworkMode
{
    OfflineSoloWithBots,
    Client,
    DedicatedServer,
    Host
}

public class NetworkSyncBridge : MonoBehaviour
{
    public static NetworkSyncBridge Instance { get; private set; }

    [Header("Network Architecture (Section 7)")]
    [SerializeField] private NetworkMode mode = NetworkMode.OfflineSoloWithBots;
    [SerializeField] private string serverRegion = "Africa-Central-Sahel";
    [SerializeField] private int tickRateHz = 30;

    public NetworkMode Mode => mode;
    public bool IsServerAuthoritative =>
        mode == NetworkMode.OfflineSoloWithBots ||
        mode == NetworkMode.DedicatedServer ||
        mode == NetworkMode.Host;

    public event Action<string> OnNetworkStatusChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        tickRateHz = Mathf.Clamp(tickRateHz, 20, 64);
    }

    public bool ValidateHitOnServer(HealthController shooter, HealthController target, float claimedDamage, float maxWeaponRange)
    {
        if (!IsServerAuthoritative || shooter == null || target == null)
            return false;

        if (shooter.IsDead || target.IsDead || claimedDamage <= 0f)
            return false;

        float distance = Vector3.Distance(shooter.transform.position, target.transform.position);
        if (distance > maxWeaponRange * 1.05f)
        {
            Debug.LogWarning("JUTRAX Anti-Cheat : Tir rejeté (distance excessive : " + distance + " m).");
            return false;
        }

        return true;
    }

    public void SetNetworkMode(NetworkMode newMode)
    {
        mode = newMode;
        OnNetworkStatusChanged?.Invoke("Mode réseau : " + mode + " (" + serverRegion + ")");
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

}
