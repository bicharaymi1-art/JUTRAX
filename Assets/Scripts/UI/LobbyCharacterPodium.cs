using UnityEngine;
using UnityEngine.UI;

public class LobbyCharacterPodium : MonoBehaviour
{
    [Header("Podium Settings")]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private RuntimeAnimatorController idleAnimator;
    [SerializeField] private Text characterNameText;
    [SerializeField] private Text lockStatusText;
    [SerializeField] private GameObject unlockButtonObj;
    [SerializeField] private float rotationSpeed = 25f;

    private GameObject currentModel;

    private void Start()
    {
        if (CharacterSelector.Instance != null)
            CharacterSelector.Instance.OnCharacterChanged += HandleCharacterChanged;

        RefreshModel();
    }

    private void OnDestroy()
    {
        if (CharacterSelector.Instance != null)
            CharacterSelector.Instance.OnCharacterChanged -= HandleCharacterChanged;
    }

    private void Update()
    {
        if (currentModel != null)
            currentModel.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }

    private void HandleCharacterChanged(int index, string charName) => RefreshModel();

    public void NextCharacter()
    {
        if (CharacterSelector.Instance != null)
            CharacterSelector.Instance.SelectNext();
    }

    public void PreviousCharacter()
    {
        if (CharacterSelector.Instance != null)
            CharacterSelector.Instance.SelectPrevious();
    }

    public void UnlockSelectedCharacter()
    {
        if (CharacterSelector.Instance != null)
            CharacterSelector.Instance.UnlockCurrentCharacter();
    }

    public void RefreshModel()
    {
        if (currentModel != null)
            Destroy(currentModel);

        if (CharacterSelector.Instance == null)
            return;

        int idx = CharacterSelector.Instance.SelectedIndex;
        bool unlocked = CharacterSelector.Instance.IsCharacterUnlocked(idx);

        if (characterNameText != null)
            characterNameText.text = CharacterSelector.Instance.SelectedCharacterName;

        if (lockStatusText != null)
        {
            lockStatusText.text = unlocked
                ? "STATUT : DEBLOQUE (PRET)"
                : "VERROUILLE — " + CharacterSelector.Instance.GetCharacterPrice(idx) + " PIECES (PREMIUM)";
            lockStatusText.color = unlocked ? Color.green : new Color(1f, 0.75f, 0.2f);
        }

        if (unlockButtonObj != null)
            unlockButtonObj.SetActive(!unlocked);

        GameObject prefab = CharacterSelector.Instance.GetSelectedPrefab();
        if (prefab == null)
            return;

        Transform parent = spawnPoint != null ? spawnPoint : transform;
        currentModel = Instantiate(prefab, parent.position, parent.rotation, parent);

        Animator anim = currentModel.GetComponent<Animator>();
        if (anim != null && idleAnimator != null)
            anim.runtimeAnimatorController = idleAnimator;
    }
}
