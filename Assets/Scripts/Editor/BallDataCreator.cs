using UnityEngine;
using UnityEditor;
using System.IO;

/// <summary>
/// Editor utility để tạo BallData assets tự động
/// </summary>
public class BallDataCreator : EditorWindow
{
    private static readonly int[] ballValues = { 2, 4, 8, 16, 32, 64, 128, 256, 512, 1024, 2048 };
    
    private string outputPath = "Assets/ScriptableObjects/Balls";
    private bool overwriteExisting = false;

    [MenuItem("Tools/2048 Balls/Create All BallData Assets")]
    public static void ShowWindow()
    {
        BallDataCreator window = GetWindow<BallDataCreator>("BallData Creator");
        window.minSize = new Vector2(400, 200);
        window.Show();
    }

    [MenuItem("Tools/2048 Balls/Quick Create BallData (Default Settings)")]
    public static void QuickCreate()
    {
        CreateAllBallDataAssets("Assets/ScriptableObjects/Balls", false);
    }

    private void OnGUI()
    {
        GUILayout.Label("BallData Asset Creator", EditorStyles.boldLabel);
        GUILayout.Space(10);

        EditorGUILayout.HelpBox(
            "This tool will create BallData ScriptableObject assets for all ball values (2, 4, 8, ..., 2048).\n\n" +
            "Each asset will have default colors, scales, and properties based on its value.",
            MessageType.Info
        );

        GUILayout.Space(10);

        // Output path
        GUILayout.Label("Output Path:", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();
        outputPath = EditorGUILayout.TextField(outputPath);
        if (GUILayout.Button("Browse", GUILayout.Width(70)))
        {
            string path = EditorUtility.OpenFolderPanel("Select Output Folder", "Assets", "");
            if (!string.IsNullOrEmpty(path))
            {
                if (path.StartsWith(Application.dataPath))
                {
                    outputPath = "Assets" + path.Substring(Application.dataPath.Length);
                }
            }
        }
        EditorGUILayout.EndHorizontal();

        GUILayout.Space(10);

        // Options
        overwriteExisting = EditorGUILayout.Toggle("Overwrite Existing", overwriteExisting);

        GUILayout.Space(20);

        // Preview
        GUILayout.Label("Will Create:", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical("box");
        foreach (int value in ballValues)
        {
            string assetName = $"Ball_{value:D4}.asset";
            string fullPath = Path.Combine(outputPath, assetName);
            
            bool exists = File.Exists(fullPath);
            Color originalColor = GUI.color;
            
            if (exists && !overwriteExisting)
            {
                GUI.color = Color.yellow;
                GUILayout.Label($"  ⚠ {assetName} (already exists, will skip)");
            }
            else if (exists && overwriteExisting)
            {
                GUI.color = Color.red;
                GUILayout.Label($"  ✓ {assetName} (will overwrite)");
            }
            else
            {
                GUI.color = Color.green;
                GUILayout.Label($"  ✓ {assetName} (new)");
            }
            
            GUI.color = originalColor;
        }
        EditorGUILayout.EndVertical();

        GUILayout.Space(20);

        // Create button
        GUI.enabled = !string.IsNullOrEmpty(outputPath);
        if (GUILayout.Button("Create All BallData Assets", GUILayout.Height(40)))
        {
            CreateAllBallDataAssets(outputPath, overwriteExisting);
            Close();
        }
        GUI.enabled = true;
    }

    private static void CreateAllBallDataAssets(string path, bool overwrite)
    {
        // Ensure directory exists
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
            Debug.Log($"Created directory: {path}");
        }

        int created = 0;
        int skipped = 0;
        int updated = 0;

        foreach (int value in ballValues)
        {
            string assetName = $"Ball_{value:D4}.asset";
            string assetPath = Path.Combine(path, assetName);

            // Check if exists
            bool exists = File.Exists(assetPath);

            if (exists && !overwrite)
            {
                Debug.Log($"Skipped (already exists): {assetPath}");
                skipped++;
                continue;
            }

            // Create or load asset
            BallData data;
            
            if (exists)
            {
                data = AssetDatabase.LoadAssetAtPath<BallData>(assetPath);
                updated++;
            }
            else
            {
                data = ScriptableObject.CreateInstance<BallData>();
                created++;
            }

            // Set properties
            data.value = value;
            data.color = GetDefaultColor(value);
            data.scale = GetDefaultScale(value);
            data.hasGlow = value >= 128;
            data.glowIntensity = value >= 128 ? 0.5f : 0f;
            data.glowColor = data.color;
            data.hasTrail = value >= 512;
            data.trailColor = data.color;
            data.trailWidth = 0.2f;
            data.trailTime = 0.3f;
            
            // Physics
            data.bounciness = 0.3f;
            data.friction = 0.3f;
            data.mass = value / 4f;

            // Effects
            data.mergeParticleCount = Mathf.Min(30 + (value / 10), 100);
            data.mergeParticleSize = 0.2f + (value / 1000f);
            data.impactParticleCount = 10;
            data.spawnAnimationDuration = 0.2f;
            data.mergeAnimationDuration = 0.3f;

            // Save
            if (exists)
            {
                EditorUtility.SetDirty(data);
            }
            else
            {
                AssetDatabase.CreateAsset(data, assetPath);
            }

            Debug.Log($"Created/Updated: {assetPath}");
        }

        // Refresh
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // Show results
        string message = $"BallData Creation Complete!\n\n" +
                        $"Created: {created}\n" +
                        $"Updated: {updated}\n" +
                        $"Skipped: {skipped}\n" +
                        $"Total: {ballValues.Length}";

        EditorUtility.DisplayDialog("Success", message, "OK");
        Debug.Log(message);
    }

    private static Color GetDefaultColor(int value)
    {
        switch (value)
        {
            case 2:    return new Color(0.53f, 0.81f, 0.92f); // Light Blue
            case 4:    return new Color(0.25f, 0.41f, 0.88f); // Royal Blue
            case 8:    return new Color(0.20f, 0.80f, 0.20f); // Lime Green
            case 16:   return new Color(1.00f, 0.84f, 0.00f); // Gold
            case 32:   return new Color(1.00f, 0.55f, 0.00f); // Orange
            case 64:   return new Color(1.00f, 0.00f, 0.00f); // Red
            case 128:  return new Color(0.58f, 0.44f, 0.86f); // Purple
            case 256:  return new Color(1.00f, 0.08f, 0.58f); // Pink
            case 512:  return new Color(0.00f, 1.00f, 1.00f); // Cyan
            case 1024: return new Color(1.00f, 0.84f, 0.00f); // Gold
            case 2048: return Color.white;                      // White
            default:   return Color.magenta;                    // Debug color
        }
    }

    private static float GetDefaultScale(int value)
    {
        // Scale increases with value
        // log2(2) = 1, log2(2048) = 11
        float logValue = Mathf.Log(value, 2);
        return 0.5f + (logValue - 1) * 0.05f;
    }
}

/// <summary>
/// Custom Create Asset Menu for BallData
/// </summary>
public class BallDataAssetCreator
{
    [MenuItem("Assets/Create/2048 Balls/Ball Data")]
    public static void CreateBallDataAsset()
    {
        BallData asset = ScriptableObject.CreateInstance<BallData>();
        
        // Default values
        asset.value = 2;
        asset.color = new Color(0.53f, 0.81f, 0.92f);
        asset.scale = 0.5f;
        asset.bounciness = 0.3f;
        asset.friction = 0.3f;
        asset.mass = 0.5f;

        string path = AssetDatabase.GetAssetPath(Selection.activeObject);
        if (string.IsNullOrEmpty(path))
        {
            path = "Assets";
        }
        else if (Path.GetExtension(path) != "")
        {
            path = path.Replace(Path.GetFileName(AssetDatabase.GetAssetPath(Selection.activeObject)), "");
        }

        string assetPathAndName = AssetDatabase.GenerateUniqueAssetPath(path + "/NewBallData.asset");

        AssetDatabase.CreateAsset(asset, assetPathAndName);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        EditorUtility.FocusProjectWindow();
        Selection.activeObject = asset;
        
        Debug.Log($"Created BallData asset: {assetPathAndName}");
    }
}
