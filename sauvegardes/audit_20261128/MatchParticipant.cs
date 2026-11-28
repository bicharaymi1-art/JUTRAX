using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(HealthController))]
public class MatchParticipant : MonoBehaviour
{
    private HealthController healthController;
    private MatchManager registeredManager;

    private void Awake()
    {
        healthController = GetComponent<HealthController>();
    }

    private void OnEnable()
    {
        Register();
    }

    private void Start()
    {
        if (registeredManager == null)
            Register();

        if (registeredManager == null)
        {
            Debug.LogError(
                "MatchParticipant : impossible de rejoindre la partie. " +
                "Vérifie la présence du MatchManager."
            );
        }
    }

    private void Register()
    {
        if (healthController == null)
            healthController = GetComponent<HealthController>();

        if (healthController == null || registeredManager != null)
            return;

        MatchManager manager = MatchManager.Instance;

        if (manager == null)
            return;

        if (manager.RegisterParticipant(healthController))
            registeredManager = manager;
    }

    private void OnDisable()
    {
        if (registeredManager == null || healthController == null)
            return;

        registeredManager.UnregisterParticipant(healthController);
        registeredManager = null;
    }
}
