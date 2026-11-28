#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class JutraxMobileUISetup : EditorWindow
{
    [MenuItem("JUTRAX/5. Generer Interface Tactile Mobile (HUD Complet)")]
    public static void BuildMobileHUD()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        GameObject canvasObj = GameObject.Find("JUTRAX_MobileHUD");
        if (canvasObj != null)
            DestroyImmediate(canvasObj);

        canvasObj = new GameObject("JUTRAX_MobileHUD");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // 1. Joystick Déplacement (Bas Gauche)
        GameObject moveJoyBg = CreateUIPanel(canvasObj.transform, "MoveJoystick_BG", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(220f, 220f), new Vector2(240f, 240f), new Color(1f, 1f, 1f, 0.2f));
        GameObject moveJoyHandle = CreateUIPanel(moveJoyBg.transform, "Handle", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(90f, 90f), new Color(1f, 1f, 1f, 0.7f));
        MobileJoystick moveJoy = moveJoyBg.AddComponent<MobileJoystick>();
        SetPrivateField(moveJoy, "background", moveJoyBg.GetComponent<RectTransform>());
        SetPrivateField(moveJoy, "handle", moveJoyHandle.GetComponent<RectTransform>());

        // 2. Zone Tactile Caméra (Moitié Droite de l'écran)
        GameObject lookZone = CreateUIPanel(canvasObj.transform, "LookTouchZone", new Vector2(0.5f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, 0f));
        lookZone.AddComponent<MobileLookJoystick>();

        // 3. Boutons d'action (Bas Droite)
        CreateActionButton(canvasObj.transform, "Btn_Fire", "TIR", new Vector2(1f, 0f), new Vector2(-220f, 220f), new Vector2(160f, 160f), new Color(0.9f, 0.2f, 0.2f, 0.8f));
        CreateActionButton(canvasObj.transform, "Btn_Jump", "SAUT", new Vector2(1f, 0f), new Vector2(-410f, 160f), new Vector2(110f, 110f), new Color(0.2f, 0.6f, 0.9f, 0.75f));
        CreateActionButton(canvasObj.transform, "Btn_Crouch", "ACCROUPI", new Vector2(1f, 0f), new Vector2(-410f, 300f), new Vector2(110f, 110f), new Color(0.3f, 0.3f, 0.3f, 0.75f));
        CreateActionButton(canvasObj.transform, "Btn_Grenade", "GRENADE", new Vector2(1f, 0f), new Vector2(-220f, 410f), new Vector2(110f, 110f), new Color(0.9f, 0.5f, 0.1f, 0.8f));
        CreateActionButton(canvasObj.transform, "Btn_Medkit", "SOIN", new Vector2(0f, 0f), new Vector2(420f, 150f), new Vector2(110f, 110f), new Color(0.2f, 0.8f, 0.3f, 0.8f));
        CreateActionButton(canvasObj.transform, "Btn_Camera", "FPS/TPS", new Vector2(1f, 1f), new Vector2(-130f, -90f), new Vector2(140f, 70f), new Color(0.15f, 0.15f, 0.15f, 0.75f));

        // 4. Viseur central (Crosshair)
        CreateUIPanel(canvasObj.transform, "Crosshair", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(14f, 14f), new Color(1f, 1f, 1f, 0.85f));

        Debug.Log("JUTRAX : Interface tactile mobile (Joysticks + Boutons + Crosshair) générée !");
    }

    private static GameObject CreateUIPanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta, Color color)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = sizeDelta;
        Image img = obj.AddComponent<Image>();
        img.color = color;
        return obj;
    }

    private static GameObject CreateActionButton(Transform parent, string name, string label, Vector2 anchor, Vector2 pos, Vector2 size, Color color)
    {
        GameObject btnObj = CreateUIPanel(parent, name, anchor, anchor, pos, size, color);
        btnObj.AddComponent<Button>();

        GameObject txtObj = new GameObject("Label");
        txtObj.transform.SetParent(btnObj.transform, false);
        RectTransform rt = txtObj.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;

        Text txt = txtObj.AddComponent<Text>();
        txt.text = label;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.fontSize = 22;
        txt.fontStyle = FontStyle.Bold;
        txt.color = Color.white;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        return btnObj;
    }

    private static void SetPrivateField(object target, string fieldName, object value)
    {
        SerializedObject so = new SerializedObject((Object)target);
        SerializedProperty prop = so.FindProperty(fieldName);
        if (prop != null)
        {
            prop.objectReferenceValue = (Object)value;
            so.ApplyModifiedProperties();
        }
    }
}
#endif
