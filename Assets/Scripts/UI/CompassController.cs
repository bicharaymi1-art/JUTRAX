using UnityEngine;
using UnityEngine.UI;

public class CompassController : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Text compassText;

    private static readonly string[] Directions = { "N", "NE", "E", "SE", "S", "SO", "O", "NO" };

    private void Start()
    {
        if (playerTransform == null && Camera.main != null)
            playerTransform = Camera.main.transform;
    }

    private void Update()
    {
        if (playerTransform == null || compassText == null) return;

        float yaw = Mathf.Repeat(playerTransform.eulerAngles.y, 360f);
        int index = Mathf.RoundToInt(yaw / 45f) % 8;
        compassText.text = Directions[index] + "  |  " + Mathf.RoundToInt(yaw).ToString("000") + "°";
    }
}
