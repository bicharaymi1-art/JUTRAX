#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public class JutraxAutoSetup : EditorWindow
{
    [MenuItem("JUTRAX/0. TOUT ASSEMBLER (Scene Complete + Animator Mixamo)")]
    public static void BuildEverything()
    {
        SetupMixamoRigAndAnimator();
        SetupManagers();
        SetupPlayerAndCamera();
        SpawnTrainingBots();
        Debug.Log("JUTRAX : Assemblage complet terminé ! Appuie sur PLAY pour tester.");
    }

    [MenuItem("JUTRAX/1. Configurer Rig et Animator Mixamo")]
    public static void SetupMixamoRigAndAnimator()
    {
        string charPath = "Assets/Models/Characters/Ch08_nonPBR.fbx";
        string idlePath = "Assets/Models/Characters/Ch08_nonPBR@Rifle Idle.fbx";
        string runPath = "Assets/Models/Characters/Ch08_nonPBR@Rifle Run.fbx";
        string diePath = "Assets/Models/Characters/Ch08_nonPBR@Rifle Run To Dying.fbx";

        ConfigureFbxHumanoid(charPath, false);
        ConfigureFbxHumanoid(idlePath, true);
        ConfigureFbxHumanoid(runPath, true);
        ConfigureFbxHumanoid(diePath, false);

        if (!AssetDatabase.IsValidFolder("Assets/Animations"))
            AssetDatabase.CreateFolder("Assets", "Animations");

        string controllerPath = "Assets/Animations/JutraxCharacterAnimator.controller";
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);

        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
        controller.AddParameter("IsCrouching", AnimatorControllerParameterType.Bool);
        controller.AddParameter("IsProne", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Jump", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Die", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("IsDead", AnimatorControllerParameterType.Bool);

        AnimatorStateMachine rootSm = controller.layers[0].stateMachine;

        AnimationClip idleClip = LoadFirstClip(idlePath);
        AnimationClip runClip = LoadFirstClip(runPath);
        AnimationClip dieClip = LoadFirstClip(diePath);

        AnimatorState idleState = rootSm.AddState("Rifle_Idle");
        idleState.motion = idleClip;
        rootSm.defaultState = idleState;

        AnimatorState runState = rootSm.AddState("Rifle_Run");
        runState.motion = runClip;

        AnimatorState dieState = rootSm.AddState("Dying");
        dieState.motion = dieClip;

        AnimatorStateTransition toRun = idleState.AddTransition(runState);
        toRun.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        toRun.hasExitTime = false;
        toRun.duration = 0.15f;

        AnimatorStateTransition toIdle = runState.AddTransition(idleState);
        toIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        toIdle.hasExitTime = false;
        toIdle.duration = 0.15f;

        AnimatorStateTransition anyToDie = rootSm.AddAnyStateTransition(dieState);
        anyToDie.AddCondition(AnimatorConditionMode.If, 0f, "Die");
        anyToDie.hasExitTime = false;
        anyToDie.duration = 0.1f;

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("JUTRAX : Rig Humanoid et Animator Mixamo créés avec succès !");
    }

    private static void ConfigureFbxHumanoid(string assetPath, bool loopTime)
    {
        ModelImporter importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
        if (importer == null)
            return;

        importer.animationType = ModelImporterAnimationType.Human;
        ModelImporterClipAnimation[] clips = importer.defaultClipAnimations;
        for (int i = 0; i < clips.Length; i++)
            clips[i].loopTime = loopTime;

        importer.clipAnimations = clips;
        importer.SaveAndReimport();
    }

    private static AnimationClip LoadFirstClip(string assetPath)
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(assetPath);
        foreach (Object obj in assets)
        {
            if (obj is AnimationClip clip && !clip.name.StartsWith("__preview__"))
                return clip;
        }
        return null;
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

        GameObject player = GameObject.Find("Player");
        if (player == null)
        {
            player = new GameObject("Player");
            player.tag = "Player";
            player.transform.position = new Vector3(0f, 1.5f, 0f);
        }

        if (player.GetComponent<CharacterController>() == null)
        {
            CharacterController cc = player.AddComponent<CharacterController>();
            cc.height = 2f;
            cc.radius = 0.4f;
            cc.center = new Vector3(0f, 1f, 0f);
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

        GameObject charPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Characters/Ch08_nonPBR.fbx");
        RuntimeAnimatorController animCtrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/JutraxCharacterAnimator.controller");

        if (charPrefab != null && player.transform.Find("Ch08_nonPBR") == null)
        {
            GameObject visual = (GameObject)PrefabUtility.InstantiatePrefab(charPrefab);
            visual.name = "Ch08_nonPBR";
            visual.transform.SetParent(player.transform);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;

            Animator anim = visual.GetComponent<Animator>();
            if (anim != null && animCtrl != null)
                anim.runtimeAnimatorController = animCtrl;
        }

        Camera mainCam = Camera.main;
        if (mainCam != null && mainCam.GetComponent<CameraController>() == null)
        {
            CameraController camCtrl = mainCam.gameObject.AddComponent<CameraController>();
            SerializedObject so = new SerializedObject(camCtrl);
            so.FindProperty("player").objectReferenceValue = player.transform;
            so.FindProperty("cameraTransform").objectReferenceValue = mainCam.transform;
            so.ApplyModifiedProperties();
        }
    }

    [MenuItem("JUTRAX/3. Creer Gestionnaires de Partie (Match + SafeZone)")]
    public static void SetupManagers()
    {
        if (FindFirstObjectByType<MatchManager>() == null)
            new GameObject("MatchManager").AddComponent<MatchManager>();

        if (FindFirstObjectByType<JutraxSoundEffects>() == null)
            new GameObject("JutraxSoundEffects").AddComponent<JutraxSoundEffects>();

        if (FindFirstObjectByType<AudioManager>() == null)
            new GameObject("AudioManager").AddComponent<AudioManager>();

        if (FindFirstObjectByType<SafeZoneController>() == null)
            new GameObject("SafeZoneController").AddComponent<SafeZoneController>();
    }

    [MenuItem("JUTRAX/4. Generer 10 Bots Realistes")]
    public static void SpawnTrainingBots()
    {
        GameObject parent = GameObject.Find("JUTRAX_Bots") ?? new GameObject("JUTRAX_Bots");
        GameObject charPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Characters/Ch08_nonPBR.fbx");
        RuntimeAnimatorController animCtrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/JutraxCharacterAnimator.controller");

        for (int i = 1; i <= 10; i++)
        {
            Vector2 circle = Random.insideUnitCircle * 60f;
            GameObject bot = new GameObject("Bot_Sahel_" + i.ToString("00"));
            bot.transform.SetParent(parent.transform);
            bot.transform.position = new Vector3(circle.x, 1.5f, circle.y);

            CharacterController cc = bot.AddComponent<CharacterController>();
            cc.height = 2f;
            cc.radius = 0.4f;
            cc.center = new Vector3(0f, 1f, 0f);

            bot.AddComponent<HealthController>();
            bot.AddComponent<KillTracker>();
            bot.AddComponent<BotController>();
            bot.AddComponent<MatchParticipant>();

            if (charPrefab != null)
            {
                GameObject visual = (GameObject)PrefabUtility.InstantiatePrefab(charPrefab);
                visual.name = "Model";
                visual.transform.SetParent(bot.transform);
                visual.transform.localPosition = Vector3.zero;
                Animator anim = visual.GetComponent<Animator>();
                if (anim != null && animCtrl != null)
                    anim.runtimeAnimatorController = animCtrl;
            }
        }
    }
}
#endif
