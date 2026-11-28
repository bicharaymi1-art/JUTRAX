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

        // 1. Sol désertique SAHEL (200x200m)
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Sol_Sahel";
        ground.transform.localScale = new Vector3(20f, 1f, 20f);
        Renderer groundRenderer = ground.GetComponent<Renderer>();
        if (groundRenderer != null)
            groundRenderer.sharedMaterial.color = new Color(0.82f, 0.68f, 0.45f); // Couleur sable

        // Quelques abris/murs pour tester la caméra TPS anti-collision
        for (int i = 0; i < 12; i++)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "Abri_Sahel_" + (i + 1);
            float angle = i * Mathf.PI * 2f / 12f;
            wall.transform.position = new Vector3(Mathf.Cos(angle) * 25f, 1.5f, Mathf.Sin(angle) * 25f);
            wall.transform.localScale = new Vector3(4f, 3f, 1f);
            wall.transform.LookAt(Vector3.zero);
        }

        // 2. GameSystems (MatchManager, SafeZone, Profils Graphiques)
        GameObject systems = new GameObject("GameSystems");
        systems.AddComponent<MatchManager>();
        systems.AddComponent<SafeZoneController>();
        systems.AddComponent<SafeZoneVisual>();
        systems.AddComponent<GraphicsQualityManager>();

        // 3. Joueur principal
        GameObject player = new GameObject("Player_JUTRAX");
        player.transform.position = new Vector3(0f, 1f, -10f);
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 2f;
        cc.center = Vector3.up;

        player.AddComponent<PlayerController>();
        player.AddComponent<HealthController>();
        player.AddComponent<MatchParticipant>();
        InventoryController inventory = player.AddComponent<InventoryController>();
        player.AddComponent<PickupInteractor>();

        // Corps visuel du joueur
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "PlayerBody";
        body.transform.SetParent(player.transform);
        body.transform.localPosition = Vector3.up;
        Object.DestroyImmediate(body.GetComponent<Collider>());

        // Arme par défaut
        GameObject weaponObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        weaponObj.name = "Fusil_Assaut_SAHEL";
        weaponObj.transform.SetParent(player.transform);
        weaponObj.transform.localPosition = new Vector3(0.3f, 1.4f, 0.6f);
        weaponObj.transform.localScale = new Vector3(0.1f, 0.15f, 0.7f);
        Object.DestroyImmediate(weaponObj.GetComponent<Collider>());
        WeaponController weapon = weaponObj.AddComponent<WeaponController>();

        // Caméra FPS/TPS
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

        // 4. Bots IA d'entraînement (4 adversaires)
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

        // 5. Interface HUD & EventSystem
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

        canvasObj.AddComponent<HUDController>();
        canvasObj.AddComponent<FPSDisplay>();

        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("JUTRAX : Scène SAHEL générée avec succès !");
    }
}
#endif
