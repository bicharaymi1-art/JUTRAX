using UnityEngine;

public static class JUTRAXGlobalServicesBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void EnsureGlobalServices()
    {
        bool needsServices =
            GraphicsQualityManager.Instance == null ||
            PlayerProfileManager.Instance == null ||
            AudioManager.Instance == null ||
            NetworkSyncBridge.Instance == null;

        if (!needsServices)
            return;

        GameObject root = new GameObject("JUTRAX_GlobalServices");

        if (GraphicsQualityManager.Instance == null)
            root.AddComponent<GraphicsQualityManager>();

        if (PlayerProfileManager.Instance == null)
            root.AddComponent<PlayerProfileManager>();

        if (AudioManager.Instance == null)
            root.AddComponent<AudioManager>();

        if (NetworkSyncBridge.Instance == null)
            root.AddComponent<NetworkSyncBridge>();
    }
}
