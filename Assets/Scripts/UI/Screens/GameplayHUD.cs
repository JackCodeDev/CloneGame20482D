using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// Gameplay HUD screen logic
/// Handles score display, pause button, combo indicator
/// </summary>
public class GameplayHUD : MonoBehaviour
{
    #region UI References
    [Header("Score Display")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI bestScoreText;
    [SerializeField] private TextMeshProUGUI comboText;
    
    [Header("Buttons")]
    [SerializeField] private Button pauseButton;
    
    [Header("Indicators")]
    [SerializeField] private GameObject comboIndicator;
    
    [Header("Next Ball Preview")]
    [SerializeField] private GameObject nextBallPreview;
    [SerializeField] private MeshRenderer nextBallRenderer;
    #endregion

    #region State
    private int currentScore = 0;
    private int currentCombo = 0;
    private Coroutine comboHideCoroutine;
    #endregion

    #region Initialization
    private void Start()
    {
        // Setup button listeners
        if (pauseButton != null)
        {
            pauseButton.onClick.AddListener(OnPauseClicked);
        }

        // Initialize display
        UpdateScoreDisplay(0);
        UpdateBestScoreDisplay();
        HideComboIndicator();
    }

    private void OnEnable()
    {
        // Subscribe to game events
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged += OnScoreChanged;
            GameManager.Instance.OnComboChanged += OnComboChanged;
        }
    }

    private void OnDisable()
    {
        // Unsubscribe from events
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged -= OnScoreChanged;
            GameManager.Instance.OnComboChanged -= OnComboChanged;
        }
    }
    #endregion

    #region Button Handlers
    /// <summary>
    /// Handle Pause button click
    /// </summary>
    public void OnPauseClicked()
    {
        Debug.Log("Pause button clicked");
        
        // Play click sound
        AudioManager.Instance?.PlaySFX("ButtonClick");
        
        // Haptic feedback
        HapticManager.Instance?.TriggerLight();
        
        // Pause game via GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.PauseGame();
        }
        
        // Show pause screen via UIManager
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowScreen("Pause");
        }
    }
    #endregion

    #region Event Handlers
    /// <summary>
    /// Called when score changes
    /// </summary>
    private void OnScoreChanged(int newScore)
    {
        UpdateScoreDisplay(newScore);
    }

    /// <summary>
    /// Called when combo changes
    /// </summary>
    private void OnComboChanged(int newCombo)
    {
        UpdateComboDisplay(newCombo);
    }
    #endregion

    #region UI Updates
    /// <summary>
    /// Update score text
    /// </summary>
    public void UpdateScoreDisplay(int score)
    {
        currentScore = score;
        
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }

    /// <summary>
    /// Update best score text
    /// </summary>
    public void UpdateBestScoreDisplay()
    {
        if (bestScoreText == null) return;

        int bestScore = 0;
        
        if (GameManager.Instance != null)
        {
            bestScore = GameManager.Instance.BestScore;
        }

        bestScoreText.text = $"BEST: {bestScore}";
    }

    /// <summary>
    /// Update combo indicator
    /// </summary>
    public void UpdateComboDisplay(int combo)
    {
        currentCombo = combo;

        if (combo > 1)
        {
            ShowComboIndicator(combo);
        }
        else
        {
            HideComboIndicator();
        }
    }

    /// <summary>
    /// Show combo indicator with animation
    /// </summary>
    public void ShowComboIndicator(int combo)
    {
        if (comboIndicator == null || comboText == null) return;

        // Update text
        comboText.text = $"COMBO x{combo}";

        // Show indicator
        comboIndicator.SetActive(true);

        // Pulse animation
        StartCoroutine(PulseComboIndicator());

        // Auto-hide after delay
        if (comboHideCoroutine != null)
        {
            StopCoroutine(comboHideCoroutine);
        }
        comboHideCoroutine = StartCoroutine(HideComboAfterDelay(2f));
    }

    /// <summary>
    /// Hide combo indicator
    /// </summary>
    public void HideComboIndicator()
    {
        if (comboIndicator != null)
        {
            comboIndicator.SetActive(false);
        }

        if (comboHideCoroutine != null)
        {
            StopCoroutine(comboHideCoroutine);
            comboHideCoroutine = null;
        }
    }

    /// <summary>
    /// Update next ball preview
    /// </summary>
    public void UpdateNextBallPreview(int value, Color color)
    {
        if (nextBallPreview == null) return;

        nextBallPreview.SetActive(true);

        if (nextBallRenderer != null)
        {
            nextBallRenderer.material.color = color;
        }
    }
    #endregion

    #region Animations
    /// <summary>
    /// Pulse animation for combo indicator
    /// </summary>
    private IEnumerator PulseComboIndicator()
    {
        if (comboIndicator == null) yield break;

        Transform comboTransform = comboIndicator.transform;
        Vector3 originalScale = comboTransform.localScale;

        // Scale up
        float duration = 0.15f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float scale = Mathf.Lerp(1f, 1.2f, elapsed / duration);
            comboTransform.localScale = originalScale * scale;
            yield return null;
        }

        // Scale down
        elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float scale = Mathf.Lerp(1.2f, 1f, elapsed / duration);
            comboTransform.localScale = originalScale * scale;
            yield return null;
        }

        comboTransform.localScale = originalScale;
    }

    /// <summary>
    /// Hide combo indicator after delay
    /// </summary>
    private IEnumerator HideComboAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        HideComboIndicator();
    }
    #endregion

    #region Debug
    #if UNITY_EDITOR
    [ContextMenu("Test Score Update")]
    private void DebugTestScore()
    {
        UpdateScoreDisplay(12345);
    }

    [ContextMenu("Test Combo Display")]
    private void DebugTestCombo()
    {
        ShowComboIndicator(5);
    }

    [ContextMenu("Test Hide Combo")]
    private void DebugHideCombo()
    {
        HideComboIndicator();
    }
    #endif
    #endregion
}
