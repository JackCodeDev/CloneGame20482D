using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Pause screen logic
/// Handles resume, restart, quit buttons
/// </summary>
public class PauseScreen : MonoBehaviour
{
    #region UI References
    [Header("UI Elements")]
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button mainMenuButton;
    
    [Header("Display")]
    [SerializeField] private TextMeshProUGUI currentScoreText;
    #endregion

    #region Initialization
    private void Start()
    {
        // Setup button listeners
        SetupButtonListeners();
        
        // Hide by default
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        // Update score display when shown
        UpdateScoreDisplay();
        
        // Pause time
        Time.timeScale = 0f;
    }

    private void OnDisable()
    {
        // Resume time
        Time.timeScale = 1f;
    }

    private void SetupButtonListeners()
    {
        if (resumeButton != null)
        {
            resumeButton.onClick.AddListener(OnResumeClicked);
        }

        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestartClicked);
        }

        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(OnSettingsClicked);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.AddListener(OnMainMenuClicked);
        }
    }
    #endregion

    #region Button Handlers
    /// <summary>
    /// Handle Resume button click
    /// </summary>
    public void OnResumeClicked()
    {
        Debug.Log("Resume button clicked");
        
        // Play click sound
        AudioManager.Instance?.PlaySFX("ButtonClick");
        
        // Haptic feedback
        HapticManager.Instance?.TriggerLight();
        
        // Resume game via GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResumeGame();
        }
        
        // Hide pause screen via UIManager
        if (UIManager.Instance != null)
        {
            UIManager.Instance.HideScreen("Pause");
        }
        
        // Or hide directly
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Handle Restart button click
    /// </summary>
    public void OnRestartClicked()
    {
        Debug.Log("Restart button clicked");
        
        // Play click sound
        AudioManager.Instance?.PlaySFX("ButtonClick");
        
        // Haptic feedback
        HapticManager.Instance?.TriggerMedium();
        
        // Resume time first
        Time.timeScale = 1f;
        
        // Restart game via GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartGame();
        }
        
        // Hide pause screen
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Handle Settings button click
    /// </summary>
    public void OnSettingsClicked()
    {
        Debug.Log("Settings button clicked (from Pause)");
        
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
        
        // Keep pause screen visible or hide it
        // Uncomment next line if you want to hide pause when showing settings
        // gameObject.SetActive(false);
    }

    /// <summary>
    /// Handle Main Menu button click
    /// </summary>
    public void OnMainMenuClicked()
    {
        Debug.Log("Main Menu button clicked");
        
        // Play click sound
        AudioManager.Instance?.PlaySFX("ButtonClick");
        
        // Haptic feedback
        HapticManager.Instance?.TriggerMedium();
        
        // Resume time first
        Time.timeScale = 1f;
        
        // Return to main menu via GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ReturnToMainMenu();
        }
        
        // Hide pause screen
        gameObject.SetActive(false);
    }
    #endregion

    #region UI Updates
    /// <summary>
    /// Update current score display
    /// </summary>
    private void UpdateScoreDisplay()
    {
        if (currentScoreText == null) return;

        int currentScore = 0;
        
        if (GameManager.Instance != null)
        {
            currentScore = GameManager.Instance.CurrentScore;
        }

        currentScoreText.text = $"Score: {currentScore}";
    }
    #endregion
}
