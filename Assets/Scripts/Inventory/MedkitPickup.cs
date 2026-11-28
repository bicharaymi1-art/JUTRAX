using UnityEngine;

public class MedkitPickup : MonoBehaviour
{
    [SerializeField] private int medkitAmount = 1;
    private bool collected;

    private void OnTriggerEnter(Collider other)
    {
        if (collected)
            return;

        MedkitInventory medInv = other.GetComponentInParent<MedkitInventory>();
        if (medInv != null && medInv.AddMedkit(medkitAmount))
        {
            collected = true;
            Destroy(gameObject);
        }
    }
}
