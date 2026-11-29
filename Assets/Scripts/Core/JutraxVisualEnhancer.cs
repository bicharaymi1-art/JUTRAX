using UnityEngine;

public class JutraxVisualEnhancer : MonoBehaviour
{
    private void Awake()
    {
        SetupSahelAtmosphere();
    }

    private void Start()
    {
        StyleAllCharacters();
        BuildSahelSceneryIfLobby();
    }

    private void SetupSahelAtmosphere()
    {
        // Ciel bleu-doré sahélien et brume chaude de désert
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(0.92f, 0.78f, 0.56f);
        RenderSettings.fogStartDistance = 45f;
        RenderSettings.fogEndDistance = 260f;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.55f, 0.75f, 0.98f);
        RenderSettings.ambientEquatorColor = new Color(0.92f, 0.76f, 0.52f);
        RenderSettings.ambientGroundColor = new Color(0.58f, 0.42f, 0.24f);

        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.45f, 0.70f, 0.96f);
        }

        // Soleil chaud du Sahel avec ombres
        Light sun = FindFirstObjectByType<Light>();
        if (sun != null)
        {
            sun.color = new Color(1f, 0.91f, 0.74f);
            sun.intensity = 1.45f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(42f, -35f, 0f);
        }
    }

    public static Material CreateProceduralMaterial(Color baseColor, Color noiseColor, float smoothness = 0.2f)
    {
        Texture2D tex = new Texture2D(64, 64);
        for (int y = 0; y < 64; y++)
        {
            for (int x = 0; x < 64; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.18f, y * 0.18f);
                tex.SetPixel(x, y, Color.Lerp(baseColor, noiseColor, n));
            }
        }
        tex.Apply();

        Shader sh = Shader.Find("Standard");
        if (sh == null) sh = Shader.Find("Legacy Shaders/Diffuse");
        Material mat = new Material(sh);
        mat.mainTexture = tex;
        mat.color = Color.white;
        if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
        return mat;
    }

    public void StyleAllCharacters()
    {
        Material skinMat = CreateProceduralMaterial(new Color(0.32f, 0.20f, 0.13f), new Color(0.26f, 0.16f, 0.10f), 0.25f);
        Material uniformMat = CreateProceduralMaterial(new Color(0.68f, 0.56f, 0.36f), new Color(0.42f, 0.36f, 0.24f), 0.15f);
        Material vestMat = CreateProceduralMaterial(new Color(0.18f, 0.20f, 0.17f), new Color(0.12f, 0.14f, 0.12f), 0.3f);

        foreach (SkinnedMeshRenderer smr in FindObjectsByType<SkinnedMeshRenderer>(FindObjectsSortMode.None))
        {
            Material[] mats = smr.materials;
            for (int i = 0; i < mats.Length; i++)
            {
                string mName = mats[i] != null ? mats[i].name.ToLower() : "";
                if (mName.Contains("body") || mName.Contains("skin") || mName.Contains("head") || i == 0)
                    mats[i] = skinMat;
                else if (i == 1)
                    mats[i] = uniformMat;
                else
                    mats[i] = vestMat;
            }
            smr.materials = mats;
        }
    }

    private void BuildSahelSceneryIfLobby()
    {
        GameObject lobbyGround = GameObject.Find("Lobby_SahelGround");
        if (lobbyGround == null) return;

        Material sandMat = CreateProceduralMaterial(new Color(0.86f, 0.68f, 0.40f), new Color(0.76f, 0.56f, 0.30f), 0.1f);
        Material bancoMat = CreateProceduralMaterial(new Color(0.72f, 0.47f, 0.28f), new Color(0.58f, 0.36f, 0.20f), 0.08f);
        Material metalDark = CreateProceduralMaterial(new Color(0.22f, 0.24f, 0.20f), new Color(0.15f, 0.16f, 0.14f), 0.45f);
        Material palmTrunkMat = CreateProceduralMaterial(new Color(0.38f, 0.26f, 0.15f), new Color(0.28f, 0.18f, 0.10f), 0.1f);
        Material palmLeafMat = CreateProceduralMaterial(new Color(0.18f, 0.45f, 0.16f), new Color(0.28f, 0.58f, 0.22f), 0.2f);

        lobbyGround.GetComponent<Renderer>().material = sandMat;

        GameObject podium = GameObject.Find("Podium_3D");
        if (podium != null)
        {
            podium.GetComponent<Renderer>().material = metalDark;
            // Anneau doré lumineux autour du podium
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.name = "Podium_GoldRing";
            ring.transform.position = new Vector3(0f, 0.08f, 0f);
            ring.transform.localScale = new Vector3(2.9f, 0.08f, 2.9f);
            ring.GetComponent<Renderer>().material = CreateProceduralMaterial(new Color(0.95f, 0.72f, 0.18f), new Color(0.8f, 0.55f, 0.1f), 0.6f);
        }

        // Campement Sahélien 3D en arrière-plan du Lobby
        CreateBancoHouse(new Vector3(-7.5f, 0f, 11f), new Vector3(5.5f, 3.4f, 4.5f), bancoMat);
        CreateBancoHouse(new Vector3(8.5f, 0f, 13f), new Vector3(6.5f, 4.0f, 5.0f), bancoMat);
        CreateBancoHouse(new Vector3(0f, 0f, 22f), new Vector3(9.0f, 4.5f, 5.5f), bancoMat);

        // Dunes lointaines
        CreateDune(new Vector3(-18f, -1.5f, 32f), new Vector3(28f, 7f, 18f), sandMat);
        CreateDune(new Vector3(16f, -1.5f, 35f), new Vector3(32f, 8.5f, 20f), sandMat);

        // Palmiers du Sahel
        CreatePalmTree(new Vector3(-4.2f, 0f, 7.5f), palmTrunkMat, palmLeafMat);
        CreatePalmTree(new Vector3(5.2f, 0f, 8.5f), palmTrunkMat, palmLeafMat);
        CreatePalmTree(new Vector3(11.5f, 0f, 10f), palmTrunkMat, palmLeafMat);

        // Véhicule 4x4 militaire stationné derrière le podium
        CreateMilitary4x4(new Vector3(4.5f, 0f, 4.8f), -35f, metalDark, sandMat);
    }

    private void CreateBancoHouse(Vector3 pos, Vector3 size, Material mat)
    {
        GameObject house = GameObject.CreatePrimitive(PrimitiveType.Cube);
        house.name = "Habitat_Banco";
        house.transform.position = pos + new Vector3(0f, size.y * 0.5f, 0f);
        house.transform.localScale = size;
        house.GetComponent<Renderer>().material = mat;
    }

    private void CreateDune(Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject dune = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        dune.name = "Dune_Sahel";
        dune.transform.position = pos;
        dune.transform.localScale = scale;
        dune.GetComponent<Renderer>().material = mat;
    }

    private void CreatePalmTree(Vector3 pos, Material trunkMat, Material leafMat)
    {
        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "Palmier_Tronc";
        trunk.transform.position = pos + new Vector3(0f, 2.4f, 0f);
        trunk.transform.localScale = new Vector3(0.32f, 2.4f, 0.32f);
        trunk.GetComponent<Renderer>().material = trunkMat;

        for (int i = 0; i < 5; i++)
        {
            GameObject leaf = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leaf.name = "Palme";
            leaf.transform.position = pos + new Vector3(0f, 4.7f, 0f);
            leaf.transform.rotation = Quaternion.Euler(22f, i * 72f, 0f);
            leaf.transform.localScale = new Vector3(0.55f, 0.08f, 2.4f);
            leaf.GetComponent<Renderer>().material = leafMat;
        }
    }

    private void CreateMilitary4x4(Vector3 pos, float yaw, Material bodyMat, Material sandMat)
    {
        GameObject root = new GameObject("Lobby_4x4_Sahel");
        root.transform.position = pos;
        root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        GameObject chassis = GameObject.CreatePrimitive(PrimitiveType.Cube);
        chassis.transform.SetParent(root.transform, false);
        chassis.transform.localPosition = new Vector3(0f, 0.75f, 0f);
        chassis.transform.localScale = new Vector3(2.0f, 0.75f, 4.1f);
        chassis.GetComponent<Renderer>().material = sandMat;

        GameObject cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cabin.transform.SetParent(root.transform, false);
        cabin.transform.localPosition = new Vector3(0f, 1.45f, 0.1f);
        cabin.transform.localScale = new Vector3(1.85f, 0.7f, 2.2f);
        cabin.GetComponent<Renderer>().material = bodyMat;
    }
}
