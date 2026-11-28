using System;
using System.IO;
using System.Text;
using UnityEngine;

[Serializable]
public class PlayerProfileData
{
    public string playerId = "";
    public string playerName = "Soldat_Sahel";
    public string faction = "Garde_du_Borkou";
    public int level = 1;
    public int xp = 0;
    public int matchesPlayed = 0;
    public int wins = 0;
    public int eliminations = 0;
}

public class PlayerProfileManager : MonoBehaviour
{
    public static PlayerProfileManager Instance { get; private set; }

    private PlayerProfileData profileData = new PlayerProfileData();
    private string savePath;

    public PlayerProfileData Profile => profileData;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        savePath = Path.Combine(Application.persistentDataPath, "jutrax_profile.json");
        LoadProfile();
    }

    public void LoadProfile()
    {
        if (File.Exists(savePath))
        {
            try
            {
                string json = File.ReadAllText(savePath);
                profileData = JsonUtility.FromJson<PlayerProfileData>(json) ?? new PlayerProfileData();
            }
            catch (Exception e)
            {
                Debug.LogWarning("JUTRAX : Impossible de lire le profil, création d'un profil par défaut. " + e.Message);
                profileData = new PlayerProfileData();
            }
        }

        if (string.IsNullOrEmpty(profileData.playerId))
        {
            profileData.playerId = GenerateUniqueId();
            SaveProfile();
        }
    }

    private string GenerateUniqueId()
    {
        const string chars = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ";
        StringBuilder sb = new StringBuilder("JTX-");
        System.Random rng = new System.Random(Guid.NewGuid().GetHashCode());
        for (int i = 0; i < 8; i++)
            sb.Append(chars[rng.Next(chars.Length)]);
        return sb.ToString();
    }

    public void CopyPlayerIdToClipboard()
    {
        if (profileData != null && !string.IsNullOrEmpty(profileData.playerId))
        {
            GUIUtility.systemCopyBuffer = profileData.playerId;
            Debug.Log("JUTRAX : ID Joueur copié -> " + profileData.playerId);
        }
    }

    public void SaveProfile()
    {
        try
        {
            string json = JsonUtility.ToJson(profileData, true);
            File.WriteAllText(savePath, json);
        }
        catch (Exception e)
        {
            Debug.LogError("JUTRAX : Erreur de sauvegarde du profil : " + e.Message);
        }
    }

    public void RecordMatchResult(bool isVictory, int kills)
    {
        profileData.matchesPlayed++;
        if (isVictory) profileData.wins++;
        profileData.eliminations += Mathf.Max(0, kills);

        int earnedXp = (isVictory ? 250 : 50) + (Mathf.Max(0, kills) * 30);
        AddExperience(earnedXp);
        SaveProfile();
    }

    public void AddExperience(int amount)
    {
        if (amount <= 0) return;

        profileData.xp += amount;
        int xpNeeded = profileData.level * 500;

        while (profileData.xp >= xpNeeded)
        {
            profileData.xp -= xpNeeded;
            profileData.level++;
            xpNeeded = profileData.level * 500;
            Debug.Log("JUTRAX : Niveau supérieur atteint ! Niveau " + profileData.level);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
