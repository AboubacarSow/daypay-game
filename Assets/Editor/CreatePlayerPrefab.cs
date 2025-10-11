using UnityEngine;
using UnityEditor;

// Editor utility to create a Player prefab with necessary components for testing.
public static class CreatePlayerPrefab
{
    [MenuItem("Tools/DayPay/Create Player Prefab")]
    public static void CreatePrefab()
    {
        // Create temporary Player GameObject
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player_PrefabTemp";
        player.transform.position = Vector3.zero;

        // Remove CapsuleCollider (we'll use CharacterController)
        var capCol = player.GetComponent<CapsuleCollider>();
        if (capCol != null) Object.DestroyImmediate(capCol);

        // Add CharacterController
        if (player.GetComponent<CharacterController>() == null)
        {
            var cc = player.AddComponent<CharacterController>();
            cc.height = 2f;
            cc.center = new Vector3(0f, 1f, 0f);
        }

        // Add required scripts if missing
        if (player.GetComponent<TPSController>() == null)
            player.AddComponent<TPSController>();
        if (player.GetComponent<PlayerInputHandler>() == null)
            player.AddComponent<PlayerInputHandler>();
        if (player.GetComponent<PlayerShooting>() == null)
            player.AddComponent<PlayerShooting>();
        if (player.GetComponent<WeaponHolder>() == null)
            player.AddComponent<WeaponHolder>();
        if (player.GetComponent<QuickPlayerSetup>() == null)
            player.AddComponent<QuickPlayerSetup>();

        // Create Prefabs folder if needed
        string prefabsPath = "Assets/Prefabs";
        if (!System.IO.Directory.Exists(prefabsPath))
        {
            System.IO.Directory.CreateDirectory(prefabsPath);
            AssetDatabase.Refresh();
        }

        // Save as prefab
        string prefabPath = "Assets/Prefabs/Player.prefab";
        var prefab = PrefabUtility.SaveAsPrefabAsset(player, prefabPath);

        // Clean up temporary object
        Object.DestroyImmediate(player);

        if (prefab != null)
        {
            EditorUtility.DisplayDialog("Player Prefab Created", "Player prefab saved at: " + prefabPath, "OK");
            Selection.activeObject = prefab;
        }
        else
        {
            EditorUtility.DisplayDialog("Error", "Prefab creation failed. Check Console for errors.", "OK");
        }

        AssetDatabase.Refresh();
    }
}
