using System;
using UnityEngine;

public class ArmorSystem : MonoBehaviour
{
    [Header("Armor Levels (0 = Aucun, 1 = Niv.1, 2 = Niv.2, 3 = Niv.3)")]
    [SerializeField] private int helmetLevel;
    [SerializeField] private int vestLevel;

    public int HelmetLevel => helmetLevel;
    public int VestLevel => vestLevel;
    public float HelmetDurability { get; private set; }
    public float VestDurability { get; private set; }

    public event Action OnArmorChanged;

    public void EquipHelmet(int level)
    {
        helmetLevel = Mathf.Clamp(level, 1, 3);
        HelmetDurability = helmetLevel * 80f;
        OnArmorChanged?.Invoke();
    }

    public void EquipVest(int level)
    {
        vestLevel = Mathf.Clamp(level, 1, 3);
        VestDurability = vestLevel * 100f;
        OnArmorChanged?.Invoke();
    }

    public float AbsorbDamage(float incomingDamage, bool isHeadshot = false)
    {
        if (incomingDamage <= 0f) return 0f;

        if (isHeadshot && helmetLevel > 0 && HelmetDurability > 0f)
        {
            float reduction = 0.25f * helmetLevel; // 25%, 50%, 75%
            float absorbed = Mathf.Min(HelmetDurability, incomingDamage * reduction);
            HelmetDurability -= absorbed;
            if (HelmetDurability <= 0f) helmetLevel = 0;
            OnArmorChanged?.Invoke();
            return Mathf.Max(0f, incomingDamage - absorbed);
        }

        if (!isHeadshot && vestLevel > 0 && VestDurability > 0f)
        {
            float reduction = 0.20f * vestLevel; // 20%, 40%, 60%
            float absorbed = Mathf.Min(VestDurability, incomingDamage * reduction);
            VestDurability -= absorbed;
            if (VestDurability <= 0f) vestLevel = 0;
            OnArmorChanged?.Invoke();
            return Mathf.Max(0f, incomingDamage - absorbed);
        }

        return incomingDamage;
    }
}
