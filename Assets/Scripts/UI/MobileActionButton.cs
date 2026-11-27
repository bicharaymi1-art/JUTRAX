using UnityEngine;
using UnityEngine.EventSystems;

public class MobileActionButton : MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler,
    IPointerExitHandler
{
    public enum ActionType
    {
        Fire, Sprint, Crouch, Jump, Reload,
        NextWeapon, PreviousWeapon, Pickup, SwitchCamera
    }

    [SerializeField] private ActionType action;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private InventoryController inventoryController;
    [SerializeField] private PickupInteractor pickupInteractor;
    [SerializeField] private CameraController cameraController;

    private bool isPressed;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (isPressed)
            return;

        isPressed = true;

        switch (action)
        {
            case ActionType.Fire:
            case ActionType.Sprint:
            case ActionType.Crouch:
                UpdateHeldAction(true);
                break;

            case ActionType.Jump:
                if (playerController != null)
                    playerController.RequestJump();
                break;

            case ActionType.Reload:
                if (inventoryController != null &&
                    inventoryController.CurrentWeapon != null)
                    inventoryController.CurrentWeapon.Reload();
                break;

            case ActionType.NextWeapon:
                if (inventoryController != null)
                    inventoryController.NextWeapon();
                break;

            case ActionType.PreviousWeapon:
                if (inventoryController != null)
                    inventoryController.PreviousWeapon();
                break;

            case ActionType.Pickup:
                if (pickupInteractor != null)
                    pickupInteractor.TryPickup();
                break;

            case ActionType.SwitchCamera:
                if (cameraController != null)
                    cameraController.SwitchCamera();
                break;
        }
    }

    private void Update()
    {
        if (!isPressed || action != ActionType.Fire)
            return;

        if (inventoryController != null &&
            inventoryController.CurrentWeapon != null)
            inventoryController.CurrentWeapon.TryShoot();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ReleaseAction();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ReleaseAction();
    }

    private void UpdateHeldAction(bool active)
    {
        if (action == ActionType.Sprint && playerController != null)
            playerController.SetSprint(active);

        if (action == ActionType.Crouch && playerController != null)
            playerController.SetCrouch(active);
    }

    private void ReleaseAction()
    {
        if (!isPressed)
            return;

        isPressed = false;
        UpdateHeldAction(false);
    }

    private void OnDisable()
    {
        ReleaseAction();
    }
}
