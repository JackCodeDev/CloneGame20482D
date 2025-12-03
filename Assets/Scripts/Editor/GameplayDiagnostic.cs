using UnityEngine;
using UnityEditor;
using System.Text;

/// <summary>
/// Tool để diagnostic tại sao ball không spawn
/// </summary>
public class GameplayDiagnostic : EditorWindow
{
    private Vector2 scrollPos;
    private string diagnosticReport = "";
    private Color goodColor = new Color(0.5f, 1f, 0.5f);
    private Color badColor = new Color(1f, 0.5f, 0.5f);
    private Color warningColor = new Color(1f, 1f, 0.5f);

    [MenuItem("Tools/2048 Balls/Diagnostic: Why No Ball Spawning?")]
    public static void ShowWindow()
    {
        GameplayDiagnostic window = GetWindow<GameplayDiagnostic>("Gameplay Diagnostic");
        window.minSize = new Vector2(500, 600);
        window.Show();
        window.RunDiagnostic();
    }

    private void OnGUI()
    {
        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("🔍 GAMEPLAY DIAGNOSTIC", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Tool này sẽ tìm tất cả vấn đề khiến ball không spawn khi Press Play",
            MessageType.Info
        );
        EditorGUILayout.Space(10);

        if (GUILayout.Button("🔄 RUN DIAGNOSTIC", GUILayout.Height(40)))
        {
            RunDiagnostic();
        }

        EditorGUILayout.Space(10);

        // Show report
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
        EditorGUILayout.TextArea(diagnosticReport, GUILayout.ExpandHeight(true));
        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space(10);

        // Quick fix buttons
        if (GUILayout.Button("Quick Fix: Setup Complete Scene"))
        {
            CompleteSceneSetup.ShowWindow();
        }

        if (GUILayout.Button("Quick Fix: Create Ball Prefab"))
        {
            CreateBallPrefab();
        }
    }

    private void RunDiagnostic()
    {
        StringBuilder report = new StringBuilder();
        report.AppendLine("═══════════════════════════════════════");
        report.AppendLine("    GAMEPLAY DIAGNOSTIC REPORT");
        report.AppendLine("═══════════════════════════════════════\n");

        int issuesFound = 0;
        int warningsFound = 0;

        // Check 1: Main Camera
        report.AppendLine("📷 [1] MAIN CAMERA CHECK");
        report.AppendLine("───────────────────────────────────────");
        Camera cam = Camera.main;
        if (cam == null)
        {
            report.AppendLine("❌ CRITICAL: No Main Camera found!");
            report.AppendLine("   → Create camera with tag 'MainCamera'");
            issuesFound++;
        }
        else
        {
            report.AppendLine($"✅ Main Camera found: {cam.gameObject.name}");
            
            if (!cam.orthographic)
            {
                report.AppendLine("⚠️  WARNING: Camera is not Orthographic");
                report.AppendLine($"   Current: Perspective");
                report.AppendLine($"   → Set to Orthographic for 2D game");
                warningsFound++;
            }
            else
            {
                report.AppendLine($"✅ Camera is Orthographic");
                report.AppendLine($"   Size: {cam.orthographicSize}");
            }

            report.AppendLine($"   Position: {cam.transform.position}");
            
            if (cam.transform.position.z >= 0)
            {
                report.AppendLine("⚠️  WARNING: Camera Z position should be negative");
                report.AppendLine($"   → Recommend Z = -10");
                warningsFound++;
            }
        }
        report.AppendLine();

        // Check 2: Container
        report.AppendLine("📦 [2] CONTAINER CHECK");
        report.AppendLine("───────────────────────────────────────");
        GameObject container = GameObject.Find("Container");
        if (container == null)
        {
            report.AppendLine("❌ CRITICAL: No Container GameObject found!");
            report.AppendLine("   → Create Container with EdgeCollider2D");
            issuesFound++;
        }
        else
        {
            report.AppendLine($"✅ Container found: {container.name}");
            
            EdgeCollider2D edge = container.GetComponent<EdgeCollider2D>();
            if (edge == null)
            {
                report.AppendLine("❌ ERROR: Container missing EdgeCollider2D!");
                report.AppendLine("   → Add EdgeCollider2D component");
                issuesFound++;
            }
            else
            {
                report.AppendLine($"✅ EdgeCollider2D present");
                report.AppendLine($"   Points: {edge.pointCount}");
                
                if (edge.pointCount < 4)
                {
                    report.AppendLine("⚠️  WARNING: Container has less than 4 points");
                    warningsFound++;
                }
            }
        }
        report.AppendLine();

        // Check 3: BallSpawner
        report.AppendLine("🎯 [3] BALL SPAWNER CHECK");
        report.AppendLine("───────────────────────────────────────");
        BallSpawner spawner = FindObjectOfType<BallSpawner>();
        if (spawner == null)
        {
            report.AppendLine("❌ CRITICAL: No BallSpawner in scene!");
            report.AppendLine("   → Create GameObject with BallSpawner script");
            issuesFound++;
        }
        else
        {
            report.AppendLine($"✅ BallSpawner found: {spawner.gameObject.name}");
            
            // Check ball prefab
            SerializedObject so = new SerializedObject(spawner);
            SerializedProperty prefabProp = so.FindProperty("ballPrefab");
            
            if (prefabProp != null && prefabProp.objectReferenceValue == null)
            {
                report.AppendLine("❌ CRITICAL: Ball Prefab NOT ASSIGNED!");
                report.AppendLine("   → Drag Ball2D.prefab to BallSpawner → Ball Prefab");
                issuesFound++;
            }
            else if (prefabProp != null)
            {
                GameObject prefab = prefabProp.objectReferenceValue as GameObject;
                report.AppendLine($"✅ Ball Prefab assigned: {prefab.name}");
                
                // Check prefab components
                if (prefab.GetComponent<Ball2D>() == null)
                {
                    report.AppendLine("❌ ERROR: Prefab missing Ball2D script!");
                    issuesFound++;
                }
                
                if (prefab.GetComponent<SpriteRenderer>() == null)
                {
                    report.AppendLine("❌ ERROR: Prefab missing SpriteRenderer!");
                    issuesFound++;
                }
                
                if (prefab.GetComponent<Rigidbody2D>() == null)
                {
                    report.AppendLine("❌ ERROR: Prefab missing Rigidbody2D!");
                    issuesFound++;
                }
            }
            
            // Check spawn point
            SerializedProperty spawnPointProp = so.FindProperty("spawnPoint");
            if (spawnPointProp != null && spawnPointProp.objectReferenceValue == null)
            {
                report.AppendLine("⚠️  WARNING: Spawn Point not assigned");
                report.AppendLine("   → Will use spawner position");
                warningsFound++;
            }
        }
        report.AppendLine();

        // Check 4: BallDropController
        report.AppendLine("🎮 [4] BALL DROP CONTROLLER CHECK");
        report.AppendLine("───────────────────────────────────────");
        BallDropController controller = FindObjectOfType<BallDropController>();
        if (controller == null)
        {
            report.AppendLine("❌ CRITICAL: No BallDropController in scene!");
            report.AppendLine("   → Create GameObject with BallDropController script");
            issuesFound++;
        }
        else
        {
            report.AppendLine($"✅ BallDropController found: {controller.gameObject.name}");
            
            SerializedObject so = new SerializedObject(controller);
            
            // Check auto spawn
            SerializedProperty autoSpawnProp = so.FindProperty("autoSpawnFirstBall");
            if (autoSpawnProp != null)
            {
                bool autoSpawn = autoSpawnProp.boolValue;
                report.AppendLine($"   Auto Spawn First Ball: {(autoSpawn ? "✅ TRUE" : "☐ FALSE")}");
                
                if (!autoSpawn)
                {
                    report.AppendLine("   ℹ️  Auto spawn disabled, player must click to spawn");
                }
            }
            
            // Check use mouse control
            SerializedProperty mouseControlProp = so.FindProperty("useMouseControl");
            if (mouseControlProp != null)
            {
                bool mouseControl = mouseControlProp.boolValue;
                report.AppendLine($"   Use Mouse Control: {(mouseControl ? "✅ TRUE" : "❌ FALSE")}");
                
                if (!mouseControl)
                {
                    report.AppendLine("⚠️  Mouse control disabled!");
                    warningsFound++;
                }
            }
        }
        report.AppendLine();

        // Check 5: Ball Database
        report.AppendLine("💾 [5] BALL DATABASE CHECK");
        report.AppendLine("───────────────────────────────────────");
        
        string[] ballDataGuids = AssetDatabase.FindAssets("t:BallData");
        report.AppendLine($"   BallData assets found: {ballDataGuids.Length}");
        
        if (ballDataGuids.Length == 0)
        {
            report.AppendLine("❌ ERROR: No BallData ScriptableObjects found!");
            report.AppendLine("   → Create BallData assets in Assets/ScriptableObjects/Balls/");
            issuesFound++;
        }
        else if (ballDataGuids.Length < 3)
        {
            report.AppendLine("⚠️  WARNING: Very few BallData assets");
            report.AppendLine($"   → Recommend at least 11 (2, 4, 8...2048)");
            warningsFound++;
        }
        else
        {
            report.AppendLine($"✅ BallData assets OK");
        }
        report.AppendLine();

        // Check 6: Ball Prefab
        report.AppendLine("⚽ [6] BALL PREFAB CHECK");
        report.AppendLine("───────────────────────────────────────");
        
        GameObject ballPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Balls/Ball2D.prefab");
        if (ballPrefab == null)
        {
            report.AppendLine("❌ CRITICAL: Ball2D.prefab not found!");
            report.AppendLine("   Path: Assets/Prefabs/Balls/Ball2D.prefab");
            report.AppendLine("   → Create Ball prefab with required components");
            issuesFound++;
        }
        else
        {
            report.AppendLine($"✅ Ball2D.prefab found");
            
            // Check components
            bool hasAllComponents = true;
            
            if (ballPrefab.GetComponent<SpriteRenderer>() == null)
            {
                report.AppendLine("   ❌ Missing: SpriteRenderer");
                hasAllComponents = false;
            }
            
            if (ballPrefab.GetComponent<CircleCollider2D>() == null)
            {
                report.AppendLine("   ❌ Missing: CircleCollider2D");
                hasAllComponents = false;
            }
            
            if (ballPrefab.GetComponent<Rigidbody2D>() == null)
            {
                report.AppendLine("   ❌ Missing: Rigidbody2D");
                hasAllComponents = false;
            }
            
            if (ballPrefab.GetComponent<Ball2D>() == null)
            {
                report.AppendLine("   ❌ Missing: Ball2D script");
                hasAllComponents = false;
            }
            
            if (hasAllComponents)
            {
                report.AppendLine("   ✅ All required components present");
            }
            else
            {
                issuesFound++;
            }
        }
        report.AppendLine();

        // Summary
        report.AppendLine("═══════════════════════════════════════");
        report.AppendLine("         DIAGNOSTIC SUMMARY");
        report.AppendLine("═══════════════════════════════════════");
        
        if (issuesFound == 0 && warningsFound == 0)
        {
            report.AppendLine("✅ NO ISSUES FOUND!");
            report.AppendLine("\nEverything looks good. If balls still don't spawn:");
            report.AppendLine("1. Check Console for runtime errors");
            report.AppendLine("2. Verify BallSpawner.Instance is not null at runtime");
            report.AppendLine("3. Check ball spawn position is in camera view");
        }
        else
        {
            if (issuesFound > 0)
            {
                report.AppendLine($"❌ CRITICAL ISSUES: {issuesFound}");
                report.AppendLine("   → Must fix these to spawn balls!");
            }
            
            if (warningsFound > 0)
            {
                report.AppendLine($"⚠️  WARNINGS: {warningsFound}");
                report.AppendLine("   → Should fix for better experience");
            }
            
            report.AppendLine("\n🔧 RECOMMENDED ACTIONS:");
            report.AppendLine("1. Use 'Complete Scene Setup' tool");
            report.AppendLine("2. Create/assign Ball2D prefab");
            report.AppendLine("3. Enable Auto Spawn First Ball");
        }
        
        report.AppendLine("═══════════════════════════════════════");

        diagnosticReport = report.ToString();
        
        // Also log to console
        Debug.Log(diagnosticReport);
        
        // Show dialog if critical issues
        if (issuesFound > 0)
        {
            EditorUtility.DisplayDialog(
                "Issues Found!", 
                $"Found {issuesFound} critical issue(s) preventing ball spawn.\n\nCheck the diagnostic window for details.", 
                "OK"
            );
        }
    }

    private void CreateBallPrefab()
    {
        // Create ball prefab
        GameObject ball = new GameObject("Ball2D");
        
        // Add components
        SpriteRenderer sr = ball.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        sr.color = Color.white;
        
        CircleCollider2D col = ball.AddComponent<CircleCollider2D>();
        col.radius = 0.5f;
        
        Rigidbody2D rb = ball.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 1f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        
        ball.AddComponent<Ball2D>();
        
        // Create directory if needed
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }
        
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Balls"))
        {
            AssetDatabase.CreateFolder("Assets/Prefabs", "Balls");
        }
        
        // Save as prefab
        string path = "Assets/Prefabs/Balls/Ball2D.prefab";
        PrefabUtility.SaveAsPrefabAsset(ball, path);
        
        // Delete from scene
        DestroyImmediate(ball);
        
        Debug.Log($"✅ Created Ball2D prefab at {path}");
        
        EditorUtility.DisplayDialog(
            "Ball Prefab Created!", 
            $"Ball2D.prefab created at:\n{path}\n\nNow drag it to BallSpawner → Ball Prefab field!", 
            "OK"
        );
        
        // Rerun diagnostic
        RunDiagnostic();
    }

    [MenuItem("Tools/2048 Balls/Quick Action: Enable Auto Spawn")]
    public static void EnableAutoSpawn()
    {
        BallDropController controller = FindObjectOfType<BallDropController>();
        
        if (controller != null)
        {
            SerializedObject so = new SerializedObject(controller);
            SerializedProperty prop = so.FindProperty("autoSpawnFirstBall");
            
            if (prop != null)
            {
                prop.boolValue = true;
                so.ApplyModifiedProperties();
                
                Debug.Log("✅ Auto Spawn First Ball ENABLED!");
                EditorUtility.DisplayDialog("Success!", "Auto Spawn First Ball is now enabled!\n\nPress Play to test!", "OK");
            }
        }
        else
        {
            Debug.LogError("❌ BallDropController not found in scene!");
            EditorUtility.DisplayDialog("Error", "No BallDropController found in scene!", "OK");
        }
    }
}
