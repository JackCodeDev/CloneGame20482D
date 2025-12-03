using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.IO;

/// <summary>
/// Editor utility để tạo và setup scenes tự động
/// </summary>
public class SceneSetup : EditorWindow
{
    private const string SCENES_PATH = "Assets/Scenes";

    [MenuItem("Tools/2048 Balls/Setup Main Menu Scene")]
    public static void SetupMainMenuScene()
    {
        // Save current scene first
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        // Create new scene
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Ensure directory exists
        if (!Directory.Exists(SCENES_PATH))
        {
            Directory.CreateDirectory(SCENES_PATH);
            AssetDatabase.Refresh();
        }

        // Setup scene
        SetupMainMenu();

        // Save scene
        string scenePath = Path.Combine(SCENES_PATH, "MainMenu.unity");
        EditorSceneManager.SaveScene(scene, scenePath);

        EditorUtility.DisplayDialog(
            "Main Menu Scene Created",
            $"Main Menu scene created successfully!\n\n" +
            $"Path: {scenePath}\n\n" +
            "✓ Camera (Orthographic)\n" +
            "✓ EventSystem\n" +
            "✓ Canvas with UI elements\n" +
            "✓ Managers GameObject\n\n" +
            "Next: Assign UI references in UIManager Inspector",
            "OK"
        );

        Debug.Log($"Created Main Menu scene: {scenePath}");
    }

    [MenuItem("Tools/2048 Balls/Setup Gameplay Scene")]
    public static void SetupGameplayScene()
    {
        // Save current scene
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        // Create new scene
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Ensure directory exists
        if (!Directory.Exists(SCENES_PATH))
        {
            Directory.CreateDirectory(SCENES_PATH);
            AssetDatabase.Refresh();
        }

        // Setup scene
        SetupGameplay();

        // Save scene
        string scenePath = Path.Combine(SCENES_PATH, "Gameplay.unity");
        EditorSceneManager.SaveScene(scene, scenePath);

        EditorUtility.DisplayDialog(
            "Gameplay Scene Created",
            $"Gameplay scene created successfully!\n\n" +
            $"Path: {scenePath}\n\n" +
            "✓ Camera (Perspective)\n" +
            "✓ Lighting\n" +
            "✓ Container\n" +
            "✓ Controllers\n" +
            "✓ Canvas with HUD\n\n" +
            "Next: Assign references in Inspector",
            "OK"
        );

        Debug.Log($"Created Gameplay scene: {scenePath}");
    }

    #region Main Menu Setup
    private static void SetupMainMenu()
    {
        // Remove default objects (we'll create our own)
        GameObject defaultCamera = GameObject.Find("Main Camera");
        if (defaultCamera != null) DestroyImmediate(defaultCamera);

        GameObject defaultLight = GameObject.Find("Directional Light");
        if (defaultLight != null) DestroyImmediate(defaultLight);

        // 1. Camera (Orthographic for 2D UI)
        GameObject cameraObj = new GameObject("Camera_UI");
        Camera camera = cameraObj.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.1f, 0.1f, 0.15f); // Dark blue
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.nearClipPlane = 0.3f;
        camera.farClipPlane = 1000f;
        cameraObj.tag = "MainCamera";

        // 2. EventSystem
        GameObject eventSystemObj = new GameObject("EventSystem");
        eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystemObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        // 3. Canvas
        GameObject canvasObj = new GameObject("Canvas_MainMenu");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObj.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        // 4. Create UI Elements
        CreateMainMenuUI(canvasObj.transform);

        // 5. Managers
        CreateManagers();
    }

    private static void CreateMainMenuUI(Transform canvasTransform)
    {
        // Background
        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(canvasTransform, false);
        Image bgImage = bg.AddComponent<Image>();
        bgImage.color = new Color(0.05f, 0.05f, 0.1f);
        RectTransform bgRect = bg.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;

        // Logo/Title
        GameObject title = new GameObject("Title");
        title.transform.SetParent(canvasTransform, false);
        TextMeshProUGUI titleText = title.AddComponent<TextMeshProUGUI>();
        titleText.text = "2048 BALLS";
        titleText.fontSize = 80;
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.color = Color.white;
        RectTransform titleRect = title.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.7f);
        titleRect.anchorMax = new Vector2(0.5f, 0.7f);
        titleRect.sizeDelta = new Vector2(600, 120);

        // Best Score Display
        GameObject bestScore = new GameObject("BestScore");
        bestScore.transform.SetParent(canvasTransform, false);
        TextMeshProUGUI bestScoreText = bestScore.AddComponent<TextMeshProUGUI>();
        bestScoreText.text = "Best Score: 0";
        bestScoreText.fontSize = 36;
        bestScoreText.alignment = TextAlignmentOptions.Center;
        bestScoreText.color = new Color(1f, 0.84f, 0f); // Gold
        RectTransform bestScoreRect = bestScore.GetComponent<RectTransform>();
        bestScoreRect.anchorMin = new Vector2(0.5f, 0.6f);
        bestScoreRect.anchorMax = new Vector2(0.5f, 0.6f);
        bestScoreRect.sizeDelta = new Vector2(400, 60);

        // Buttons Container
        GameObject buttonsContainer = new GameObject("Buttons");
        buttonsContainer.transform.SetParent(canvasTransform, false);
        RectTransform buttonsRect = buttonsContainer.GetComponent<RectTransform>();
        buttonsRect.anchorMin = new Vector2(0.5f, 0.3f);
        buttonsRect.anchorMax = new Vector2(0.5f, 0.3f);
        buttonsRect.sizeDelta = new Vector2(400, 300);

        // Play Button
        CreateButton("PlayButton", "PLAY", buttonsContainer.transform, new Vector2(0, 80), new Color(0.2f, 0.7f, 0.3f));

        // Settings Button
        CreateButton("SettingsButton", "SETTINGS", buttonsContainer.transform, new Vector2(0, 0), new Color(0.3f, 0.5f, 0.8f));

        // Quit Button
        CreateButton("QuitButton", "QUIT", buttonsContainer.transform, new Vector2(0, -80), new Color(0.8f, 0.3f, 0.3f));
    }

    private static void CreateButton(string name, string label, Transform parent, Vector2 position, Color color)
    {
        GameObject buttonObj = new GameObject(name);
        buttonObj.transform.SetParent(parent, false);

        // Button component
        Button button = buttonObj.AddComponent<Button>();
        Image buttonImage = buttonObj.AddComponent<Image>();
        buttonImage.color = color;

        RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.anchoredPosition = position;
        buttonRect.sizeDelta = new Vector2(300, 60);

        // Button text
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(buttonObj.transform, false);
        TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();
        text.text = label;
        text.fontSize = 32;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        // Color tint on hover
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.2f, 1.2f, 1.2f);
        colors.pressedColor = new Color(0.8f, 0.8f, 0.8f);
        button.colors = colors;
    }
    #endregion

    #region Gameplay Setup
    private static void SetupGameplay()
    {
        // Remove defaults
        GameObject defaultCamera = GameObject.Find("Main Camera");
        if (defaultCamera != null) DestroyImmediate(defaultCamera);

        // 1. Camera (Perspective)
        GameObject cameraObj = new GameObject("Camera_Main");
        Camera camera = cameraObj.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.1f, 0.1f, 0.15f);
        camera.transform.position = new Vector3(0f, 8f, -10f);
        camera.transform.rotation = Quaternion.Euler(30f, 0f, 0f);
        camera.fieldOfView = 60f;
        cameraObj.tag = "MainCamera";

        // 2. Lighting
        GameObject lightObj = GameObject.Find("Directional Light");
        if (lightObj == null)
        {
            lightObj = new GameObject("Directional Light");
            Light light = lightObj.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = Color.white;
            light.intensity = 1f;
            lightObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        // 3. Container (try to load prefab)
        GameObject containerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Environment/Container.prefab");
        if (containerPrefab != null)
        {
            GameObject container = PrefabUtility.InstantiatePrefab(containerPrefab) as GameObject;
            container.name = "Container";
        }
        else
        {
            Debug.LogWarning("Container prefab not found. Create it first with Tools → 2048 Balls → Create Container Prefab");
        }

        // 4. Controllers
        GameObject controllersObj = new GameObject("Controllers");

        GameObject ballSpawnerObj = new GameObject("BallSpawner");
        ballSpawnerObj.transform.SetParent(controllersObj.transform);
        ballSpawnerObj.AddComponent<BallSpawner>();

        GameObject dropControllerObj = new GameObject("DropController");
        dropControllerObj.transform.SetParent(controllersObj.transform);
        dropControllerObj.AddComponent<DropController>();

        GameObject container2DObj = new GameObject("Container2D");
        container2DObj.transform.SetParent(controllersObj.transform);
        container2DObj.AddComponent<Container2D>();

        // 5. EventSystem
        GameObject eventSystemObj = new GameObject("EventSystem");
        eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystemObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        // 6. Canvas (HUD)
        GameObject canvasObj = new GameObject("Canvas_Gameplay");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        CreateGameplayHUD(canvasObj.transform);

        // 7. Managers (if not DontDestroyOnLoad)
        // Typically managers are created in MainMenu and persist
        // But we can add them here for testing
        CreateManagers();

        // 8. Spawn Point
        GameObject spawnPointObj = new GameObject("SpawnPoint");
        spawnPointObj.transform.position = new Vector3(0f, 10f, 0f);
    }

    private static void CreateGameplayHUD(Transform canvasTransform)
    {
        // Top Bar
        GameObject topBar = new GameObject("TopBar");
        topBar.transform.SetParent(canvasTransform, false);
        RectTransform topBarRect = topBar.GetComponent<RectTransform>();
        topBarRect.anchorMin = new Vector2(0f, 1f);
        topBarRect.anchorMax = new Vector2(1f, 1f);
        topBarRect.anchoredPosition = new Vector2(0f, -50f);
        topBarRect.sizeDelta = new Vector2(0f, 100f);

        // Pause Button
        GameObject pauseBtn = new GameObject("PauseButton");
        pauseBtn.transform.SetParent(topBar.transform, false);
        Button pauseButton = pauseBtn.AddComponent<Button>();
        Image pauseImage = pauseBtn.AddComponent<Image>();
        pauseImage.color = new Color(0.8f, 0.3f, 0.3f);
        RectTransform pauseRect = pauseBtn.GetComponent<RectTransform>();
        pauseRect.anchorMin = new Vector2(0f, 0.5f);
        pauseRect.anchorMax = new Vector2(0f, 0.5f);
        pauseRect.anchoredPosition = new Vector2(80f, 0f);
        pauseRect.sizeDelta = new Vector2(120f, 60f);

        GameObject pauseText = new GameObject("Text");
        pauseText.transform.SetParent(pauseBtn.transform, false);
        TextMeshProUGUI pauseTMP = pauseText.AddComponent<TextMeshProUGUI>();
        pauseTMP.text = "| |";
        pauseTMP.fontSize = 32;
        pauseTMP.alignment = TextAlignmentOptions.Center;
        RectTransform pauseTextRect = pauseText.GetComponent<RectTransform>();
        pauseTextRect.anchorMin = Vector2.zero;
        pauseTextRect.anchorMax = Vector2.one;
        pauseTextRect.sizeDelta = Vector2.zero;

        // Score Text
        GameObject scoreObj = new GameObject("ScoreText");
        scoreObj.transform.SetParent(topBar.transform, false);
        TextMeshProUGUI scoreText = scoreObj.AddComponent<TextMeshProUGUI>();
        scoreText.text = "0";
        scoreText.fontSize = 48;
        scoreText.alignment = TextAlignmentOptions.Center;
        scoreText.color = Color.white;
        RectTransform scoreRect = scoreObj.GetComponent<RectTransform>();
        scoreRect.anchorMin = new Vector2(0.5f, 0.5f);
        scoreRect.anchorMax = new Vector2(0.5f, 0.5f);
        scoreRect.anchoredPosition = new Vector2(0f, 0f);
        scoreRect.sizeDelta = new Vector2(400f, 80f);

        // Best Score Text
        GameObject bestScoreObj = new GameObject("BestScoreText");
        bestScoreObj.transform.SetParent(topBar.transform, false);
        TextMeshProUGUI bestScoreText = bestScoreObj.AddComponent<TextMeshProUGUI>();
        bestScoreText.text = "BEST: 0";
        bestScoreText.fontSize = 24;
        bestScoreText.alignment = TextAlignmentOptions.Right;
        bestScoreText.color = new Color(1f, 0.84f, 0f);
        RectTransform bestScoreRect = bestScoreObj.GetComponent<RectTransform>();
        bestScoreRect.anchorMin = new Vector2(1f, 0.5f);
        bestScoreRect.anchorMax = new Vector2(1f, 0.5f);
        bestScoreRect.anchoredPosition = new Vector2(-80f, 0f);
        bestScoreRect.sizeDelta = new Vector2(200f, 40f);

        // Combo Indicator (hidden by default)
        GameObject comboObj = new GameObject("ComboIndicator");
        comboObj.transform.SetParent(canvasTransform, false);
        comboObj.SetActive(false);
        RectTransform comboRect = comboObj.GetComponent<RectTransform>();
        comboRect.anchorMin = new Vector2(0.5f, 0.7f);
        comboRect.anchorMax = new Vector2(0.5f, 0.7f);
        comboRect.anchoredPosition = Vector2.zero;
        comboRect.sizeDelta = new Vector2(300f, 80f);

        GameObject comboTextObj = new GameObject("ComboText");
        comboTextObj.transform.SetParent(comboObj.transform, false);
        TextMeshProUGUI comboText = comboTextObj.AddComponent<TextMeshProUGUI>();
        comboText.text = "COMBO x2";
        comboText.fontSize = 36;
        comboText.alignment = TextAlignmentOptions.Center;
        comboText.color = new Color(1f, 0.5f, 0f);
        RectTransform comboTextRect = comboTextObj.GetComponent<RectTransform>();
        comboTextRect.anchorMin = Vector2.zero;
        comboTextRect.anchorMax = Vector2.one;
        comboTextRect.sizeDelta = Vector2.zero;
    }
    #endregion

    #region Managers
    private static void CreateManagers()
    {
        GameObject managersObj = new GameObject("Managers");

        // GameManager
        GameObject gmObj = new GameObject("GameManager");
        gmObj.transform.SetParent(managersObj.transform);
        gmObj.AddComponent<GameManager>();

        // AudioManager
        GameObject amObj = new GameObject("AudioManager");
        amObj.transform.SetParent(managersObj.transform);
        amObj.AddComponent<AudioManager>();

        // VFXManager
        GameObject vfxObj = new GameObject("VFXManager");
        vfxObj.transform.SetParent(managersObj.transform);
        vfxObj.AddComponent<VFXManager>();

        // HapticManager
        GameObject hapticObj = new GameObject("HapticManager");
        hapticObj.transform.SetParent(managersObj.transform);
        hapticObj.AddComponent<HapticManager>();

        // UIManager
        GameObject uiObj = new GameObject("UIManager");
        uiObj.transform.SetParent(managersObj.transform);
        uiObj.AddComponent<UIManager>();

        // InputManager
        GameObject inputObj = new GameObject("InputManager");
        inputObj.transform.SetParent(managersObj.transform);
        inputObj.AddComponent<InputManager>();

        Debug.Log("Created Managers GameObject with all manager scripts");
    }
    #endregion
}
