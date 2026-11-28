using System;
using UnityEngine;

public class JutraxAntiCheat : MonoBehaviour
{
    public static JutraxAntiCheat Instance { get; private set; }

    [Header("Anti-Cheat Thresholds")]
    [SerializeField] private float maxAllowedRunSpeed = 14f;
    [SerializeField] private float teleportDistanceThreshold = 25f;
    [SerializeField] private float minAllowedShotInterval = 0.06f;
    [SerializeField] private int maxInfractionsBeforeKick = 3;

    private Vector3 lastValidPosition;
    private float lastCheckTime;
    private float lastShotTimestamp;
    private int infractionCount;
    private bool isBanned;

    public int InfractionCount => infractionCount;
    public bool IsBanned => isBanned;

    public event Action<string> OnCheatDetected;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        lastValidPosition = transform.position;
        lastCheckTime = Time.time;
    }

    private void LateUpdate()
    {
        if (isBanned) return;

        float dt = Time.time - lastCheckTime;
        if (dt < 0.5f) return;

        ParachuteController para = GetComponent<ParachuteController>();
        SahelVehicleController veh = GetComponentInParent<SahelVehicleController>();

        if ((para != null && para.IsDropping) || veh != null)
        {
            lastValidPosition = transform.position;
            lastCheckTime = Time.time;
            return;
        }

        Vector3 flatCurrent = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 flatLast = new Vector3(lastValidPosition.x, 0f, lastValidPosition.z);
        float distance = Vector3.Distance(flatCurrent, flatLast);
        float speed = distance / dt;

        if (distance > teleportDistanceThreshold || speed > maxAllowedRunSpeed)
        {
            transform.position = lastValidPosition;
            RegisterInfraction("Deplacement anormal / SpeedHack (" + speed.ToString("F1") + " m/s)");
        }
        else
        {
            lastValidPosition = transform.position;
        }

        ValidateHealthIntegrity();
        lastCheckTime = Time.time;
    }

    public bool ValidateShotRate()
    {
        if (isBanned) return false;

        float now = Time.time;
        if (now - lastShotTimestamp < minAllowedShotInterval)
        {
            RegisterInfraction("Cadence de tir modifiee (Rapid-Fire Hack)");
            return false;
        }

        lastShotTimestamp = now;
        return true;
    }

    private void ValidateHealthIntegrity()
    {
        HealthController hc = GetComponent<HealthController>();
        if (hc != null && hc.CurrentHealth > hc.MaxHealth + 1f)
        {
            RegisterInfraction("Modification memoire des PV (God Mode)");
        }
    }

    public void RegisterInfraction(string reason)
    {
        infractionCount++;
        string msg = "JUTRAX Anti-Cheat [" + infractionCount + "/" + maxInfractionsBeforeKick + "] : " + reason;
        Debug.LogWarning(msg);
        OnCheatDetected?.Invoke(msg);

        if (infractionCount >= maxInfractionsBeforeKick)
        {
            isBanned = true;
            PlayerPrefs.SetInt("JUTRAX_AccountBanned", 1);
            PlayerPrefs.Save();
            Debug.LogError("JUTRAX Anti-Cheat : Joueur exclu pour triche repetee !");
        }
    }
}
