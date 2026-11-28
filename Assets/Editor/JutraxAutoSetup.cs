#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class JutraxAutoSetup : EditorWindow
{
    [MenuItem("JUTRAX/1. Assembler Joueur et Camera")]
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

        if (player.GetComponent<PlayerController>() == null)
            player.AddComponent<PlayerController>();

        if (player.GetComponent<HealthController>() == null)
            player.AddComponent<HealthController>();

        if (player.GetComponent<InventoryController>() == null)
            player.AddComponent<InventoryController>();

        if (player.GetComponent<PickupInteractor>() == null)
            player.AddComponent<PickupInteractor>();

        if (player.GetComponent<MatchParticipant>() == null)
            player.AddComponent<MatchParticipant>();

        Camera mainCam = Camera.main;
        if (mainCam != null && mainCam.GetComponent<CameraController>() == null)
        {
            CameraController camCtrl = mainCam.gameObject.AddComponent<CameraController>();
            SerializedObject so = new SerializedObject(camCtrl);
            so.FindProperty("player").objectReferenceValue = player.transform;
            so.FindProperty("cameraTransform").objectReferenceValue = mainCam.transform;
            so.ApplyModifiedProperties();
        }

        Debug.Log("JUTRAX : Joueur et Caméra assemblés automatiquement !");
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
}
#endif
