using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class JutraxMatchmakingLobby : MonoBehaviour
{
    public static JutraxMatchmakingLobby Instance { get; private set; }

    [Header("Matchmaking Settings")]
    [SerializeField] private int targetTotalCombatants = 16;
    [SerializeField] private float matchmakingWaitSeconds = 15f;
    [SerializeField] private string arenaSceneName = "SAHEL_Main";

    private bool isSearching;
    private int connectedHumanPlayers = 1;
    private string activeRoomCode = "";

    public bool IsSearching => isSearching;
    public int ConnectedHumanPlayers => connectedHumanPlayers;
    public int BotsToFill => Mathf.Max(0, targetTotalCombatants - connectedHumanPlayers);
    public string ActiveRoomCode => activeRoomCode;

    public event Action<string> OnMatchmakingStatus;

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

    public void StartPublicMatchmaking()
    {
        if (isSearching) return;
        activeRoomCode = "";
        StartCoroutine(MatchmakingRoutine());
    }

    public string CreatePrivateRoom()
    {
        activeRoomCode = "SAH" + UnityEngine.Random.Range(100, 999);
        connectedHumanPlayers = 1;
        if (NetworkSyncBridge.Instance != null)
            NetworkSyncBridge.Instance.SetNetworkMode(NetworkMode.Host);

        OnMatchmakingStatus?.Invoke("Salon prive cree : Code " + activeRoomCode + " (En attente d'amis...)");
        return activeRoomCode;
    }

    public bool JoinPrivateRoom(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return false;
        activeRoomCode = code.Trim().ToUpper();
        if (NetworkSyncBridge.Instance != null)
            NetworkSyncBridge.Instance.SetNetworkMode(NetworkMode.Client);

        OnMatchmakingStatus?.Invoke("Connexion au salon " + activeRoomCode + "...");
        return true;
    }

    public void CancelMatchmaking()
    {
        if (!isSearching) return;
        StopAllCoroutines();
        isSearching = false;
        OnMatchmakingStatus?.Invoke("Recherche annulee.");
    }

    private IEnumerator MatchmakingRoutine()
    {
        isSearching = true;
        connectedHumanPlayers = 1;

        if (NetworkSyncBridge.Instance != null && NetworkSyncBridge.Instance.Mode == NetworkMode.OfflineSoloWithBots)
            NetworkSyncBridge.Instance.SetNetworkMode(NetworkMode.Host);

        float remaining = matchmakingWaitSeconds;
        while (remaining > 0f)
        {
            OnMatchmakingStatus?.Invoke("Recherche Sahel (" + connectedHumanPlayers + "/" + targetTotalCombatants + " joueurs) — " + Mathf.CeilToInt(remaining) + "s");
            yield return new WaitForSeconds(1f);
            remaining -= 1f;
        }

        isSearching = false;
        OnMatchmakingStatus?.Invoke("Partie prete ! (" + connectedHumanPlayers + " joueur(s) + " + BotsToFill + " bots)");
        SceneManager.LoadScene(arenaSceneName);
    }
}
