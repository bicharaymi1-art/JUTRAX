using UnityEngine;

public class PlayerVisualController : MonoBehaviour
{
    [Header("Player Visuals")]
    [SerializeField] private GameObject playerBody;
    [SerializeField] private GameObject fpsArms;
    [SerializeField] private GameObject fpsWeapon;

    [Header("Camera")]
    [SerializeField] private CameraController cameraController;

    private void Start()
    {
        if (cameraController == null)
        {
            Debug.LogError(
                "PlayerVisualController: CameraController manquant."
            );
            enabled = false;
            return;
        }

        if (playerBody == null || fpsArms == null || fpsWeapon == null)
        {
            Debug.LogError(
                "PlayerVisualController: références visuelles manquantes."
            );
            enabled = false;
            return;
        }

        UpdateVisuals();
    }

    private void LateUpdate()
    {
        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        bool firstPerson = cameraController.IsFirstPerson();

        playerBody.SetActive(!firstPerson);
        fpsArms.SetActive(firstPerson);
        fpsWeapon.SetActive(firstPerson);
    }

    public void RefreshVisuals()
    {
        UpdateVisuals();
    }
}
