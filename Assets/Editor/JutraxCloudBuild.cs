#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class JutraxCloudBuild
{
    public static void PrepareAndBuildScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        JutraxAutoSetup.BuildEverything();
        JutraxMobileUISetup.BuildMobileHUD();

        string scenePath = "Assets/Scenes/SAHEL_Main.unity";
        EditorSceneManager.SaveScene(scene, scenePath);

        EditorBuildSettings.scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene(scenePath, true)
        };
        AssetDatabase.SaveAssets();
        Debug.Log("JUTRAX Cloud Build : Scène SAHEL_Main sauvegardée et prête !");
    }
}
#endif
