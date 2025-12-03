using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// Game Over screen logic
/// Shows final score, best score, restart/menu buttons
/// </summary>
public class GameOverScreen : MonoBehaviour
{
    #region UI References
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI bestScoreText;
    [SerializeField] private TextMeshProUGUI highestBallText;
    [SerializeField] private TextMeshProUGUI newRecordText;
    
    [Header("Buttons")]
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button shareButton;
    
    [Header("Animation")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float fadeInDuration = 0.5f;
    #endregion

    #region State
    private bool isNewRecord = false;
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
        // Update display when shown
        UpdateDisplay();
        
        // Animate in
        StartCoroutine(AnimateIn());
    }

    private void SetupButtonListeners()
    {
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestartClicked);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.AddListener(OnMainMenuClicked);
        }

        if (shareButton != null)
        {
            shareButton.onClick.AddListener(OnShareClicked);
        }
    }
    #endregion

    #region Button Handlers
    /// <summary>
    /// Handle Restart button click
    /// </summary>
    public void OnRestartClicked()
    {
        Debug.Log("Restart button clicked (Game Over)");
        
        // Play click sound
        AudioManager.Instance?.PlaySFX("ButtonClick");
        
        // Haptic feedback
        HapticManager.Instance?.TriggerMedium();
        
        // Restart game via GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartGame();
        }
        
        // Hide screen
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Handle Main Menu button click
    /// </summary>
    public void OnMainMenuClicked()
    {
        Debug.Log("Main Menu button clicked (Game Over)");
        
        // Play click sound
        AudioManager.Instance?.PlaySFX("ButtonClick");
        
        // Haptic feedback
        HapticManager.Instance?.TriggerMedium();
        
        // Return to main menu via GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ReturnToMainMenu();
        }
        
        // Hide screen
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Handle Share button click (mobile/social)
    /// </summary>
    public void OnShareClicked()
    {
        Debug.Log("Share button clicked");
        
        // Play click sound
        AudioManager.Instance?.PlaySFX("ButtonClick");
        
        // Haptic feedback
        HapticManager.Instance?.TriggerLight();
        
        // Share score (implementation depends on platform)
        ShareScore();
    }
    #endregion

    #region UI Updates
    /// <summary>
    /// Update all display elements
    /// </summary>
    public void UpdateDisplay()
    {
        if (GameManager.Instance == null) return;

        int finalScore = GameManager.Instance.CurrentScore;
        int bestScore = GameManager.Instance.BestScore;
        
        // Check if new record
        isNewRecord = finalScore >= bestScore && finalScore > 0;

        // Update texts
        if (finalScoreText != null)
        {
            finalScoreText.text = finalScore.ToString();
        }

        if (bestScoreText != null)
        {
            bestScoreText.text = $"BEST: {bestScore}";
        }

        // Update highest ball reached
        if (highestBallText != null)
        {
            int highestBall = GetHighestBallReached();
            highestBallText.text = $"Highest Ball: {highestBall}";
        }

        // Show/hide new record indicator
        if (newRecordText != null)
        {
            newRecordText.gameObject.SetActive(isNewRecord);
            
            if (isNewRecord)
            {
                newRecordText.text = "NEW RECORD!";
                
                // Celebrate new record
                CelebrateNewRecord();
            }
        }
    }

    /// <summary>
    /// Get highest ball value reached in this game
    /// </summary>
    private int GetHighestBallReached()
    {
        int highestValue = 2; // Default minimum

        // Try to get from GameManager if it tracks this
        // For now, find all active balls and get highest value
        GameObject[] balls = GameObject.FindGameObjectsWithTag("Ball");
        
        foreach (GameObject ballObj in balls)
        {
            Ball2D ball = ballObj.GetComponent<Ball2D>();
            if (ball != null)
            {
                int ballValue = ball.Value;
                if (ballValue > highestValue)
                {
                    highestValue = ballValue;
                }
            }
        }

        return highestValue;
    }

    /// <summary>
    /// Celebrate new record with effects
    /// </summary>
    private void CelebrateNewRecord()
    {
        // Play achievement sound
        AudioManager.Instance?.PlaySFX("Achievement");
        
        // Haptic feedback
        HapticManager.Instance?.OnAchievement();
        
        // VFX fireworks (if available)
        if (VFXManager.Instance != null && Camera.main != null)
        {
            Vector3 screenCenter = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 10f));
            VFXManager.Instance.PlayFireworks(screenCenter);
        }
        
        // Pulse animation
        if (newRecordText != null)
        {
            StartCoroutine(PulseNewRecordText());
        }
    }
    #endregion

    #region Animations
    /// <summary>
    /// Fade in animation
    /// </summary>
    private IEnumerator AnimateIn()
    {
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }

        // Start invisible
        canvasGroup.alpha = 0f;

        // Small delay
        yield return new WaitForSeconds(0.2f);

        // Fade in
        float elapsed = 0f;
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeInDuration);
            yield return null;
        }

        canvasGroup.alpha = 1f;
    }

    /// <summary>
    /// Pulse animation for new record text
    /// </summary>
    private IEnumerator PulseNewRecordText()
    {
        if (newRecordText == null) yield break;

        Transform textTransform = newRecordText.transform;
        Vector3 originalScale = textTransform.localScale;

        for (int i = 0; i < 3; i++) // Pulse 3 times
        {
            // Scale up
            float duration = 0.3f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float scale = Mathf.Lerp(1f, 1.3f, elapsed / duration);
                textTransform.localScale = originalScale * scale;
                yield return null;
            }

            // Scale down
            elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float scale = Mathf.Lerp(1.3f, 1f, elapsed / duration);
                textTransform.localScale = originalScale * scale;
                yield return null;
            }

            yield return new WaitForSeconds(0.1f);
        }

        textTransform.localScale = originalScale;
    }
    #endregion

    #region Share Functionality
    /// <summary>
    /// Share score on social media / screenshot
    /// </summary>
    private void ShareScore()
    {
        int finalScore = GameManager.Instance != null ? GameManager.Instance.CurrentScore : 0;
        
        string shareText = $"I scored {finalScore} in 2048 Balls! Can you beat it?";
        
        #if UNITY_ANDROID || UNITY_IOS
        // Mobile: Use native share
        StartCoroutine(ShareScreenshot(shareText));
        #else
        // PC: Copy to clipboard
        GUIUtility.systemCopyBuffer = shareText;
        Debug.Log($"Score copied to clipboard: {shareText}");
        
        // Show message
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowMessage("Score copied to clipboard!");
        }
        #endif
    }

    /// <summary>
    /// Take screenshot and share (mobile)
    /// </summary>
    private IEnumerator ShareScreenshot(string text)
    {
        // Wait for end of frame
        yield return new WaitForEndOfFrame();

        // Take screenshot
        Texture2D screenshot = ScreenCapture.CaptureScreenshotAsTexture();

        // Share using native plugin (requires NativeShare plugin or similar)
        // This is a placeholder - implement with actual share plugin
        Debug.Log($"Sharing screenshot with text: {text}");

        // Cleanup
        Destroy(screenshot);
        
        // Show message
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowMessage("Screenshot shared!");
        }
    }
    #endregion

    #region Debug
    #if UNITY_EDITOR
    [ContextMenu("Test Game Over Display")]
    private void DebugTestDisplay()
    {
        UpdateDisplay();
    }

    [ContextMenu("Test New Record")]
    private void DebugTestNewRecord()
    {
        isNewRecord = true;
        if (newRecordText != null)
        {
            newRecordText.gameObject.SetActive(true);
        }
        CelebrateNewRecord();
    }
    #endif
    #endregion
}
