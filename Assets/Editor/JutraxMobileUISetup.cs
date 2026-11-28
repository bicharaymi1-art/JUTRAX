#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class JutraxMobileUISetup : EditorWindow
{
    [MenuItem("JUTRAX/5. Generer Interface Tactile Mobile (HUD + Icones PNG)")]
    public static void BuildMobileHUD()
    {
        ConfigureSpriteImport("Assets/Sprites/UI/icon_crosshair.png");
        ConfigureSpriteImport("Assets/Sprites/UI/icon_fire.png");
        ConfigureSpriteImport("Assets/Sprites/UI/icon_medkit.png");
        ConfigureSpriteImport("Assets/Sprites/UI/icon_grenade.png");
        ConfigureSpriteImport("Assets/Sprites/UI/icon_jump.png");
        ConfigureSpriteImport("Assets/Sprites/UI/icon_crouch.png");
        ConfigureSpriteImport("Assets/Sprites/UI/icon_camera.png");
        ConfigureSpriteImport("Assets/Sprites/UI/icon_peek_left.png");
        ConfigureSpriteImport("Assets/Sprites/UI/icon_peek_right.png");
        ConfigureSpriteImport("Assets/Sprites/UI/icon_scope.png");
        ConfigureSpriteImport("Assets/Sprites/UI/icon_vehicle.png");

        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        GameObject canvasObj = GameObject.Find("JUTRAX_MobileHUD");
        if (canvasObj != null) DestroyImmediate(canvasObj);

        canvasObj = new GameObject("JUTRAX_MobileHUD");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject moveJoyBg = CreateUIPanel(canvasObj.transform, "MoveJoystick_BG", Vector2.zero, Vector2.zero, new Vector2(220f, 220f), new Vector2(240f, 240f), new Color(1f, 1f, 1f, 0.2f), null);
        GameObject moveJoyHandle = CreateUIPanel(moveJoyBg.transform, "Handle", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(90f, 90f), new Color(1f, 1f, 1f, 0.7f), null);
        MobileJoystick moveJoy = moveJoyBg.AddComponent<MobileJoystick>();
        SetPrivateField(moveJoy, "background", moveJoyBg.GetComponent<RectTransform>());
        SetPrivateField(moveJoy, "handle", moveJoyHandle.GetComponent<RectTransform>());

        GameObject lookZone = CreateUIPanel(canvasObj.transform, "LookTouchZone", new Vector2(0.5f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, 0f), null);
        lookZone.AddComponent<MobileLookJoystick>();

        CreateActionButton(canvasObj.transform, "Btn_Fire", "", new Vector2(1f, 0f), new Vector2(-220f, 220f), new Vector2(160f, 160f), new Color(0.9f, 0.2f, 0.2f, 0.85f), "Assets/Sprites/UI/icon_fire.png");
        CreateActionButton(canvasObj.transform, "Btn_Jump", "", new Vector2(1f, 0f), new Vector2(-410f, 160f), new Vector2(110f, 110f), new Color(0.2f, 0.6f, 0.9f, 0.8f), "Assets/Sprites/UI/icon_jump.png");
        CreateActionButton(canvasObj.transform, "Btn_Crouch", "", new Vector2(1f, 0f), new Vector2(-410f, 300f), new Vector2(110f, 110f), new Color(0.3f, 0.3f, 0.3f, 0.8f), "Assets/Sprites/UI/icon_crouch.png");
        CreateActionButton(canvasObj.transform, "Btn_Grenade", "", new Vector2(1f, 0f), new Vector2(-220f, 410f), new Vector2(110f, 110f), new Color(0.9f, 0.5f, 0.1f, 0.85f), "Assets/Sprites/UI/icon_grenade.png");
        CreateActionButton(canvasObj.transform, "Btn_Medkit", "", new Vector2(0f, 0f), new Vector2(420f, 150f), new Vector2(110f, 110f), new Color(0.2f, 0.8f, 0.3f, 0.85f), "Assets/Sprites/UI/icon_medkit.png");
        CreateActionButton(canvasObj.transform, "Btn_Scope", "", new Vector2(1f, 0f), new Vector2(-410f, 440f), new Vector2(115f, 115f), new Color(0.15f, 0.15f, 0.15f, 0.85f), "Assets/Sprites/UI/icon_scope.png");
        CreateActionButton(canvasObj.transform, "Btn_Vehicle", "", new Vector2(0f, 0f), new Vector2(560f, 150f), new Vector2(115f, 115f), new Color(0.85f, 0.55f, 0.15f, 0.85f), "Assets/Sprites/UI/icon_vehicle.png");
        CreateActionButton(canvasObj.transform, "Btn_PeekLeft", "", new Vector2(0f, 1f), new Vector2(120f, -240f), new Vector2(105f, 105f), new Color(0.2f, 0.2f, 0.2f, 0.75f), "Assets/Sprites/UI/icon_peek_left.png");
        CreateActionButton(canvasObj.transform, "Btn_PeekRight", "", new Vector2(0f, 1f), new Vector2(245f, -240f), new Vector2(105f, 105f), new Color(0.2f, 0.2f, 0.2f, 0.75f), "Assets/Sprites/UI/icon_peek_right.png");
        CreateActionButton(canvasObj.transform, "Btn_Camera", "FPS/TPS", new Vector2(1f, 1f), new Vector2(-130f, -90f), new Vector2(140f, 70f), new Color(0.15f, 0.15f, 0.15f, 0.8f), "Assets/Sprites/UI/icon_camera.png");

        CreateUIPanel(canvasObj.transform, "Crosshair", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(48f, 48f), Color.white, "Assets/Sprites/UI/icon_crosshair.png");

        Debug.Log("JUTRAX : HUD tactile mobile avec icônes PNG généré !");
    }

    private static void ConfigureSpriteImport(string path)
    {
        TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp != null && imp.textureType != TextureImporterType.Sprite)
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.SaveAndReimport();
        }
    }

    private static GameObject CreateUIPanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta, Color color, string spritePath)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
        rt.anchoredPosition = anchoredPos; rt.sizeDelta = sizeDelta;
        Image img = obj.AddComponent<Image>();
        img.color = color;
        if (!string.IsNullOrEmpty(spritePath))
        {
            Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            if (sp != null) img.sprite = sp;
        }
        return obj;
    }

    private static GameObject CreateActionButton(Transform parent, string name, string label, Vector2 anchor, Vector2 pos, Vector2 size, Color color, string spritePath)
    {
        GameObject btnObj = CreateUIPanel(parent, name, anchor, anchor, pos, size, color, spritePath);
        btnObj.AddComponent<Button>();

        if (!string.IsNullOrEmpty(label))
        {
            GameObject txtObj = new GameObject("Label");
            txtObj.transform.SetParent(btnObj.transform, false);
            RectTransform rt = txtObj.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.sizeDelta = Vector2.zero;
            Text txt = txtObj.AddComponent<Text>();
            txt.text = label; txt.alignment = TextAnchor.MiddleCenter;
            txt.fontSize = 18; txt.fontStyle = FontStyle.Bold; txt.color = Color.white;
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }
        return btnObj;
    }

    private static void SetPrivateField(object target, string fieldName, object value)
    {
        SerializedObject so = new SerializedObject((Object)target);
        SerializedProperty prop = so.FindProperty(fieldName);
        if (prop != null) { prop.objectReferenceValue = (Object)value; so.ApplyModifiedProperties(); }
    }
}
#endif
