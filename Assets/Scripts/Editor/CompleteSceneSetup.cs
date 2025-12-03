using UnityEngine;
using UnityEditor;

/// <summary>
/// One-click tool để setup complete scene cho 2048 Ball game
/// Fix issue: Press Play không thấy ball spawn
/// </summary>
public class CompleteSceneSetup : EditorWindow
{
    private bool setupCamera = true;
    private bool setupBackground = true;
    private bool setupContainer = true;
    private bool setupBallSpawner = true;
    private bool setupDropController = true;
    private bool setupDropIndicator = true;

    [MenuItem("Tools/2048 Balls/Complete Scene Setup")]
    public static void ShowWindow()
    {
        CompleteSceneSetup window = GetWindow<CompleteSceneSetup>("Scene Setup");
        window.minSize = new Vector2(400, 600);
        window.Show();
    }

    private void OnGUI()
    {
        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("COMPLETE SCENE SETUP", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Tool này sẽ tự động setup toàn bộ scene để game chạy được ngay!\n\n" +
            "Giải quyết vấn đề: Press Play không thấy ball spawn",
            MessageType.Info
        );
        EditorGUILayout.Space(10);

        // Options
        EditorGUILayout.LabelField("Select Components to Setup:", EditorStyles.boldLabel);
        setupCamera = EditorGUILayout.Toggle("📷 Main Camera", setupCamera);
        setupBackground = EditorGUILayout.Toggle("🎨 Background", setupBackground);
        setupContainer = EditorGUILayout.Toggle("📦 Container (EdgeCollider)", setupContainer);
        setupBallSpawner = EditorGUILayout.Toggle("🎯 Ball Spawner", setupBallSpawner);
        setupDropController = EditorGUILayout.Toggle("🎮 Drop Controller", setupDropController);
        setupDropIndicator = EditorGUILayout.Toggle("💫 Drop Indicator", setupDropIndicator);

        EditorGUILayout.Space(20);

        // Setup button
        if (GUILayout.Button("🚀 SETUP COMPLETE SCENE", GUILayout.Height(50)))
        {
            SetupCompleteScene();
        }

        EditorGUILayout.Space(10);

        // Quick fix buttons
        EditorGUILayout.LabelField("Quick Fixes:", EditorStyles.boldLabel);
        
        if (GUILayout.Button("Fix Camera Only"))
        {
            SetupCamera();
        }
        
        if (GUILayout.Button("Fix Container Only"))
        {
            SetupContainer();
        }
        
        if (GUILayout.Button("Fix Ball Spawner Only"))
        {
            SetupBallSpawner();
        }

        EditorGUILayout.Space(20);

        // Info
        EditorGUILayout.HelpBox(
            "SAU KHI SETUP:\n\n" +
            "1. Check Hierarchy có đủ GameObjects\n" +
            "2. Check BallSpawner có Ball Prefab assigned\n" +
            "3. Press Play để test!\n" +
            "4. Click + Drag để spawn ball",
            MessageType.None
        );
    }

    private void SetupCompleteScene()
    {
        int setupCount = 0;

        if (setupCamera)
        {
            SetupCamera();
            setupCount++;
        }

        if (setupBackground)
        {
            SetupBackground();
            setupCount++;
        }

        if (setupContainer)
        {
            SetupContainer();
            setupCount++;
        }

        if (setupBallSpawner)
        {
            SetupBallSpawner();
            setupCount++;
        }

        if (setupDropController)
        {
            SetupDropController();
            setupCount++;
        }

        if (setupDropIndicator)
        {
            SetupDropIndicator();
            setupCount++;
        }

        Debug.Log($"<color=green>✅ Setup complete! {setupCount} components created.</color>");
        
        EditorUtility.DisplayDialog(
            "Scene Setup Complete!", 
            $"✅ Setup {setupCount} components!\n\n" +
            "Next steps:\n" +
            "1. Check BallSpawner → Ball Prefab field\n" +
            "2. Drag Ball2D prefab from Assets/Prefabs/\n" +
            "3. Press Play to test!\n\n" +
            "Click + Drag mouse to spawn ball!", 
            "OK"
        );
    }

    private void SetupCamera()
    {
        Camera cam = Camera.main;
        
        if (cam == null)
        {
            // Create camera if doesn't exist
            GameObject camObj = new GameObject("Main Camera");
            cam = camObj.AddComponent<Camera>();
            camObj.tag = "MainCamera";
        }

        // Setup camera
        cam.transform.position = new Vector3(0, 0, -10);
        cam.transform.rotation = Quaternion.identity;
        cam.orthographic = true;
        cam.orthographicSize = 8;
        cam.backgroundColor = new Color(0.1f, 0.13f, 0.18f, 1f);
        cam.clearFlags = CameraClearFlags.SolidColor;

        EditorUtility.SetDirty(cam);
        Debug.Log("<color=cyan>✅ Camera setup complete!</color>");
    }

    private void SetupBackground()
    {
        GameObject bg = GameObject.Find("Background");
        
        if (bg == null)
        {
            bg = new GameObject("Background");
        }

        // Position behind everything
        bg.transform.position = new Vector3(0, 0, 1);
        bg.transform.localScale = new Vector3(10, 15, 1);

        // Add sprite renderer if needed
        SpriteRenderer spriteRend = bg.GetComponent<SpriteRenderer>();
        if (spriteRend == null)
        {
            spriteRend = bg.AddComponent<SpriteRenderer>();
        }

        // Create white square sprite
        spriteRend.sprite = CreateWhiteSquareSprite();
        spriteRend.color = new Color(0.09f, 0.13f, 0.24f, 1f); // Dark blue
        spriteRend.sortingLayerName = "Default";
        spriteRend.sortingOrder = -10;

        Debug.Log("<color=cyan>✅ Background created!</color>");
    }

    private void SetupContainer()
    {
        GameObject container = GameObject.Find("Container");
        
        if (container == null)
        {
            container = new GameObject("Container");
        }

        container.transform.position = Vector3.zero;
        container.transform.rotation = Quaternion.identity;
        container.transform.localScale = Vector3.one;

        // Add EdgeCollider2D
        EdgeCollider2D edge = container.GetComponent<EdgeCollider2D>();
        if (edge == null)
        {
            edge = container.AddComponent<EdgeCollider2D>();
        }

        // Setup points (container walls)
        Vector2[] points = new Vector2[]
        {
            new Vector2(-2.25f, -4.5f),  // Bottom left
            new Vector2(-2.25f, 5f),     // Top left
            new Vector2(2.25f, 5f),      // Top right
            new Vector2(2.25f, -4.5f),   // Bottom right
            new Vector2(-2.25f, -4.5f)   // Close loop
        };

        edge.points = points;

        // Add visual (optional line renderer)
        LineRenderer line = container.GetComponent<LineRenderer>();
        if (line == null)
        {
            line = container.AddComponent<LineRenderer>();
        }

        line.positionCount = points.Length;
        line.startWidth = 0.1f;
        line.endWidth = 0.1f;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = Color.white;
        line.endColor = Color.white;
        line.sortingOrder = 1;

        for (int i = 0; i < points.Length; i++)
        {
            line.SetPosition(i, new Vector3(points[i].x, points[i].y, 0));
        }

        Debug.Log("<color=cyan>✅ Container created with EdgeCollider2D!</color>");
    }

    private void SetupBallSpawner()
    {
        GameObject spawner = GameObject.Find("BallSpawner");
        
        if (spawner == null)
        {
            spawner = new GameObject("BallSpawner");
        }

        spawner.transform.position = Vector3.zero;

        // Add BallSpawner component
        BallSpawner spawnerScript = spawner.GetComponent<BallSpawner>();
        if (spawnerScript == null)
        {
            spawnerScript = spawner.AddComponent<BallSpawner>();
        }

        // Create spawn point
        GameObject spawnPoint = GameObject.Find("SpawnPoint");
        if (spawnPoint == null)
        {
            spawnPoint = new GameObject("SpawnPoint");
            spawnPoint.transform.SetParent(spawner.transform);
            spawnPoint.transform.position = new Vector3(0, 9, 0);
        }

        // Setup via SerializedObject
        SerializedObject so = new SerializedObject(spawnerScript);
        
        // Find ball prefab
        GameObject ballPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Balls/Ball2D.prefab");
        if (ballPrefab != null)
        {
            SerializedProperty ballPrefabProp = so.FindProperty("ballPrefab");
            if (ballPrefabProp != null)
            {
                ballPrefabProp.objectReferenceValue = ballPrefab;
            }
        }
        else
        {
            Debug.LogWarning("⚠️ Ball2D prefab not found at Assets/Prefabs/Balls/Ball2D.prefab");
            Debug.LogWarning("   Please create Ball2D prefab and assign manually!");
        }

        // Assign spawn point
        SerializedProperty spawnPointProp = so.FindProperty("spawnPoint");
        if (spawnPointProp != null)
        {
            spawnPointProp.objectReferenceValue = spawnPoint.transform;
        }

        so.ApplyModifiedProperties();

        Debug.Log("<color=cyan>✅ BallSpawner created!</color>");
        
        if (ballPrefab == null)
        {
            EditorUtility.DisplayDialog(
                "Warning", 
                "⚠️ Ball2D prefab not found!\n\n" +
                "Please:\n" +
                "1. Create Ball2D prefab in Assets/Prefabs/Balls/\n" +
                "2. Drag to BallSpawner → Ball Prefab field", 
                "OK"
            );
        }
    }

    private void SetupDropController()
    {
        GameObject controller = GameObject.Find("BallDropController");
        
        if (controller == null)
        {
            controller = new GameObject("BallDropController");
        }

        controller.transform.position = Vector3.zero;

        // Add BallDropController component
        BallDropController controllerScript = controller.GetComponent<BallDropController>();
        if (controllerScript == null)
        {
            controllerScript = controller.AddComponent<BallDropController>();
        }

        Debug.Log("<color=cyan>✅ BallDropController created!</color>");
    }

    private void SetupDropIndicator()
    {
        // Use DropIndicatorCreator to create indicator
        GameObject indicator = GameObject.Find("DropIndicator");
        
        if (indicator == null)
        {
            // Create simple circle indicator
            indicator = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            indicator.name = "DropIndicator";
            indicator.transform.position = new Vector3(0, -4, 0);
            indicator.transform.localScale = new Vector3(0.8f, 0.1f, 0.8f);

            // Remove collider
            DestroyImmediate(indicator.GetComponent<Collider>());

            // Setup material
            Renderer rend = indicator.GetComponent<Renderer>();
            if (rend != null)
            {
                rend.material = new Material(Shader.Find("Sprites/Default"));
                Color color = Color.white;
                color.a = 0.6f;
                rend.material.color = color;
            }

            indicator.SetActive(false);
        }

        // Assign to BallDropController
        BallDropController controller = FindObjectOfType<BallDropController>();
        if (controller != null)
        {
            SerializedObject so = new SerializedObject(controller);
            SerializedProperty prop = so.FindProperty("dropIndicator");
            if (prop != null)
            {
                prop.objectReferenceValue = indicator;
                so.ApplyModifiedProperties();
            }
        }

        Debug.Log("<color=cyan>✅ Drop Indicator created and assigned!</color>");
    }

    private Sprite CreateWhiteSquareSprite()
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 100f);
    }

    [MenuItem("Tools/2048 Balls/Quick Fix: No Ball Spawning")]
    public static void QuickFixNoSpawn()
    {
        int fixes = 0;
        System.Text.StringBuilder report = new System.Text.StringBuilder();
        report.AppendLine("DIAGNOSTIC REPORT:\n");

        // Check 1: Camera
        Camera cam = Camera.main;
        if (cam == null)
        {
            report.AppendLine("❌ No Main Camera found!");
            fixes++;
        }
        else if (!cam.orthographic)
        {
            report.AppendLine("⚠️ Camera is not Orthographic");
            cam.orthographic = true;
            cam.orthographicSize = 8;
            fixes++;
        }
        else
        {
            report.AppendLine("✅ Camera OK");
        }

        // Check 2: BallSpawner
        BallSpawner spawner = FindObjectOfType<BallSpawner>();
        if (spawner == null)
        {
            report.AppendLine("❌ No BallSpawner in scene!");
            fixes++;
        }
        else
        {
            report.AppendLine("✅ BallSpawner exists");
            
            // Check ball prefab
            SerializedObject so = new SerializedObject(spawner);
            SerializedProperty prefabProp = so.FindProperty("ballPrefab");
            if (prefabProp != null && prefabProp.objectReferenceValue == null)
            {
                report.AppendLine("❌ Ball Prefab not assigned!");
                fixes++;
            }
            else
            {
                report.AppendLine("✅ Ball Prefab assigned");
            }
        }

        // Check 3: Container
        GameObject container = GameObject.Find("Container");
        if (container == null)
        {
            report.AppendLine("❌ No Container found!");
            fixes++;
        }
        else if (container.GetComponent<EdgeCollider2D>() == null)
        {
            report.AppendLine("⚠️ Container has no EdgeCollider2D");
            fixes++;
        }
        else
        {
            report.AppendLine("✅ Container OK");
        }

        // Check 4: BallDropController
        BallDropController controller = FindObjectOfType<BallDropController>();
        if (controller == null)
        {
            report.AppendLine("❌ No BallDropController in scene!");
            fixes++;
        }
        else
        {
            report.AppendLine("✅ BallDropController exists");
        }

        Debug.Log(report.ToString());

        if (fixes > 0)
        {
            EditorUtility.DisplayDialog(
                "Issues Found!", 
                report.ToString() + $"\n\n{fixes} issues found!\n\nRun 'Complete Scene Setup' to fix.", 
                "OK"
            );
        }
        else
        {
            EditorUtility.DisplayDialog(
                "All Good!", 
                report.ToString() + "\n\nNo issues found!\n\nIf balls still don't spawn, check Console for errors.", 
                "OK"
            );
        }
    }
}
