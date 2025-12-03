using UnityEngine;
using UnityEditor;
using System.IO;

/// <summary>
/// Editor utility để tạo ball materials tự động
/// </summary>
public class MaterialCreator : EditorWindow
{
    private const string MATERIALS_PATH = "Assets/Art/Materials/Balls";
    private const string BALLDATA_PATH = "Assets/ScriptableObjects/Balls";
    
    private static readonly int[] ballValues = { 2, 4, 8, 16, 32, 64, 128, 256, 512, 1024, 2048 };
    
    private bool assignToBallData = true;
    private bool overwriteExisting = false;

    [MenuItem("Tools/2048 Balls/Create Ball Materials")]
    public static void ShowWindow()
    {
        MaterialCreator window = GetWindow<MaterialCreator>("Material Creator");
        window.minSize = new Vector2(400, 300);
        window.Show();
    }

    [MenuItem("Tools/2048 Balls/Quick Create Ball Materials")]
    public static void QuickCreate()
    {
        CreateAllBallMaterials(true, false);
    }

    private void OnGUI()
    {
        GUILayout.Label("Ball Materials Creator", EditorStyles.boldLabel);
        GUILayout.Space(10);

        EditorGUILayout.HelpBox(
            "This tool will create materials for all ball values (2, 4, 8, ..., 2048).\n\n" +
            "Each material will have:\n" +
            "• Standard shader\n" +
            "• Color from BallData\n" +
            "• Smooth metallic finish\n" +
            "• Emission for high-value balls (>= 128)",
            MessageType.Info
        );

        GUILayout.Space(10);

        // Options
        assignToBallData = EditorGUILayout.Toggle("Assign to BallData", assignToBallData);
        overwriteExisting = EditorGUILayout.Toggle("Overwrite Existing", overwriteExisting);

        GUILayout.Space(10);

        // Preview
        EditorGUILayout.LabelField("Will Create:", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical("box");
        
        foreach (int value in ballValues)
        {
            string matName = $"Ball_{value:D4}.mat";
            string matPath = Path.Combine(MATERIALS_PATH, matName);
            bool exists = File.Exists(matPath);
            
            Color originalColor = GUI.color;
            
            if (exists && !overwriteExisting)
            {
                GUI.color = Color.yellow;
                GUILayout.Label($"  ⚠ {matName} (exists, will skip)");
            }
            else if (exists && overwriteExisting)
            {
                GUI.color = Color.red;
                GUILayout.Label($"  ✓ {matName} (will overwrite)");
            }
            else
            {
                GUI.color = Color.green;
                GUILayout.Label($"  ✓ {matName} (new)");
            }
            
            GUI.color = originalColor;
        }
        
        EditorGUILayout.EndVertical();

        GUILayout.Space(20);

        // Create button
        if (GUILayout.Button("Create All Ball Materials", GUILayout.Height(40)))
        {
            CreateAllBallMaterials(assignToBallData, overwriteExisting);
            Close();
        }
    }

    private static void CreateAllBallMaterials(bool assignToBallData, bool overwrite)
    {
        // Ensure directories exist
        if (!Directory.Exists(MATERIALS_PATH))
        {
            Directory.CreateDirectory(MATERIALS_PATH);
            AssetDatabase.Refresh();
        }

        int created = 0;
        int skipped = 0;
        int updated = 0;

        foreach (int value in ballValues)
        {
            string matName = $"Ball_{value:D4}.mat";
            string matPath = Path.Combine(MATERIALS_PATH, matName);
            
            // Check if exists
            bool exists = File.Exists(matPath);
            
            if (exists && !overwrite)
            {
                Debug.Log($"Skipped (exists): {matPath}");
                skipped++;
                continue;
            }

            // Get BallData for this value
            BallData ballData = LoadBallData(value);
            
            if (ballData == null)
            {
                Debug.LogWarning($"No BallData found for value {value}. Using default colors.");
            }

            // Create or load material
            Material mat;
            
            if (exists)
            {
                mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                updated++;
            }
            else
            {
                mat = new Material(Shader.Find("Standard"));
                created++;
            }

            // Configure material
            ConfigureMaterial(mat, value, ballData);

            // Save material
            if (exists)
            {
                EditorUtility.SetDirty(mat);
            }
            else
            {
                AssetDatabase.CreateAsset(mat, matPath);
            }

            // Assign to BallData
            if (assignToBallData && ballData != null)
            {
                ballData.material = mat;
                EditorUtility.SetDirty(ballData);
            }

            Debug.Log($"Created/Updated material: {matPath}");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // Show results
        string message = $"Ball Materials Creation Complete!\n\n" +
                        $"Created: {created}\n" +
                        $"Updated: {updated}\n" +
                        $"Skipped: {skipped}\n" +
                        $"Total: {ballValues.Length}";

        EditorUtility.DisplayDialog("Success", message, "OK");
        Debug.Log(message);
    }

    private static void ConfigureMaterial(Material mat, int value, BallData ballData)
    {
        mat.name = $"Ball_{value:D4}";

        // Get color
        Color color = ballData != null ? ballData.color : GetDefaultColor(value);

        // Basic properties
        mat.SetColor("_Color", color);
        mat.SetFloat("_Metallic", 0.2f);
        mat.SetFloat("_Glossiness", 0.8f); // Smoothness

        // Check if should have glow (emission)
        bool hasGlow = ballData != null ? ballData.hasGlow : (value >= 128);
        
        if (hasGlow)
        {
            // Enable emission
            mat.EnableKeyword("_EMISSION");
            
            float glowIntensity = ballData != null ? ballData.glowIntensity : 0.5f;
            Color glowColor = ballData != null ? ballData.glowColor : color;
            
            // Set emission color (color * intensity)
            mat.SetColor("_EmissionColor", glowColor * glowIntensity);
        }
        else
        {
            // Disable emission
            mat.DisableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", Color.black);
        }

        // Rendering mode: Opaque
        mat.SetFloat("_Mode", 0); // Opaque
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
        mat.SetInt("_ZWrite", 1);
        mat.DisableKeyword("_ALPHATEST_ON");
        mat.DisableKeyword("_ALPHABLEND_ON");
        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        mat.renderQueue = -1;
    }

    private static BallData LoadBallData(int value)
    {
        string ballDataPath = Path.Combine(BALLDATA_PATH, $"Ball_{value:D4}.asset");
        return AssetDatabase.LoadAssetAtPath<BallData>(ballDataPath);
    }

    private static Color GetDefaultColor(int value)
    {
        // Same colors as in BallDataCreator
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
            default:   return Color.magenta;                    // Debug
        }
    }

    [MenuItem("Tools/2048 Balls/Materials/Create VFX Materials")]
    public static void CreateVFXMaterials()
    {
        string vfxPath = "Assets/Art/Materials/VFX";
        
        if (!Directory.Exists(vfxPath))
        {
            Directory.CreateDirectory(vfxPath);
        }

        int created = 0;

        // Particle Additive Material
        string additivePath = Path.Combine(vfxPath, "Particle_Additive.mat");
        if (!File.Exists(additivePath))
        {
            Material additive = new Material(Shader.Find("Particles/Standard Unlit"));
            additive.name = "Particle_Additive";
            
            // Additive blending
            additive.SetFloat("_BlendMode", 1);
            additive.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            additive.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.One);
            additive.SetInt("_ZWrite", 0);
            additive.EnableKeyword("_ALPHATEST_ON");
            additive.renderQueue = 3000;
            additive.SetColor("_Color", Color.white);
            
            AssetDatabase.CreateAsset(additive, additivePath);
            created++;
        }

        // Particle Soft Material
        string softPath = Path.Combine(vfxPath, "Particle_Soft.mat");
        if (!File.Exists(softPath))
        {
            Material soft = new Material(Shader.Find("Particles/Standard Unlit"));
            soft.name = "Particle_Soft";
            
            // Alpha blending
            soft.SetFloat("_BlendMode", 0);
            soft.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            soft.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            soft.SetInt("_ZWrite", 0);
            soft.renderQueue = 3000;
            soft.SetColor("_Color", Color.white);
            
            AssetDatabase.CreateAsset(soft, softPath);
            created++;
        }

        // Trail Material
        string trailPath = Path.Combine(vfxPath, "Trail_Default.mat");
        if (!File.Exists(trailPath))
        {
            Material trail = new Material(Shader.Find("Particles/Standard Unlit"));
            trail.name = "Trail_Default";
            
            trail.SetFloat("_BlendMode", 1);
            trail.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            trail.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.One);
            trail.SetColor("_Color", Color.white);
            trail.renderQueue = 3000;
            
            AssetDatabase.CreateAsset(trail, trailPath);
            created++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog(
            "VFX Materials Created",
            $"Created {created} VFX material(s):\n\n" +
            "✓ Particle_Additive.mat\n" +
            "✓ Particle_Soft.mat\n" +
            "✓ Trail_Default.mat",
            "OK"
        );

        Debug.Log($"Created {created} VFX materials");
    }

    [MenuItem("Tools/2048 Balls/Materials/Create Container Materials")]
    public static void CreateContainerMaterials()
    {
        string envPath = "Assets/Art/Materials/Environment";
        
        if (!Directory.Exists(envPath))
        {
            Directory.CreateDirectory(envPath);
        }

        int created = 0;

        // Container Wall Material
        string wallPath = Path.Combine(envPath, "Container_Wall.mat");
        if (!File.Exists(wallPath))
        {
            Material wall = new Material(Shader.Find("Standard"));
            wall.name = "Container_Wall";
            wall.SetColor("_Color", new Color(0.8f, 0.8f, 0.8f));
            wall.SetFloat("_Metallic", 0.1f);
            wall.SetFloat("_Glossiness", 0.3f);
            
            AssetDatabase.CreateAsset(wall, wallPath);
            created++;
        }

        // Container Floor Material
        string floorPath = Path.Combine(envPath, "Container_Floor.mat");
        if (!File.Exists(floorPath))
        {
            Material floor = new Material(Shader.Find("Standard"));
            floor.name = "Container_Floor";
            floor.SetColor("_Color", new Color(0.6f, 0.6f, 0.6f));
            floor.SetFloat("_Metallic", 0.0f);
            floor.SetFloat("_Glossiness", 0.2f);
            
            AssetDatabase.CreateAsset(floor, floorPath);
            created++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog(
            "Container Materials Created",
            $"Created {created} container material(s):\n\n" +
            "✓ Container_Wall.mat\n" +
            "✓ Container_Floor.mat",
            "OK"
        );

        Debug.Log($"Created {created} container materials");
    }
}
