using UnityEngine;
using UnityEditor;
using System.IO;

/// <summary>
/// Editor utility để tạo VFX prefabs tự động
/// </summary>
public class VFXPrefabCreator : EditorWindow
{
    private const string VFX_PATH = "Assets/Prefabs/VFX";
    private const string MATERIALS_PATH = "Assets/Art/Materials/VFX";

    [MenuItem("Tools/2048 Balls/Create All VFX Prefabs")]
    public static void CreateAllVFXPrefabs()
    {
        // Ensure directories exist
        EnsureDirectories();

        int created = 0;

        // Create each VFX
        if (CreateMergeParticles()) created++;
        if (CreateSpawnSparkles()) created++;
        if (CreateImpactDust()) created++;
        if (CreateShockwave()) created++;

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog(
            "VFX Creation Complete",
            $"Created {created} VFX prefab(s)!\n\n" +
            "✓ MergeParticles.prefab\n" +
            "✓ SpawnSparkles.prefab\n" +
            "✓ ImpactDust.prefab\n" +
            "✓ Shockwave.prefab\n\n" +
            $"Location: {VFX_PATH}/",
            "OK"
        );

        Debug.Log($"Created {created} VFX prefabs in {VFX_PATH}/");
    }

    [MenuItem("Tools/2048 Balls/VFX/Create Merge Particles")]
    public static bool CreateMergeParticles()
    {
        string prefabPath = Path.Combine(VFX_PATH, "MergeParticles.prefab");

        GameObject vfxObj = new GameObject("MergeParticles");
        ParticleSystem ps = vfxObj.AddComponent<ParticleSystem>();

        // Main Module
        var main = ps.main;
        main.duration = 1f;
        main.loop = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 1f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 5f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.3f);
        main.startColor = Color.white;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.playOnAwake = false;
        main.maxParticles = 100;

        // Emission Module
        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] {
            new ParticleSystem.Burst(0f, 30, 50)
        });

        // Shape Module (Sphere)
        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.5f;
        shape.radiusThickness = 1f;

        // Color over Lifetime (Fade out)
        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(Color.white, 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLifetime.color = gradient;

        // Size over Lifetime
        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve sizeCurve = new AnimationCurve();
        sizeCurve.AddKey(0f, 1f);
        sizeCurve.AddKey(1f, 0f);
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

        // Renderer
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.material = GetOrCreateParticleMaterial("Particle_Additive");

        // Save prefab
        SavePrefab(vfxObj, prefabPath);
        DestroyImmediate(vfxObj);

        Debug.Log($"Created: {prefabPath}");
        return true;
    }

    [MenuItem("Tools/2048 Balls/VFX/Create Spawn Sparkles")]
    public static bool CreateSpawnSparkles()
    {
        string prefabPath = Path.Combine(VFX_PATH, "SpawnSparkles.prefab");

        GameObject vfxObj = new GameObject("SpawnSparkles");
        ParticleSystem ps = vfxObj.AddComponent<ParticleSystem>();

        // Main Module
        var main = ps.main;
        main.duration = 0.5f;
        main.loop = false;
        main.startLifetime = 0.8f;
        main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 6f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.2f);
        main.startColor = new Color(1f, 0.9f, 0.3f, 1f); // Yellow sparkles
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.playOnAwake = false;

        // Emission Module
        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] {
            new ParticleSystem.Burst(0f, 15, 25)
        });

        // Shape Module (Cone pointing up)
        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 15f;
        shape.radius = 0.1f;
        shape.rotation = new Vector3(-90f, 0f, 0f); // Point upward

        // Velocity over Lifetime (gravity)
        var velocityOverLifetime = ps.velocityOverLifetime;
        velocityOverLifetime.enabled = true;
        velocityOverLifetime.y = new ParticleSystem.MinMaxCurve(-5f);

        // Color over Lifetime
        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(new Color(1f, 1f, 0.5f), 0f),
                new GradientColorKey(new Color(1f, 0.5f, 0f), 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLifetime.color = gradient;

        // Renderer
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.material = GetOrCreateParticleMaterial("Particle_Additive");

        SavePrefab(vfxObj, prefabPath);
        DestroyImmediate(vfxObj);

        Debug.Log($"Created: {prefabPath}");
        return true;
    }

    [MenuItem("Tools/2048 Balls/VFX/Create Impact Dust")]
    public static bool CreateImpactDust()
    {
        string prefabPath = Path.Combine(VFX_PATH, "ImpactDust.prefab");

        GameObject vfxObj = new GameObject("ImpactDust");
        ParticleSystem ps = vfxObj.AddComponent<ParticleSystem>();

        // Main Module
        var main = ps.main;
        main.duration = 0.3f;
        main.loop = false;
        main.startLifetime = 0.5f;
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 2f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.15f);
        main.startColor = new Color(0.8f, 0.8f, 0.8f, 0.5f); // Gray dust
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.playOnAwake = false;

        // Emission Module
        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] {
            new ParticleSystem.Burst(0f, 10, 15)
        });

        // Shape Module (Hemisphere)
        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Hemisphere;
        shape.radius = 0.3f;

        // Color over Lifetime
        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(Color.gray, 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(0.5f, 0f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLifetime.color = gradient;

        // Size over Lifetime
        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve sizeCurve = new AnimationCurve();
        sizeCurve.AddKey(0f, 0.5f);
        sizeCurve.AddKey(0.5f, 1f);
        sizeCurve.AddKey(1f, 0f);
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

        // Renderer
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.material = GetOrCreateParticleMaterial("Particle_Soft");

        SavePrefab(vfxObj, prefabPath);
        DestroyImmediate(vfxObj);

        Debug.Log($"Created: {prefabPath}");
        return true;
    }

    [MenuItem("Tools/2048 Balls/VFX/Create Shockwave")]
    public static bool CreateShockwave()
    {
        string prefabPath = Path.Combine(VFX_PATH, "Shockwave.prefab");

        GameObject vfxObj = new GameObject("Shockwave");

        // Create quad mesh
        MeshFilter meshFilter = vfxObj.AddComponent<MeshFilter>();
        meshFilter.sharedMesh = CreateQuadMesh();

        // Add renderer
        MeshRenderer renderer = vfxObj.AddComponent<MeshRenderer>();
        renderer.material = GetOrCreateShockwaveMaterial();

        // Rotate to horizontal (XZ plane)
        vfxObj.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

        // Add shockwave animation script
        // Note: This will be animated in code (VFXManager.AnimateShockwave)

        SavePrefab(vfxObj, prefabPath);
        DestroyImmediate(vfxObj);

        Debug.Log($"Created: {prefabPath}");
        return true;
    }

    #region Helper Methods
    private static void EnsureDirectories()
    {
        if (!Directory.Exists(VFX_PATH))
        {
            Directory.CreateDirectory(VFX_PATH);
        }

        if (!Directory.Exists(MATERIALS_PATH))
        {
            Directory.CreateDirectory(MATERIALS_PATH);
        }

        AssetDatabase.Refresh();
    }

    private static void SavePrefab(GameObject obj, string path)
    {
        // Check if exists
        if (File.Exists(path))
        {
            // Overwrite
            GameObject existingPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existingPrefab != null)
            {
                PrefabUtility.SaveAsPrefabAsset(obj, path);
                return;
            }
        }

        // Create new
        PrefabUtility.SaveAsPrefabAsset(obj, path);
    }

    private static Material GetOrCreateParticleMaterial(string name)
    {
        string matPath = Path.Combine(MATERIALS_PATH, $"{name}.mat");

        // Try load existing
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);

        if (mat != null)
            return mat;

        // Create new
        mat = new Material(Shader.Find("Particles/Standard Unlit"));
        mat.name = name;

        if (name.Contains("Additive"))
        {
            mat.SetFloat("_BlendMode", 1); // Additive
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.One);
        }
        else if (name.Contains("Soft"))
        {
            mat.SetFloat("_BlendMode", 0); // Alpha blend
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        }

        mat.SetColor("_Color", Color.white);
        mat.EnableKeyword("_ALPHATEST_ON");
        mat.renderQueue = 3000; // Transparent

        AssetDatabase.CreateAsset(mat, matPath);

        return mat;
    }

    private static Material GetOrCreateShockwaveMaterial()
    {
        string matPath = Path.Combine(MATERIALS_PATH, "Shockwave.mat");

        Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);

        if (mat != null)
            return mat;

        // Create additive material
        mat = new Material(Shader.Find("Particles/Standard Unlit"));
        mat.name = "Shockwave";
        mat.SetFloat("_BlendMode", 1); // Additive
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.One);
        mat.SetColor("_Color", new Color(1f, 1f, 1f, 0.5f));
        mat.renderQueue = 3000;

        AssetDatabase.CreateAsset(mat, matPath);

        return mat;
    }

    private static Mesh CreateQuadMesh()
    {
        Mesh mesh = new Mesh();
        mesh.name = "Quad";

        // Vertices
        Vector3[] vertices = new Vector3[4]
        {
            new Vector3(-0.5f, -0.5f, 0),
            new Vector3(0.5f, -0.5f, 0),
            new Vector3(-0.5f, 0.5f, 0),
            new Vector3(0.5f, 0.5f, 0)
        };

        // Triangles
        int[] triangles = new int[6]
        {
            0, 2, 1,
            2, 3, 1
        };

        // UVs
        Vector2[] uvs = new Vector2[4]
        {
            new Vector2(0, 0),
            new Vector2(1, 0),
            new Vector2(0, 1),
            new Vector2(1, 1)
        };

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        mesh.RecalculateNormals();

        return mesh;
    }
    #endregion
}
