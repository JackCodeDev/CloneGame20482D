using UnityEngine;
using UnityEditor;
using TMPro;

/// <summary>
/// Editor tool to create Ball2D prefab with all required 2D components
/// </summary>
public class Ball2DPrefabCreator : EditorWindow
{
    [MenuItem("Tools/2048 Balls 2D/Create Ball2D Prefab")]
    public static void CreateBall2DPrefab()
    {
        // Create GameObject
        GameObject ballObj = new GameObject("Ball2D");
        
        // 1. Add Sprite Renderer
        SpriteRenderer spriteRenderer = ballObj.AddComponent<SpriteRenderer>();
        // Use Unity's built-in Circle sprite
        spriteRenderer.sprite = Resources.GetBuiltinResource<Sprite>("UI/Skin/UISprite.psd");
        // Alternative: You can manually assign "Circle" sprite from Unity's default sprites
        spriteRenderer.color = Color.white;
        spriteRenderer.sortingOrder = 10;
        
        // 2. Add Circle Collider 2D
        CircleCollider2D collider = ballObj.AddComponent<CircleCollider2D>();
        collider.radius = 0.5f;
        
        // Create physics material 2D
        PhysicsMaterial2D physicsMat = new PhysicsMaterial2D("Ball2DPhysics");
        physicsMat.friction = 0.3f;
        physicsMat.bounciness = 0.3f;
        
        // Save physics material
        string physMatDir = "Assets/Physics2D";
        if (!System.IO.Directory.Exists(physMatDir))
        {
            System.IO.Directory.CreateDirectory(physMatDir);
        }
        
        string physMatPath = $"{physMatDir}/Ball2D_Physics.physicsMaterial2D";
        AssetDatabase.CreateAsset(physicsMat, physMatPath);
        AssetDatabase.SaveAssets();
        
        collider.sharedMaterial = physicsMat;
        
        // 3. Add Rigidbody 2D
        Rigidbody2D rb = ballObj.AddComponent<Rigidbody2D>();
        rb.mass = 1f;
        rb.gravityScale = 1f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        
        // 4. Add Ball2D Script
        ballObj.AddComponent<Ball2D>();
        
        // 5. Create Number Display Canvas
        GameObject canvasObj = new GameObject("NumberCanvas");
        canvasObj.transform.SetParent(ballObj.transform);
        canvasObj.transform.localPosition = Vector3.zero;
        
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        
        RectTransform canvasRect = canvasObj.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(1, 1);
        canvasObj.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
        
        // 6. Create Number Text
        GameObject textObj = new GameObject("NumberText");
        textObj.transform.SetParent(canvasObj.transform);
        textObj.transform.localPosition = Vector3.zero;
        
        TextMeshProUGUI textMesh = textObj.AddComponent<TextMeshProUGUI>();
        textMesh.text = "2";
        textMesh.fontSize = 72;
        textMesh.alignment = TextAlignmentOptions.Center;
        textMesh.color = Color.white;
        textMesh.fontStyle = FontStyles.Bold;
        textMesh.enableWordWrapping = false;
        
        // Add outline
        textMesh.outlineWidth = 0.2f;
        textMesh.outlineColor = Color.black;
        
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        textRect.anchoredPosition = Vector2.zero;
        
        // Set scale and layer
        ballObj.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
        ballObj.layer = LayerMask.NameToLayer("Default");
        ballObj.tag = "Ball";
        
        // Ensure Prefabs folder exists
        string prefabDir = "Assets/Prefabs/Balls";
        if (!System.IO.Directory.Exists(prefabDir))
        {
            System.IO.Directory.CreateDirectory(prefabDir);
        }
        
        // Save as Prefab
        string prefabPath = $"{prefabDir}/Ball2D.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(ballObj, prefabPath);
        
        // Cleanup scene object
        DestroyImmediate(ballObj);
        
        // Select prefab
        Selection.activeObject = prefab;
        EditorGUIUtility.PingObject(prefab);
        
        AssetDatabase.Refresh();
        
        EditorUtility.DisplayDialog(
            "Success!",
            $"Ball2D prefab created successfully!\n\n" +
            $"Path: {prefabPath}\n\n" +
            "✓ Sprite Renderer\n" +
            "✓ Circle Collider 2D\n" +
            "✓ Rigidbody 2D (Freeze Rotation)\n" +
            "✓ Ball2D script\n" +
            "✓ Number display canvas\n" +
            "✓ TextMeshPro text\n\n" +
            "Next: Assign this prefab to BallSpawner!",
            "OK"
        );
        
        Debug.Log($"<color=green>✓ Ball2D prefab created: {prefabPath}</color>");
    }
}
