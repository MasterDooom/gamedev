using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;

public static class CourseworkSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/CourseworkScene.unity";

    [MenuItem("Coursework/Build Submission Scene")]
    public static void Build()
    {
        EnsureFolders();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Material blue = MakeMaterial("Blue", new Color(0.08f, 0.44f, 0.9f));
        Material pink = MakeMaterial("Pink", new Color(1f, 0.16f, 0.55f));
        Material gold = MakeMaterial("Gold", new Color(1f, 0.65f, 0.06f));
        Material mint = MakeMaterial("Mint", new Color(0.08f, 0.9f, 0.65f));
        Material dark = MakeMaterial("Arena", new Color(0.08f, 0.11f, 0.2f));

        var world = new GameObject("STAGE 1 - MINI SCENE");
        var cube = Primitive("Moving Cube", PrimitiveType.Cube, new Vector3(-6, 0.7f, -2.5f), new Vector3(1.3f, 1.3f, 1.3f), blue, world.transform);
        cube.AddComponent<AutoMover>();
        var sphere = Primitive("Spinning Sphere (SPACE changes colour)", PrimitiveType.Sphere, new Vector3(-5, 1f, 2.8f), Vector3.one * 1.6f, pink, world.transform);
        sphere.AddComponent<SpinnerColorChanger>();
        var sprite = Primitive("Sprite - Yellow Disc", PrimitiveType.Cylinder, new Vector3(4.8f, 0.15f, -3f), new Vector3(1.5f, .1f, 1.5f), gold, world.transform);
        sprite.transform.Rotate(90, 0, 0);
        world.AddComponent<HelloWorldCounter>();

        var arena = new GameObject("STAGE 2 - INTERACTIVE ARENA");
        Primitive("Arena Floor", PrimitiveType.Cube, Vector3.zero, new Vector3(20f, .2f, 12f), dark, arena.transform);
        for (int i = 0; i < 4; i++)
        {
            bool side = i < 2;
            float sign = i % 2 == 0 ? -1 : 1;
            Primitive("Boundary", PrimitiveType.Cube, side ? new Vector3(sign * 9.5f, .6f, 0) : new Vector3(0, .6f, sign * 5.5f), side ? new Vector3(.3f, 1f, 11f) : new Vector3(19f, 1f, .3f), dark, arena.transform);
        }

        var player = Primitive("Player - WASD / Arrow Keys", PrimitiveType.Capsule, new Vector3(0, 0.8f, 0), Vector3.one, mint, arena.transform);
        player.tag = "Player";
        player.AddComponent<Rigidbody>();
        player.AddComponent<PlayerController>();

        var block = Primitive("Physics Block - Push Me", PrimitiveType.Cube, new Vector3(3, .7f, 0), new Vector3(1.4f, 1.4f, 1.4f), blue, arena.transform);
        block.AddComponent<Rigidbody>();

        var trigger = Primitive("Trigger Zone", PrimitiveType.Cube, new Vector3(-6, .06f, 3.5f), new Vector3(2.2f, .12f, 2.2f), gold, arena.transform);
        trigger.GetComponent<Collider>().isTrigger = true;
        trigger.AddComponent<TriggerZone>();

        var prefab = BuildCollectiblePrefab(gold);
        var spawner = new GameObject("Collectible Spawner (every 2 seconds)");
        spawner.transform.SetParent(arena.transform);
        var cs = spawner.AddComponent<CollectibleSpawner>();
        var serialized = new SerializedObject(cs);
        serialized.FindProperty("collectiblePrefab").objectReferenceValue = prefab;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        var cameraGo = new GameObject("Main Camera");
        var camera = cameraGo.AddComponent<Camera>();
        cameraGo.tag = "MainCamera";
        cameraGo.transform.position = new Vector3(0, 14f, -15f);
        cameraGo.transform.rotation = Quaternion.Euler(42f, 0f, 0f);
        camera.orthographic = true;
        camera.orthographicSize = 8f;
        camera.backgroundColor = new Color(0.04f, 0.06f, 0.14f);
        camera.clearFlags = CameraClearFlags.SolidColor;

        var light = new GameObject("Directional Light");
        var lightComponent = light.AddComponent<Light>();
        lightComponent.type = LightType.Directional;
        lightComponent.intensity = 1.3f;
        light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        CreateHud();
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("Coursework scene generated successfully.");
    }

    private static void CreateHud()
    {
        var canvasGo = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var textGo = new GameObject("Instructions", typeof(RectTransform), typeof(Text));
        textGo.transform.SetParent(canvasGo.transform, false);
        var rect = textGo.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 1); rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 1); rect.anchoredPosition = new Vector2(24, -24); rect.sizeDelta = new Vector2(500, 110);
        var text = textGo.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 22; text.color = Color.white; text.alignment = TextAnchor.UpperLeft;
        textGo.AddComponent<ScoreTracker>();
    }

    private static GameObject BuildCollectiblePrefab(Material material)
    {
        var coin = Primitive("Collectible Coin", PrimitiveType.Cylinder, new Vector3(0, -20, 0), new Vector3(.7f, .18f, .7f), material, null);
        coin.transform.Rotate(0, 0, 90);
        coin.GetComponent<Collider>().isTrigger = true;
        coin.AddComponent<Collectible>();
        var prefab = PrefabUtility.SaveAsPrefabAsset(coin, "Assets/Prefabs/CollectibleCoin.prefab");
        Object.DestroyImmediate(coin);
        return prefab;
    }

    private static GameObject Primitive(string name, PrimitiveType type, Vector3 position, Vector3 scale, Material material, Transform parent)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name; go.transform.position = position; go.transform.localScale = scale; go.transform.SetParent(parent, true);
        go.GetComponent<Renderer>().sharedMaterial = material;
        return go;
    }

    private static Material MakeMaterial(string name, Color colour)
    {
        string path = $"Assets/Materials/{name}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null) { material = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(material, path); }
        material.color = colour;
        return material;
    }

    private static void EnsureFolders()
    {
        foreach (var folder in new[] { "Assets/Scenes", "Assets/Prefabs", "Assets/Materials" })
            if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets", folder.Substring("Assets/".Length));
    }

    [InitializeOnLoadMethod]
    private static void CreateSceneOnFirstOpen()
    {
        // A fresh clone has no generated Unity assets yet. Create the complete
        // playable scene as soon as the project is first opened in Unity.
        if (!File.Exists(ScenePath)) EditorApplication.delayCall += Build;
    }
}

