using UnityEngine;
using UnityEditor;
using System.IO;

/// <summary>
/// Editor utility để tạo GameSettings asset
/// </summary>
public class GameSettingsCreator
{
    private const string DEFAULT_PATH = "Assets/ScriptableObjects/Settings";
    private const string ASSET_NAME = "GameSettings.asset";

    [MenuItem("Tools/2048 Balls/Create GameSettings Asset")]
    public static void CreateGameSettingsAsset()
    {
        // Ensure directory exists
        if (!Directory.Exists(DEFAULT_PATH))
        {
            Directory.CreateDirectory(DEFAULT_PATH);
            Debug.Log($"Created directory: {DEFAULT_PATH}");
        }

        string fullPath = Path.Combine(DEFAULT_PATH, ASSET_NAME);

        // Check if already exists
        if (File.Exists(fullPath))
        {
            bool overwrite = EditorUtility.DisplayDialog(
                "GameSettings Already Exists",
                $"A GameSettings asset already exists at:\n{fullPath}\n\nDo you want to overwrite it?",
                "Overwrite",
                "Cancel"
            );

            if (!overwrite)
            {
                // Select existing asset
                GameSettings existing = AssetDatabase.LoadAssetAtPath<GameSettings>(fullPath);
                Selection.activeObject = existing;
                EditorGUIUtility.PingObject(existing);
                Debug.Log("Using existing GameSettings asset");
                return;
            }
        }

        // Create asset
        GameSettings settings = ScriptableObject.CreateInstance<GameSettings>();

        // Set default values (already set in GameSettings.cs, but we can override here if needed)
        ConfigureDefaultSettings(settings);

        // Save asset
        AssetDatabase.CreateAsset(settings, fullPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // Select and ping
        Selection.activeObject = settings;
        EditorGUIUtility.PingObject(settings);

        // Show success message
        EditorUtility.DisplayDialog(
            "Success",
            $"GameSettings asset created successfully at:\n{fullPath}\n\n" +
            "You can now edit the settings in the Inspector.",
            "OK"
        );

        Debug.Log($"Created GameSettings asset: {fullPath}");
    }

    [MenuItem("Tools/2048 Balls/Validate GameSettings")]
    public static void ValidateGameSettings()
    {
        string fullPath = Path.Combine(DEFAULT_PATH, ASSET_NAME);

        if (!File.Exists(fullPath))
        {
            EditorUtility.DisplayDialog(
                "GameSettings Not Found",
                $"No GameSettings asset found at:\n{fullPath}\n\n" +
                "Create one using:\nTools → 2048 Balls → Create GameSettings Asset",
                "OK"
            );
            return;
        }

        GameSettings settings = AssetDatabase.LoadAssetAtPath<GameSettings>(fullPath);

        if (settings == null)
        {
            EditorUtility.DisplayDialog(
                "Error",
                "Failed to load GameSettings asset!",
                "OK"
            );
            return;
        }

        // Validate
        bool valid = settings.ValidateSettings();

        if (valid)
        {
            EditorUtility.DisplayDialog(
                "Validation Success",
                "GameSettings is valid!\n\n✓ All settings are correct.",
                "OK"
            );
        }
        else
        {
            EditorUtility.DisplayDialog(
                "Validation Failed",
                "GameSettings has some issues!\n\nCheck the Console for details.",
                "OK"
            );
        }
    }

    [MenuItem("Tools/2048 Balls/Apply GameSettings to Project")]
    public static void ApplyGameSettings()
    {
        string fullPath = Path.Combine(DEFAULT_PATH, ASSET_NAME);

        if (!File.Exists(fullPath))
        {
            EditorUtility.DisplayDialog(
                "GameSettings Not Found",
                "Please create GameSettings asset first!",
                "OK"
            );
            return;
        }

        GameSettings settings = AssetDatabase.LoadAssetAtPath<GameSettings>(fullPath);

        if (settings == null)
        {
            EditorUtility.DisplayDialog(
                "Error",
                "Failed to load GameSettings!",
                "OK"
            );
            return;
        }

        // Apply physics settings
        settings.ApplyPhysicsSettings();

        // Apply performance settings
        settings.ApplyPerformanceSettings();

        EditorUtility.DisplayDialog(
            "Success",
            "GameSettings applied to project!\n\n" +
            "✓ Physics settings applied\n" +
            "✓ Performance settings applied",
            "OK"
        );
    }

    private static void ConfigureDefaultSettings(GameSettings settings)
    {
        // Settings are already configured with default values in GameSettings.cs
        // This method can be used to override or add additional configuration

        Debug.Log("GameSettings configured with default values");
    }
}

/// <summary>
/// Custom editor for GameSettings
/// </summary>
[CustomEditor(typeof(GameSettings))]
public class GameSettingsEditor : Editor
{
    private SerializedProperty spawnProbabilities;
    private SerializedProperty spawnValues;
    private SerializedProperty difficultyTiers;
    private SerializedProperty milestoneBonuses;

    private void OnEnable()
    {
        spawnProbabilities = serializedObject.FindProperty("spawnProbabilities");
        spawnValues = serializedObject.FindProperty("spawnValues");
        difficultyTiers = serializedObject.FindProperty("difficultyTiers");
        milestoneBonuses = serializedObject.FindProperty("milestoneBonuses");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        GameSettings settings = (GameSettings)target;

        // Header
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("2048 Balls - Game Settings", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Centralized game configuration. Edit values here and they will be used throughout the game.",
            MessageType.Info
        );
        EditorGUILayout.Space();

        // Draw default inspector
        DrawDefaultInspector();

        EditorGUILayout.Space(10);

        // Validation section
        EditorGUILayout.LabelField("Validation", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Validate Settings"))
        {
            bool valid = settings.ValidateSettings();
            
            if (valid)
            {
                EditorUtility.DisplayDialog("Validation", "✓ All settings are valid!", "OK");
            }
            else
            {
                EditorUtility.DisplayDialog("Validation", "⚠ Some settings have issues. Check Console.", "OK");
            }
        }

        if (GUILayout.Button("Apply to Project"))
        {
            settings.ApplyPhysicsSettings();
            settings.ApplyPerformanceSettings();
            EditorUtility.DisplayDialog("Success", "Settings applied to project!", "OK");
        }

        EditorGUILayout.EndHorizontal();

        // Quick info
        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Quick Info", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical("box");
        
        EditorGUILayout.LabelField($"Difficulty Tiers: {settings.difficultyTiers.Length}");
        EditorGUILayout.LabelField($"Milestones: {settings.milestoneBonuses.Length}");
        EditorGUILayout.LabelField($"Max Active Balls: {settings.maxActiveBalls}");
        EditorGUILayout.LabelField($"Target FPS: {settings.targetFrameRate}");
        
        EditorGUILayout.EndVertical();

        serializedObject.ApplyModifiedProperties();
    }
}
