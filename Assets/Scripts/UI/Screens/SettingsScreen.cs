using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Settings screen logic
/// Controls audio volumes, haptics, and progress reset
/// </summary>
public class SettingsScreen : MonoBehaviour
{
    #region UI References
    [Header("Volume Sliders")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider bgmVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    
    [Header("Volume Labels")]
    [SerializeField] private TextMeshProUGUI masterVolumeLabel;
    [SerializeField] private TextMeshProUGUI bgmVolumeLabel;
    [SerializeField] private TextMeshProUGUI sfxVolumeLabel;
    
    [Header("Toggles")]
    [SerializeField] private Toggle hapticsToggle;
    
    [Header("Buttons")]
    [SerializeField] private Button resetProgressButton;
    [SerializeField] private Button backButton;
    #endregion

    #region Initialization
    private void Start()
    {
        // Setup button listeners
        SetupButtonListeners();
        
        // Setup slider listeners
        SetupSliderListeners();
        
        // Load current settings
        LoadSettings();
        
        // Hide by default (if in gameplay scene)
        // gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        // Refresh settings when screen becomes active
        LoadSettings();
    }

    private void SetupButtonListeners()
    {
        if (resetProgressButton != null)
        {
            resetProgressButton.onClick.AddListener(OnResetProgressClicked);
        }

        if (backButton != null)
        {
            backButton.onClick.AddListener(OnBackClicked);
        }
    }

    private void SetupSliderListeners()
    {
        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
        }

        if (bgmVolumeSlider != null)
        {
            bgmVolumeSlider.onValueChanged.AddListener(OnBGMVolumeChanged);
        }

        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
        }

        if (hapticsToggle != null)
        {
            hapticsToggle.onValueChanged.AddListener(OnHapticsToggled);
        }
    }
    #endregion

    #region Load Settings
    /// <summary>
    /// Load current settings from managers
    /// </summary>
    private void LoadSettings()
    {
        // Load audio volumes
        if (AudioManager.Instance != null)
        {
            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.value = AudioManager.Instance.MasterVolume;
                UpdateVolumeLabel(masterVolumeLabel, AudioManager.Instance.MasterVolume);
            }

            if (bgmVolumeSlider != null)
            {
                bgmVolumeSlider.value = AudioManager.Instance.BGMVolume;
                UpdateVolumeLabel(bgmVolumeLabel, AudioManager.Instance.BGMVolume);
            }

            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.value = AudioManager.Instance.SFXVolume;
                UpdateVolumeLabel(sfxVolumeLabel, AudioManager.Instance.SFXVolume);
            }
        }

        // Load haptics setting
        if (hapticsToggle != null && HapticManager.Instance != null)
        {
            hapticsToggle.isOn = HapticManager.Instance.HapticsEnabled;
        }
    }
    #endregion

    #region Volume Handlers
    /// <summary>
    /// Handle master volume slider change
    /// </summary>
    public void OnMasterVolumeChanged(float value)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMasterVolume(value);
        }

        UpdateVolumeLabel(masterVolumeLabel, value);
    }

    /// <summary>
    /// Handle BGM volume slider change
    /// </summary>
    public void OnBGMVolumeChanged(float value)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetBGMVolume(value);
        }

        UpdateVolumeLabel(bgmVolumeLabel, value);
    }

    /// <summary>
    /// Handle SFX volume slider change
    /// </summary>
    public void OnSFXVolumeChanged(float value)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSFXVolume(value);
        }

        UpdateVolumeLabel(sfxVolumeLabel, value);
        
        // Play test sound
        if (AudioManager.Instance != null && value > 0.01f)
        {
            AudioManager.Instance.PlaySFX("ButtonClick");
        }
    }

    /// <summary>
    /// Update volume label text
    /// </summary>
    private void UpdateVolumeLabel(TextMeshProUGUI label, float value)
    {
        if (label != null)
        {
            int percentage = Mathf.RoundToInt(value * 100f);
            label.text = $"{percentage}%";
        }
    }
    #endregion

    #region Haptics Handler
    /// <summary>
    /// Handle haptics toggle change
    /// </summary>
    public void OnHapticsToggled(bool enabled)
    {
        if (HapticManager.Instance != null)
        {
            HapticManager.Instance.SetHapticsEnabled(enabled);
        }

        // Play click sound
        AudioManager.Instance?.PlaySFX("ButtonClick");
        
        // Test haptic if enabled
        if (enabled)
        {
            HapticManager.Instance?.TriggerLight();
        }

        Debug.Log($"Haptics: {(enabled ? "ON" : "OFF")}");
    }
    #endregion

    #region Button Handlers
    /// <summary>
    /// Handle Reset Progress button click
    /// </summary>
    public void OnResetProgressClicked()
    {
        Debug.Log("Reset Progress button clicked");
        
        // Play click sound
        AudioManager.Instance?.PlaySFX("ButtonClick");
        
        // Haptic feedback
        HapticManager.Instance?.TriggerMedium();
        
        // Show confirmation dialog
        ShowResetConfirmation();
    }

    /// <summary>
    /// Handle Back button click
    /// </summary>
    public void OnBackClicked()
    {
        Debug.Log("Back button clicked (from Settings)");
        
        // Play click sound
        AudioManager.Instance?.PlaySFX("ButtonClick");
        
        // Haptic feedback
        HapticManager.Instance?.TriggerLight();
        
        // Hide settings screen
        if (UIManager.Instance != null)
        {
            UIManager.Instance.HideScreen("Settings");
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
    #endregion

    #region Reset Progress
    /// <summary>
    /// Show confirmation dialog for reset
    /// </summary>
    private void ShowResetConfirmation()
    {
        // Option 1: Use Unity UI Dialog (if you have one)
        // Option 2: Simple PlayerPrefs confirmation
        
        #if UNITY_EDITOR
        bool confirm = UnityEditor.EditorUtility.DisplayDialog(
            "Reset Progress",
            "Are you sure you want to reset all progress?\n\nThis will delete:\n- Best Score\n- All saved data\n\nThis action cannot be undone!",
            "Reset",
            "Cancel"
        );

        if (confirm)
        {
            ResetAllProgress();
        }
        #else
        // In build, directly reset (or implement custom dialog)
        // For safety, require double-click or hold
        Debug.LogWarning("Reset Progress: Implement confirmation dialog for builds!");
        // ResetAllProgress();
        #endif
    }

    /// <summary>
    /// Reset all player progress
    /// </summary>
    private void ResetAllProgress()
    {
        Debug.Log("Resetting all progress...");

        // Clear PlayerPrefs (saved data)
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        // Reset GameManager scores
        if (GameManager.Instance != null)
        {
            // Reset via GameManager method
            GameManager.Instance.ResetProgress();
        }

        // Play feedback
        AudioManager.Instance?.PlaySFX("Achievement"); // Use different sound
        HapticManager.Instance?.TriggerHeavy();

        // Show message
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowMessage("Progress Reset!");
        }

        Debug.Log("All progress reset successfully");

        // Reload settings UI
        LoadSettings();
    }
    #endregion

    #region Public Methods
    /// <summary>
    /// Refresh all settings from managers
    /// </summary>
    public void RefreshSettings()
    {
        LoadSettings();
    }

    /// <summary>
    /// Reset to default settings (not progress)
    /// </summary>
    public void ResetToDefaults()
    {
        // Default volumes
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMasterVolume(1f);
            AudioManager.Instance.SetBGMVolume(0.7f);
            AudioManager.Instance.SetSFXVolume(0.8f);
        }

        // Default haptics
        if (HapticManager.Instance != null)
        {
            HapticManager.Instance.SetHapticsEnabled(true);
        }

        // Refresh UI
        LoadSettings();

        Debug.Log("Settings reset to defaults");
    }
    #endregion

    #region Debug
    #if UNITY_EDITOR
    [ContextMenu("Test Load Settings")]
    private void DebugLoadSettings()
    {
        LoadSettings();
    }

    [ContextMenu("Test Reset Progress")]
    private void DebugResetProgress()
    {
        ShowResetConfirmation();
    }

    [ContextMenu("Test Reset To Defaults")]
    private void DebugResetDefaults()
    {
        ResetToDefaults();
    }
    #endif
    #endregion
}

/// <summary>
/// Extension for GameManager to support progress reset
/// </summary>
public partial class GameManager
{
    /// <summary>
    /// Reset all progress (call from settings)
    /// </summary>
    public void ResetProgress()
    {
        currentScore = 0;
        bestScore = 0;
        comboCount = 0;
        
        SaveGameData();
        
        Debug.Log("GameManager progress reset");
    }
}
