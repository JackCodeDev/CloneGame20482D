using UnityEngine;
using UnityEditor;

/// <summary>
/// Tool để fix ball lăn mãi không dừng
/// </summary>
public class BallPhysicsFixer : EditorWindow
{
    [MenuItem("Tools/2048 Balls/Fix Rolling Physics")]
    public static void FixRollingPhysics()
    {
        string[] guids = AssetDatabase.FindAssets("t:BallData", new[] { "Assets/ScriptableObjects/Balls" });
        
        int fixedCount = 0;
        
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            BallData ballData = AssetDatabase.LoadAssetAtPath<BallData>(path);
            
            if (ballData != null)
            {
                // Fix Angular Drag - QUAN TRỌNG!
                ballData.angularDrag = 2.5f;  // Dừng lăn nhanh
                
                // Fix Friction
                ballData.friction = 0.4f;     // Tăng ma sát
                
                // Đảm bảo rolling enabled
                ballData.allowRolling = true;
                
                EditorUtility.SetDirty(ballData);
                fixedCount++;
                
                Debug.Log($"Fixed {ballData.name}: Angular Drag = 2.5, Friction = 0.4");
            }
        }
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log($"<color=green>✅ Fixed {fixedCount} balls - Ball sẽ dừng lăn nhanh hơn!</color>");
        
        EditorUtility.DisplayDialog(
            "Physics Fixed!", 
            $"Đã fix {fixedCount} balls:\n\n" +
            "✅ Angular Drag: 2.5 (dừng lăn nhanh)\n" +
            "✅ Friction: 0.4 (ma sát cao hơn)\n" +
            "✅ Allow Rolling: TRUE\n\n" +
            "Ball giờ sẽ lăn tự nhiên và DỪNG nhanh!", 
            "OK"
        );
    }
    
    [MenuItem("Tools/2048 Balls/Super Sticky Balls (High Friction)")]
    public static void MakeBallsSticky()
    {
        string[] guids = AssetDatabase.FindAssets("t:BallData", new[] { "Assets/ScriptableObjects/Balls" });
        
        int fixedCount = 0;
        
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            BallData ballData = AssetDatabase.LoadAssetAtPath<BallData>(path);
            
            if (ballData != null)
            {
                // SUPER HIGH DRAG - Dừng cực nhanh
                ballData.angularDrag = 5.0f;   // Max
                ballData.friction = 0.8f;      // Rất dính
                ballData.allowRolling = true;
                
                EditorUtility.SetDirty(ballData);
                fixedCount++;
            }
        }
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log($"<color=yellow>⚡ Made {fixedCount} balls SUPER STICKY!</color>");
        
        EditorUtility.DisplayDialog(
            "Super Sticky Balls!", 
            $"Ball giờ sẽ:\n\n" +
            "• Lăn rất ít\n" +
            "• Dừng CỰC NHANH\n" +
            "• Friction cao (dính)\n\n" +
            "Angular Drag: 5.0 (MAX)\n" +
            "Friction: 0.8", 
            "OK"
        );
    }
    
    [MenuItem("Tools/2048 Balls/Balanced Rolling (Recommended)")]
    public static void BalancedRolling()
    {
        string[] guids = AssetDatabase.FindAssets("t:BallData", new[] { "Assets/ScriptableObjects/Balls" });
        
        int fixedCount = 0;
        
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            BallData ballData = AssetDatabase.LoadAssetAtPath<BallData>(path);
            
            if (ballData != null)
            {
                // BALANCED - Vừa phải, tự nhiên
                ballData.angularDrag = 1.8f;   // Cân bằng
                ballData.friction = 0.5f;      // Vừa phải
                ballData.allowRolling = true;
                
                EditorUtility.SetDirty(ballData);
                fixedCount++;
            }
        }
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log($"<color=cyan>⭐ Set {fixedCount} balls to BALANCED physics</color>");
        
        EditorUtility.DisplayDialog(
            "Balanced Physics!", 
            $"⭐ KHUYẾN NGHỊ - Cài đặt cân bằng:\n\n" +
            "✅ Angular Drag: 1.8\n" +
            "✅ Friction: 0.5\n" +
            "✅ Allow Rolling: TRUE\n\n" +
            "Ball lăn tự nhiên và dừng vừa phải!", 
            "OK"
        );
    }
}
