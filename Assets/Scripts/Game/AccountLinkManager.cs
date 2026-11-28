using System;
using UnityEngine;

public class AccountLinkManager : MonoBehaviour
{
    public static AccountLinkManager Instance { get; private set; }

    public string LinkedEmail { get; private set; }
    public string LinkedFacebookId { get; private set; }
    public bool IsEmailLinked => !string.IsNullOrEmpty(LinkedEmail);
    public bool IsFacebookLinked => !string.IsNullOrEmpty(LinkedFacebookId);

    public event Action OnAccountUpdated;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LinkedEmail = PlayerPrefs.GetString("JUTRAX_LinkedEmail", "");
        LinkedFacebookId = PlayerPrefs.GetString("JUTRAX_LinkedFB", "");
    }

    public void LinkEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            return;

        LinkedEmail = email.Trim();
        PlayerPrefs.SetString("JUTRAX_LinkedEmail", LinkedEmail);
        PlayerPrefs.Save();
        OnAccountUpdated?.Invoke();
    }

    public void LinkFacebook(string facebookUserOrId)
    {
        if (string.IsNullOrWhiteSpace(facebookUserOrId))
            return;

        LinkedFacebookId = facebookUserOrId.Trim();
        PlayerPrefs.SetString("JUTRAX_LinkedFB", LinkedFacebookId);
        PlayerPrefs.Save();
        OnAccountUpdated?.Invoke();
    }

    public void UnlinkAll()
    {
        LinkedEmail = "";
        LinkedFacebookId = "";
        PlayerPrefs.DeleteKey("JUTRAX_LinkedEmail");
        PlayerPrefs.DeleteKey("JUTRAX_LinkedFB");
        PlayerPrefs.Save();
        OnAccountUpdated?.Invoke();
    }

    public string GetAccountSummary()
    {
        string mail = IsEmailLinked ? LinkedEmail : "Non lie";
        string fb = IsFacebookLinked ? "Lie (" + LinkedFacebookId + ")" : "Non lie";
        return "Email : " + mail + " | Facebook : " + fb;
    }
}
