using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string arenaSceneName = "Test_Sahel_Arena";

    [Header("Profile UI (Section 8)")]
    [SerializeField] private Text playerNameText;
    [SerializeField] private Text statsSummaryText;

    private void Start()
    {
        RefreshProfileDisplay();
    }

    public void RefreshProfileDisplay()
    {
        if (PlayerProfileManager.Instance == null)
            return;

        PlayerProfileData data = PlayerProfileManager.Instance.Profile;

        if (playerNameText != null)
            playerNameText.text = data.playerName + " | NIV. " + data.level + " (" + data.faction + ")";

        if (statsSummaryText != null)
            statsSummaryText.text = "PARTIES : " + data.matchesPlayed + " | VICTOIRES : " + data.wins + " | ÉLIMINATIONS : " + data.eliminations;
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
        if (!string.IsNullOrEmpty(arenaSceneName))
            SceneManager.LoadScene(arenaSceneName);
    }
}
