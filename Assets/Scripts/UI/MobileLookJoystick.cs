using UnityEngine;
using UnityEngine.EventSystems;

[DisallowMultipleComponent]
public class MobileLookJoystick : MonoBehaviour,
    IPointerDownHandler,
    IDragHandler,
    IPointerUpHandler
{
    [Header("References")]
    [SerializeField] private RectTransform lookArea;
    [SerializeField] private RectTransform lookHandle;
    [SerializeField] private CameraController cameraController;

    [Header("Settings")]
    [SerializeField, Range(0.1f, 1f)]
    private float lookSensitivity = 0.5f;

    [SerializeField, Range(0.1f, 1f)]
    private float handleRange = 0.8f;

    private Vector2 inputVector;
    public Vector2 LookDirection => inputVector;
    private int activePointerId = -1;

    private void Awake()
    {
        if (lookArea == null)
            lookArea = transform as RectTransform;

        ResetJoystick();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (activePointerId != -1)
            return;

        activePointerId = eventData.pointerId;
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId)
            return;

        if (lookArea == null || cameraController == null)
            return;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            lookArea,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint))
            return;

        Vector2 offset = localPoint - lookArea.rect.center;

        float radius = Mathf.Min(
            lookArea.rect.width,
            lookArea.rect.height
        ) * 0.5f;

        if (radius <= 0f)
            return;

        inputVector = Vector2.ClampMagnitude(offset / radius, 1f);

        cameraController.SetLookInput(
            inputVector * lookSensitivity
        );

        if (lookHandle != null)
        {
            lookHandle.anchoredPosition =
                inputVector * radius * handleRange;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId)
            return;

        ResetJoystick();
    }

    private void ResetJoystick()
    {
        activePointerId = -1;
        inputVector = Vector2.zero;

        if (cameraController != null)
            cameraController.StopLookInput();

        if (lookHandle != null)
            lookHandle.anchoredPosition = Vector2.zero;
    }

    private void OnDisable()
    {
        ResetJoystick();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
            ResetJoystick();
    }

    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused)
            ResetJoystick();
    }
}
