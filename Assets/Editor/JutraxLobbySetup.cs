        menuSo.FindProperty("playerNameText").objectReferenceValue = playerTxt;
        menuSo.FindProperty("statsSummaryText").objectReferenceValue = statsTxt;
        menuSo.FindProperty("accountStatusText").objectReferenceValue = accTxt;
        menuSo.FindProperty("warningText").objectReferenceValue = warnTxt;
        menuSo.ApplyModifiedProperties();

        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Lobby_Main.unity");
        AssetDatabase.SaveAssets();
        Debug.Log("JUTRAX : Lobby 3D complet généré !");
    }

    private static Text CreateLabel(Transform parent, string name, string text, Vector2 anchor, Vector2 pos, Vector2 size, int fontSize)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = anchor; rt.anchorMax = anchor;
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        Text t = obj.AddComponent<Text>();
        t.text = text; t.fontSize = fontSize; t.fontStyle = FontStyle.Bold;
        t.alignment = TextAnchor.MiddleCenter; t.color = Color.white;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return t;
    }

    private static Button CreateButton(Transform parent, string name, string label, Vector2 anchor, Vector2 pos, Vector2 size, Color bg)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = anchor; rt.anchorMax = anchor;
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        Image img = obj.AddComponent<Image>(); img.color = bg;
        Button btn = obj.AddComponent<Button>();
        CreateLabel(obj.transform, "Text", label, new Vector2(0.5f, 0.5f), Vector2.zero, size, 22);
        return btn;
    }
}
#endif
