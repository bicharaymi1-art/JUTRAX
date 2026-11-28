using UnityEngine;

public class SahelTerrainGenerator : MonoBehaviour
{
    [Header("Carte SAHEL (Section 6)")]
    [SerializeField] private int seed = 235;
    [SerializeField] private float mapRadius = 180f;
    [SerializeField] private int duneCount = 25;
    [SerializeField] private int compoundCount = 6;

    private void Start()
    {
        GenerateSahelFeatures();
    }

    public void GenerateSahelFeatures()
    {
        Random.InitState(seed);

        // 1. Dunes et reliefs naturels
        for (int i = 0; i < duneCount; i++)
        {
            Vector2 rnd = Random.insideUnitCircle * mapRadius;
            GameObject dune = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            dune.name = "Dune_Sahel_" + i;
            dune.transform.SetParent(transform);
            dune.transform.position = new Vector3(rnd.x, -1.5f, rnd.y);
            dune.transform.localScale = new Vector3(Random.Range(14f, 30f), Random.Range(3f, 6f), Random.Range(14f, 30f));

            Renderer r = dune.GetComponent<Renderer>();
            if (r != null) r.sharedMaterial.color = new Color(0.85f, 0.70f, 0.44f);
        }

        // 2. Campements / Habitats sahéliens (cases et murets en banco)
        for (int i = 0; i < compoundCount; i++)
        {
            Vector2 rnd = Random.insideUnitCircle * (mapRadius * 0.75f);
            Vector3 center = new Vector3(rnd.x, 0f, rnd.y);

            GameObject hut = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            hut.name = "Habitat_Banco_" + i;
            hut.transform.SetParent(transform);
            hut.transform.position = center + Vector3.up * 1.5f;
            hut.transform.localScale = new Vector3(4.5f, 1.5f, 4.5f);

            Renderer r = hut.GetComponent<Renderer>();
            if (r != null) r.sharedMaterial.color = new Color(0.72f, 0.52f, 0.34f);
        }

        // 3. Oasis centrale avec point d'eau
        GameObject oasis = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        oasis.name = "Oasis_Sahel";
        oasis.transform.SetParent(transform);
        oasis.transform.position = new Vector3(0f, 0.05f, 15f);
        oasis.transform.localScale = new Vector3(18f, 0.05f, 18f);
        Renderer oasisRenderer = oasis.GetComponent<Renderer>();
        if (oasisRenderer != null) oasisRenderer.sharedMaterial.color = new Color(0.15f, 0.55f, 0.65f);
    }
}
