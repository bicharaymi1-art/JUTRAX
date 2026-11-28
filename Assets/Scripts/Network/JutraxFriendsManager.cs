using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class FriendEntry
{
    public string friendId;
    public string friendName;
    public bool isOnline;
}

[Serializable]
public class FriendListWrapper
{
    public List<FriendEntry> friends = new List<FriendEntry>();
}

public class JutraxFriendsManager : MonoBehaviour
{
    public static JutraxFriendsManager Instance { get; private set; }

    public const int MaxSquadMembers = 4;

    private FriendListWrapper data = new FriendListWrapper();
    private readonly List<string> currentLobbySquadIds = new List<string>();
    private string savePath;

    public IReadOnlyList<FriendEntry> Friends => data.friends;
    public IReadOnlyList<string> LobbySquadIds => currentLobbySquadIds;

    public event Action OnFriendsUpdated;
    public event Action<string> OnInviteSent;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        savePath = Path.Combine(Application.persistentDataPath, "jutrax_friends.json");
        LoadFriends();

        if (PlayerProfileManager.Instance != null)
            currentLobbySquadIds.Add(PlayerProfileManager.Instance.Profile.playerId);
    }

    public bool AddFriendById(string targetId, string nickname = "Allie_Sahel")
    {
        if (string.IsNullOrWhiteSpace(targetId)) return false;

        string cleanId = targetId.Trim().ToUpper();
        if (!cleanId.StartsWith("JTX-") || cleanId.Length < 8)
            return false;

        if (PlayerProfileManager.Instance != null && cleanId == PlayerProfileManager.Instance.Profile.playerId)
            return false;

        foreach (FriendEntry f in data.friends)
        {
            if (f.friendId == cleanId)
                return false;
        }

        data.friends.Add(new FriendEntry
        {
            friendId = cleanId,
            friendName = string.IsNullOrWhiteSpace(nickname) ? "Allie_" + cleanId.Substring(4, 4) : nickname.Trim(),
            isOnline = true
        });

        SaveFriends();
        OnFriendsUpdated?.Invoke();
        return true;
    }

    public void RemoveFriend(string targetId)
    {
        data.friends.RemoveAll(f => f.friendId == targetId);
        SaveFriends();
        OnFriendsUpdated?.Invoke();
    }

    public string InviteFriendToSquad(string friendId)
    {
        if (currentLobbySquadIds.Count >= MaxSquadMembers)
            return "Escouade complete (4/4 joueurs).";

        string roomCode = "";
        if (JutraxMatchmakingLobby.Instance != null)
        {
            roomCode = string.IsNullOrEmpty(JutraxMatchmakingLobby.Instance.ActiveRoomCode)
                ? JutraxMatchmakingLobby.Instance.CreatePrivateRoom()
                : JutraxMatchmakingLobby.Instance.ActiveRoomCode;
        }

        string myId = PlayerProfileManager.Instance != null ? PlayerProfileManager.Instance.Profile.playerId : "JTX-HOST";
        string inviteMessage = "Rejoins mon escouade JUTRAX ! Mon ID : " + myId + " | Code Salon : " + roomCode;

        GUIUtility.systemCopyBuffer = inviteMessage;
        OnInviteSent?.Invoke(inviteMessage);
        Debug.Log("JUTRAX Invitation envoyée à " + friendId + " -> " + inviteMessage);
        return inviteMessage;
    }

    public bool AcceptSquadInvite(string hostRoomCode, string friendId)
    {
        if (currentLobbySquadIds.Count >= MaxSquadMembers || string.IsNullOrWhiteSpace(hostRoomCode))
            return false;

        if (!currentLobbySquadIds.Contains(friendId))
            currentLobbySquadIds.Add(friendId);

        if (JutraxMatchmakingLobby.Instance != null)
            JutraxMatchmakingLobby.Instance.JoinPrivateRoom(hostRoomCode);

        OnFriendsUpdated?.Invoke();
        return true;
    }

    private void SaveFriends()
    {
        try
        {
            File.WriteAllText(savePath, JsonUtility.ToJson(data, true));
        }
        catch (Exception e)
        {
            Debug.LogWarning("JUTRAX : Erreur sauvegarde liste d'amis : " + e.Message);
        }
    }

    private void LoadFriends()
    {
        if (!File.Exists(savePath)) return;
        try
        {
            data = JsonUtility.FromJson<FriendListWrapper>(File.ReadAllText(savePath)) ?? new FriendListWrapper();
        }
        catch
        {
            data = new FriendListWrapper();
        }
    }
}
