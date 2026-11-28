using UnityEngine;
using UnityEngine.UI;

public class MinimapController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private SafeZoneController safeZone;

    [Header("UI Indicators")]
    [SerializeField] private RectTransform playerArrow;
    [SerializeField] private RectTransform safeZoneDirectionArrow;
    [SerializeField] private Text zoneDistanceText;

    private float nextUpdateTime;

    private void Start()
    {
        if (safeZone == null)
            safeZone = FindFirstObjectByType<SafeZoneController>();
    }

    private void Update()
    {
        if (player == null)
            return;

        // Orientation de la flèche joueur
        if (playerArrow != null)
            playerArrow.localEulerAngles = new Vector3(0f, 0f, -player.eulerAngles.y);

        // Mise à jour distance et direction vers la SafeZone (5 fois/sec pour économiser la batterie)
        if (Time.time >= nextUpdateTime && safeZone != null)
        {
            nextUpdateTime = Time.time + 0.2f;
            UpdateSafeZoneIndicator();
        }
    }

    private void UpdateSafeZoneIndicator()
    {
        Vector2 playerPos = new Vector2(player.position.x, player.position.z);
        Vector2 zoneCenter = new Vector2(safeZone.SafeCenter.x, safeZone.SafeCenter.z);
        float distToCenter = Vector2.Distance(playerPos, zoneCenter);
        float distOutside = Mathf.Max(0f, distToCenter - safeZone.CurrentRadius);

        if (zoneDistanceText != null)
        {
            zoneDistanceText.text = distOutside > 0f
                ? "HORS ZONE : " + Mathf.CeilToInt(distOutside) + " m"
                : "DANS LA ZONE";
        }

        if (safeZoneDirectionArrow != null)
        {
            safeZoneDirectionArrow.gameObject.SetActive(distOutside > 0f);
            if (distOutside > 0f)
            {
                Vector3 dir = (safeZone.SafeCenter - player.position).normalized;
                float angle = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg - player.eulerAngles.y;
                safeZoneDirectionArrow.localEulerAngles = new Vector3(0f, 0f, -angle);
            }
        }
    }
}
