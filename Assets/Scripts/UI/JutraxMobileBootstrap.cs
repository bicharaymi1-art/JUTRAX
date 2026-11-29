using UnityEngine;
using UnityEngine.UI;

public class JutraxMobileBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ForceLandscapeOrientation()
    {
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        Screen.autorotateToLandscapeLeft = true;
        Screen.autorotateToLandscapeRight = true;
        Screen.autorotateToPortrait = false;
        Screen.autorotateToPortraitUpsideDown = false;
        Application.targetFrameRate = 60;
    }

    private void Start()
    {
        EnsureEventSystem();
        if (FindFirstObjectByType<JutraxVisualEnhancer>() == null) gameObject.AddComponent<JutraxVisualEnhancer>();
        BuildTouchControlsIfMissing();
    }

    private void EnsureEventSystem()
    {
        var es = FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>();
        if (es == null)
        {
            var go = new GameObject("EventSystem");
            es = go.AddComponent<UnityEngine.EventSystems.EventSystem>();
        }
        var newMod = System.Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
        if (newMod != null)
        {
            var oldMod = es.GetComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            if (oldMod != null) Destroy(oldMod);
            if (es.GetComponent(newMod) == null) es.gameObject.AddComponent(newMod);
        }
    }

    private void BuildTouchControlsIfMissing()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        PlayerController player = FindFirstObjectByType<PlayerController>();
        CameraController cam = FindFirstObjectByType<CameraController>();
        if (canvas == null || player == null) return;

        Transform root = canvas.transform.Find("MobileTouchControls");
        if (root == null)
        {
            GameObject go = new GameObject("MobileTouchControls");
            go.transform.SetParent(canvas.transform, false);
            root = go.transform;
        }

        if (root.childCount > 0) return;

        // Joystick Gauche (Déplacement)
        MobileJoystick moveJoy = CreateJoystick(root, "MoveJoystick", new Vector2(180f, 180f), new Vector2(0f, 0f), new Color(1f, 1f, 1f, 0.25f), false);
        // Joystick Droit (Caméra)
        MobileLookJoystick lookJoy = CreateLookJoystick(root, "LookJoystick", new Vector2(-220f, 200f), new Vector2(1f, 0f), new Color(1f, 1f, 1f, 0.2f));

        // Boutons d'action tactiles à droite
        WeaponController weapon = player.GetComponentInChildren<WeaponController>();
        CreateActionButton(root, "Btn_BackLobby", "LOBBY", new Vector2(-110f, 650f), new Vector2(120f, 65f), new Color(0.15f, 0.15f, 0.15f, 0.75f), () => UnityEngine.SceneManagement.SceneManager.LoadScene("Lobby"));
        CreateActionButton(root, "Btn_Fire", "TIRER", new Vector2(-130f, 340f), new Vector2(140f, 140f), new Color(0.9f, 0.2f, 0.2f, 0.75f), () => { if (weapon != null) weapon.TryShoot(); });
        CreateActionButton(root, "Btn_Jump", "SAUT", new Vector2(-110f, 140f), new Vector2(105f, 105f), new Color(0.2f, 0.6f, 0.9f, 0.65f), () => player.RequestJump());
        CreateActionButton(root, "Btn_Crouch", "BAISSER", new Vector2(-240f, 120f), new Vector2(100f, 100f), new Color(0.3f, 0.3f, 0.3f, 0.65f), () => player.ToggleCrouch());
        CreateActionButton(root, "Btn_Reload", "RECH.", new Vector2(-270f, 250f), new Vector2(100f, 100f), new Color(0.9f, 0.6f, 0.1f, 0.65f), () => { if (weapon != null) weapon.Reload(); });

        ScopeController scope = player.GetComponent<ScopeController>();
        if (scope != null)
            CreateActionButton(root, "Btn_Aim", "VISER", new Vector2(-130f, 500f), new Vector2(105f, 105f), new Color(0.2f, 0.8f, 0.4f, 0.65f), () => scope.ToggleAim());

        PeekController peek = player.GetComponent<PeekController>();
        if (peek != null)
        {
            CreateActionButton(root, "Btn_PeekL", "<", new Vector2(110f, 340f), new Vector2(85f, 85f), new Color(0.2f, 0.2f, 0.2f, 0.6f), () => peek.TogglePeekLeft());
            CreateActionButton(root, "Btn_PeekR", ">", new Vector2(215f, 340f), new Vector2(85f, 85f), new Color(0.2f, 0.2f, 0.2f, 0.6f), () => peek.TogglePeekRight());
        }

        // Lier les joysticks au joueur et à la caméra
        var joyFields = typeof(MobileJoystick).GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        foreach (var f in joyFields)
        {
            if (f.Name == "playerController") f.SetValue(moveJoy, player);
        }
        var lookFields = typeof(MobileLookJoystick).GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        foreach (var f in lookFields)
        {
            if (f.Name == "cameraController") f.SetValue(lookJoy, cam);
        }
    }

    private MobileJoystick CreateJoystick(Transform parent, string name, Vector2 pos, Vector2 anchor, Color col, bool isLook)
    {
        GameObject bg = new GameObject(name);
        bg.transform.SetParent(parent, false);
        RectTransform rt = bg.AddComponent<RectTransform>();
        rt.anchorMin = anchor; rt.anchorMax = anchor; rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(220f, 220f);
        Image img = bg.AddComponent<Image>(); img.color = col;

        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(bg.transform, false);
        RectTransform hrt = handle.AddComponent<RectTransform>();
        hrt.sizeDelta = new Vector2(90f, 90f);
        Image himg = handle.AddComponent<Image>(); himg.color = new Color(1f, 1f, 1f, 0.6f);

        MobileJoystick joy = bg.AddComponent<MobileJoystick>();
        var fields = typeof(MobileJoystick).GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        foreach (var f in fields)
        {
            if (f.Name == "joystickArea") f.SetValue(joy, rt);
            if (f.Name == "joystickHandle") f.SetValue(joy, hrt);
        }
        return joy;
    }

    private MobileLookJoystick CreateLookJoystick(Transform parent, string name, Vector2 pos, Vector2 anchor, Color col)
    {
        GameObject bg = new GameObject(name);
        bg.transform.SetParent(parent, false);
        RectTransform rt = bg.AddComponent<RectTransform>();
        rt.anchorMin = anchor; rt.anchorMax = anchor; rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(240f, 240f);
        Image img = bg.AddComponent<Image>(); img.color = col;

        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(bg.transform, false);
        RectTransform hrt = handle.AddComponent<RectTransform>();
        hrt.sizeDelta = new Vector2(90f, 90f);
        Image himg = handle.AddComponent<Image>(); himg.color = new Color(1f, 1f, 1f, 0.5f);

        MobileLookJoystick joy = bg.AddComponent<MobileLookJoystick>();
        var fields = typeof(MobileLookJoystick).GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        foreach (var f in fields)
        {
            if (f.Name == "lookArea") f.SetValue(joy, rt);
            if (f.Name == "lookHandle") f.SetValue(joy, hrt);
        }
        return joy;
    }

    private void CreateActionButton(Transform parent, string name, string label, Vector2 pos, Vector2 size, Color col, UnityEngine.Events.UnityAction action)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);
        RectTransform rt = btnObj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(1f, 0f); rt.anchorMax = new Vector2(1f, 0f); rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos; rt.sizeDelta = size;

        Image img = btnObj.AddComponent<Image>(); img.color = col;
        Button btn = btnObj.AddComponent<Button>();
        btn.onClick.AddListener(action);

        GameObject txtObj = new GameObject("Label");
        txtObj.transform.SetParent(btnObj.transform, false);
        RectTransform trt = txtObj.AddComponent<RectTransform>();
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one; trt.sizeDelta = Vector2.zero;
        Text txt = txtObj.AddComponent<Text>();
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = 22; txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white; txt.text = label;
    }
}
