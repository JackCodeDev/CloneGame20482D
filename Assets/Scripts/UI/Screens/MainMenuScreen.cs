using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// Main Menu screen logic
/// Handles button events và UI updates cho main menu
/// </summary>
public class MainMenuScreen : MonoBehaviour
{
    #region UI References
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI bestScoreText;
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;
    
    [Header("Animation")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float fadeInDuration = 0.5f;
    [SerializeField] private float buttonAnimDelay = 0.1f;
    #endregion

    #region Initialization
    private void Start()
    {
        // Setup button listeners
        SetupButtonListeners();
        
        // Update best score display
        UpdateBestScoreDisplay();
        
        // Animate screen on start
        StartCoroutine(AnimateScreenIn());
    }

    private void OnEnable()
    {
        // Update best score when screen becomes active
        UpdateBestScoreDisplay();
    }

    private void SetupButtonListeners()
    {
        if (playButton != null)
        {
            playButton.onClick.AddListener(OnPlayClicked);
        }

        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(OnSettingsClicked);
        }

        if (quitButton != null)
        {
            quitButton.onClick.AddListener(OnQuitClicked);
        }
    }
    #endregion

    #region Button Handlers
    /// <summary>
    /// Handle Play button click
    /// </summary>
    public void OnPlayClicked()
    {
        Debug.Log("Play button clicked");
        
        // Play click sound
        AudioManager.Instance?.PlaySFX("ButtonClick");
        
        // Haptic feedback
        HapticManager.Instance?.TriggerLight();
        
        // Start game via GameManager
        if (GameManager.Instance != null)
        {
            // Animate out before starting
            StartCoroutine(AnimateScreenOutAndPlay());
        }
        else
        {
            Debug.LogError("GameManager not found!");
        }
    }

    /// <summary>
    /// Handle Settings button click
    /// </summary>
    public void OnSettingsClicked()
    {
        Debug.Log("Settings button clicked");
        
        // Play click sound
        AudioManager.Instance?.PlaySFX("ButtonClick");
        
        // Haptic feedback
        HapticManager.Instance?.TriggerLight();
        
        // Show settings screen via UIManager
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowScreen("Settings");
        }
        else
        {
            Debug.LogWarning("UIManager not found! Settings not implemented yet.");
        }
    }

    /// <summary>
    /// Handle Quit button click
    /// </summary>
    public void OnQuitClicked()
    {
        Debug.Log("Quit button clicked");
        
        // Play click sound
        AudioManager.Instance?.PlaySFX("ButtonClick");
        
        // Haptic feedback
        HapticManager.Instance?.TriggerLight();
        
        // Quit game via GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.QuitGame();
        }
        else
        {
            // Fallback: Direct quit
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
    }
    #endregion

    #region UI Updates
    /// <summary>
    /// Update best score display from saved data
    /// </summary>
    public void UpdateBestScoreDisplay()
    {
        if (bestScoreText == null) return;

        int bestScore = 0;

        // Get best score from GameManager
        if (GameManager.Instance != null)
        {
            bestScore = GameManager.Instance.BestScore;
        }
        else
        {
            // Fallback: Read directly from PlayerPrefs
            bestScore = PlayerPrefs.GetInt("BestScore", 0);
        }

        // Update text
        bestScoreText.text = $"BEST: {bestScore}";
        
        Debug.Log($"Updated best score display: {bestScore}");
    }

    /// <summary>
    /// Refresh screen (call when returning from gameplay)
    /// </summary>
    public void RefreshScreen()
    {
        UpdateBestScoreDisplay();
    }
    #endregion

    #region Animations
    /// <summary>
    /// Animate screen in with fade
    /// </summary>
    private IEnumerator AnimateScreenIn()
    {
        if (canvasGroup == null)
        {
            // Create canvas group if not assigned
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }

        // Start invisible
        canvasGroup.alpha = 0f;

        // Fade in
        float elapsed = 0f;
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeInDuration);
            yield return null;
        }

        canvasGroup.alpha = 1f;

        // Animate buttons in sequence
        yield return AnimateButtonsIn();
    }

    /// <summary>
    /// Animate buttons appearing one by one
    /// </summary>
    private IEnumerator AnimateButtonsIn()
    {
        Button[] buttons = new Button[] { playButton, settingsButton, quitButton };

        foreach (Button button in buttons)
        {
            if (button != null)
            {
                // Scale animation
                Vector3 originalScale = button.transform.localScale;
                button.transform.localScale = Vector3.zero;

                float duration = 0.3f;
                float elapsed = 0f;

                while (elapsed < duration)
                {
                    elapsed += Time.deltaTime;
                    float t = elapsed / duration;
                    // Ease out back
                    float overshoot = 1.70158f;
                    t = t - 1f;
                    float scale = t * t * ((overshoot + 1f) * t + overshoot) + 1f;
                    button.transform.localScale = originalScale * scale;
                    yield return null;
                }

                button.transform.localScale = originalScale;
                
                // Small delay before next button
                yield return new WaitForSeconds(buttonAnimDelay);
            }
        }
    }

    /// <summary>
    /// Animate screen out before starting game
    /// </summary>
    private IEnumerator AnimateScreenOutAndPlay()
    {
        if (canvasGroup != null)
        {
            float duration = 0.3f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
                yield return null;
            }

            canvasGroup.alpha = 0f;
        }

        // Small delay for dramatic effect
        yield return new WaitForSeconds(0.1f);

        // Start game
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame();
        }
    }

    /// <summary>
    /// Pulse animation for title (optional, call in Update or coroutine)
    /// </summary>
    public void PulseTitle()
    {
        if (titleText != null && !isPulsing)
        {
            StartCoroutine(PulseTitleCoroutine());
        }
    }

    private bool isPulsing = false;

    private IEnumerator PulseTitleCoroutine()
    {
        isPulsing = true;

        Vector3 originalScale = titleText.transform.localScale;
        float duration = 1f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float scale = 1f + Mathf.Sin(elapsed / duration * Mathf.PI * 2f) * 0.05f;
            titleText.transform.localScale = originalScale * scale;
            yield return null;
        }

        titleText.transform.localScale = originalScale;
        isPulsing = false;
    }
    #endregion

    #region Debug
    #if UNITY_EDITOR
    [ContextMenu("Test Refresh Display")]
    private void DebugRefreshDisplay()
    {
        UpdateBestScoreDisplay();
    }

    [ContextMenu("Test Pulse Animation")]
    private void DebugPulseAnimation()
    {
        PulseTitle();
    }

    [ContextMenu("Test Button Animations")]
    private void DebugButtonAnimations()
    {
        StartCoroutine(AnimateButtonsIn());
    }
    #endif
    #endregion
}
