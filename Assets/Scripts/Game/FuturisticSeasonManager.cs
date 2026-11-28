using UnityEngine;

public class FuturisticSeasonManager : MonoBehaviour
{
    public static FuturisticSeasonManager Instance { get; private set; }

    [Header("Current & Future Updates (LiveOps)")]
    [SerializeField] private string currentVersion = "1.0.0";
    [SerializeField] private string activeSeasonName = "SAISON 1 : L'EVEIL DU SAHEL";
    [SerializeField] private string nextUpdateTeaser = "PROCHAINE MAJ FUTURISTE (v2.0) : Cyber-Dunes, Drones Tactiques & Armes Plasma";
    [SerializeField] private bool futuristicEventModeEnabled = false;

    public string CurrentVersion => currentVersion;
    public string ActiveSeasonName => activeSeasonName;
    public string NextUpdateTeaser => nextUpdateTeaser;
    public bool IsFuturisticModeActive => futuristicEventModeEnabled;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public string GetSeasonBannerText()
    {
        return activeSeasonName + " (v" + currentVersion + ") — " + nextUpdateTeaser;
    }
}
