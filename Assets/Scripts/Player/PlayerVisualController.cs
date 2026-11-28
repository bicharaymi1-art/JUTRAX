using UnityEngine;

public class PlayerVisualController : MonoBehaviour
{
    [Header("Player Visuals")]
    [SerializeField] private GameObject playerBody;
    [SerializeField] private GameObject fpsArms;
    [SerializeField] private GameObject fpsWeapon;

    [Header("Camera")]
    [SerializeField] private CameraController cameraController;

    private bool? lastFirstPersonState;

    private void Start()
    {
        if (cameraController == null)
        {
            Debug.LogError("PlayerVisualController: CameraController manquant.");
            enabled = false;
            return;
        }

        if (playerBody == null)
        {
            Debug.LogError("PlayerVisualController: playerBody manquant.");
            enabled = false;
            return;
        }

        UpdateVisuals(force: true);
    }

    private void LateUpdate()
    {
        UpdateVisuals(force: false);
    }

    private void UpdateVisuals(bool force)
    {
        bool firstPerson = cameraController.IsFirstPerson();

        if (!force && lastFirstPersonState.HasValue && lastFirstPersonState.Value == firstPerson)
            return;

        lastFirstPersonState = firstPerson;

        if (playerBody != null)
            playerBody.SetActive(!firstPerson);

        if (fpsArms != null)
            fpsArms.SetActive(firstPerson);

        if (fpsWeapon != null)
            fpsWeapon.SetActive(firstPerson);
    }

    public void RefreshVisuals()
    {
        UpdateVisuals(force: true);
    }
}
