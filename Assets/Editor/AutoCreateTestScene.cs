using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

// Small editor helper to create a test TPS scene quickly.
public static class AutoCreateTestScene
{
    [MenuItem("Tools/DayPay/Create Test TPS Scene")]
    [MenuItem("Window/DayPay/Create Test TPS Scene")]
    public static void CreateTestScene()
    {
        // Create an empty scene
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "TestScene";

        // Ground (Plane)
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(3f, 1f, 3f);

        // Directional Light
        GameObject lightGO = new GameObject("Directional Light");
        var light = lightGO.AddComponent<Light>();
        light.type = LightType.Directional;
        light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        // Main Camera
        GameObject camGO = new GameObject("Main Camera");
        Camera cam = camGO.AddComponent<Camera>();
        camGO.tag = "MainCamera";
        camGO.transform.position = new Vector3(0f, 2f, -4f);
        camGO.transform.LookAt(Vector3.zero);

        // Player (Capsule)
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 1f, 0f);

        // Remove the primitive CapsuleCollider (we'll use CharacterController)
        var capCollider = player.GetComponent<CapsuleCollider>();
        if (capCollider != null) Object.DestroyImmediate(capCollider);

        // Add a CharacterController
        var cc = player.AddComponent<CharacterController>();
        cc.height = 2f;
        cc.center = new Vector3(0f, 1f, 0f);

        // Add QuickPlayerSetup so runtime will add other components
        if (player.GetComponent<QuickPlayerSetup>() == null)
            player.AddComponent<QuickPlayerSetup>();

        // --- Police NPC (test target) -------------------------------------------------
        GameObject police = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        police.name = "PoliceNPC";
        police.transform.position = new Vector3(0f, 1f, 6f);
        // Add PoliceAI component (stub or real implementation will handle health)
        if (police.GetComponent<PoliceAI>() == null)
            police.AddComponent<PoliceAI>();
        // Optional: make the police a different color for visibility
        var policeRenderer = police.GetComponent<Renderer>();
        if (policeRenderer != null)
        {
            policeRenderer.material = new Material(Shader.Find("Standard"));
            policeRenderer.material.color = Color.blue;
        }
        // Tag/layer can be set if needed
        police.tag = "Untagged";
        // ------------------------------------------------------------------------------

        // Select and focus
        Selection.activeGameObject = player;
        SceneView.lastActiveSceneView.FrameSelected();

        // Ensure Scenes folder exists and save
        string scenePath = "Assets/Scenes/TestScene.unity";
        if (!System.IO.Directory.Exists("Assets/Scenes"))
            System.IO.Directory.CreateDirectory("Assets/Scenes");

        EditorSceneManager.SaveScene(scene, scenePath);

        EditorUtility.DisplayDialog("Test Scene Created", "TestScene created at: " + scenePath + "\nSelect Player in Hierarchy and press Play to test.", "OK");
    }
}
