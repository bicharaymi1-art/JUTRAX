using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class JutraxLobbyUI : MonoBehaviour
{
    public Text characterNameText;
    public Text lockStatusText;
    public GameObject unlockButtonObj;
    public Text walletText;
    public Text seasonBannerText;
    public Text matchmakingStatusText;
    public Text playButtonText;
    public Text roomCodeText;

    private void Start()
    {
        Screen.orientation = ScreenOrientation.LandscapeLeft;

        if (CharacterSelector.Instance != null)
            CharacterSelector.Instance.OnCharacterChanged += OnCharacterUpdated;

        if (JutraxMatchmakingLobby.Instance != null)
            JutraxMatchmakingLobby.Instance.OnMatchmakingStatus += OnMatchmakingUpdated;

        RefreshAllUI();
    }

    private void OnDestroy()
    {
        if (CharacterSelector.Instance != null)
            CharacterSelector.Instance.OnCharacterChanged -= OnCharacterUpdated;

        if (JutraxMatchmakingLobby.Instance != null)
            JutraxMatchmakingLobby.Instance.OnMatchmakingStatus -= OnMatchmakingUpdated;
    }

    private void OnCharacterUpdated(int index, string charName) => RefreshAllUI();

    private void OnMatchmakingUpdated(string status)
    {
        if (matchmakingStatusText != null)
            matchmakingStatusText.text = status;
    }

    public void RefreshAllUI()
    {
        if (CharacterSelector.Instance != null)
        {
            if (characterNameText != null)
                characterNameText.text = CharacterSelector.Instance.SelectedCharacterName;

            bool unlocked = CharacterSelector.Instance.IsCurrentCharacterUnlocked();
            if (lockStatusText != null)
                lockStatusText.text = unlocked ? "DISPONIBLE" : "VERROUILLE (" + CharacterSelector.Instance.GetCharacterPrice(CharacterSelector.Instance.SelectedIndex) + " PIECES)";

            if (unlockButtonObj != null)
                unlockButtonObj.SetActive(!unlocked);
        }

        if (MissionRewardManager.Instance != null && walletText != null)
        {
            walletText.text = "NIVEAU " + MissionRewardManager.Instance.PlayerLevel + "  |  PIECES : " + MissionRewardManager.Instance.Coins;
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
                if (playButtonText != null) playButtonText.text = "JOUER";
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
