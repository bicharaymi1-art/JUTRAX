using UnityEngine;

[RequireComponent(typeof(SafeZoneController))]
public class SafeZoneVisual : MonoBehaviour
{
    [Header("Visual Cylinder")]
    [SerializeField] private Transform zoneCylinder;
    [SerializeField] private float wallHeight = 150f;

    private SafeZoneController safeZone;

    private void Awake()
    {
        safeZone = GetComponent<SafeZoneController>();

        if (zoneCylinder == null)
        {
            GameObject cyl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cyl.name = "SafeZone_Wall";
            cyl.transform.SetParent(transform);
            Destroy(cyl.GetComponent<Collider>());
            Renderer rend = cyl.GetComponent<Renderer>();
            if (rend != null)
            {
                Material mat = new Material(Shader.Find("Sprites/Default"));
                mat.color = new Color(0.1f, 0.7f, 1f, 0.15f);
                rend.material = mat;
            }
            zoneCylinder = cyl.transform;
        }
    }

    private void LateUpdate()
    {
        if (safeZone == null || zoneCylinder == null)
            return;

        zoneCylinder.position = new Vector3(
            safeZone.SafeCenter.x,
            wallHeight * 0.5f,
            safeZone.SafeCenter.z
        );

        float diameter = safeZone.CurrentRadius * 2f;
        zoneCylinder.localScale = new Vector3(diameter, wallHeight * 0.5f, diameter);
    }
}
