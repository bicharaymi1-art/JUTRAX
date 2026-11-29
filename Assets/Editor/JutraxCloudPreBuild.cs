#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[InitializeOnLoad]
public class JutraxCloudPreBuild : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    static JutraxCloudPreBuild()
    {
        if (Application.isBatchMode)
        {
            EnsureScenesExist();
        }
    }

    public void OnPreprocessBuild(BuildReport report)
    {
        EnsureScenesExist();
    }

    public static void EnsureScenesExist()
    {
        string sceneDir = "Assets/Scenes";
        string lobbyPath = sceneDir + "/Lobby.unity";
        string arenaPath = sceneDir + "/SAHEL_Main.unity";

        if (!Directory.Exists(sceneDir))
            Directory.CreateDirectory(sceneDir);

        // 1. Générer la scène d'arène SAHEL_Main.unity
        JutraxSceneBuilder.BuildSahelArena();
        JutraxAutoSetup.BuildEverything();
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), arenaPath);

        // 2. Générer la scène de démarrage Lobby.unity avec Podium 3D
        BuildLobbyScene(lobbyPath);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(lobbyPath, true),
            new EditorBuildSettingsScene(arenaPath, true)
        };
        Debug.Log("[JUTRAX Cloud] Scenes Lobby.unity (0) et SAHEL_Main.unity (1) configurees !");
    }

    private static void BuildLobbyScene(string lobbyPath)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Sol désertique du Lobby
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Lobby_SahelGround";
        ground.transform.localScale = new Vector3(15f, 1f, 15f);
        Renderer gr = ground.GetComponent<Renderer>();
        if (gr != null) gr.sharedMaterial.color = new Color(0.84f, 0.70f, 0.46f);

        // Podium circulaire 3D
        GameObject podiumBase = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        podiumBase.name = "Podium_3D";
        podiumBase.transform.position = new Vector3(0f, 0.15f, 0f);
        podiumBase.transform.localScale = new Vector3(2.6f, 0.15f, 2.6f);
        Renderer pr = podiumBase.GetComponent<Renderer>();
        if (pr != null) pr.sharedMaterial.color = new Color(0.22f, 0.20f, 0.18f);

        GameObject spawnPoint = new GameObject("PodiumSpawnPoint");
        spawnPoint.transform.position = new Vector3(0f, 0.3f, 0f);

        // Caméra cadrée sur le personnage du podium
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = new Vector3(0f, 1.55f, -3.4f);
            cam.transform.LookAt(new Vector3(0f, 1.15f, 0f));
        }

        // Managers du Lobby
        GameObject managers = new GameObject("LobbyManagers");
        CharacterSelector selector = managers.AddComponent<CharacterSelector>();
        managers.AddComponent<MissionRewardManager>();
        managers.AddComponent<FuturisticSeasonManager>();
        managers.AddComponent<JutraxMatchmakingLobby>();
        managers.AddComponent<PlayerProfileManager>();
        managers.AddComponent<JutraxFriendsManager>();

        // Charger les 4 modèles Mixamo pour le sélecteur
        string[] fbxPaths = new[]
        {
            "Assets/Models/Characters/Ch08_nonPBR.fbx",
            "Assets/Models/Characters/Ch09_nonPBR.fbx",
            "Assets/Models/Characters/Ch22_nonPBR.fbx",
            "Assets/Models/Characters/Ch33_nonPBR.fbx"
        };
        List<GameObject> roster = new List<GameObject>();
        foreach (string p in fbxPaths)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(p);
            if (prefab != null) roster.Add(prefab);
        }
        SerializedObject selSo = new SerializedObject(selector);
        SerializedProperty prefabsProp = selSo.FindProperty("characterPrefabs");
        if (prefabsProp != null && roster.Count > 0)
        {
            prefabsProp.arraySize = roster.Count;
            for (int i = 0; i < roster.Count; i++)
                prefabsProp.GetArrayElementAtIndex(i).objectReferenceValue = roster[i];
            selSo.ApplyModifiedProperties();
        }

        // EventSystem
        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<StandaloneInputModule>();

        // Interface UI du Lobby
        GameObject canvasObj = new GameObject("Lobby_Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        JutraxLobbyUI lobbyUI = canvasObj.AddComponent<JutraxLobbyUI>();
        LobbyCharacterPodium podiumCtrl = managers.AddComponent<LobbyCharacterPodium>();

        // Titre & Portefeuille
        // Titre & Portefeuille
        CreateText(canvasObj.transform, "Title", "JUTRAX", new Vector2(40, -20), new Vector2(0, 1), TextAnchor.UpperLeft, 48, new Color(1f, 0.82f, 0.2f));
        Text profHeader = CreateText(canvasObj.transform, "ProfileHeader", "Soldat_Sahel [JTX-00000000]\nFaction : Garde_du_Borkou | NIV. 1", new Vector2(40, -85), new Vector2(0, 1), TextAnchor.UpperLeft, 20, new Color(1f, 0.95f, 0.75f));
        Text profStats = CreateText(canvasObj.transform, "ProfileStats", "Matchs : 0 | Victoires : 0 | Eliminations : 0", new Vector2(40, -145), new Vector2(0, 1), TextAnchor.UpperLeft, 18, new Color(0.8f, 0.9f, 1f));
        Text walletTxt = CreateText(canvasObj.transform, "Wallet", "NIVEAU 1  |  PIECES : 200", new Vector2(-40, -30), new Vector2(1, 1), TextAnchor.UpperRight, 28, Color.white);
        Text seasonTxt = CreateText(canvasObj.transform, "SeasonBanner", "SAISON 1 : L'EVEIL DU SAHEL", new Vector2(0, -35), new Vector2(0.5f, 1), TextAnchor.UpperCenter, 24, new Color(0.5f, 0.9f, 1f));

        // Infos Personnage au centre bas
        Text charNameTxt = CreateText(canvasObj.transform, "CharName", "Moussa (Gratuit)", new Vector2(0, 190), new Vector2(0.5f, 0), TextAnchor.MiddleCenter, 36, Color.white);
        Text lockTxt = CreateText(canvasObj.transform, "LockStatus", "DISPONIBLE", new Vector2(0, 145), new Vector2(0.5f, 0), TextAnchor.MiddleCenter, 24, new Color(0.4f, 1f, 0.5f));

        // Boutons Précédent / Suivant / Débloquer
        CreateButton(canvasObj.transform, "Btn_Prev", "<", new Vector2(-280, 190), new Vector2(0.5f, 0), new Vector2(90, 90), new Color(0.15f, 0.15f, 0.15f, 0.8f), lobbyUI.OnPrevCharacter);
        CreateButton(canvasObj.transform, "Btn_Next", ">", new Vector2(280, 190), new Vector2(0.5f, 0), new Vector2(90, 90), new Color(0.15f, 0.15f, 0.15f, 0.8f), lobbyUI.OnNextCharacter);
        GameObject unlockBtn = CreateButton(canvasObj.transform, "Btn_Unlock", "DEBLOQUER (500)", new Vector2(0, 80), new Vector2(0.5f, 0), new Vector2(300, 65), new Color(0.9f, 0.55f, 0.1f, 0.95f), lobbyUI.OnUnlockCharacter);

        // Panneau Missions à gauche
        CreateText(canvasObj.transform, "MissionsTitle", "MISSIONS DU JOUR :\n• Eliminer 3 ennemis (+250)\n• Survivre 1 match (+150)\n• Victoire Royale (+500)", new Vector2(40, -210), new Vector2(0, 1), TextAnchor.UpperLeft, 22, new Color(0.95f, 0.95f, 0.95f));
        Text roomTxt = CreateText(canvasObj.transform, "RoomCode", "", new Vector2(40, 150), new Vector2(0, 0), TextAnchor.LowerLeft, 24, new Color(1f, 0.9f, 0.4f));
        CreateButton(canvasObj.transform, "Btn_Room", "SALON PRIVE", new Vector2(180, 80), new Vector2(0, 0), new Vector2(280, 70), new Color(0.2f, 0.45f, 0.8f, 0.9f), lobbyUI.OnCreatePrivateRoom);

        // Bouton JOUER & Lancement Rapide à droite
        Text statusTxt = CreateText(canvasObj.transform, "MatchStatus", "Pret pour le largage sur SAHEL", new Vector2(-40, 230), new Vector2(1, 0), TextAnchor.LowerRight, 22, Color.white);
        GameObject playBtn = CreateButton(canvasObj.transform, "Btn_Play", "JOUER (MATCHMAKING)", new Vector2(-210, 145), new Vector2(1, 0), new Vector2(340, 85), new Color(0.95f, 0.65f, 0.05f, 1f), lobbyUI.OnClickPlay);
        CreateButton(canvasObj.transform, "Btn_Instant", "ENTRAINEMENT DIRECT", new Vector2(-210, 55), new Vector2(1, 0), new Vector2(340, 65), new Color(0.2f, 0.7f, 0.35f, 0.95f), lobbyUI.OnQuickLaunchArena);

        // Lier les références UI
        lobbyUI.profileHeaderText = profHeader;
        lobbyUI.profileStatsText = profStats;
        lobbyUI.characterNameText = charNameTxt;
        lobbyUI.lockStatusText = lockTxt;
        lobbyUI.unlockButtonObj = unlockBtn;
        lobbyUI.walletText = walletTxt;
        lobbyUI.seasonBannerText = seasonTxt;
        lobbyUI.matchmakingStatusText = statusTxt;
        lobbyUI.playButtonText = playBtn.GetComponentInChildren<Text>();
        lobbyUI.roomCodeText = roomTxt;

        RuntimeAnimatorController animCtrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/JutraxCharacterAnimator.controller");
        SerializedObject podSo = new SerializedObject(podiumCtrl);
        podSo.FindProperty("spawnPoint").objectReferenceValue = spawnPoint.transform;
        if (animCtrl != null) podSo.FindProperty("idleAnimator").objectReferenceValue = animCtrl;
        podSo.FindProperty("characterNameText").objectReferenceValue = charNameTxt;
        podSo.FindProperty("lockStatusText").objectReferenceValue = lockTxt;
        podSo.FindProperty("unlockButtonObj").objectReferenceValue = unlockBtn;
        podSo.ApplyModifiedProperties();

        EditorSceneManager.SaveScene(scene, lobbyPath);
    }

    private static Text CreateText(Transform parent, string name, string content, Vector2 pos, Vector2 anchor, TextAnchor align, int size, Color col)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchor; rt.anchorMax = anchor; rt.pivot = anchor;
        rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(600, 160);
        Text t = go.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = size; t.alignment = align; t.color = col; t.text = content;
        return t;
    }

    private static GameObject CreateButton(Transform parent, string name, string label, Vector2 pos, Vector2 anchor, Vector2 size, Color col, UnityEngine.Events.UnityAction onClick)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchor; rt.anchorMax = anchor; rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        Image img = go.AddComponent<Image>(); img.color = col;
        Button btn = go.AddComponent<Button>();
        btn.onClick.AddListener(onClick);

        GameObject txtObj = new GameObject("Text");
        txtObj.transform.SetParent(go.transform, false);
        RectTransform trt = txtObj.AddComponent<RectTransform>();
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one; trt.sizeDelta = Vector2.zero;
        Text t = txtObj.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = 24; t.alignment = TextAnchor.MiddleCenter; t.color = Color.white; t.text = label;
        return go;
    }
}
#endif
