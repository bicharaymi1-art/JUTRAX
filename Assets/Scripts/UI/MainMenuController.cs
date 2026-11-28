using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string arenaSceneName = "SAHEL_Main";

    [Header("Profile & Account UI")]
    [SerializeField] private Text playerNameText;
    [SerializeField] private Text statsSummaryText;
    [SerializeField] private Text accountStatusText;
    [SerializeField] private Text warningText;

    private void Start()
    {
        if (AccountLinkManager.Instance != null)
            AccountLinkManager.Instance.OnAccountUpdated += RefreshAccountDisplay;

        RefreshProfileDisplay();
        RefreshAccountDisplay();
    }

    private void OnDestroy()
    {
        if (AccountLinkManager.Instance != null)
            AccountLinkManager.Instance.OnAccountUpdated -= RefreshAccountDisplay;
    }

    public void RefreshProfileDisplay()
    {
        if (PlayerProfileManager.Instance != null)
        {
            PlayerProfileData data = PlayerProfileManager.Instance.Profile;
            if (playerNameText != null)
                playerNameText.text = data.playerName + " | NIV. " + data.level + " (" + data.faction + ") | ID: " + data.playerId;

            if (statsSummaryText != null)
                statsSummaryText.text = "PARTIES : " + data.matchesPlayed + " | VICTOIRES : " + data.wins + " | KILLS : " + data.eliminations;
        }
    }

    public void RefreshAccountDisplay()
    {
        if (accountStatusText != null && AccountLinkManager.Instance != null)
            accountStatusText.text = AccountLinkManager.Instance.GetAccountSummary();
    }

    public void QuickLinkDemoEmail()
    {
        if (AccountLinkManager.Instance != null)
            AccountLinkManager.Instance.LinkEmail("joueur.jutrax@jtbstudios.com");
    }

    public void QuickLinkDemoFacebook()
    {
        if (AccountLinkManager.Instance != null)
            AccountLinkManager.Instance.LinkFacebook("FB_JUTRAX_PLAYER");
    }

    public void UnlinkAccount()
    {
        if (AccountLinkManager.Instance != null)
            AccountLinkManager.Instance.UnlinkAll();
    }

    public void SelectLowGraphics() => SetGraphics(0);
    public void SelectMediumGraphics() => SetGraphics(1);
    public void SelectHighGraphics() => SetGraphics(2);

    private void SetGraphics(int profileIndex)
    {
        if (GraphicsQualityManager.Instance != null)
            GraphicsQualityManager.Instance.SetProfileIndex(profileIndex);
    }

    public void PlayMatch()
    {
        if (JutraxAntiCheat.IsAccountCurrentlyBanned(out string banMsg))
        {
            if (warningText != null) warningText.text = banMsg;
            return;
        }
    {
        if (CharacterSelector.Instance != null && !CharacterSelector.Instance.IsCurrentCharacterUnlocked())
        {
            if (warningText != null)
                warningText.text = "Personnage payant verrouille ! Debloquez-le ou choisissez un personnage gratuit.";
            return;
        }

        if (!string.IsNullOrEmpty(arenaSceneName))
            SceneManager.LoadScene(arenaSceneName);
    }
}
