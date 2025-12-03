using UnityEngine;
using UnityEditor;

/// <summary>
/// Editor script để tự động gán sprites vào BallData assets
/// </summary>
public class BallDataSpriteSetter : EditorWindow
{
    [MenuItem("Tools/2048 Balls/Auto Assign Ball Sprites")]
    public static void AssignBallSprites()
    {
        // Load tất cả BallData assets
        string[] guids = AssetDatabase.FindAssets("t:BallData", new[] { "Assets/ScriptableObjects/Balls" });
        
        int assignedCount = 0;
        
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            BallData ballData = AssetDatabase.LoadAssetAtPath<BallData>(path);
            
            if (ballData != null)
            {
                // Tìm sprite tương ứng dựa trên value
                string spritePath = $"Assets/Art/Sprites/Balls/ball-{ballData.value}.png";
                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
                
                if (sprite != null)
                {
                    ballData.sprite = sprite;
                    EditorUtility.SetDirty(ballData);
                    assignedCount++;
                    Debug.Log($"✅ Assigned sprite to {ballData.name}: {sprite.name}");
                }
                else
                {
                    Debug.LogWarning($"⚠️ Sprite not found for {ballData.name} at path: {spritePath}");
                }
            }
        }
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log($"<color=green>✅ HOÀN TẤT! Đã gán {assignedCount} sprites vào BallData assets.</color>");
        EditorUtility.DisplayDialog(
            "Auto Assign Complete", 
            $"Đã gán {assignedCount} sprites vào BallData assets!", 
            "OK"
        );
    }
    
    [MenuItem("Tools/2048 Balls/Verify Ball Sprites")]
    public static void VerifyBallSprites()
    {
        string[] guids = AssetDatabase.FindAssets("t:BallData", new[] { "Assets/ScriptableObjects/Balls" });
        
        Debug.Log("=== KIỂM TRA BALLDATA SPRITES ===");
        
        int totalCount = 0;
        int assignedCount = 0;
        
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            BallData ballData = AssetDatabase.LoadAssetAtPath<BallData>(path);
            
            if (ballData != null)
            {
                totalCount++;
                
                if (ballData.sprite != null)
                {
                    assignedCount++;
                    Debug.Log($"✅ {ballData.name} (Value: {ballData.value}) → Sprite: {ballData.sprite.name}");
                }
                else
                {
                    Debug.LogWarning($"❌ {ballData.name} (Value: {ballData.value}) → NO SPRITE!");
                }
            }
        }
        
        Debug.Log($"=== KẾT QUẢ: {assignedCount}/{totalCount} sprites assigned ===");
    }
    
    [MenuItem("Tools/2048 Balls/Reset All Colors to White")]
    public static void ResetAllColorsToWhite()
    {
        string[] guids = AssetDatabase.FindAssets("t:BallData", new[] { "Assets/ScriptableObjects/Balls" });
        
        int resetCount = 0;
        
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            BallData ballData = AssetDatabase.LoadAssetAtPath<BallData>(path);
            
            if (ballData != null)
            {
                ballData.color = Color.white;
                EditorUtility.SetDirty(ballData);
                resetCount++;
            }
        }
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log($"<color=green>✅ Reset {resetCount} BallData colors to WHITE (255,255,255,255)</color>");
        EditorUtility.DisplayDialog(
            "Reset Colors Complete", 
            $"Đã reset {resetCount} BallData colors thành màu trắng!\n\nSprites giờ sẽ hiển thị đúng màu gốc.", 
            "OK"
        );
    }
    
    [MenuItem("Tools/2048 Balls/Set Default Collider Settings")]
    public static void SetDefaultColliderSettings()
    {
        string[] guids = AssetDatabase.FindAssets("t:BallData", new[] { "Assets/ScriptableObjects/Balls" });
        
        int updatedCount = 0;
        
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            BallData ballData = AssetDatabase.LoadAssetAtPath<BallData>(path);
            
            if (ballData != null)
            {
                // Set default collider settings
                ballData.colliderRadiusMultiplier = 0.9f;  // 90% - sát vừa
                ballData.colliderRadiusAbsolute = 0f;      // Không dùng absolute
                
                EditorUtility.SetDirty(ballData);
                updatedCount++;
            }
        }
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log($"<color=green>✅ Set default collider settings cho {updatedCount} BallData (Multiplier = 0.9)</color>");
        EditorUtility.DisplayDialog(
            "Default Settings Applied", 
            $"Đã set collider settings cho {updatedCount} BallData:\n\n" +
            "• Collider Radius Multiplier: 0.9 (90%)\n" +
            "• Collider Radius Absolute: 0 (disabled)\n\n" +
            "Bây giờ bạn có thể tùy chỉnh từng BallData trong Inspector!", 
            "OK"
        );
    }
    
    [MenuItem("Tools/2048 Balls/Enable Rolling (All Balls)")]
    public static void EnableRollingAllBalls()
    {
        string[] guids = AssetDatabase.FindAssets("t:BallData", new[] { "Assets/ScriptableObjects/Balls" });
        
        int updatedCount = 0;
        
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            BallData ballData = AssetDatabase.LoadAssetAtPath<BallData>(path);
            
            if (ballData != null)
            {
                ballData.allowRolling = true;
                ballData.angularDrag = 1.5f;  // Giảm xoay vừa phải
                
                EditorUtility.SetDirty(ballData);
                updatedCount++;
            }
        }
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log($"<color=green>✅ Enabled rolling cho {updatedCount} balls</color>");
        EditorUtility.DisplayDialog(
            "Rolling Enabled!", 
            $"Đã bật ROLLING cho {updatedCount} balls!\n\n" +
            "• Allow Rolling: TRUE\n" +
            "• Angular Drag: 1.5\n\n" +
            "Ball giờ sẽ lăn tự nhiên khi va chạm!", 
            "OK"
        );
    }
    
    [MenuItem("Tools/2048 Balls/Disable Rolling (All Balls)")]
    public static void DisableRollingAllBalls()
    {
        string[] guids = AssetDatabase.FindAssets("t:BallData", new[] { "Assets/ScriptableObjects/Balls" });
        
        int updatedCount = 0;
        
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            BallData ballData = AssetDatabase.LoadAssetAtPath<BallData>(path);
            
            if (ballData != null)
            {
                ballData.allowRolling = false;
                ballData.angularDrag = 0f;
                
                EditorUtility.SetDirty(ballData);
                updatedCount++;
            }
        }
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log($"<color=yellow>⚠️ Disabled rolling cho {updatedCount} balls</color>");
        EditorUtility.DisplayDialog(
            "Rolling Disabled!", 
            $"Đã tắt ROLLING cho {updatedCount} balls!\n\n" +
            "• Allow Rolling: FALSE\n" +
            "• Angular Drag: 0\n\n" +
            "Ball giờ sẽ KHÔNG lăn (số luôn thẳng).", 
            "OK"
        );
    }
}
