using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Profiling;

public class FPSDisplay : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] private Text statsText;
    [SerializeField] private float refreshInterval = 0.5f;

    private int frameCount;
    private float elapsedTime;

    // Cache des chaînes pour éviter les allocations GC sur mobile
    private readonly string[] cachedFpsStrings = new string[145];

    private void Awake()
    {
        for (int i = 0; i < cachedFpsStrings.Length; i++)
            cachedFpsStrings[i] = i + " FPS";
    }

    private void Update()
    {
        frameCount++;
        elapsedTime += Time.unscaledDeltaTime;

        if (elapsedTime >= refreshInterval)
        {
            int fps = Mathf.Clamp(Mathf.RoundToInt(frameCount / elapsedTime), 0, cachedFpsStrings.Length - 1);
            long memoryMb = Profiler.GetTotalAllocatedMemoryLong() / (1024 * 1024);

            if (statsText != null)
                statsText.text = cachedFpsStrings[fps] + " | RAM: " + memoryMb + " Mo";

            frameCount = 0;
            elapsedTime = 0f;
        }
    }
}
