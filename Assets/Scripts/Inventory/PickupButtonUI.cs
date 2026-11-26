using UnityEngine;
using UnityEngine.UI;

public class PickupButtonUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PickupInteractor pickupInteractor;
    [SerializeField] private Button pickupButton;
    [SerializeField] private GameObject buttonContainer;

    private void Awake()
    {
        if (pickupInteractor == null || pickupButton == null)
        {
            Debug.LogError(
                "PickupButtonUI : références manquantes."
            );

            enabled = false;
            return;
        }

        UpdateButtonVisibility(false);
    }

    private void OnEnable()
    {
        if (pickupInteractor == null || pickupButton == null)
            return;

        pickupInteractor.OnPickupAvailabilityChanged +=
            UpdateButtonVisibility;

        pickupButton.onClick.AddListener(HandlePickupClick);

        UpdateButtonVisibility(
            pickupInteractor.HasNearbyPickup
        );
    }

    private void HandlePickupClick()
    {
        if (pickupInteractor != null)
            pickupInteractor.TryPickup();
    }

    private void UpdateButtonVisibility(bool available)
    {
        if (buttonContainer != null)
            buttonContainer.SetActive(available);
        else if (pickupButton != null)
            pickupButton.gameObject.SetActive(available);
    }

    private void OnDisable()
    {
        if (pickupInteractor != null)
        {
            pickupInteractor.OnPickupAvailabilityChanged -=
                UpdateButtonVisibility;
        }

        if (pickupButton != null)
            pickupButton.onClick.RemoveListener(HandlePickupClick);
    }
}
