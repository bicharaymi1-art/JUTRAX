using UnityEngine;
using UnityEngine.EventSystems;

[DisallowMultipleComponent]
public class MobileJoystick : MonoBehaviour,
    IPointerDownHandler,
    IDragHandler,
    IPointerUpHandler
{
    [SerializeField] private RectTransform joystickArea;
    [SerializeField] private RectTransform joystickHandle;
    [SerializeField] private PlayerController playerController;
    [SerializeField, Range(0.1f, 1f)] private float handleRange = 0.8f;

    private Vector2 inputVector;

    private void Awake()
    {
        if (joystickArea == null)
            joystickArea = transform as RectTransform;

        ResetJoystick();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (joystickArea == null || playerController == null)
            return;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            joystickArea,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint))
            return;

        Vector2 center = joystickArea.rect.center;
        Vector2 offset = localPoint - center;
        float radius = Mathf.Min(
            joystickArea.rect.width,
            joystickArea.rect.height) * 0.5f;

        if (radius <= 0f)
            return;

        inputVector = Vector2.ClampMagnitude(offset / radius, 1f);
        playerController.SetMoveInput(inputVector);

        if (joystickHandle != null)
            joystickHandle.anchoredPosition =
                inputVector * radius * handleRange;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ResetJoystick();
    }

    private void ResetJoystick()
    {
        inputVector = Vector2.zero;

        if (playerController != null)
            playerController.SetMoveInput(Vector2.zero);

        if (joystickHandle != null)
            joystickHandle.anchoredPosition = Vector2.zero;
    }

    private void OnDisable()
    {
        ResetJoystick();
    }
}
