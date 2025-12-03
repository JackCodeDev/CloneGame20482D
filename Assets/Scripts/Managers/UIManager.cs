using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// Quản lý tất cả UI screens và elements
/// Handles screen transitions, score updates, animations
/// </summary>
public class UIManager : MonoBehaviour
{
    #region Singleton
    public static UIManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion

    #region Screens
    [Header("UI Screens")]
    [SerializeField] private GameObject mainMenuScreen;
    [SerializeField] private GameObject gameplayHUD;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject gameOverScreen;

    private Dictionary<string, GameObject> screens = new Dictionary<string, GameObject>();
    private GameObject currentScreen;
    #endregion

    #region Gameplay HUD Elements
    [Header("Gameplay HUD")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI bestScoreText;
    [SerializeField] private TextMeshProUGUI comboText;
    [SerializeField] private GameObject comboIndicator;
    [SerializeField] private GameObject nextBallPreview;
    [SerializeField] private Button pauseButton;
    #endregion

    #region Main Menu Elements
    [Header("Main Menu")]
    [SerializeField] private TextMeshProUGUI menuBestScoreText;
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;
    #endregion

    #region Pause Menu Elements
    [Header("Pause Menu")]
    [SerializeField] private TextMeshProUGUI pauseScoreText;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    #endregion

    #region Game Over Elements
    [Header("Game Over")]
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI gameOverBestScoreText;
    [SerializeField] private GameObject newBestScoreIndicator;
    [SerializeField] private TextMeshProUGUI highestBallText;
    [SerializeField] private Button playAgainButton;
    [SerializeField] private Button gameOverMainMenuButton;
    [SerializeField] private Button shareButton;
    #endregion

    #region Animation Settings
    [Header("Animation Settings")]
    [SerializeField] private float scoreAnimationDuration = 0.5f;
    [SerializeField] private float screenFadeDuration = 0.3f;
    [SerializeField] private AnimationCurve scoreCountCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    #endregion

    #region State
    private int displayedScore = 0;
    private Coroutine scoreAnimationCoroutine;
    #endregion

    #region Initialization
    private void Start()
    {
        InitializeScreens();
        SetupButtonListeners();
        SubscribeToEvents();
        
        // Show main menu by default
        ShowScreen("MainMenu");
        
        Debug.Log("UIManager initialized");
    }

    private void InitializeScreens()
    {
        // Register all screens
        if (mainMenuScreen != null) 
            screens["MainMenu"] = mainMenuScreen;
        if (gameplayHUD != null) 
            screens["Gameplay"] = gameplayHUD;
        if (pauseMenu != null) 
            screens["Pause"] = pauseMenu;
        if (gameOverScreen != null) 
            screens["GameOver"] = gameOverScreen;

        // Hide all screens initially
        foreach (var screen in screens.Values)
        {
            if (screen != null)
                screen.SetActive(false);
        }

        // Hide combo indicator
        if (comboIndicator != null)
            comboIndicator.SetActive(false);
    }

    private void SetupButtonListeners()
    {
        // Main Menu
        if (playButton != null)
            playButton.onClick.AddListener(OnPlayButtonClicked);
        if (settingsButton != null)
            settingsButton.onClick.AddListener(OnSettingsButtonClicked);
        if (quitButton != null)
            quitButton.onClick.AddListener(OnQuitButtonClicked);

        // Gameplay HUD
        if (pauseButton != null)
            pauseButton.onClick.AddListener(OnPauseButtonClicked);

        // Pause Menu
        if (resumeButton != null)
            resumeButton.onClick.AddListener(OnResumeButtonClicked);
        if (restartButton != null)
            restartButton.onClick.AddListener(OnRestartButtonClicked);
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(OnMainMenuButtonClicked);

        // Game Over
        if (playAgainButton != null)
            playAgainButton.onClick.AddListener(OnPlayAgainButtonClicked);
        if (gameOverMainMenuButton != null)
            gameOverMainMenuButton.onClick.AddListener(OnMainMenuButtonClicked);
        if (shareButton != null)
            shareButton.onClick.AddListener(OnShareButtonClicked);
    }

    private void SubscribeToEvents()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStart += HandleGameStart;
            GameManager.Instance.OnGamePause += HandleGamePause;
            GameManager.Instance.OnGameResume += HandleGameResume;
            GameManager.Instance.OnGameOver += HandleGameOver;
            GameManager.Instance.OnScoreChanged += HandleScoreChanged;
            GameManager.Instance.OnComboChanged += HandleComboChanged;
            GameManager.Instance.OnMilestoneReached += HandleMilestoneReached;
        }
    }

    private void OnDestroy()
    {
        // Unsubscribe from events
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStart -= HandleGameStart;
            GameManager.Instance.OnGamePause -= HandleGamePause;
            GameManager.Instance.OnGameResume -= HandleGameResume;
            GameManager.Instance.OnGameOver -= HandleGameOver;
            GameManager.Instance.OnScoreChanged -= HandleScoreChanged;
            GameManager.Instance.OnComboChanged -= HandleComboChanged;
            GameManager.Instance.OnMilestoneReached -= HandleMilestoneReached;
        }
    }
    #endregion

    #region Screen Management
    /// <summary>
    /// Show a specific screen by name
    /// </summary>
    public void ShowScreen(string screenName)
    {
        if (!screens.ContainsKey(screenName))
        {
            Debug.LogWarning($"Screen '{screenName}' not found!");
            return;
        }

        // Hide current screen
        if (currentScreen != null)
        {
            StartCoroutine(FadeOutScreen(currentScreen));
        }

        // Show new screen
        GameObject newScreen = screens[screenName];
        if (newScreen != null)
        {
            currentScreen = newScreen;
            StartCoroutine(FadeInScreen(newScreen));
        }

        Debug.Log($"Showing screen: {screenName}");
    }

    /// <summary>
    /// Hide a specific screen
    /// </summary>
    public void HideScreen(string screenName)
    {
        if (screens.ContainsKey(screenName))
        {
            GameObject screen = screens[screenName];
            if (screen != null)
            {
                StartCoroutine(FadeOutScreen(screen));
            }
        }
    }

    /// <summary>
    /// Hide all screens
    /// </summary>
    public void HideAllScreens()
    {
        foreach (var screen in screens.Values)
        {
            if (screen != null)
            {
                screen.SetActive(false);
            }
        }
        currentScreen = null;
    }

    private IEnumerator FadeInScreen(GameObject screen)
    {
        screen.SetActive(true);
        
        CanvasGroup canvasGroup = screen.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = screen.AddComponent<CanvasGroup>();
        }

        float elapsed = 0f;
        canvasGroup.alpha = 0f;

        while (elapsed < screenFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / screenFadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 1f;
    }

    private IEnumerator FadeOutScreen(GameObject screen)
    {
        CanvasGroup canvasGroup = screen.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            screen.SetActive(false);
            yield break;
        }

        float elapsed = 0f;
        float startAlpha = canvasGroup.alpha;

        while (elapsed < screenFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, elapsed / screenFadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        screen.SetActive(false);
    }
    #endregion

    #region Score Display
    /// <summary>
    /// Update score with animated count-up effect
    /// </summary>
    public void UpdateScore(int newScore, bool animate = true)
    {
        if (!animate)
        {
            displayedScore = newScore;
            if (scoreText != null)
            {
                scoreText.text = newScore.ToString("N0");
            }
            return;
        }

        // Stop any running animation
        if (scoreAnimationCoroutine != null)
        {
            StopCoroutine(scoreAnimationCoroutine);
        }

        // Start new animation
        scoreAnimationCoroutine = StartCoroutine(AnimateScoreChange(displayedScore, newScore));
    }

    private IEnumerator AnimateScoreChange(int fromScore, int toScore)
    {
        float elapsed = 0f;

        while (elapsed < scoreAnimationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / scoreAnimationDuration;
            
            // Apply animation curve
            float curveValue = scoreCountCurve.Evaluate(t);
            
            // Lerp between scores
            int currentScore = Mathf.RoundToInt(Mathf.Lerp(fromScore, toScore, curveValue));
            displayedScore = currentScore;

            // Update text
            if (scoreText != null)
            {
                scoreText.text = currentScore.ToString("N0");
                
                // Pulse effect
                float scale = 1f + Mathf.Sin(t * Mathf.PI) * 0.1f;
                scoreText.transform.localScale = Vector3.one * scale;
            }

            yield return null;
        }

        // Ensure final value is set
        displayedScore = toScore;
        if (scoreText != null)
        {
            scoreText.text = toScore.ToString("N0");
            scoreText.transform.localScale = Vector3.one;
        }
    }

    /// <summary>
    /// Update best score display
    /// </summary>
    public void UpdateBestScore(int bestScore)
    {
        if (bestScoreText != null)
        {
            bestScoreText.text = $"BEST: {bestScore:N0}";
        }

        if (menuBestScoreText != null)
        {
            menuBestScoreText.text = $"Best Score: {bestScore:N0}";
        }
    }
    #endregion

    #region Combo Display
    /// <summary>
    /// Update combo indicator
    /// </summary>
    public void UpdateCombo(int comboCount)
    {
        if (comboCount <= 1)
        {
            // Hide combo indicator
            if (comboIndicator != null)
            {
                StartCoroutine(HideComboIndicator());
            }
        }
        else
        {
            // Show combo indicator
            if (comboIndicator != null && !comboIndicator.activeSelf)
            {
                comboIndicator.SetActive(true);
                StartCoroutine(ShowComboIndicator());
            }

            // Update combo text
            if (comboText != null)
            {
                comboText.text = $"COMBO x{comboCount}";
                
                // Pulse animation
                StartCoroutine(PulseComboText());
            }
        }
    }

    private IEnumerator ShowComboIndicator()
    {
        if (comboIndicator == null) yield break;

        Transform transform = comboIndicator.transform;
        transform.localScale = Vector3.zero;

        float duration = 0.3f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / duration;
            
            // Elastic ease out
            float scale = EaseOutElastic(t);
            transform.localScale = Vector3.one * scale;

            yield return null;
        }

        transform.localScale = Vector3.one;
    }

    private IEnumerator HideComboIndicator()
    {
        if (comboIndicator == null) yield break;

        Transform transform = comboIndicator.transform;
        float duration = 0.2f;
        float elapsed = 0f;
        Vector3 startScale = transform.localScale;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / duration;
            
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            
            // Fade out
            CanvasGroup cg = comboIndicator.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.alpha = 1f - t;
            }

            yield return null;
        }

        comboIndicator.SetActive(false);
        
        // Reset alpha
        CanvasGroup canvasGroup = comboIndicator.GetComponent<CanvasGroup>();
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
        }
    }

    private IEnumerator PulseComboText()
    {
        if (comboText == null) yield break;

        Transform transform = comboText.transform;
        Vector3 originalScale = transform.localScale;

        // Scale up
        float duration = 0.1f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / duration;
            transform.localScale = originalScale * (1f + t * 0.3f);
            yield return null;
        }

        // Scale back
        elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / duration;
            transform.localScale = Vector3.Lerp(originalScale * 1.3f, originalScale, t);
            yield return null;
        }

        transform.localScale = originalScale;
    }

    private float EaseOutElastic(float t)
    {
        float p = 0.3f;
        return Mathf.Pow(2f, -10f * t) * Mathf.Sin((t - p / 4f) * (2f * Mathf.PI) / p) + 1f;
    }
    #endregion

    #region Next Ball Preview
    /// <summary>
    /// Update next ball preview display
    /// </summary>
    public void UpdateNextBallPreview(int ballValue)
    {
        if (nextBallPreview == null) return;

        // Find or create preview ball visual
        // This can be implemented based on your specific needs
        // For now, just log
        Debug.Log($"Next ball preview: {ballValue}");
    }
    #endregion

    #region Button Handlers
    private void OnPlayButtonClicked()
    {
        Debug.Log("Play button clicked");
        
        // Play button sound
        AudioManager.Instance?.PlayButtonClick();
        
        // Start game
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame();
        }
        
        // Show gameplay HUD
        ShowScreen("Gameplay");
    }

    private void OnSettingsButtonClicked()
    {
        Debug.Log("Settings button clicked");
        AudioManager.Instance?.PlayButtonClick();
        
        // TODO: Show settings screen
        Debug.Log("Settings screen not implemented yet");
    }

    private void OnQuitButtonClicked()
    {
        Debug.Log("Quit button clicked");
        AudioManager.Instance?.PlayButtonClick();
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.QuitGame();
        }
    }

    private void OnPauseButtonClicked()
    {
        Debug.Log("Pause button clicked");
        AudioManager.Instance?.PlayButtonClick();
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.PauseGame();
        }
    }

    private void OnResumeButtonClicked()
    {
        Debug.Log("Resume button clicked");
        AudioManager.Instance?.PlayButtonClick();
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResumeGame();
        }
    }

    private void OnRestartButtonClicked()
    {
        Debug.Log("Restart button clicked");
        AudioManager.Instance?.PlayButtonClick();
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartGame();
        }
        
        ShowScreen("Gameplay");
    }

    private void OnMainMenuButtonClicked()
    {
        Debug.Log("Main Menu button clicked");
        AudioManager.Instance?.PlayButtonClick();
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ReturnToMainMenu();
        }
        
        ShowScreen("MainMenu");
    }

    private void OnPlayAgainButtonClicked()
    {
        Debug.Log("Play Again button clicked");
        AudioManager.Instance?.PlayButtonClick();
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartGame();
        }
        
        ShowScreen("Gameplay");
    }

    private void OnShareButtonClicked()
    {
        Debug.Log("Share button clicked");
        AudioManager.Instance?.PlayButtonClick();
        
        // TODO: Implement share functionality
        Debug.Log("Share functionality not implemented yet");
    }
    #endregion

    #region Event Handlers
    private void HandleGameStart()
    {
        ShowScreen("Gameplay");
        
        // Reset displayed score
        displayedScore = 0;
        UpdateScore(0, false);
        
        // Update best score
        if (GameManager.Instance != null)
        {
            UpdateBestScore(GameManager.Instance.BestScore);
        }
        
        // Hide combo
        if (comboIndicator != null)
        {
            comboIndicator.SetActive(false);
        }
    }

    private void HandleGamePause()
    {
        ShowScreen("Pause");
        
        // Update pause screen score
        if (pauseScoreText != null && GameManager.Instance != null)
        {
            pauseScoreText.text = $"Score: {GameManager.Instance.CurrentScore:N0}";
        }
    }

    private void HandleGameResume()
    {
        ShowScreen("Gameplay");
    }

    private void HandleGameOver()
    {
        ShowScreen("GameOver");
        
        if (GameManager.Instance == null) return;

        // Update final score
        if (finalScoreText != null)
        {
            finalScoreText.text = GameManager.Instance.CurrentScore.ToString("N0");
        }

        // Update best score
        if (gameOverBestScoreText != null)
        {
            gameOverBestScoreText.text = $"Best: {GameManager.Instance.BestScore:N0}";
        }

        // Show "NEW!" indicator if new best score
        if (newBestScoreIndicator != null)
        {
            bool isNewBest = GameManager.Instance.CurrentScore >= GameManager.Instance.BestScore;
            newBestScoreIndicator.SetActive(isNewBest);
        }

        // TODO: Show highest ball reached
        if (highestBallText != null)
        {
            // This requires tracking highest ball value
            highestBallText.text = "Highest: ???";
        }
    }

    private void HandleScoreChanged(int newScore)
    {
        UpdateScore(newScore, true);
    }

    private void HandleComboChanged(int comboCount)
    {
        UpdateCombo(comboCount);
    }

    private void HandleMilestoneReached(int value)
    {
        Debug.Log($"Milestone reached: {value}");
        
        // TODO: Show milestone celebration
        // Could show a popup or special animation
    }
    #endregion

    #region Public Helpers
    /// <summary>
    /// Show a temporary message/popup
    /// </summary>
    public void ShowMessage(string message, float duration = 2f)
    {
        Debug.Log($"UI Message: {message}");
        // TODO: Implement popup message system
    }

    /// <summary>
    /// Get current active screen name
    /// </summary>
    public string GetCurrentScreenName()
    {
        if (currentScreen == null) return "None";
        
        foreach (var kvp in screens)
        {
            if (kvp.Value == currentScreen)
                return kvp.Key;
        }
        
        return "Unknown";
    }
    #endregion

    #region Debug
    #if UNITY_EDITOR
    [ContextMenu("Test Score Animation")]
    private void TestScoreAnimation()
    {
        UpdateScore(displayedScore + 500, true);
    }

    [ContextMenu("Test Combo")]
    private void TestCombo()
    {
        UpdateCombo(3);
    }

    [ContextMenu("Show Main Menu")]
    private void DebugShowMainMenu()
    {
        ShowScreen("MainMenu");
    }

    [ContextMenu("Show Gameplay")]
    private void DebugShowGameplay()
    {
        ShowScreen("Gameplay");
    }
    #endif
    #endregion
}
