#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class JutraxLobbySetup : EditorWindow
{
    [MenuItem("JUTRAX/7. Construire Scene Lobby 3D (Complet : Podium + Premium + Compte)")]
    public static void BuildLobbyScene()
    {
        JutraxAutoSetup.SetupMixamoRigAndAnimator();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        if (Camera.main != null)
        {
            Camera.main.transform.position = new Vector3(0f, 1.4f, 3.2f);
            Camera.main.transform.rotation = Quaternion.Euler(8f, 180f, 0f);
        }

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Sol_Lobby_Sahel";
        ground.transform.localScale = new Vector3(10f, 1f, 10f);

        GameObject podiumBase = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        podiumBase.name = "Podium_Base";
        podiumBase.transform.position = new Vector3(0f, 0.05f, 0f);
        podiumBase.transform.localScale = new Vector3(1.6f, 0.05f, 1.6f);

        GameObject podiumRoot = new GameObject("LobbyCharacterPodium");
        podiumRoot.transform.position = new Vector3(0f, 0.1f, 0f);
        LobbyCharacterPodium podium = podiumRoot.AddComponent<LobbyCharacterPodium>();

        if (FindFirstObjectByType<PlayerProfileManager>() == null) new GameObject("PlayerProfileManager").AddComponent<PlayerProfileManager>();
        new GameObject("AccountLinkManager").AddComponent<AccountLinkManager>();
        new GameObject("JutraxFriendsManager").AddComponent<JutraxFriendsManager>();
        new GameObject("MissionRewardManager").AddComponent<MissionRewardManager>();
        new GameObject("FuturisticSeasonManager").AddComponent<FuturisticSeasonManager>();
        CharacterSelector selector = new GameObject("CharacterSelector").AddComponent<CharacterSelector>();

        List<GameObject> roster = new List<GameObject>();
        foreach (string raw in Directory.GetFiles("Assets/Models/Characters", "*.fbx"))
        {
            string p = raw.Replace("\\", "/");
            if (!p.Contains("@"))
            {
                GameObject g = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                if (g != null) roster.Add(g);
            }
        }

        SerializedObject selSo = new SerializedObject(selector);
        SerializedProperty prefProp = selSo.FindProperty("characterPrefabs");
        prefProp.arraySize = roster.Count;
        for (int i = 0; i < roster.Count; i++) prefProp.GetArrayElementAtIndex(i).objectReferenceValue = roster[i];
        selSo.ApplyModifiedProperties();

        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<StandaloneInputModule>();

        GameObject canvasObj = new GameObject("JUTRAX_LobbyCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        canvasObj.AddComponent<GraphicRaycaster>();

        MainMenuController menuCtrl = canvasObj.AddComponent<MainMenuController>();

        CreateLabel(canvasObj.transform, "Title", "JUTRAX — BATTLE ROYALE", new Vector2(0f, 1f), new Vector2(300f, -65f), new Vector2(540f, 70f), 34);
        Text playerTxt = CreateLabel(canvasObj.transform, "PlayerInfo", "COMMANDANT | NIV. 1", new Vector2(0f, 1f), new Vector2(300f, -125f), new Vector2(540f, 45f), 22);
        Text statsTxt = CreateLabel(canvasObj.transform, "StatsInfo", "PARTIES : 0 | VICTOIRES : 0 | KILLS : 0", new Vector2(0f, 1f), new Vector2(300f, -165f), new Vector2(540f, 40f), 18);

        Text accTxt = CreateLabel(canvasObj.transform, "AccountInfo", "Email : Non lie | Facebook : Non lie", new Vector2(1f, 1f), new Vector2(-330f, -65f), new Vector2(600f, 45f), 18);
        Button emailBtn = CreateButton(canvasObj.transform, "Btn_LinkEmail", "LIER EMAIL", new Vector2(1f, 1f), new Vector2(-460f, -125f), new Vector2(210f, 55f), new Color(0.2f, 0.5f, 0.8f, 0.9f));
        Button fbBtn = CreateButton(canvasObj.transform, "Btn_LinkFB", "LIER FACEBOOK", new Vector2(1f, 1f), new Vector2(-220f, -125f), new Vector2(230f, 55f), new Color(0.15f, 0.35f, 0.75f, 0.9f));

        Text charNameTxt = CreateLabel(canvasObj.transform, "CharName", "Moussa (Gratuit)", new Vector2(0.5f, 0f), new Vector2(0f, 175f), new Vector2(460f, 45f), 26);
        Text lockTxt = CreateLabel(canvasObj.transform, "LockStatus", "STATUT : DEBLOQUE", new Vector2(0.5f, 0f), new Vector2(0f, 130f), new Vector2(460f, 40f), 20);
        Text warnTxt = CreateLabel(canvasObj.transform, "WarningText", "", new Vector2(0.5f, 0f), new Vector2(0f, 230f), new Vector2(680f, 45f), 20);
        warnTxt.color = Color.red;

        Button prevBtn = CreateButton(canvasObj.transform, "Btn_Prev", "<", new Vector2(0.5f, 0f), new Vector2(-280f, 160f), new Vector2(80f, 70f), new Color(0.2f, 0.2f, 0.2f, 0.85f));
        Button nextBtn = CreateButton(canvasObj.transform, "Btn_Next", ">", new Vector2(0.5f, 0f), new Vector2(280f, 160f), new Vector2(80f, 70f), new Color(0.2f, 0.2f, 0.2f, 0.85f));
        Button unlockBtn = CreateButton(canvasObj.transform, "Btn_Unlock", "DEBLOQUER (500)", new Vector2(0.5f, 0f), new Vector2(0f, 65f), new Vector2(300f, 60f), new Color(0.85f, 0.65f, 0.1f, 0.95f));
        Button playBtn = CreateButton(canvasObj.transform, "Btn_Play", "JOUER", new Vector2(1f, 0f), new Vector2(-220f, 110f), new Vector2(320f, 95f), new Color(0.9f, 0.45f, 0.1f, 0.95f));

        UnityEditor.Events.UnityEventTools.AddPersistentListener(prevBtn.onClick, podium.PreviousCharacter);
        UnityEditor.Events.UnityEventTools.AddPersistentListener(nextBtn.onClick, podium.NextCharacter);
        UnityEditor.Events.UnityEventTools.AddPersistentListener(unlockBtn.onClick, podium.UnlockSelectedCharacter);
        UnityEditor.Events.UnityEventTools.AddPersistentListener(playBtn.onClick, menuCtrl.PlayMatch);
        UnityEditor.Events.UnityEventTools.AddPersistentListener(emailBtn.onClick, menuCtrl.QuickLinkDemoEmail);
        UnityEditor.Events.UnityEventTools.AddPersistentListener(fbBtn.onClick, menuCtrl.QuickLinkDemoFacebook);

        var animCtrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/JutraxCharacterAnimator.controller");
        SerializedObject podSo = new SerializedObject(podium);
        podSo.FindProperty("spawnPoint").objectReferenceValue = podiumRoot.transform;
        podSo.FindProperty("idleAnimator").objectReferenceValue = animCtrl;
        podSo.FindProperty("characterNameText").objectReferenceValue = charNameTxt;
        podSo.FindProperty("lockStatusText").objectReferenceValue = lockTxt;
        podSo.FindProperty("unlockButtonObj").objectReferenceValue = unlockBtn.gameObject;
        podSo.ApplyModifiedProperties();

        SerializedObject menuSo = new SerializedObject(menuCtrl);
        menuSo.FindProperty("playerNameText").objectReferenceValue = playerTxt;
        menuSo.FindProperty("statsSummaryText").objectReferenceValue = statsTxt;
        menuSo.FindProperty("accountStatusText").objectReferenceValue = accTxt;
        menuSo.FindProperty("warningText").objectReferenceValue = warnTxt;
        menuSo.ApplyModifiedProperties();

        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Lobby_Main.unity");
        AssetDatabase.SaveAssets();
        Debug.Log("JUTRAX : Lobby 3D complet généré !");
    }

    private static Text CreateLabel(Transform parent, string name, string text, Vector2 anchor, Vector2 pos, Vector2 size, int fontSize)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = anchor; rt.anchorMax = anchor; rt.anchoredPosition = pos; rt.sizeDelta = size;
        Text t = obj.AddComponent<Text>();
        t.text = text; t.fontSize = fontSize; t.fontStyle = FontStyle.Bold; t.alignment = TextAnchor.MiddleCenter; t.color = Color.white;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return t;
    }

    private static Button CreateButton(Transform parent, string name, string label, Vector2 anchor, Vector2 pos, Vector2 size, Color bg)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = anchor; rt.anchorMax = anchor; rt.anchoredPosition = pos; rt.sizeDelta = size;
        Image img = obj.AddComponent<Image>(); img.color = bg;
        Button btn = obj.AddComponent<Button>();
        CreateLabel(obj.transform, "Text", label, new Vector2(0.5f, 0.5f), Vector2.zero, size, 22);
        return btn;
    }
}
#endif
