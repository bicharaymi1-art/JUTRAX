using System;
using UnityEngine;

[RequireComponent(typeof(InventoryController))]
public class PickupInteractor : MonoBehaviour
{
    [Header("Pickup Detection")]
    [SerializeField] private float detectionRadius = 2.5f;
    [SerializeField] private LayerMask pickupLayers = ~0;

    private InventoryController inventory;
    private PickupController nearbyPickup;

    public PickupController NearbyPickup => nearbyPickup;
    public bool HasNearbyPickup => nearbyPickup != null;

    public event Action<bool> OnPickupAvailabilityChanged;

    private void Awake()
    {
        inventory = GetComponent<InventoryController>();
    }

    private void Update()
    {
        DetectNearbyPickup();
    }

    private void DetectNearbyPickup()
    {
        Collider[] colliders = Physics.OverlapSphere(
            transform.position,
            detectionRadius,
            pickupLayers
        );

        PickupController nearest = null;
        float nearestDistance = float.MaxValue;

        foreach (Collider hit in colliders)
        {
            PickupController pickup =
                hit.GetComponentInParent<PickupController>();

            if (pickup == null)
                continue;

            float distance =
                (pickup.transform.position - transform.position).sqrMagnitude;

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = pickup;
            }
        }

        if (nearest == nearbyPickup)
            return;

        bool wasAvailable = nearbyPickup != null;
        nearbyPickup = nearest;
        bool isAvailable = nearbyPickup != null;

        if (wasAvailable != isAvailable)
            OnPickupAvailabilityChanged?.Invoke(isAvailable);
    }

    public void TryPickup()
    {
        if (nearbyPickup == null || inventory == null)
            return;

        PickupController target = nearbyPickup;

        if (target.TryCollect(inventory))
        {
            nearbyPickup = null;
            OnPickupAvailabilityChanged?.Invoke(false);
        }
    }

    private void OnDisable()
    {
        if (nearbyPickup != null)
        {
            nearbyPickup = null;
            OnPickupAvailabilityChanged?.Invoke(false);
        }
    }
}
