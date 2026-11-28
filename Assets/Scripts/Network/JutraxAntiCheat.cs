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

    private const string BanUntilTicksKey = "JUTRAX_BanUntilUtcTicks";
    private const string BanCountKey = "JUTRAX_BanStrikeCount";

    private Vector3 lastValidPosition;
    private float lastCheckTime;
    private float lastShotTimestamp;
    private int infractionCount;
    private bool isKickedFromMatch;

    public bool IsKickedFromMatch => isKickedFromMatch;
    public event Action<string> OnCheatDetected;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    private void Start()
    {
        lastValidPosition = transform.position;
        lastCheckTime = Time.time;
    }

    public static bool IsAccountCurrentlyBanned(out string banMessage)
    {
        long ticks = long.Parse(PlayerPrefs.GetString(BanUntilTicksKey, "0"));
        if (ticks > 0)
        {
            DateTime banUntil = new DateTime(ticks, DateTimeKind.Utc);
            if (DateTime.UtcNow < banUntil)
            {
                banMessage = "COMPTE BANNI POUR TRICHE jusqu'au " + banUntil.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
                return true;
            }
        }
        banMessage = "";
        return false;
    }

    private void LateUpdate()
    {
        if (isKickedFromMatch) return;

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
            RegisterInfraction("SpeedHack / Teleportation (" + speed.ToString("F1") + " m/s)");
        }
        else
        {
            lastValidPosition = transform.position;
        }

        HealthController hc = GetComponent<HealthController>();
        if (hc != null && hc.CurrentHealth > hc.MaxHealth + 1f)
            RegisterInfraction("Modification PV (God Mode)");

        lastCheckTime = Time.time;
    }

    public bool ValidateShotRate()
    {
        if (isKickedFromMatch) return false;
        float now = Time.time;
        if (now - lastShotTimestamp < minAllowedShotInterval)
        {
            RegisterInfraction("Tir rapide illegal (Rapid-Fire)");
            return false;
        }
        lastShotTimestamp = now;
        return true;
    }

    public void RegisterInfraction(string reason)
    {
        infractionCount++;
        string msg = "JUTRAX Anti-Cheat [" + infractionCount + "/" + maxInfractionsBeforeKick + "] : " + reason;
        Debug.LogWarning(msg);
        OnCheatDetected?.Invoke(msg);

        if (infractionCount >= maxInfractionsBeforeKick)
        {
            isKickedFromMatch = true;
            ApplyGraduatedBan();
        }
    }

    private void ApplyGraduatedBan()
    {
        int strikes = PlayerPrefs.GetInt(BanCountKey, 0) + 1;
        PlayerPrefs.SetInt(BanCountKey, strikes);

        int banDays = strikes == 1 ? 7 : (strikes == 2 ? 30 : 3650); // 7 jours -> 30 jours -> 10 ans
        DateTime banUntil = DateTime.UtcNow.AddDays(banDays);

        PlayerPrefs.SetString(BanUntilTicksKey, banUntil.Ticks.ToString());
        PlayerPrefs.Save();
        Debug.LogError("JUTRAX Anti-Cheat : Bannissement de " + banDays + " jours (jusqu'au " + banUntil.ToString("dd/MM/yyyy") + ") !");
    }
}
