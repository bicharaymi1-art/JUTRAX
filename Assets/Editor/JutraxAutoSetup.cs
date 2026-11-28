#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class JutraxAutoSetup : EditorWindow
{
    [MenuItem("JUTRAX/1. Assembler Joueur Complet et Camera")]
    public static void SetupPlayerAndCamera()
    {
        GameObject player = GameObject.Find("Player");
        if (player == null)
        {
            player = new GameObject("Player");
            player.tag = "Player";
            player.transform.position = new Vector3(0f, 2f, 0f);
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

        Camera mainCam = Camera.main;
        if (mainCam != null && mainCam.GetComponent<CameraController>() == null)
        {
            CameraController camCtrl = mainCam.gameObject.AddComponent<CameraController>();
            SerializedObject so = new SerializedObject(camCtrl);
            so.FindProperty("player").objectReferenceValue = player.transform;
            so.FindProperty("cameraTransform").objectReferenceValue = mainCam.transform;
            so.ApplyModifiedProperties();
        }

        Debug.Log("JUTRAX : Joueur complet (Tir, Soins, Parachute, Grenades, Kills) et Caméra assemblés !");
    }

    [MenuItem("JUTRAX/2. Creer Gestionnaires de Partie (Match + SafeZone)")]
    public static void SetupManagers()
    {
        if (FindFirstObjectByType<MatchManager>() == null)
        {
            GameObject mm = new GameObject("MatchManager");
            mm.AddComponent<MatchManager>();
        }

        if (FindFirstObjectByType<SafeZoneController>() == null)
        {
            GameObject sz = new GameObject("SafeZoneController");
            sz.AddComponent<SafeZoneController>();
        }

        Debug.Log("JUTRAX : MatchManager et SafeZoneController créés !");
    }

    [MenuItem("JUTRAX/3. Generer 10 Bots d'Entrainement")]
    public static void SpawnTrainingBots()
    {
        GameObject parent = GameObject.Find("JUTRAX_Bots");
        if (parent == null)
            parent = new GameObject("JUTRAX_Bots");

        for (int i = 1; i <= 10; i++)
        {
            Vector2 circle = Random.insideUnitCircle * 60f;
            GameObject bot = new GameObject("Bot_Sahel_" + i.ToString("00"));
            bot.transform.SetParent(parent.transform);
            bot.transform.position = new Vector3(circle.x, 2f, circle.y);

            CharacterController cc = bot.AddComponent<CharacterController>();
            cc.height = 2f;
            cc.radius = 0.4f;
            cc.center = new Vector3(0f, 1f, 0f);

            bot.AddComponent<HealthController>();
            bot.AddComponent<KillTracker>();
            bot.AddComponent<BotController>();
            bot.AddComponent<MatchParticipant>();
        }

        Debug.Log("JUTRAX : 10 Bots d'entraînement générés sur la carte !");
    }
}
#endif
