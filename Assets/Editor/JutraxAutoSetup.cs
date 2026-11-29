#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public class JutraxAutoSetup : EditorWindow
{
    [MenuItem("JUTRAX/0. TOUT ASSEMBLER (Scene Complete + Roster)")]
    public static void BuildEverything()
    {
        SetupMixamoRigAndAnimator();
        SetupManagers();
        SetupPlayerAndCamera();
        SpawnTrainingBots();
        Debug.Log("JUTRAX : Assemblage complet terminé ! Appuie sur PLAY.");
    }

    [MenuItem("JUTRAX/1. Configurer Rig Humanoid et Animator Mixamo")]
    public static void SetupMixamoRigAndAnimator()
    {
        foreach (string rawPath in Directory.GetFiles("Assets/Models/Characters", "*.fbx"))
        {
            string path = rawPath.Replace("\\", "/");
            bool isLoop = path.Contains("@Rifle Idle") || path.Contains("@Rifle Run.fbx");
            ModelImporter imp = AssetImporter.GetAtPath(path) as ModelImporter;
            if (imp == null) continue;
            imp.animationType = ModelImporterAnimationType.Human;
            var clips = imp.defaultClipAnimations;
            for (int i = 0; i < clips.Length; i++) clips[i].loopTime = isLoop;
            imp.clipAnimations = clips;
            imp.SaveAndReimport();
        }

        if (!AssetDatabase.IsValidFolder("Assets/Animations"))
            AssetDatabase.CreateFolder("Assets", "Animations");

        AnimatorController ctrl = AnimatorController.CreateAnimatorControllerAtPath("Assets/Animations/JutraxCharacterAnimator.controller");
        ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
        ctrl.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
        ctrl.AddParameter("IsCrouching", AnimatorControllerParameterType.Bool);
        ctrl.AddParameter("IsProne", AnimatorControllerParameterType.Bool);
        ctrl.AddParameter("Jump", AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("Die", AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("IsDead", AnimatorControllerParameterType.Bool);

        AnimatorStateMachine sm = ctrl.layers[0].stateMachine;
        AnimatorState idle = sm.AddState("Rifle_Idle");
        idle.motion = LoadClip("Assets/Models/Characters/Ch08_nonPBR@Rifle Idle.fbx");
        sm.defaultState = idle;

        AnimatorState run = sm.AddState("Rifle_Run");
        run.motion = LoadClip("Assets/Models/Characters/Ch08_nonPBR@Rifle Run.fbx");

        AnimatorState die = sm.AddState("Dying");
        die.motion = LoadClip("Assets/Models/Characters/Ch08_nonPBR@Rifle Run To Dying.fbx");

        var toRun = idle.AddTransition(run);
        toRun.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        toRun.hasExitTime = false; toRun.duration = 0.15f;

        var toIdle = run.AddTransition(idle);
        toIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        toIdle.hasExitTime = false; toIdle.duration = 0.15f;

        var toDie = sm.AddAnyStateTransition(die);
        toDie.AddCondition(AnimatorConditionMode.If, 0f, "Die");
        toDie.hasExitTime = false; toDie.duration = 0.1f;

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static AnimationClip LoadClip(string path)
    {
        foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(path))
            if (o is AnimationClip c && !c.name.StartsWith("__preview__")) return c;
        return null;
    }

    private static List<GameObject> GetRoster()
    {
        List<GameObject> list = new List<GameObject>();
        foreach (string raw in Directory.GetFiles("Assets/Models/Characters", "*.fbx"))
        {
            string p = raw.Replace("\\", "/");
            if (!p.Contains("@"))
            {
                GameObject g = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                if (g != null) list.Add(g);
            }
        }
        return list;
    }

    [MenuItem("JUTRAX/2. Assembler Joueur Complet et Camera")]
    public static void SetupPlayerAndCamera()
    {
        if (GameObject.Find("Sol_Sahel_Test") == null && FindFirstObjectByType<Terrain>() == null)
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Sol_Sahel_Test";
            ground.transform.localScale = new Vector3(30f, 1f, 30f);
        }

        GameObject player = GameObject.Find("Player") ?? new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 1.5f, 0f);

        if (player.GetComponent<CharacterController>() == null)
        {
            var cc = player.AddComponent<CharacterController>();
            cc.height = 2f; cc.radius = 0.4f; cc.center = new Vector3(0f, 1f, 0f);
        }

        if (player.GetComponent<PlayerController>() == null) player.AddComponent<PlayerController>();
        if (player.GetComponent<HealthController>() == null) player.AddComponent<HealthController>();
        if (player.GetComponent<KillTracker>() == null) player.AddComponent<KillTracker>();
        if (player.GetComponent<ParachuteController>() == null) player.AddComponent<ParachuteController>();
        if (player.GetComponent<InventoryController>() == null) player.AddComponent<InventoryController>();
        if (player.GetComponent<MedkitInventory>() == null) player.AddComponent<MedkitInventory>();
        if (player.GetComponent<GrenadeController>() == null) player.AddComponent<GrenadeController>();
        if (player.GetComponent<PickupInteractor>() == null) player.AddComponent<PickupInteractor>();
        if (player.GetComponent<MatchParticipant>() == null) player.AddComponent<MatchParticipant>();
        if (player.GetComponent<MobileInputBridge>() == null) player.AddComponent<MobileInputBridge>();
        if (player.GetComponent<PeekController>() == null) player.AddComponent<PeekController>();
        if (player.GetComponent<ScopeController>() == null) player.AddComponent<ScopeController>();
        if (player.GetComponent<ArmorSystem>() == null) player.AddComponent<ArmorSystem>();
        if (player.GetComponent<SquadReviveController>() == null) player.AddComponent<SquadReviveController>();
        if (player.GetComponent<JutraxAntiCheat>() == null) player.AddComponent<JutraxAntiCheat>();

        var roster = GetRoster();
        var animCtrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/JutraxCharacterAnimator.controller");
        if (roster.Count > 0 && player.transform.Find("PlayerModel") == null)
        {
            GameObject vis = (GameObject)PrefabUtility.InstantiatePrefab(roster[0]);
            vis.name = "PlayerModel";
            vis.transform.SetParent(player.transform);
            vis.transform.localPosition = Vector3.zero;
            Animator a = vis.GetComponent<Animator>();
            if (a != null && animCtrl != null) a.runtimeAnimatorController = animCtrl;
        }

        Camera cam = Camera.main;
        if (cam != null && cam.GetComponent<CameraController>() == null)
        {
            var cc = cam.gameObject.AddComponent<CameraController>();
            SerializedObject so = new SerializedObject(cc);
            so.FindProperty("player").objectReferenceValue = player.transform;
            so.FindProperty("cameraTransform").objectReferenceValue = cam.transform;
            so.ApplyModifiedProperties();
        }
    }

    [MenuItem("JUTRAX/3. Creer Gestionnaires (Match + Audio + SafeZone)")]
    public static void SetupManagers()
    {
        if (FindFirstObjectByType<NetworkSyncBridge>() == null) new GameObject("NetworkSyncBridge").AddComponent<NetworkSyncBridge>();
        if (FindFirstObjectByType<JutraxMatchmakingLobby>() == null) new GameObject("JutraxMatchmakingLobby").AddComponent<JutraxMatchmakingLobby>();
        if (FindFirstObjectByType<MatchManager>() == null) new GameObject("MatchManager").AddComponent<MatchManager>();
        if (FindFirstObjectByType<AudioManager>() == null) new GameObject("AudioManager").AddComponent<AudioManager>();
        if (FindFirstObjectByType<SafeZoneController>() == null) new GameObject("SafeZoneController").AddComponent<SafeZoneController>();
        if (FindFirstObjectByType<CharacterSelector>() == null) new GameObject("CharacterSelector").AddComponent<CharacterSelector>();
    }

    [MenuItem("JUTRAX/4. Generer 15 Bots Varies")]
    public static void SpawnTrainingBots()
    {
        GameObject parent = GameObject.Find("JUTRAX_Bots") ?? new GameObject("JUTRAX_Bots");
        var roster = GetRoster();
        var animCtrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/JutraxCharacterAnimator.controller");

        for (int i = 1; i <= 15; i++)
        {
            Vector2 c = Random.insideUnitCircle * 75f;
            GameObject bot = new GameObject("Bot_Sahel_" + i.ToString("00"));
            bot.transform.SetParent(parent.transform);
            bot.transform.position = new Vector3(c.x, 1.5f, c.y);

            var cc = bot.AddComponent<CharacterController>();
            cc.height = 2f; cc.radius = 0.4f; cc.center = new Vector3(0f, 1f, 0f);

            bot.AddComponent<HealthController>();
            bot.AddComponent<KillTracker>();
            bot.AddComponent<BotController>();
            bot.AddComponent<MatchParticipant>();

            if (roster.Count > 0)
            {
                GameObject vis = (GameObject)PrefabUtility.InstantiatePrefab(roster[(i - 1) % roster.Count]);
                vis.name = "Model";
                vis.transform.SetParent(bot.transform);
                vis.transform.localPosition = Vector3.zero;
                Animator a = vis.GetComponent<Animator>();
                if (a != null && animCtrl != null) a.runtimeAnimatorController = animCtrl;
            }
        }
    }
}
#endif
