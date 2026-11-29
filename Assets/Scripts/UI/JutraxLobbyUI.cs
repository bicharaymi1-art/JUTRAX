using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class JutraxLobbyUI : MonoBehaviour
{
    public Text profileHeaderText;
    public Text profileStatsText;
    public Text characterNameText;
    public Text lockStatusText;
    public GameObject unlockButtonObj;
    public Text walletText;
    public Text seasonBannerText;
    public Text matchmakingStatusText;
    public Text playButtonText;
    public Text roomCodeText;

    private void Awake()
    {
        EnsureWorkingEventSystem();
        if (FindFirstObjectByType<JutraxVisualEnhancer>() == null) gameObject.AddComponent<JutraxVisualEnhancer>();
    }

    private void Start()
    {
        Screen.orientation = ScreenOrientation.LandscapeLeft;

        if (CharacterSelector.Instance != null)
            CharacterSelector.Instance.OnCharacterChanged += OnCharacterUpdated;

        if (JutraxMatchmakingLobby.Instance != null)
            JutraxMatchmakingLobby.Instance.OnMatchmakingStatus += OnMatchmakingUpdated;

        RefreshAllUI();
    }

    private void EnsureWorkingEventSystem()
    {
        EventSystem es = FindFirstObjectByType<EventSystem>();
        if (es == null)
        {
            GameObject go = new GameObject("EventSystem");
            es = go.AddComponent<EventSystem>();
        }

        // Si le nouveau InputSystemUIInputModule est disponible dans Unity 6, on l'attache automatiquement
        System.Type newInputModuleType = System.Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
        if (newInputModuleType != null)
        {
            StandaloneInputModule oldMod = es.GetComponent<StandaloneInputModule>();
            if (oldMod != null) Destroy(oldMod);
            if (es.GetComponent(newInputModuleType) == null)
                es.gameObject.AddComponent(newInputModuleType);
        }
        else if (es.GetComponent<StandaloneInputModule>() == null)
        {
            es.gameObject.AddComponent<StandaloneInputModule>();
        }
    }

    private void OnDestroy()
    {
        if (CharacterSelector.Instance != null)
            CharacterSelector.Instance.OnCharacterChanged -= OnCharacterUpdated;

        if (JutraxMatchmakingLobby.Instance != null)
            JutraxMatchmakingLobby.Instance.OnMatchmakingStatus -= OnMatchmakingUpdated;
    }

    private void OnCharacterUpdated(int index, string charName) { RefreshAllUI(); var ve = FindFirstObjectByType<JutraxVisualEnhancer>(); if (ve != null) ve.StyleAllCharacters(); }

    private void OnMatchmakingUpdated(string status)
    {
        if (matchmakingStatusText != null)
            matchmakingStatusText.text = status;
    }

    public void RefreshAllUI()
    {
        int coins = MissionRewardManager.Instance != null ? MissionRewardManager.Instance.Coins : 200;
        int lvl = PlayerProfileManager.Instance != null ? PlayerProfileManager.Instance.Profile.level : 1;

        if (PlayerProfileManager.Instance != null)
        {
            var p = PlayerProfileManager.Instance.Profile;
            if (profileHeaderText != null)
                profileHeaderText.text = p.playerName + "  [" + p.playerId + "]\nFaction : " + p.faction + "  |  NIV. " + p.level + " (" + p.xp + " XP)";

            if (profileStatsText != null)
                profileStatsText.text = "Matchs : " + p.matchesPlayed + "  |  Victoires : " + p.wins + "  |  Eliminations : " + p.eliminations;
        }

        if (walletText != null)
            walletText.text = "NIV. " + lvl + "  |  PIECES : " + coins;

        if (CharacterSelector.Instance != null)
        {
            if (characterNameText != null)
                characterNameText.text = CharacterSelector.Instance.SelectedCharacterName;

            bool unlocked = CharacterSelector.Instance.IsCurrentCharacterUnlocked();
            if (lockStatusText != null)
                lockStatusText.text = unlocked ? "COMBATTANT PRET" : "VERROUILLE (" + CharacterSelector.Instance.GetCharacterPrice(CharacterSelector.Instance.SelectedIndex) + " PIECES)";

            if (unlockButtonObj != null)
                unlockButtonObj.SetActive(!unlocked);
        }

        if (FuturisticSeasonManager.Instance != null && seasonBannerText != null)
        {
            seasonBannerText.text = FuturisticSeasonManager.Instance.GetSeasonBannerText();
        }
    }

    public void OnNextCharacter()
    {
        if (CharacterSelector.Instance != null) CharacterSelector.Instance.SelectNext();
    }

    public void OnPrevCharacter()
    {
        if (CharacterSelector.Instance != null) CharacterSelector.Instance.SelectPrevious();
    }

    public void OnUnlockCharacter()
    {
        if (CharacterSelector.Instance != null)
        {
            CharacterSelector.Instance.UnlockCurrentCharacter();
            RefreshAllUI();
        }
    }

    public void OnCreatePrivateRoom()
    {
        if (JutraxMatchmakingLobby.Instance != null && roomCodeText != null)
        {
            string code = JutraxMatchmakingLobby.Instance.CreatePrivateRoom();
            roomCodeText.text = "CODE SALON PRIVE : " + code;
        }
    }

    public void OnClickPlay()
    {
        if (CharacterSelector.Instance != null && !CharacterSelector.Instance.IsCurrentCharacterUnlocked())
        {
            if (matchmakingStatusText != null)
                matchmakingStatusText.text = "Debloque d'abord ce combattant ou choisis Moussa / Amina !";
            return;
        }

        if (JutraxMatchmakingLobby.Instance != null)
        {
            if (!JutraxMatchmakingLobby.Instance.IsSearching)
            {
                JutraxMatchmakingLobby.Instance.StartPublicMatchmaking();
                if (playButtonText != null) playButtonText.text = "ANNULER";
            }
            else
            {
                JutraxMatchmakingLobby.Instance.CancelMatchmaking();
                if (playButtonText != null) playButtonText.text = "JOUER (MATCHMAKING)";
                if (matchmakingStatusText != null) matchmakingStatusText.text = "Pret pour le largage sur SAHEL";
            }
        }
        else
        {
            SceneManager.LoadScene("SAHEL_Main");
        }
    }

    public void OnQuickLaunchArena()
    {
        SceneManager.LoadScene("SAHEL_Main");
    }
}
