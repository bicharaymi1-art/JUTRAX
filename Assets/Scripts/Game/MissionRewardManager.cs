using System;
using UnityEngine;

[Serializable]
public class DailyMission
{
    public string id;
    public string title;
    public int targetCount;
    public int currentCount;
    public int coinReward;
    public int xpReward;
    public bool isCompleted;
}

public class MissionRewardManager : MonoBehaviour
{
    public static MissionRewardManager Instance { get; private set; }

    [Header("Player Wallet & XP")]
    [SerializeField] private int startingCoins = 200;

    [Header("Active Missions")]
    [SerializeField] private DailyMission[] missions = new DailyMission[]
    {
        new DailyMission { id = "M1_KILLS", title = "Eliminer 3 adversaires dans le Sahel", targetCount = 3, coinReward = 250, xpReward = 150 },
        new DailyMission { id = "M2_SURVIVE", title = "Terminer 1 partie Battle Royale", targetCount = 1, coinReward = 150, xpReward = 100 },
        new DailyMission { id = "M3_VICTORY", title = "Remporter une Victoire Royale", targetCount = 1, coinReward = 500, xpReward = 400 }
    };

    public int Coins { get; private set; }
    public int TotalXP { get; private set; }
    public int PlayerLevel => 1 + (TotalXP / 500);
    public string LastRewardNotification { get; private set; }

    public event Action<int, int> OnWalletUpdated;
    public event Action<DailyMission> OnMissionAutoCompleted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Coins = PlayerPrefs.GetInt("JUTRAX_Coins", startingCoins);
        TotalXP = PlayerPrefs.GetInt("JUTRAX_TotalXP", 0);
        LoadMissions();
    }

    public void RecordKillProgress(int killsAdded = 1) => AddProgress("M1_KILLS", killsAdded);
    public void RecordMatchCompleted() => AddProgress("M2_SURVIVE", 1);
    public void RecordVictory() => AddProgress("M3_VICTORY", 1);

    public void AddProgress(string missionId, int amount)
    {
        if (amount <= 0 || missions == null) return;

        foreach (DailyMission m in missions)
        {
            if (m.id != missionId || m.isCompleted) continue;

            m.currentCount = Mathf.Min(m.targetCount, m.currentCount + amount);
            if (m.currentCount >= m.targetCount)
            {
                m.isCompleted = true;
                GrantAutomaticReward(m);
            }
            SaveMissions();
        }
    }

    private void GrantAutomaticReward(DailyMission mission)
    {
        Coins += mission.coinReward;
        TotalXP += mission.xpReward;
        LastRewardNotification = "MISSION TERMINEE : " + mission.title + " (+" + mission.coinReward + " Pieces | +" + mission.xpReward + " XP)";

        SaveWallet();
        Debug.Log("JUTRAX Auto-Reward : " + LastRewardNotification);
        OnMissionAutoCompleted?.Invoke(mission);
    }

    public bool TrySpendCoins(int amount)
    {
        if (amount <= 0 || Coins < amount) return false;
        Coins -= amount;
        SaveWallet();
        return true;
    }

    private void SaveWallet()
    {
        PlayerPrefs.SetInt("JUTRAX_Coins", Coins);
        PlayerPrefs.SetInt("JUTRAX_TotalXP", TotalXP);
        PlayerPrefs.Save();
        OnWalletUpdated?.Invoke(Coins, PlayerLevel);
    }

    private void SaveMissions()
    {
        foreach (DailyMission m in missions)
        {
            PlayerPrefs.SetInt("JUTRAX_M_Prog_" + m.id, m.currentCount);
            PlayerPrefs.SetInt("JUTRAX_M_Done_" + m.id, m.isCompleted ? 1 : 0);
        }
        PlayerPrefs.Save();
    }

    private void LoadMissions()
    {
        foreach (DailyMission m in missions)
        {
            m.currentCount = PlayerPrefs.GetInt("JUTRAX_M_Prog_" + m.id, 0);
            m.isCompleted = PlayerPrefs.GetInt("JUTRAX_M_Done_" + m.id, 0) == 1;
        }
    }
}
