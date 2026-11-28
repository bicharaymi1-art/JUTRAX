using UnityEngine;

public class DeathCrate : MonoBehaviour
{
    [Header("Crate Loot Contents")]
    [SerializeField] private int medkitsInside = 1;
    [SerializeField] private int grenadesInside = 1;
    [SerializeField] private int armorUpgradeLevel = 2;
    [SerializeField] private int scopeUpgradeLevel = 2;

    private bool looted;

    public static void SpawnAt(Vector3 position)
    {
        GameObject crateObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        crateObj.name = "Jutrax_DeathCrate";
        crateObj.transform.position = position + Vector3.up * 0.35f;
        crateObj.transform.localScale = new Vector3(0.9f, 0.55f, 0.6f);

        Renderer rend = crateObj.GetComponent<Renderer>();
        if (rend != null) rend.material.color = new Color(0.55f, 0.35f, 0.15f);

        BoxCollider col = crateObj.GetComponent<BoxCollider>();
        if (col != null) col.isTrigger = true;

        crateObj.AddComponent<DeathCrate>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (looted) return;

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null) return;

        looted = true;

        MedkitInventory med = player.GetComponent<MedkitInventory>();
        if (med != null) med.AddMedkit(medkitsInside);

        GrenadeController gren = player.GetComponent<GrenadeController>();
        if (gren != null) gren.AddGrenade(grenadesInside);

        ArmorSystem armor = player.GetComponent<ArmorSystem>();
        if (armor != null)
        {
            if (armor.HelmetLevel < armorUpgradeLevel) armor.EquipHelmet(armorUpgradeLevel);
            if (armor.VestLevel < armorUpgradeLevel) armor.EquipVest(armorUpgradeLevel);
        }

        ScopeController scope = player.GetComponent<ScopeController>();
        if (scope != null) scope.UpgradeScope(scopeUpgradeLevel);

        Debug.Log("JUTRAX : Caisse de butin fouillée (Medkit, Grenade, Armure Niv." + armorUpgradeLevel + ", Lunette) !");
        Destroy(gameObject);
    }
}
