using UnityEngine;

public enum AndroidGraphicsProfile
{
    Low = 0,    // Faible : priorité fluidité (30 FPS, ombres désactivées)
    Medium = 1, // Moyen : compromis qualité / performances (60 FPS, ombres légères)
    High = 2    // Élevé : qualité supérieure (60 FPS, résolution native)
}

public class GraphicsQualityManager : MonoBehaviour
{
    public static GraphicsQualityManager Instance { get; private set; }

    [Header("Default Android Profile")]
    [SerializeField] private AndroidGraphicsProfile currentProfile = AndroidGraphicsProfile.Medium;

    public AndroidGraphicsProfile CurrentProfile => currentProfile;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        ApplyProfile(currentProfile);
    }

    public void ApplyProfile(AndroidGraphicsProfile profile)
    {
        currentProfile = profile;
        QualitySettings.vSyncCount = 0;

        switch (profile)
        {
            case AndroidGraphicsProfile.Low:
                Application.targetFrameRate = 30;
                QualitySettings.shadows = ShadowQuality.Disable;
                QualitySettings.shadowDistance = 0f;
                QualitySettings.lodBias = 0.6f;
                QualitySettings.globalTextureMipmapLimit = 1; // Textures demi-résolution
                Screen.SetResolution(
                    Mathf.RoundToInt(Screen.currentResolution.width * 0.75f),
                    Mathf.RoundToInt(Screen.currentResolution.height * 0.75f),
                    true
                );
                break;

            case AndroidGraphicsProfile.Medium:
                Application.targetFrameRate = 60;
                QualitySettings.shadows = ShadowQuality.HardOnly;
                QualitySettings.shadowDistance = 40f;
                QualitySettings.lodBias = 1.0f;
                QualitySettings.globalTextureMipmapLimit = 0;
                Screen.SetResolution(
                    Mathf.RoundToInt(Screen.currentResolution.width * 0.9f),
                    Mathf.RoundToInt(Screen.currentResolution.height * 0.9f),
                    true
                );
                break;

            case AndroidGraphicsProfile.High:
                Application.targetFrameRate = 60;
                QualitySettings.shadows = ShadowQuality.All;
                QualitySettings.shadowDistance = 80f;
                QualitySettings.lodBias = 1.5f;
                QualitySettings.globalTextureMipmapLimit = 0;
                Screen.SetResolution(
                    Screen.currentResolution.width,
                    Screen.currentResolution.height,
                    true
                );
                break;
        }

        Debug.Log("JUTRAX : Profil graphique Android appliqué -> " + profile);
    }

    public void SetProfileIndex(int index)
    {
        if (index >= 0 && index <= 2)
            ApplyProfile((AndroidGraphicsProfile)index);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

}
