using UnityEngine;
using UnityEditor;

/// <summary>
/// Tool tạo Drop Indicator với nhiều style khác nhau
/// </summary>
public class DropIndicatorCreator : EditorWindow
{
    private enum IndicatorStyle
    {
        SimpleCircle,
        PulsingRing,
        TargetCrosshair,
        Arrow,
        Ripple
    }

    private IndicatorStyle selectedStyle = IndicatorStyle.PulsingRing;
    private Color indicatorColor = new Color(1f, 1f, 1f, 0.6f);
    private float indicatorSize = 0.8f;
    private float groundY = -4f;
    private bool autoAssign = true;

    [MenuItem("Tools/2048 Balls/Create Drop Indicator")]
    public static void ShowWindow()
    {
        DropIndicatorCreator window = GetWindow<DropIndicatorCreator>("Drop Indicator Creator");
        window.minSize = new Vector2(400, 500);
        window.Show();
    }

    private void OnGUI()
    {
        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("DROP INDICATOR CREATOR", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Tạo Drop Indicator với style khác nhau cho BallDropController", MessageType.Info);
        EditorGUILayout.Space(10);

        // Style selection
        EditorGUILayout.LabelField("Indicator Style:", EditorStyles.boldLabel);
        selectedStyle = (IndicatorStyle)EditorGUILayout.EnumPopup("Style:", selectedStyle);
        
        // Show preview description
        EditorGUILayout.Space(5);
        ShowStyleDescription(selectedStyle);
        EditorGUILayout.Space(10);

        // Settings
        EditorGUILayout.LabelField("Settings:", EditorStyles.boldLabel);
        indicatorColor = EditorGUILayout.ColorField("Color:", indicatorColor);
        indicatorSize = EditorGUILayout.Slider("Size:", indicatorSize, 0.3f, 2f);
        groundY = EditorGUILayout.FloatField("Ground Y Position:", groundY);
        autoAssign = EditorGUILayout.Toggle("Auto-Assign to Controller:", autoAssign);

        EditorGUILayout.Space(20);

        // Create button
        if (GUILayout.Button("CREATE INDICATOR", GUILayout.Height(40)))
        {
            CreateIndicator(selectedStyle);
        }

        EditorGUILayout.Space(10);

        // Quick buttons
        EditorGUILayout.LabelField("Quick Actions:", EditorStyles.boldLabel);
        
        if (GUILayout.Button("Create Simple Circle (Fast)"))
        {
            CreateIndicator(IndicatorStyle.SimpleCircle);
        }
        
        if (GUILayout.Button("Create Pulsing Ring (Recommended)"))
        {
            CreateIndicator(IndicatorStyle.PulsingRing);
        }
    }

    private void ShowStyleDescription(IndicatorStyle style)
    {
        string description = "";
        
        switch (style)
        {
            case IndicatorStyle.SimpleCircle:
                description = "🔵 Simple Circle\n• Vòng tròn đơn giản\n• Không animation\n• Nhẹ nhất";
                break;
            case IndicatorStyle.PulsingRing:
                description = "⭐ Pulsing Ring (KHUYẾN NGHỊ)\n• Vòng tròn pulse (lớn/nhỏ)\n• Smooth animation\n• Dễ nhìn nhất";
                break;
            case IndicatorStyle.TargetCrosshair:
                description = "🎯 Target Crosshair\n• Dấu + chéo góc\n• Giống scope\n• Professional look";
                break;
            case IndicatorStyle.Arrow:
                description = "⬇ Arrow\n• Mũi tên chỉ xuống\n• Rõ ràng\n• Có direction";
                break;
            case IndicatorStyle.Ripple:
                description = "💫 Ripple\n• 3 vòng tròn lan ra\n• Dynamic effect\n• Đẹp nhất (nặng hơn)";
                break;
        }
        
        EditorGUILayout.HelpBox(description, MessageType.None);
    }

    private void CreateIndicator(IndicatorStyle style)
    {
        GameObject indicator = null;

        switch (style)
        {
            case IndicatorStyle.SimpleCircle:
                indicator = CreateSimpleCircle();
                break;
            case IndicatorStyle.PulsingRing:
                indicator = CreatePulsingRing();
                break;
            case IndicatorStyle.TargetCrosshair:
                indicator = CreateTargetCrosshair();
                break;
            case IndicatorStyle.Arrow:
                indicator = CreateArrow();
                break;
            case IndicatorStyle.Ripple:
                indicator = CreateRipple();
                break;
        }

        if (indicator != null)
        {
            // Position
            indicator.transform.position = new Vector3(0f, groundY, 0f);
            
            // Select in hierarchy
            Selection.activeGameObject = indicator;
            
            // Auto-assign to controller
            if (autoAssign)
            {
                AssignToController(indicator);
            }
            
            Debug.Log($"<color=green>✅ Created Drop Indicator: {style}</color>");
            EditorUtility.DisplayDialog(
                "Success!", 
                $"Drop Indicator created!\n\nStyle: {style}\n\n" +
                (autoAssign ? "Auto-assigned to BallDropController." : "Drag to BallDropController manually."), 
                "OK"
            );
        }
    }

    private GameObject CreateSimpleCircle()
    {
        GameObject indicator = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        indicator.name = "DropIndicator_Circle";
        
        // Remove collider
        DestroyImmediate(indicator.GetComponent<Collider>());
        
        // Setup renderer
        Renderer rend = indicator.GetComponent<Renderer>();
        rend.material = new Material(Shader.Find("Sprites/Default"));
        rend.material.color = indicatorColor;
        
        // Flatten
        indicator.transform.localScale = new Vector3(indicatorSize, 0.1f, indicatorSize);
        
        return indicator;
    }

    private GameObject CreatePulsingRing()
    {
        GameObject indicator = new GameObject("DropIndicator_PulsingRing");
        
        // Add sprite renderer
        SpriteRenderer spriteRend = indicator.AddComponent<SpriteRenderer>();
        
        // Create circle sprite (using built-in)
        spriteRend.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        spriteRend.color = indicatorColor;
        spriteRend.sortingOrder = 5;
        
        // Scale
        indicator.transform.localScale = Vector3.one * indicatorSize;
        
        return indicator;
    }

    private GameObject CreateTargetCrosshair()
    {
        GameObject indicator = new GameObject("DropIndicator_Target");
        
        // Create 4 lines (crosshair)
        for (int i = 0; i < 4; i++)
        {
            GameObject line = new GameObject($"Line_{i}");
            line.transform.SetParent(indicator.transform);
            
            SpriteRenderer spriteRend = line.AddComponent<SpriteRenderer>();
            spriteRend.sprite = CreateLineSprite();
            spriteRend.color = indicatorColor;
            spriteRend.sortingOrder = 5;
            
            // Position and rotate
            float angle = i * 90f;
            line.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
            line.transform.localPosition = Vector3.zero;
            line.transform.localScale = new Vector3(0.1f, indicatorSize * 0.5f, 1f);
        }
        
        return indicator;
    }

    private GameObject CreateArrow()
    {
        GameObject indicator = new GameObject("DropIndicator_Arrow");
        
        // Create arrow shape using primitive
        GameObject arrowHead = GameObject.CreatePrimitive(PrimitiveType.Cube);
        arrowHead.name = "ArrowHead";
        arrowHead.transform.SetParent(indicator.transform);
        arrowHead.transform.localPosition = Vector3.zero;
        arrowHead.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
        arrowHead.transform.localScale = new Vector3(0.3f, 0.3f, 0.1f);
        
        DestroyImmediate(arrowHead.GetComponent<Collider>());
        Renderer rend = arrowHead.GetComponent<Renderer>();
        rend.material = new Material(Shader.Find("Sprites/Default"));
        rend.material.color = indicatorColor;
        
        indicator.transform.localScale = Vector3.one * indicatorSize;
        
        return indicator;
    }

    private GameObject CreateRipple()
    {
        GameObject indicator = new GameObject("DropIndicator_Ripple");
        
        // Create 3 rings
        for (int i = 0; i < 3; i++)
        {
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ring.name = $"Ring_{i}";
            ring.transform.SetParent(indicator.transform);
            
            DestroyImmediate(ring.GetComponent<Collider>());
            
            Renderer rend = ring.GetComponent<Renderer>();
            rend.material = new Material(Shader.Find("Sprites/Default"));
            
            Color ringColor = indicatorColor;
            ringColor.a = indicatorColor.a * (1f - i * 0.3f);
            rend.material.color = ringColor;
            
            float scale = indicatorSize * (1f + i * 0.3f);
            ring.transform.localScale = new Vector3(scale, 0.1f, scale);
            ring.transform.localPosition = Vector3.zero;
        }
        
        return indicator;
    }

    private Sprite CreateLineSprite()
    {
        // Create simple white square texture
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 100f);
    }

    private void AssignToController(GameObject indicator)
    {
        BallDropController controller = FindObjectOfType<BallDropController>();
        
        if (controller != null)
        {
            SerializedObject so = new SerializedObject(controller);
            SerializedProperty prop = so.FindProperty("dropIndicator");
            
            if (prop != null)
            {
                prop.objectReferenceValue = indicator;
                so.ApplyModifiedProperties();
                
                Debug.Log($"<color=cyan>✅ Assigned indicator to {controller.name}</color>");
            }
        }
        else
        {
            Debug.LogWarning("⚠️ BallDropController not found in scene. Assign manually.");
        }
    }

    [MenuItem("Tools/2048 Balls/Quick Setup Drop Indicator")]
    public static void QuickSetup()
    {
        // Quick setup with recommended settings
        DropIndicatorCreator creator = CreateInstance<DropIndicatorCreator>();
        creator.selectedStyle = IndicatorStyle.PulsingRing;
        creator.indicatorColor = new Color(1f, 1f, 1f, 0.6f);
        creator.indicatorSize = 0.8f;
        creator.groundY = -4f;
        creator.autoAssign = true;
        
        creator.CreateIndicator(IndicatorStyle.PulsingRing);
    }
}
