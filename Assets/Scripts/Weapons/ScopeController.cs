using System;
using UnityEngine;

public class ScopeController : MonoBehaviour
{
    [Header("Zoom Settings")]
    [SerializeField] private float hipFireFOV = 60f;
    [SerializeField] private float ironSightFOV = 48f;
    [SerializeField] private float scope2xFOV = 32f;
    [SerializeField] private float scope4xFOV = 18f;
    [SerializeField] private float zoomSpeed = 12f;

    private Camera targetCamera;
    private int maxUnlockedZoom = 2; // 1 = IronSight, 2 = 2x, 3 = 4x
    private int currentZoomLevel; // 0 = HipFire, 1 = Iron, 2 = 2x, 3 = 4x

    public bool IsAiming => currentZoomLevel > 0;
    public int CurrentZoomLevel => currentZoomLevel;
    public event Action<int> OnScopeChanged;

    private void Start()
    {
        targetCamera = Camera.main;
    }

    public void UpgradeScope(int level)
    {
        maxUnlockedZoom = Mathf.Clamp(Mathf.Max(maxUnlockedZoom, level), 1, 3);
    }

    public void ToggleAim()
    {
        currentZoomLevel = (currentZoomLevel == 0) ? maxUnlockedZoom : 0;
        OnScopeChanged?.Invoke(currentZoomLevel);
    }

    public void CycleZoom()
    {
        currentZoomLevel = (currentZoomLevel + 1) % (maxUnlockedZoom + 1);
        OnScopeChanged?.Invoke(currentZoomLevel);
    }

    public void CancelAim()
    {
        if (currentZoomLevel == 0) return;
        currentZoomLevel = 0;
        OnScopeChanged?.Invoke(0);
    }

    private void Update()
    {
        if (targetCamera == null) return;

        float desiredFOV = hipFireFOV;
        if (currentZoomLevel == 1) desiredFOV = ironSightFOV;
        else if (currentZoomLevel == 2) desiredFOV = scope2xFOV;
        else if (currentZoomLevel == 3) desiredFOV = scope4xFOV;

        targetCamera.fieldOfView = Mathf.Lerp(targetCamera.fieldOfView, desiredFOV, Time.deltaTime * zoomSpeed);
    }
}
