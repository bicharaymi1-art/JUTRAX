using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class JutraxMatchmakingLobby : MonoBehaviour
{
    public static JutraxMatchmakingLobby Instance { get; private set; }

    [Header("Dynamic Matchmaking Settings")]
    [SerializeField] private int targetTotalCombatants = 16;
    [SerializeField] private float matchmakingWaitSeconds = 45f; // 30s a 60s de regroupement joueurs
    [SerializeField] private bool fillEmptySlotsWithBots = true;
    [SerializeField] private string arenaSceneName = "SAHEL_Main";

    private bool isSearching;
    private int connectedHumanPlayers = 1;
    private string activeRoomCode = "";

    public bool IsSearching => isSearching;
    public int ConnectedHumanPlayers => connectedHumanPlayers;
    public int BotsToFill => fillEmptySlotsWithBots ? Mathf.Max(0, targetTotalCombatants - connectedHumanPlayers) : 0;
    public int HumanPercentage => Mathf.RoundToInt((connectedHumanPlayers / (float)Mathf.Max(1, connectedHumanPlayers + BotsToFill)) * 100f);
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

    public void RegisterIncomingHumanPlayer()
    {
        if (!isSearching) return;
        connectedHumanPlayers = Mathf.Min(targetTotalCombatants, connectedHumanPlayers + 1);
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

        float remaining = Mathf.Clamp(matchmakingWaitSeconds, 30f, 60f);
        while (remaining > 0f)
        {
            if (connectedHumanPlayers >= targetTotalCombatants)
            {
                OnMatchmakingStatus?.Invoke("Salon complet (100% Joueurs : " + connectedHumanPlayers + "/" + targetTotalCombatants + ") — Lancement !");
                yield return new WaitForSeconds(1f);
                LaunchMatch();
                yield break;
            }

            OnMatchmakingStatus?.Invoke("Regroupement joueurs (" + connectedHumanPlayers + "/" + targetTotalCombatants + ") — " + Mathf.CeilToInt(remaining) + "s");
            yield return new WaitForSeconds(1f);
            remaining -= 1f;
        }

        LaunchMatch();
    }

    private void LaunchMatch()
    {
        isSearching = false;
        int bots = BotsToFill;
        string ratio = bots == 0
            ? "100% Joueurs (" + connectedHumanPlayers + ")"
            : connectedHumanPlayers + " Joueurs + " + bots + " Bots (" + HumanPercentage + "% Humains)";

        OnMatchmakingStatus?.Invoke("Match lance : " + ratio);
        SceneManager.LoadScene(arenaSceneName);
    }
}
