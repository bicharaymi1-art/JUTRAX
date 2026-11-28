#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public static class JutraxSceneBuilder
{
    [MenuItem("JUTRAX/1. Construire Arène SAHEL complète")]
    public static void BuildSahelArena()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Sol_Sahel";
        ground.transform.localScale = new Vector3(20f, 1f, 20f);
        Renderer groundRenderer = ground.GetComponent<Renderer>();
        if (groundRenderer != null)
            groundRenderer.sharedMaterial.color = new Color(0.82f, 0.68f, 0.45f);

        for (int i = 0; i < 12; i++)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "Abri_Sahel_" + (i + 1);
            float angle = i * Mathf.PI * 2f / 12f;
            wall.transform.position = new Vector3(Mathf.Cos(angle) * 25f, 1.5f, Mathf.Sin(angle) * 25f);
            wall.transform.localScale = new Vector3(4f, 3f, 1f);
            wall.transform.LookAt(Vector3.zero);
        }

        GameObject systems = new GameObject("GameSystems");
        systems.AddComponent<MatchManager>();
        SafeZoneController safeZone = systems.AddComponent<SafeZoneController>();
        systems.AddComponent<SafeZoneVisual>();
        systems.AddComponent<GraphicsQualityManager>();
        systems.AddComponent<PlayerProfileManager>();
        systems.AddComponent<AudioManager>();

        GameObject player = new GameObject("Player_JUTRAX");
        player.transform.position = new Vector3(0f, 1f, -10f);
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 2f;
        cc.center = Vector3.up;

        PlayerController playerCtrl = player.AddComponent<PlayerController>();
        HealthController playerHealth = player.AddComponent<HealthController>();
        player.AddComponent<MatchParticipant>();
        InventoryController inventory = player.AddComponent<InventoryController>();
        PickupInteractor pickup = player.AddComponent<PickupInteractor>();

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "PlayerBody";
        body.transform.SetParent(player.transform);
        body.transform.localPosition = Vector3.up;
        Object.DestroyImmediate(body.GetComponent<Collider>());

        GameObject weaponObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        weaponObj.name = "Fusil_Assaut_SAHEL";
        weaponObj.transform.SetParent(player.transform);
        weaponObj.transform.localPosition = new Vector3(0.3f, 1.4f, 0.6f);
        weaponObj.transform.localScale = new Vector3(0.1f, 0.15f, 0.7f);
        Object.DestroyImmediate(weaponObj.GetComponent<Collider>());
        WeaponController weapon = weaponObj.AddComponent<WeaponController>();

        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            CameraController camCtrl = mainCam.gameObject.AddComponent<CameraController>();
            SerializedObject camSo = new SerializedObject(camCtrl);
            camSo.FindProperty("player").objectReferenceValue = player.transform;
            camSo.FindProperty("cameraTransform").objectReferenceValue = mainCam.transform;
            camSo.ApplyModifiedProperties();

            SerializedObject weapSo = new SerializedObject(weapon);
            weapSo.FindProperty("aimCamera").objectReferenceValue = mainCam;
            weapSo.ApplyModifiedProperties();
        }

        GameObject vehicle = GameObject.CreatePrimitive(PrimitiveType.Cube);
        vehicle.name = "Vehicule_4x4_Sahel";
        vehicle.transform.position = new Vector3(8f, 1f, -5f);
        vehicle.transform.localScale = new Vector3(2.2f, 1.4f, 4.2f);
        Rigidbody vehRb = vehicle.AddComponent<Rigidbody>();
        vehRb.mass = 1400f;
        vehicle.AddComponent<VehicleController>();

        for (int i = 0; i < 4; i++)
        {
            GameObject bot = new GameObject("Bot_Sahel_0" + (i + 1));
            float angle = i * Mathf.PI * 0.5f;
            bot.transform.position = new Vector3(Mathf.Cos(angle) * 35f, 1f, Mathf.Sin(angle) * 35f);

            CharacterController botCc = bot.AddComponent<CharacterController>();
            botCc.height = 2f;
            botCc.center = Vector3.up;

            bot.AddComponent<HealthController>();
            bot.AddComponent<MatchParticipant>();
            bot.AddComponent<BotController>();

            GameObject botMesh = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            botMesh.name = "BotVisual";
            botMesh.transform.SetParent(bot.transform);
            botMesh.transform.localPosition = Vector3.up;
            Object.DestroyImmediate(botMesh.GetComponent<Collider>());
        }

        if (Object.FindObjectOfType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        GameObject canvasObj = new GameObject("HUD_Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        HUDController hud = canvasObj.AddComponent<HUDController>();
        FPSDisplay fpsDisplay = canvasObj.AddComponent<FPSDisplay>();
        MinimapController minimap = canvasObj.AddComponent<MinimapController>();

        Text aliveText = CreateHudText(canvasObj.transform, "AliveCountText", new Vector2(20, -20), new Vector2(0, 1), TextAnchor.UpperLeft, "SURVIVANTS : 5");
        Text stateText = CreateHudText(canvasObj.transform, "MatchStateText", new Vector2(0, -20), new Vector2(0.5f, 1), TextAnchor.UpperCenter, "EN ATTENTE");
        Text countdownText = CreateHudText(canvasObj.transform, "CountdownText", new Vector2(0, -60), new Vector2(0.5f, 1), TextAnchor.UpperCenter, "");
        Text resultText = CreateHudText(canvasObj.transform, "MatchResultText", new Vector2(0, 0), new Vector2(0.5f, 0.5f), TextAnchor.MiddleCenter, "");
        Text healthText = CreateHudText(canvasObj.transform, "HealthText", new Vector2(20, 20), new Vector2(0, 0), TextAnchor.LowerLeft, "100 / 100");
        Text ammoText = CreateHudText(canvasObj.transform, "AmmoText", new Vector2(-20, 20), new Vector2(1, 0), TextAnchor.LowerRight, "30 / 120");
        Text fpsText = CreateHudText(canvasObj.transform, "FPSText", new Vector2(-20, -20), new Vector2(1, 1), TextAnchor.UpperRight, "60 FPS");
        Text zoneText = CreateHudText(canvasObj.transform, "ZoneDistanceText", new Vector2(-20, -60), new Vector2(1, 1), TextAnchor.UpperRight, "DANS LA ZONE");

        SerializedObject hudSo = new SerializedObject(hud);
        hudSo.FindProperty("healthController").objectReferenceValue = playerHealth;
        hudSo.FindProperty("inventoryController").objectReferenceValue = inventory;
        hudSo.FindProperty("playerController").objectReferenceValue = playerCtrl;
        hudSo.FindProperty("pickupInteractor").objectReferenceValue = pickup;
        hudSo.FindProperty("aliveCountText").objectReferenceValue = aliveText;
        hudSo.FindProperty("matchStateText").objectReferenceValue = stateText;
        hudSo.FindProperty("countdownText").objectReferenceValue = countdownText;
        hudSo.FindProperty("matchResultText").objectReferenceValue = resultText;
        hudSo.FindProperty("healthText").objectReferenceValue = healthText;
        hudSo.FindProperty("ammoText").objectReferenceValue = ammoText;
        hudSo.ApplyModifiedProperties();

        SerializedObject fpsSo = new SerializedObject(fpsDisplay);
        fpsSo.FindProperty("statsText").objectReferenceValue = fpsText;
        fpsSo.ApplyModifiedProperties();

        SerializedObject mapSo = new SerializedObject(minimap);
        mapSo.FindProperty("player").objectReferenceValue = player.transform;
        mapSo.FindProperty("safeZone").objectReferenceValue = safeZone;
        mapSo.FindProperty("zoneDistanceText").objectReferenceValue = zoneText;
        mapSo.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("JUTRAX : Arène SAHEL assemblée avec succès !");
    }

    private static Text CreateHudText(Transform parent, string name, Vector2 anchoredPos, Vector2 anchor, TextAnchor alignment, string defaultText)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = new Vector2(450, 50);

        Text txt = go.AddComponent<Text>();
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = 26;
        txt.alignment = alignment;
        txt.color = Color.white;
        txt.text = defaultText;
        return txt;
    }
}
#endif
