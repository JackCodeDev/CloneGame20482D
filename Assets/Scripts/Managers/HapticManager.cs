using UnityEngine;

/// <summary>
/// Quản lý haptic feedback cho mobile
/// </summary>
public class HapticManager : MonoBehaviour
{
    #region Singleton
    public static HapticManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadSettings();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion

    #region Settings
    [Header("Haptic Settings")]
    [SerializeField] private bool hapticsEnabled = true;
    
    public bool HapticsEnabled
    {
        get => hapticsEnabled;
        set
        {
            hapticsEnabled = value;
            SaveSettings();
        }
    }
    #endregion

    #region Haptic Methods
    /// <summary>
    /// Light haptic (quick tap)
    /// </summary>
    public void LightHaptic()
    {
        if (!hapticsEnabled) return;
        
        #if UNITY_IOS && !UNITY_EDITOR
        Handheld.Vibrate();
        #elif UNITY_ANDROID && !UNITY_EDITOR
        AndroidVibrate(30); // 30ms
        #endif
    }

    /// <summary>
    /// Medium haptic (button press)
    /// </summary>
    public void MediumHaptic()
    {
        if (!hapticsEnabled) return;
        
        #if UNITY_IOS && !UNITY_EDITOR
        Handheld.Vibrate();
        #elif UNITY_ANDROID && !UNITY_EDITOR
        AndroidVibrate(50); // 50ms
        #endif
    }

    /// <summary>
    /// Heavy haptic (important event)
    /// </summary>
    public void HeavyHaptic()
    {
        if (!hapticsEnabled) return;
        
        #if UNITY_IOS && !UNITY_EDITOR
        Handheld.Vibrate();
        #elif UNITY_ANDROID && !UNITY_EDITOR
        AndroidVibrate(100); // 100ms
        #endif
    }

    /// <summary>
    /// Success haptic pattern
    /// </summary>
    public void SuccessHaptic()
    {
        if (!hapticsEnabled) return;
        
        #if UNITY_ANDROID && !UNITY_EDITOR
        // Short-short-long pattern
        AndroidVibrate(new long[] { 0, 50, 50, 50, 50, 100 }, -1);
        #else
        HeavyHaptic();
        #endif
    }

    /// <summary>
    /// Error/Warning haptic pattern
    /// </summary>
    public void ErrorHaptic()
    {
        if (!hapticsEnabled) return;
        
        #if UNITY_ANDROID && !UNITY_EDITOR
        // Long-short-long pattern
        AndroidVibrate(new long[] { 0, 100, 50, 50, 50, 100 }, -1);
        #else
        HeavyHaptic();
        #endif
    }
    #endregion

    #region Game Event Haptics
    /// <summary>
    /// Haptic khi ball được dropped
    /// </summary>
    public void OnBallDrop()
    {
        LightHaptic();
    }

    /// <summary>
    /// Haptic khi merge (intensity based on value)
    /// </summary>
    public void OnMerge(int value)
    {
        if (value <= 32)
        {
            LightHaptic();
        }
        else if (value <= 256)
        {
            MediumHaptic();
        }
        else
        {
            HeavyHaptic();
        }
    }

    /// <summary>
    /// Haptic khi game over
    /// </summary>
    public void OnGameOver()
    {
        ErrorHaptic();
    }

    /// <summary>
    /// Haptic khi đạt milestone (2048)
    /// </summary>
    public void OnMilestone()
    {
        SuccessHaptic();
    }

    /// <summary>
    /// Haptic khi UI button clicked
    /// </summary>
    public void OnButtonClick()
    {
        LightHaptic();
    }
    
    /// <summary>
    /// Haptic khi đạt achievement
    /// </summary>
    public void OnAchievement()
    {
        SuccessHaptic();
    }
    #endregion
    
    #region Compatibility Aliases
    // Alias methods for compatibility with existing code
    public void TriggerLight() => LightHaptic();
    public void TriggerMedium() => MediumHaptic();
    public void TriggerHeavy() => HeavyHaptic();
    
    public void SetHapticsEnabled(bool enabled)
    {
        HapticsEnabled = enabled;
    }
    #endregion

    #region Android Vibration
    #if UNITY_ANDROID && !UNITY_EDITOR
    private void AndroidVibrate(long milliseconds)
    {
        try
        {
            using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var vibrator = currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator"))
            {
                if (vibrator != null)
                {
                    vibrator.Call("vibrate", milliseconds);
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"Android vibration failed: {e.Message}");
        }
    }

    private void AndroidVibrate(long[] pattern, int repeat)
    {
        try
        {
            using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var vibrator = currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator"))
            {
                if (vibrator != null)
                {
                    vibrator.Call("vibrate", pattern, repeat);
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"Android vibration pattern failed: {e.Message}");
        }
    }
    #endif
    #endregion

    #region Save/Load Settings
    private void SaveSettings()
    {
        PlayerPrefs.SetInt("HapticsEnabled", hapticsEnabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void LoadSettings()
    {
        hapticsEnabled = PlayerPrefs.GetInt("HapticsEnabled", 1) == 1;
    }
    #endregion

    #region Debug
    #if UNITY_EDITOR
    [ContextMenu("Test Light Haptic")]
    private void DebugLightHaptic()
    {
        Debug.Log("Light Haptic (enable on device)");
        LightHaptic();
    }

    [ContextMenu("Test Heavy Haptic")]
    private void DebugHeavyHaptic()
    {
        Debug.Log("Heavy Haptic (enable on device)");
        HeavyHaptic();
    }

    [ContextMenu("Test Success Haptic")]
    private void DebugSuccessHaptic()
    {
        Debug.Log("Success Haptic (enable on device)");
        SuccessHaptic();
    }
    #endif
    #endregion
}
