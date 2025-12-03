using UnityEngine;
using TMPro;
using System.Text;

/// <summary>
/// Debug UI overlay
/// Shows FPS, memory, ball count, etc.
/// </summary>
public class DebugUI : MonoBehaviour
{
    #region UI References
    [Header("UI Elements")]
    [SerializeField] private GameObject debugPanel;
    [SerializeField] private TextMeshProUGUI debugText;
    [SerializeField] private bool createUIIfMissing = true;
    #endregion

    #region Settings
    [Header("Display Settings")]
    [SerializeField] private float updateInterval = 0.5f;
    [SerializeField] private bool showFPS = true;
    [SerializeField] private bool showMemory = true;
    [SerializeField] private bool showBallCount = true;
    [SerializeField] private bool showScore = true;
    [SerializeField] private bool showTimeScale = true;
    #endregion

    #region State
    private float deltaTime = 0f;
    private float updateTimer = 0f;
    private StringBuilder stringBuilder = new StringBuilder();
    #endregion

    #region Initialization
    private void Start()
    {
        // Create UI if missing
        if (debugText == null && createUIIfMissing)
        {
            CreateDebugUI();
        }

        // Initial visibility
        if (DebugManager.Instance != null)
        {
            SetVisible(DebugManager.Instance.IsDebugUIVisible);
        }
    }

    private void CreateDebugUI()
    {
        // Find or create Canvas
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("DebugCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
            canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        }

        // Create debug panel
        GameObject panel = new GameObject("DebugPanel");
        panel.transform.SetParent(canvas.transform, false);
        debugPanel = panel;

        RectTransform panelRect = panel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0, 1); // Top-left
        panelRect.anchorMax = new Vector2(0, 1);
        panelRect.pivot = new Vector2(0, 1);
        panelRect.anchoredPosition = new Vector2(10, -10);
        panelRect.sizeDelta = new Vector2(300, 200);

        // Create text
        GameObject textObj = new GameObject("DebugText");
        textObj.transform.SetParent(panel.transform, false);
        debugText = textObj.AddComponent<TextMeshProUGUI>();
        
        debugText.fontSize = 14;
        debugText.color = Color.green;
        debugText.alignment = TextAlignmentOptions.TopLeft;
        
        RectTransform textRect = debugText.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        Debug.Log("Created Debug UI");
    }
    #endregion

    #region Update
    private void Update()
    {
        // Calculate FPS
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;

        // Update display at interval
        updateTimer += Time.unscaledDeltaTime;
        if (updateTimer >= updateInterval)
        {
            UpdateDebugDisplay();
            updateTimer = 0f;
        }
    }

    private void UpdateDebugDisplay()
    {
        if (debugText == null) return;

        stringBuilder.Clear();
        stringBuilder.AppendLine("=== DEBUG INFO ===");

        // FPS
        if (showFPS)
        {
            float fps = 1.0f / deltaTime;
            Color fpsColor = GetFPSColor(fps);
            stringBuilder.AppendLine($"FPS: <color=#{ColorUtility.ToHtmlStringRGB(fpsColor)}>{fps:F0}</color>");
        }

        // Memory
        if (showMemory)
        {
            float memoryMB = System.GC.GetTotalMemory(false) / 1024f / 1024f;
            stringBuilder.AppendLine($"Memory: {memoryMB:F1} MB");
        }

        // Ball Count
        if (showBallCount)
        {
            int ballCount = DebugManager.Instance != null ? DebugManager.Instance.GetBallCount() : 0;
            stringBuilder.AppendLine($"Balls: {ballCount}");
        }

        // Score
        if (showScore && GameManager.Instance != null)
        {
            int score = GameManager.Instance.CurrentScore;
            int bestScore = GameManager.Instance.BestScore;
            stringBuilder.AppendLine($"Score: {score} (Best: {bestScore})");
        }

        // Time Scale
        if (showTimeScale)
        {
            stringBuilder.AppendLine($"Time Scale: {Time.timeScale:F2}");
        }

        // Selected ball value
        if (DebugManager.Instance != null && DebugManager.Instance.DebugEnabled)
        {
            int selectedValue = DebugManager.Instance.CurrentSelectedValue;
            stringBuilder.AppendLine($"\nSelected Ball: {selectedValue}");
        }

        // Platform info
        stringBuilder.AppendLine($"\nPlatform: {Application.platform}");
        stringBuilder.AppendLine($"Unity: {Application.unityVersion}");

        debugText.text = stringBuilder.ToString();
    }

    private Color GetFPSColor(float fps)
    {
        if (fps >= 55f) return Color.green;
        if (fps >= 30f) return Color.yellow;
        return Color.red;
    }
    #endregion

    #region Public Methods
    /// <summary>
    /// Show/hide debug UI
    /// </summary>
    public void SetVisible(bool visible)
    {
        if (debugPanel != null)
        {
            debugPanel.SetActive(visible);
        }
        
        enabled = visible;
    }

    /// <summary>
    /// Toggle visibility
    /// </summary>
    public void Toggle()
    {
        bool newState = debugPanel != null ? !debugPanel.activeSelf : false;
        SetVisible(newState);
    }
    #endregion
}
