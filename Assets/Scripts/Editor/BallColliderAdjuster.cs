using UnityEngine;
using UnityEditor;

/// <summary>
/// Tool để điều chỉnh CircleCollider2D radius cho Ball prefab
/// Giúp các ball sát nhau hơn, không có khoảng trống
/// </summary>
public class BallColliderAdjuster : EditorWindow
{
    private GameObject ballPrefab;
    private float colliderRadius = 0.38f;
    private bool applyToAllBalls = true;
    
    [MenuItem("Tools/2048 Balls/Adjust Ball Collider")]
    public static void ShowWindow()
    {
        BallColliderAdjuster window = GetWindow<BallColliderAdjuster>("Ball Collider Adjuster");
        window.minSize = new Vector2(400, 300);
        window.Show();
    }
    
    private void OnGUI()
    {
        GUILayout.Label("ĐIỀU CHỈNH COLLIDER CHO BALL", EditorStyles.boldLabel);
        GUILayout.Space(10);
        
        EditorGUILayout.HelpBox(
            "Giảm Collider Radius để các ball sát nhau hơn.\n" +
            "Radius nhỏ hơn = ball gần nhau, không có khoảng trống.\n\n" +
            "KHUYẾN NGHỊ:\n" +
            "• Visual radius: ~0.40-0.45 (sprite size)\n" +
            "• Collider radius: 0.35-0.40 (nhỏ hơn 5-10%)\n" +
            "• Thử nghiệm để tìm giá trị tốt nhất!", 
            MessageType.Info
        );
        
        GUILayout.Space(10);
        
        // Ball Prefab
        ballPrefab = EditorGUILayout.ObjectField(
            "Ball Prefab", 
            ballPrefab, 
            typeof(GameObject), 
            false
        ) as GameObject;
        
        GUILayout.Space(5);
        
        // Collider Radius Slider
        GUILayout.Label("Collider Radius:");
        colliderRadius = EditorGUILayout.Slider(colliderRadius, 0.2f, 0.6f);
        
        GUILayout.Space(5);
        
        // Current value display
        if (ballPrefab != null)
        {
            CircleCollider2D col = ballPrefab.GetComponent<CircleCollider2D>();
            if (col != null)
            {
                EditorGUILayout.HelpBox(
                    $"Giá trị hiện tại: {col.radius:F3}\n" +
                    $"Giá trị mới: {colliderRadius:F3}\n" +
                    $"Chênh lệch: {(colliderRadius - col.radius):F3}",
                    MessageType.None
                );
            }
        }
        
        GUILayout.Space(10);
        
        // Apply button
        GUI.enabled = ballPrefab != null;
        
        if (GUILayout.Button("✅ Apply Radius to Prefab", GUILayout.Height(40)))
        {
            ApplyRadiusToPrefab();
        }
        
        GUI.enabled = true;
        
        GUILayout.Space(10);
        
        // Quick presets
        GUILayout.Label("QUICK PRESETS:", EditorStyles.boldLabel);
        
        EditorGUILayout.BeginHorizontal();
        
        if (GUILayout.Button("Sát Nhất\n(0.35)"))
        {
            colliderRadius = 0.35f;
        }
        
        if (GUILayout.Button("Sát Vừa\n(0.38)"))
        {
            colliderRadius = 0.38f;
        }
        
        if (GUILayout.Button("Bình Thường\n(0.40)"))
        {
            colliderRadius = 0.40f;
        }
        
        if (GUILayout.Button("Rộng\n(0.45)"))
        {
            colliderRadius = 0.45f;
        }
        
        EditorGUILayout.EndHorizontal();
        
        GUILayout.Space(10);
        
        // Auto-load button
        if (GUILayout.Button("🔍 Auto Load Ball2D Prefab"))
        {
            LoadBallPrefab();
        }
    }
    
    private void ApplyRadiusToPrefab()
    {
        if (ballPrefab == null)
        {
            EditorUtility.DisplayDialog("Error", "Chưa chọn Ball Prefab!", "OK");
            return;
        }
        
        CircleCollider2D col = ballPrefab.GetComponent<CircleCollider2D>();
        
        if (col == null)
        {
            EditorUtility.DisplayDialog("Error", "Ball Prefab không có CircleCollider2D!", "OK");
            return;
        }
        
        float oldRadius = col.radius;
        col.radius = colliderRadius;
        
        // Mark as dirty to save
        EditorUtility.SetDirty(ballPrefab);
        
        // Save
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log($"<color=green>✅ Updated Ball Collider Radius: {oldRadius:F3} → {colliderRadius:F3}</color>");
        
        EditorUtility.DisplayDialog(
            "Success!", 
            $"Đã cập nhật Collider Radius:\n\n" +
            $"Cũ: {oldRadius:F3}\n" +
            $"Mới: {colliderRadius:F3}\n\n" +
            $"Test trong game để xem kết quả!",
            "OK"
        );
    }
    
    private void LoadBallPrefab()
    {
        string[] guids = AssetDatabase.FindAssets("Ball2D t:Prefab", new[] { "Assets/Prefabs/Balls" });
        
        if (guids.Length > 0)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[0]);
            ballPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            
            CircleCollider2D col = ballPrefab.GetComponent<CircleCollider2D>();
            if (col != null)
            {
                colliderRadius = col.radius;
            }
            
            Debug.Log($"✅ Loaded: {path}");
        }
        else
        {
            EditorUtility.DisplayDialog("Not Found", "Không tìm thấy Ball2D prefab!", "OK");
        }
    }
    
    // Menu shortcut
    [MenuItem("Tools/2048 Balls/Quick Fix - Tight Collider")]
    public static void QuickFixTightCollider()
    {
        string[] guids = AssetDatabase.FindAssets("Ball2D t:Prefab", new[] { "Assets/Prefabs/Balls" });
        
        if (guids.Length == 0)
        {
            EditorUtility.DisplayDialog("Error", "Không tìm thấy Ball2D prefab!", "OK");
            return;
        }
        
        string path = AssetDatabase.GUIDToAssetPath(guids[0]);
        GameObject ballPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        
        CircleCollider2D col = ballPrefab.GetComponent<CircleCollider2D>();
        
        if (col == null)
        {
            EditorUtility.DisplayDialog("Error", "Ball2D không có CircleCollider2D!", "OK");
            return;
        }
        
        float oldRadius = col.radius;
        col.radius = 0.38f; // Optimal tight value
        
        EditorUtility.SetDirty(ballPrefab);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log($"<color=green>✅ QUICK FIX: Ball Collider {oldRadius:F3} → 0.38</color>");
        
        EditorUtility.DisplayDialog(
            "Quick Fix Applied!", 
            $"Đã set Collider Radius = 0.38 (Sát Vừa)\n\n" +
            $"Cũ: {oldRadius:F3}\n" +
            $"Mới: 0.38\n\n" +
            $"Ball giờ sẽ sát nhau hơn!",
            "OK"
        );
    }
}
