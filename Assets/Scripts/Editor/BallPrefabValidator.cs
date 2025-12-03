using UnityEngine;
using UnityEditor;
using System.IO;

/// <summary>
/// Tool để validate và auto-create Ball2D prefab đúng chuẩn
/// </summary>
public class BallPrefabValidator : EditorWindow
{
    private GameObject ballPrefab;
    private string validationReport = "";
    private Vector2 scrollPos;

    [MenuItem("Tools/2048 Balls/Validate & Fix Ball Prefab")]
    public static void ShowWindow()
    {
        BallPrefabValidator window = GetWindow<BallPrefabValidator>("Ball Prefab Validator");
        window.minSize = new Vector2(500, 600);
        window.Show();
        window.LoadAndValidate();
    }

    private void OnGUI()
    {
        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("⚽ BALL PREFAB VALIDATOR", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Tool này sẽ check Ball2D prefab và tự động fix nếu có vấn đề",
            MessageType.Info
        );
        EditorGUILayout.Space(10);

        // Ball prefab field
        EditorGUILayout.LabelField("Ball Prefab:", EditorStyles.boldLabel);
        ballPrefab = (GameObject)EditorGUILayout.ObjectField(
            "Ball2D Prefab", 
            ballPrefab, 
            typeof(GameObject), 
            false
        );

        EditorGUILayout.Space(10);

        // Buttons
        EditorGUILayout.BeginHorizontal();
        
        if (GUILayout.Button("🔍 VALIDATE PREFAB", GUILayout.Height(40)))
        {
            if (ballPrefab != null)
            {
                ValidatePrefab();
            }
            else
            {
                LoadAndValidate();
            }
        }
        
        if (GUILayout.Button("🔧 CREATE NEW PREFAB", GUILayout.Height(40)))
        {
            CreateNewBallPrefab();
        }
        
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(10);

        if (GUILayout.Button("🚀 CREATE & ASSIGN TO SPAWNER", GUILayout.Height(40)))
        {
            CreateAndAssignToSpawner();
        }

        EditorGUILayout.Space(10);

        // Validation report
        EditorGUILayout.LabelField("Validation Report:", EditorStyles.boldLabel);
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos, GUILayout.Height(300));
        EditorGUILayout.TextArea(validationReport, GUILayout.ExpandHeight(true));
        EditorGUILayout.EndScrollView();
    }

    private void LoadAndValidate()
    {
        // Try to load existing prefab
        string path = "Assets/Prefabs/Balls/Ball2D.prefab";
        ballPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        
        if (ballPrefab != null)
        {
            ValidatePrefab();
        }
        else
        {
            validationReport = "❌ Ball2D.prefab not found at:\n" + path + "\n\nClick 'CREATE NEW PREFAB' to create it.";
        }
    }

    private void ValidatePrefab()
    {
        if (ballPrefab == null)
        {
            validationReport = "❌ No prefab selected!";
            return;
        }

        System.Text.StringBuilder report = new System.Text.StringBuilder();
        report.AppendLine("═══════════════════════════════════════");
        report.AppendLine($"  VALIDATING: {ballPrefab.name}");
        report.AppendLine("═══════════════════════════════════════\n");

        bool isValid = true;
        int issueCount = 0;

        // Check 1: SpriteRenderer
        report.AppendLine("📸 [1] SPRITE RENDERER");
        report.AppendLine("───────────────────────────────────────");
        SpriteRenderer sr = ballPrefab.GetComponent<SpriteRenderer>();
        if (sr == null)
        {
            report.AppendLine("❌ SpriteRenderer component missing!");
            report.AppendLine("   → Add SpriteRenderer component");
            isValid = false;
            issueCount++;
        }
        else
        {
            report.AppendLine("✅ SpriteRenderer present");
            
            if (sr.sprite == null)
            {
                report.AppendLine("⚠️  No sprite assigned");
                report.AppendLine("   → Will use BallData sprite at runtime");
            }
            else
            {
                report.AppendLine($"   Sprite: {sr.sprite.name}");
            }
            
            report.AppendLine($"   Color: {sr.color}");
            report.AppendLine($"   Sorting Layer: {sr.sortingLayerName}");
            report.AppendLine($"   Order: {sr.sortingOrder}");
        }
        report.AppendLine();

        // Check 2: CircleCollider2D
        report.AppendLine("⭕ [2] CIRCLE COLLIDER 2D");
        report.AppendLine("───────────────────────────────────────");
        CircleCollider2D col = ballPrefab.GetComponent<CircleCollider2D>();
        if (col == null)
        {
            report.AppendLine("❌ CircleCollider2D component missing!");
            report.AppendLine("   → Add CircleCollider2D component");
            isValid = false;
            issueCount++;
        }
        else
        {
            report.AppendLine("✅ CircleCollider2D present");
            report.AppendLine($"   Radius: {col.radius}");
            
            if (col.radius < 0.3f || col.radius > 0.6f)
            {
                report.AppendLine("⚠️  Unusual radius (recommend 0.45-0.5)");
            }
        }
        report.AppendLine();

        // Check 3: Rigidbody2D
        report.AppendLine("🎯 [3] RIGIDBODY 2D");
        report.AppendLine("───────────────────────────────────────");
        Rigidbody2D rb = ballPrefab.GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            report.AppendLine("❌ Rigidbody2D component missing!");
            report.AppendLine("   → Add Rigidbody2D component");
            isValid = false;
            issueCount++;
        }
        else
        {
            report.AppendLine("✅ Rigidbody2D present");
            report.AppendLine($"   Body Type: {rb.bodyType}");
            
            if (rb.bodyType != RigidbodyType2D.Dynamic)
            {
                report.AppendLine("⚠️  Body Type should be Dynamic");
            }
            
            report.AppendLine($"   Gravity Scale: {rb.gravityScale}");
            
            if (rb.gravityScale == 0)
            {
                report.AppendLine("⚠️  Gravity is 0 (ball won't fall)");
            }
            
            report.AppendLine($"   Collision Detection: {rb.collisionDetectionMode}");
            
            if (rb.collisionDetectionMode != CollisionDetectionMode2D.Continuous)
            {
                report.AppendLine("⚠️  Recommend Continuous for fast moving objects");
            }
        }
        report.AppendLine();

        // Check 4: Ball2D Script
        report.AppendLine("⚙️ [4] BALL2D SCRIPT");
        report.AppendLine("───────────────────────────────────────");
        Ball2D ball2D = ballPrefab.GetComponent<Ball2D>();
        if (ball2D == null)
        {
            report.AppendLine("❌ Ball2D script missing!");
            report.AppendLine("   → Add Ball2D component");
            isValid = false;
            issueCount++;
        }
        else
        {
            report.AppendLine("✅ Ball2D script present");
        }
        report.AppendLine();

        // Summary
        report.AppendLine("═══════════════════════════════════════");
        report.AppendLine("         VALIDATION SUMMARY");
        report.AppendLine("═══════════════════════════════════════");
        
        if (isValid && issueCount == 0)
        {
            report.AppendLine("✅ PREFAB IS VALID!");
            report.AppendLine("\nAll required components are present.");
            report.AppendLine("Ready to use in BallSpawner.");
        }
        else
        {
            report.AppendLine($"❌ ISSUES FOUND: {issueCount}");
            report.AppendLine("\nClick 'CREATE NEW PREFAB' to create a valid one.");
        }
        
        report.AppendLine("═══════════════════════════════════════");

        validationReport = report.ToString();
        Debug.Log(validationReport);
    }

    private void CreateNewBallPrefab()
    {
        // Create directories if needed
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }
        
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Balls"))
        {
            AssetDatabase.CreateFolder("Assets/Prefabs", "Balls");
        }

        // Create ball GameObject
        GameObject ball = new GameObject("Ball2D");
        
        // Add SpriteRenderer
        SpriteRenderer sr = ball.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        sr.color = Color.white;
        sr.sortingLayerName = "Default";
        sr.sortingOrder = 10;
        
        // Add CircleCollider2D
        CircleCollider2D col = ball.AddComponent<CircleCollider2D>();
        col.radius = 0.5f;
        
        // Add Rigidbody2D
        Rigidbody2D rb = ball.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 1f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        
        // Add Ball2D script
        ball.AddComponent<Ball2D>();
        
        // Save as prefab
        string path = "Assets/Prefabs/Balls/Ball2D.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(ball, path);
        
        // Delete from scene
        DestroyImmediate(ball);
        
        // Load and validate
        ballPrefab = prefab;
        ValidatePrefab();
        
        Debug.Log($"✅ Created new Ball2D prefab at: {path}");
        
        EditorUtility.DisplayDialog(
            "Success!", 
            $"Ball2D prefab created!\n\nPath: {path}\n\nNow assign it to BallSpawner → Ball Prefab field.", 
            "OK"
        );
        
        // Ping in project
        EditorGUIUtility.PingObject(prefab);
    }

    private void CreateAndAssignToSpawner()
    {
        // Create prefab if doesn't exist
        if (ballPrefab == null)
        {
            CreateNewBallPrefab();
        }

        // Find BallSpawner
        BallSpawner spawner = FindObjectOfType<BallSpawner>();
        
        if (spawner == null)
        {
            EditorUtility.DisplayDialog(
                "Error", 
                "No BallSpawner found in scene!\n\nCreate BallSpawner GameObject first.", 
                "OK"
            );
            return;
        }

        // Assign prefab to spawner
        SerializedObject so = new SerializedObject(spawner);
        SerializedProperty prefabProp = so.FindProperty("ballPrefab");
        
        if (prefabProp != null)
        {
            prefabProp.objectReferenceValue = ballPrefab;
            so.ApplyModifiedProperties();
            
            Debug.Log($"✅ Assigned Ball2D prefab to {spawner.name}");
            
            EditorUtility.DisplayDialog(
                "Success!", 
                $"Ball2D prefab assigned to BallSpawner!\n\nNow Press Play to test!", 
                "OK"
            );
            
            // Select spawner
            Selection.activeGameObject = spawner.gameObject;
        }
    }

    [MenuItem("Tools/2048 Balls/Quick Fix: Create & Assign Ball Prefab")]
    public static void QuickCreateAndAssign()
    {
        BallPrefabValidator validator = CreateInstance<BallPrefabValidator>();
        validator.CreateAndAssignToSpawner();
    }
}
