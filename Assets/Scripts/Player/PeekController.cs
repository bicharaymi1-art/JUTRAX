using UnityEngine;

public class PeekController : MonoBehaviour
{
    [Header("Peek Settings")]
    [SerializeField] private Transform visualRoot;
    [SerializeField] private float maxLeanAngle = 18f;
    [SerializeField] private float lateralOffset = 0.45f;
    [SerializeField] private float smoothSpeed = 10f;

    private int peekDirection;
    private float currentLean;
    private float currentOffset;

    public int PeekDirection => peekDirection;
    public float CurrentLateralOffset => currentOffset;

    private void Start()
    {
        if (visualRoot == null)
            visualRoot = transform.Find("PlayerModel");
    }

    public void TogglePeekLeft() => peekDirection = (peekDirection == -1) ? 0 : -1;
    public void TogglePeekRight() => peekDirection = (peekDirection == 1) ? 0 : 1;
    public void ResetPeek() => peekDirection = 0;

    private void Update()
    {
        currentLean = Mathf.Lerp(currentLean, -peekDirection * maxLeanAngle, Time.deltaTime * smoothSpeed);
        currentOffset = Mathf.Lerp(currentOffset, peekDirection * lateralOffset, Time.deltaTime * smoothSpeed);

        if (visualRoot != null)
        {
            Vector3 euler = visualRoot.localEulerAngles;
            euler.z = currentLean;
            visualRoot.localEulerAngles = euler;
            visualRoot.localPosition = new Vector3(currentOffset * 0.5f, visualRoot.localPosition.y, visualRoot.localPosition.z);
        }
    }
}
