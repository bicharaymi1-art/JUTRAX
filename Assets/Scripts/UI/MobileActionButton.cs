using UnityEngine;
using UnityEngine.EventSystems;

[DisallowMultipleComponent]
public class MobileActionButton : MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler,
    IPointerExitHandler
{
    public enum ActionType
    {
        Fire, Sprint, Crouch, Jump, Reload,
        NextWeapon, PreviousWeapon, Pickup, SwitchCamera,
        Prone
    }

    [SerializeField] private ActionType action;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private InventoryController inventoryController;
    [SerializeField] private PickupInteractor pickupInteractor;
    [SerializeField] private CameraController cameraController;

    private bool isPressed;
    private bool hasActivePointer;
    private int activePointerId;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (hasActivePointer)
            return;

        hasActivePointer = true;
        activePointerId = eventData.pointerId;
        isPressed = true;

        switch (action)
        {
            case ActionType.Fire:
                break;

            case ActionType.Sprint:
                UpdateHeldAction(true);
                break;

            case ActionType.Crouch:
                if (playerController != null)
                    playerController.ToggleCrouch();
                break;

            case ActionType.Prone:
                if (playerController != null)
                    playerController.ToggleProne();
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
        if (!hasActivePointer ||
            eventData.pointerId != activePointerId)
            return;

        ReleaseAction();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!hasActivePointer ||
            eventData.pointerId != activePointerId)
            return;

        ReleaseAction();
    }

    private void UpdateHeldAction(bool active)
    {
        if (action == ActionType.Sprint &&
            playerController != null)
        {
            playerController.SetSprint(active);
        }
    }

    private void ReleaseAction()
    {
        if (!hasActivePointer && !isPressed)
            return;

        isPressed = false;
        hasActivePointer = false;
        UpdateHeldAction(false);
    }

    private void OnDisable()
    {
        ReleaseAction();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
            ReleaseAction();
    }

    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused)
            ReleaseAction();
    }
}
