using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum MatchTeamMode
{
    Solo = 1,
    Duo = 2,
    Squad = 4
}

public class EndMatchUI : MonoBehaviour
{
    [Header("Mode & UI References")]
    [SerializeField] private MatchTeamMode teamMode = MatchTeamMode.Solo;
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Text titleText;
    [SerializeField] private Text summaryText;
    [SerializeField] private Text rewardText;

    [Header("Scenes")]
    [SerializeField] private string lobbySceneName = "Lobby_Main";
    [SerializeField] private string arenaSceneName = "SAHEL_Main";

    private HealthController playerHealth;
    private KillTracker playerKills;
    private SquadReviveController playerSquad;
    private bool matchEnded;

    private void Start()
    {
        if (panelRoot != null) panelRoot.SetActive(false);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerHealth = player.GetComponent<HealthController>();
            playerKills = player.GetComponent<KillTracker>();
            playerSquad = player.GetComponent<SquadReviveController>();
            if (playerHealth != null) playerHealth.OnDeath += HandlePlayerDeath;
        }

        if (MatchManager.Instance != null)
            MatchManager.Instance.OnWinnerDeclared += OnWinnerDeclared;
    }

    private void OnDestroy()
    {
        if (playerHealth != null) playerHealth.OnDeath -= HandlePlayerDeath;
        if (MatchManager.Instance != null) MatchManager.Instance.OnWinnerDeclared -= OnWinnerDeclared;
    }

    private void Update()
    {
        if (matchEnded || teamMode == MatchTeamMode.Solo || playerSquad == null) return;

        int mySquadId = playerSquad.SquadId;
        int mySquadAlive = 0;
        int enemyAlive = 0;

        foreach (SquadReviveController member in FindObjectsByType<SquadReviveController>(FindObjectsSortMode.None))
        {
            HealthController h = member.GetComponent<HealthController>();
            if (h == null || h.IsDead) continue;

            if (member.SquadId == mySquadId) mySquadAlive++;
            else enemyAlive++;
        }

        if (mySquadAlive > 0 && enemyAlive == 0)
        {
            ShowEndScreen(true, 1);
        }
    }

    private void OnWinnerDeclared(HealthController winner)
    {
        if (matchEnded) return;
        bool isPlayerWinner = winner != null && playerHealth != null && winner == playerHealth;
        if (isPlayerWinner) ShowEndScreen(true, 1);
    }

    private void HandlePlayerDeath(HealthController _)
    {
        OnPlayerEliminated();
    }

    private void OnPlayerEliminated()
    {
        if (teamMode != MatchTeamMode.Solo && playerSquad != null)
        {
            foreach (SquadReviveController member in FindObjectsByType<SquadReviveController>(FindObjectsSortMode.None))
            {
                if (member != playerSquad && member.SquadId == playerSquad.SquadId)
                {
                    HealthController h = member.GetComponent<HealthController>();
                    if (h != null && !h.IsDead) return; // Un coequipier est encore vivant, le match continue !
                }
            }
        }

        int rank = MatchManager.Instance != null ? Mathf.Max(2, MatchManager.Instance.AliveCount + 1) : 2;
        ShowEndScreen(false, rank);
    }

    public void ShowEndScreen(bool isVictory, int placement)
    {
        if (matchEnded) return;
        matchEnded = true;

        int kills = playerKills != null ? playerKills.Kills : 0;
        int xpEarned = (isVictory ? 250 : 50) + (kills * 30);
        int coinsEarned = (isVictory ? 200 : 40) + (kills * 25);

        if (PlayerProfileManager.Instance != null)
            PlayerProfileManager.Instance.RecordMatchResult(isVictory, kills);

        if (MissionRewardManager.Instance != null)
        {
            MissionRewardManager.Instance.RecordMatchCompleted();
            if (isVictory) MissionRewardManager.Instance.RecordVictory();
        }

        if (titleText != null)
        {
            string modeLabel = teamMode == MatchTeamMode.Solo ? "SOLO" : (teamMode == MatchTeamMode.Duo ? "DUO" : "SQUAD");
            titleText.text = isVictory ? "VICTOIRE ROYALE (" + modeLabel + ") — LEGENDE DU SAHEL !" : "ELIMINE (" + modeLabel + ") — TOP #" + placement;
            titleText.color = isVictory ? new Color(1f, 0.8f, 0.15f) : new Color(0.95f, 0.3f, 0.3f);
        }

        if (summaryText != null)
            summaryText.text = "CLASSEMENT : #" + placement + "   |   ELIMINATIONS : " + kills;

        if (rewardText != null)
            rewardText.text = "RECOMPENSES : +" + xpEarned + " XP   |   +" + coinsEarned + " PIECES JUTRAX";

        if (panelRoot != null) panelRoot.SetActive(true);
    }

    public void ReturnToLobby()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(lobbySceneName);
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(arenaSceneName);
    }
}
