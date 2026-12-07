using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PlatformerLevelGenerator
{
    private static readonly string ScriptsFolder = "Assets/Scripts";
    private static readonly string ScenesFolder = "Assets/Scenes";
    private static readonly string SampleScenePath = ScenesFolder + "/SampleScene.unity";
    private static readonly string WoodTexturePath = "Assets/Textures/WoodPlanks.jpg";
    private static readonly string GameplayMusicPath = "Assets/Resources/GameplayMusic.mp3";

    [MenuItem("Tools/Generate Platformer Levels")]
    public static void Generate()
    {
        if (!AssetDatabase.IsValidFolder(ScriptsFolder))
        {
            AssetDatabase.CreateFolder("Assets", "Scripts");
        }

        if (!AssetDatabase.IsValidFolder("Assets/Editor"))
        {
            AssetDatabase.CreateFolder("Assets", "Editor");
        }

        Scene sampleScene = CreateLevel(SampleScenePath);
        EditorSceneManager.SaveScene(sampleScene);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(SampleScenePath, true)
        };

        EditorSceneManager.OpenScene(SampleScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Both editable platformer maps were added to SampleScene.");
    }

    private static Scene CreateLevel(string path)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "SampleScene";

        CreateLightingAndEnvironment();

        GameObject counter = new GameObject("Coin Counter");
        counter.AddComponent<CoinCounter>();
        counter.AddComponent<PlatformerLevelSetup>();
        AudioClip gameplayMusic = AssetDatabase.LoadAssetAtPath<AudioClip>(GameplayMusicPath);
        if (gameplayMusic != null)
        {
            AudioSource audioSource = counter.AddComponent<AudioSource>();
            audioSource.clip = gameplayMusic;
            audioSource.loop = true;
            audioSource.spatialBlend = 0.0f;
            audioSource.volume = 0.65f;
        }
        else
        {
            Debug.LogError("Gameplay music was not found at " + GameplayMusicPath);
        }

        Vector3 spawnPosition = new Vector3(-12.0f, 1.0f, 0.0f);

        GameObject player = CreatePlayer(spawnPosition);
        CreateCamera(player);
        BuildFirstLevel(player);
        BuildSecondLevel();

        EditorSceneManager.SaveScene(scene, path);
        return scene;
    }

    private static void CreateLightingAndEnvironment()
    {
        RenderSettings.ambientLight = new Color(0.65f, 0.70f, 0.75f);
        RenderSettings.fog = false;

        GameObject lightObject = new GameObject("Sun");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = new Color(1.0f, 0.95f, 0.85f);
        light.intensity = 1.1f;
        light.shadows = LightShadows.Soft;
        lightObject.transform.rotation = Quaternion.Euler(50.0f, -30.0f, 0.0f);
    }

    private static GameObject CreatePlayer(Vector3 position)
    {
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.tag = "Player";
        player.transform.position = position;
        player.transform.localScale = new Vector3(0.8f, 1.0f, 0.8f);
        SetMaterial(player, new Color(0.20f, 0.55f, 1.0f));

        Object.DestroyImmediate(player.GetComponent<Collider>());
        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = 2.0f;
        controller.radius = 0.45f;
        controller.center = new Vector3(0.0f, 0.0f, 0.0f);
        controller.stepOffset = 0.35f;
        controller.slopeLimit = 45.0f;

        PlayerController movement = player.AddComponent<PlayerController>();
        SerializedObject movementSerialized = new SerializedObject(movement);
        movementSerialized.FindProperty("walkSpeed").floatValue = 6.0f;
        movementSerialized.FindProperty("runSpeed").floatValue = 10.0f;
        movementSerialized.FindProperty("jumpSpeed").floatValue = 8.5f;
        movementSerialized.FindProperty("gravity").floatValue = 24.0f;
        movementSerialized.FindProperty("fallLimit").floatValue = -10.0f;
        movementSerialized.ApplyModifiedProperties();

        return player;
    }

    private static void CreateCamera(GameObject player)
    {
        Camera existingCamera = Camera.main;
        GameObject cameraObject;

        if (existingCamera != null)
        {
            cameraObject = existingCamera.gameObject;
        }
        else
        {
            cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
        }

        cameraObject.transform.position = player.transform.position + new Vector3(0.0f, 7.0f, -10.0f);
        CameraFollow follow = cameraObject.AddComponent<CameraFollow>();
        SerializedObject followSerialized = new SerializedObject(follow);
        followSerialized.FindProperty("focusOffset").vector3Value = new Vector3(0.0f, 0.8f, 0.0f);
        followSerialized.FindProperty("distance").floatValue = 10.0f;
        followSerialized.FindProperty("pitch").floatValue = 25.0f;
        followSerialized.FindProperty("followSpeed").floatValue = 8.0f;
        followSerialized.ApplyModifiedProperties();
        follow.SetTarget(player.transform);
    }

    private static void BuildFirstLevel(GameObject player)
    {
        CreateGround(new Vector3(0.0f, -0.5f, 0.0f), new Vector3(30.0f, 1.0f, 16.0f), new Color(0.25f, 0.65f, 0.30f));
        CreateDeltaruneTree();

        CreatePlatform(new Vector3(-7.0f, 1.0f, 2.0f), new Vector3(5.0f, 0.5f, 3.0f), new Color(0.90f, 0.55f, 0.25f));
        CreatePlatform(new Vector3(-1.0f, 2.2f, -2.0f), new Vector3(4.0f, 0.5f, 3.0f), new Color(0.30f, 0.55f, 0.90f));
        CreatePlatform(new Vector3(5.0f, 3.4f, 1.0f), new Vector3(4.0f, 0.5f, 3.0f), new Color(0.85f, 0.35f, 0.75f));
        CreatePlatform(new Vector3(10.0f, 4.6f, -1.0f), new Vector3(4.0f, 0.5f, 3.0f), new Color(0.95f, 0.75f, 0.20f));

        CreateCoins(new[]
        {
            new Vector3(-7.0f, 2.0f, 2.0f),
            new Vector3(-1.0f, 3.2f, -2.0f),
            new Vector3(5.0f, 4.4f, 1.0f),
            new Vector3(10.0f, 5.6f, -1.0f),
            new Vector3(13.0f, 1.0f, 5.0f)
        });

        CreateFinishArea(new Vector3(13.0f, 0.25f, 5.0f), "Level2");
    }

    private static void BuildSecondLevel()
    {
        CreateGround(new Vector3(100.0f, -0.5f, 0.0f), new Vector3(26.0f, 1.0f, 18.0f), new Color(0.25f, 0.45f, 0.75f));
        CreatePlatform(new Vector3(94.0f, 1.2f, 3.0f), new Vector3(4.0f, 0.5f, 4.0f), new Color(0.90f, 0.35f, 0.30f));
        CreatePlatform(new Vector3(99.0f, 2.4f, 0.0f), new Vector3(3.5f, 0.5f, 3.0f), new Color(0.95f, 0.65f, 0.25f));
        CreatePlatform(new Vector3(104.0f, 3.6f, -3.0f), new Vector3(3.5f, 0.5f, 3.0f), new Color(0.35f, 0.80f, 0.55f));
        CreatePlatform(new Vector3(109.0f, 4.8f, 1.0f), new Vector3(3.5f, 0.5f, 3.0f), new Color(0.70f, 0.40f, 0.85f));
        CreatePlatform(new Vector3(111.0f, 6.0f, 5.0f), new Vector3(4.0f, 0.5f, 4.0f), new Color(0.95f, 0.85f, 0.30f));

        CreateCoins(new[]
        {
            new Vector3(94.0f, 2.2f, 3.0f),
            new Vector3(99.0f, 3.4f, 0.0f),
            new Vector3(104.0f, 4.6f, -3.0f),
            new Vector3(109.0f, 5.8f, 1.0f),
            new Vector3(111.0f, 7.0f, 5.0f),
            new Vector3(108.0f, 1.0f, 6.0f)
        });

        CreateFinishArea(new Vector3(111.0f, 6.25f, 5.0f), null);
    }

    private static void CreateGround(Vector3 position, Vector3 scale, Color color)
    {
        GameObject ground = CreatePlatform(position, scale, color);
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(WoodTexturePath);
        if (texture == null)
        {
            Debug.LogError("Ground texture was not found at " + WoodTexturePath);
            return;
        }

        Material material = ground.GetComponent<Renderer>().sharedMaterial;
        material.mainTexture = texture;
        material.mainTextureScale = new Vector2(8.0f, 4.0f);
        material.color = Color.white;
    }

    private static void CreateDeltaruneTree()
    {
        GameObject tree = new GameObject("Deltarune Pink Tree");
        tree.transform.position = new Vector3(-10.0f, 0.0f, -5.0f);

        GameObject trunk = CreateTreePart(
            tree.transform,
            "Tree Trunk",
            PrimitiveType.Cube,
            new Vector3(0.0f, 1.35f, 0.0f),
            new Vector3(0.65f, 2.7f, 0.65f),
            new Color(0.38f, 0.22f, 0.14f));
        Texture2D woodTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(WoodTexturePath);
        if (woodTexture != null)
        {
            Material trunkMaterial = trunk.GetComponent<Renderer>().sharedMaterial;
            trunkMaterial.mainTexture = woodTexture;
            trunkMaterial.mainTextureScale = new Vector2(2.0f, 1.0f);
            trunkMaterial.color = Color.white;
        }

        Color leafColor = new Color(0.95f, 0.2f, 0.82f);
        CreateTreePart(tree.transform, "Pink Canopy Left", PrimitiveType.Sphere, new Vector3(-0.75f, 2.8f, 0.0f), Vector3.one * 1.7f, leafColor);
        CreateTreePart(tree.transform, "Pink Canopy Right", PrimitiveType.Sphere, new Vector3(0.75f, 2.8f, 0.0f), Vector3.one * 1.7f, leafColor);
        CreateTreePart(tree.transform, "Pink Canopy Top", PrimitiveType.Sphere, new Vector3(0.0f, 3.65f, 0.0f), Vector3.one * 1.8f, leafColor);
        CreateTreePart(tree.transform, "Pink Canopy Front", PrimitiveType.Sphere, new Vector3(0.0f, 2.85f, 0.8f), Vector3.one * 1.65f, leafColor);
        CreateTreePart(tree.transform, "Pink Canopy Back", PrimitiveType.Sphere, new Vector3(0.0f, 2.85f, -0.8f), Vector3.one * 1.65f, leafColor);
    }

    private static GameObject CreateTreePart(
        Transform parent,
        string partName,
        PrimitiveType primitiveType,
        Vector3 localPosition,
        Vector3 localScale,
        Color color)
    {
        GameObject part = GameObject.CreatePrimitive(primitiveType);
        part.name = partName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        Object.DestroyImmediate(part.GetComponent<Collider>());
        SetMaterial(part, color);
        return part;
    }

    private static GameObject CreatePlatform(Vector3 position, Vector3 scale, Color color)
    {
        GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
        platform.name = "Platform";
        platform.transform.position = position;
        platform.transform.localScale = scale;
        SetMaterial(platform, color);
        return platform;
    }

    private static void CreateCoins(IReadOnlyList<Vector3> positions)
    {
        for (int i = 0; i < positions.Count; i++)
        {
            GameObject coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            coin.name = "Coin_" + (i + 1);
            coin.transform.position = positions[i];
            coin.transform.localScale = new Vector3(0.65f, 0.08f, 0.65f);
            coin.transform.rotation = Quaternion.Euler(90.0f, 0.0f, 0.0f);

            SetMaterial(coin, new Color(1.0f, 0.82f, 0.08f));
            Object.DestroyImmediate(coin.GetComponent<Collider>());
            SphereCollider trigger = coin.AddComponent<SphereCollider>();
            trigger.radius = 0.75f;
            trigger.isTrigger = true;
            coin.AddComponent<CoinPickup>();
        }
    }

    private static void CreateFinishArea(Vector3 position, string targetSceneName)
    {
        GameObject finish = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        finish.name = "Finish Area";
        finish.transform.position = position;
        finish.transform.localScale = new Vector3(1.8f, 0.12f, 1.8f);
        SetMaterial(finish, new Color(0.90f, 0.95f, 1.0f));

        Object.DestroyImmediate(finish.GetComponent<Collider>());
        BoxCollider trigger = finish.AddComponent<BoxCollider>();
        trigger.size = new Vector3(1.8f, 2.0f, 1.8f);
        trigger.isTrigger = true;

        LevelFinish levelFinish = finish.AddComponent<LevelFinish>();
        if (!string.IsNullOrEmpty(targetSceneName))
        {
            SerializedObject serializedFinish = new SerializedObject(levelFinish);
            serializedFinish.FindProperty("targetSceneName").stringValue = targetSceneName;
            serializedFinish.ApplyModifiedProperties();
        }
    }

    private static void SetMaterial(GameObject gameObject, Color color)
    {
        Shader shader = Shader.Find("Standard");
        if (shader == null)
        {
            shader = Shader.Find("Universal Render Pipeline/Lit");
        }
        if (shader == null)
        {
            shader = Shader.Find("Diffuse");
        }

        Material material = new Material(shader);
        material.color = color;

        Renderer renderer = gameObject.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.sharedMaterial = material;
        }
    }
}
