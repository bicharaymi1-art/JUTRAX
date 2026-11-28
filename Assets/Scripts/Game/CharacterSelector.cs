using System;
using UnityEngine;

public class CharacterSelector : MonoBehaviour
{
    public static CharacterSelector Instance { get; private set; }

    [Header("Available Characters (2 Gratuits + 2 Payants)")]
    [SerializeField] private string[] characterNames = new string[]
    {
        "Moussa (Gratuit)",
        "Amina (Gratuit)",
        "Commandant Idriss (Premium)",
        "David (Premium)"
    };

    [SerializeField] private bool[] isPaidCharacter = new bool[]
    {
        false,
        false,
        true,
        true
    };

    [SerializeField] private int[] unlockPrices = new int[]
    {
        0,
        0,
        500,
        500
    };

    [SerializeField] private GameObject[] characterPrefabs;

    private int selectedIndex;

    public int SelectedIndex => selectedIndex;
    public string SelectedCharacterName =>
        characterNames != null && selectedIndex >= 0 && selectedIndex < characterNames.Length
            ? characterNames[selectedIndex]
            : "Combattant";

    public event Action<int, string> OnCharacterChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        selectedIndex = PlayerPrefs.GetInt("JUTRAX_SelectedCharacter", 0);
    }

    public bool IsCharacterUnlocked(int index)
    {
        if (index < 0 || isPaidCharacter == null || index >= isPaidCharacter.Length)
            return true;

        if (!isPaidCharacter[index])
            return true;

        return PlayerPrefs.GetInt("JUTRAX_CharUnlocked_" + index, 0) == 1;
    }

    public bool IsCurrentCharacterUnlocked() => IsCharacterUnlocked(selectedIndex);

    public int GetCharacterPrice(int index)
    {
        if (unlockPrices == null || index < 0 || index >= unlockPrices.Length)
            return 0;
        return unlockPrices[index];
    }

    public void UnlockCharacter(int index)
    {
        int price = GetCharacterPrice(index);
        if (MissionRewardManager.Instance != null && !MissionRewardManager.Instance.TrySpendCoins(price)) return;
        PlayerPrefs.SetInt("JUTRAX_CharUnlocked_" + index, 1);
        PlayerPrefs.Save();
        OnCharacterChanged?.Invoke(selectedIndex, SelectedCharacterName);
    }

    public void UnlockCurrentCharacter() => UnlockCharacter(selectedIndex);

    public void SelectNext()
    {
        if (characterNames == null || characterNames.Length == 0)
            return;

        selectedIndex = (selectedIndex + 1) % characterNames.Length;
        SaveAndNotify();
    }

    public void SelectPrevious()
    {
        if (characterNames == null || characterNames.Length == 0)
            return;

        selectedIndex = (selectedIndex - 1 + characterNames.Length) % characterNames.Length;
        SaveAndNotify();
    }

    public void SelectIndex(int index)
    {
        if (characterNames == null || index < 0 || index >= characterNames.Length)
            return;

        selectedIndex = index;
        SaveAndNotify();
    }

    public GameObject GetSelectedPrefab()
    {
        if (characterPrefabs == null || characterPrefabs.Length == 0)
            return null;

        int safeIndex = Mathf.Clamp(selectedIndex, 0, characterPrefabs.Length - 1);
        return characterPrefabs[safeIndex];
    }

    private void SaveAndNotify()
    {
        if (IsCharacterUnlocked(selectedIndex))
        {
            PlayerPrefs.SetInt("JUTRAX_SelectedCharacter", selectedIndex);
            PlayerPrefs.Save();
        }
        OnCharacterChanged?.Invoke(selectedIndex, SelectedCharacterName);
    }
}
