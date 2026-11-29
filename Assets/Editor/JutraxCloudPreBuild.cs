#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public class JutraxCloudPreBuild : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    static JutraxCloudPreBuild()
    {
        if (Application.isBatchMode)
        {
            EnsureSceneExists();
        }
    }

    public void OnPreprocessBuild(BuildReport report)
    {
        EnsureSceneExists();
    }

    public static void EnsureSceneExists()
    {
        string sceneDir = "Assets/Scenes";
        string scenePath = sceneDir + "/SAHEL.unity";

        if (!Directory.Exists(sceneDir))
            Directory.CreateDirectory(sceneDir);

        if (!File.Exists(scenePath))
        {
            Debug.Log("[JUTRAX Cloud] Generation automatique de l'arene SAHEL et du Roster...");
            JutraxSceneBuilder.BuildSahelArena();
            JutraxAutoSetup.BuildEverything();
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), scenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(scenePath, true)
        };
        Debug.Log("[JUTRAX Cloud] Scene SAHEL.unity configuree dans EditorBuildSettings !");
    }
}
#endif
