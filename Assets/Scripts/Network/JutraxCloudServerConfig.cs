using UnityEngine;

public enum FreeNetworkBackend
{
    LocalOfflineBots,
    EpicOnlineServices_100PercentFree,
    LiteNetLib_P2P_OpenSource
}

public class JutraxCloudServerConfig : MonoBehaviour
{
    public static JutraxCloudServerConfig Instance { get; private set; }

    [Header("100% Free Multiplayer Architecture (Unlimited Players P2P)")]
    [SerializeField] private FreeNetworkBackend backend = FreeNetworkBackend.EpicOnlineServices_100PercentFree;
    [SerializeField] private string eosProductId = "REMPLACER_PAR_EOS_PRODUCT_ID_GRATUIT";
    [SerializeField] private string eosSandboxId = "REMPLACER_PAR_EOS_SANDBOX_ID";
    [SerializeField] private int playersPerMatchRoom = 16;

    [Header("Lowest Ping Regions")]
    [SerializeField] private string[] preferredRegions = new string[]
    {
        "af-central-sahel",
        "eu-west",
        "me-central"
    };

    public FreeNetworkBackend Backend => backend;
    public int PlayersPerMatchRoom => playersPerMatchRoom;
    public bool IsFreeCloudReady =>
        backend != FreeNetworkBackend.LocalOfflineBots &&
        !eosProductId.StartsWith("REMPLACER");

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

    public string GetActiveRegion() => preferredRegions != null && preferredRegions.Length > 0 ? preferredRegions[0] : "af-central-sahel";
}
