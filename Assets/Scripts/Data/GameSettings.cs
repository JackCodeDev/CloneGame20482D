using UnityEngine;

/// <summary>
/// ScriptableObject chứa tất cả game settings và configuration
/// Centralized config cho easy balancing
/// </summary>
[CreateAssetMenu(fileName = "GameSettings", menuName = "2048 Balls/Game Settings", order = 0)]
public class GameSettings : ScriptableObject
{
    #region Spawn Settings
    [Header("Spawn Settings")]
    [Tooltip("Xác suất spawn cho mỗi giá trị [2, 4, 8]")]
    public float[] spawnProbabilities = { 0.7f, 0.25f, 0.05f };
    
    [Tooltip("Giá trị có thể spawn [2, 4, 8]")]
    public int[] spawnValues = { 2, 4, 8 };
    
    [Tooltip("Spawn height (Y position)")]
    [Range(5f, 15f)]
    public float spawnHeight = 10f;
    
    [Tooltip("Spawn cooldown giữa các lần drop")]
    [Range(0.1f, 1f)]
    public float spawnCooldown = 0.3f;
    #endregion

    #region Container Settings
    [Header("Container Dimensions")]
    [Tooltip("Kích thước container (Width, Height, Depth)")]
    public Vector3 containerSize = new Vector3(6f, 10f, 3f);
    
    [Tooltip("Vị trí center của container")]
    public Vector3 containerCenter = Vector3.zero;
    
    [Tooltip("Độ dày tường")]
    [Range(0.1f, 0.5f)]
    public float wallThickness = 0.2f;
    
    [Tooltip("Horizontal bounds cho spawning")]
    public Vector2 horizontalBounds = new Vector2(-2.5f, 2.5f);
    #endregion

    #region Death Line Settings
    [Header("Death Line")]
    [Tooltip("Chiều cao death line (game over threshold)")]
    [Range(5f, 10f)]
    public float deathLineHeight = 8f;
    
    [Tooltip("Chiều cao warning line")]
    [Range(4f, 9f)]
    public float warningHeight = 7f;
    
    [Tooltip("Khoảng thời gian check game over")]
    [Range(0.1f, 1f)]
    public float gameOverCheckInterval = 0.5f;
    #endregion

    #region Physics Settings
    [Header("Physics Settings")]
    [Tooltip("Gravity scale (Unity default = -9.81)")]
    public float gravity = -9.81f;
    
    [Tooltip("Default ball mass")]
    [Range(0.5f, 5f)]
    public float defaultMass = 1f;
    
    [Tooltip("Default bounciness")]
    [Range(0f, 1f)]
    public float defaultBounciness = 0.3f;
    
    [Tooltip("Default friction")]
    [Range(0f, 1f)]
    public float defaultFriction = 0.3f;
    
    [Tooltip("Linear damping (air resistance)")]
    [Range(0f, 2f)]
    public float linearDamping = 0.5f;
    
    [Tooltip("Angular damping (rotation resistance)")]
    [Range(0f, 2f)]
    public float angularDamping = 0.05f;
    
    [Tooltip("Physics timestep (Fixed Timestep)")]
    [Range(0.01f, 0.02f)]
    public float physicsTimestep = 0.02f;
    #endregion

    #region Difficulty Tiers
    [Header("Difficulty Tiers")]
    [Tooltip("Score thresholds cho từng difficulty tier")]
    public DifficultyTier[] difficultyTiers = new DifficultyTier[]
    {
        new DifficultyTier { name = "Easy", scoreThreshold = 0, probabilities = new float[] { 0.7f, 0.25f, 0.05f } },
        new DifficultyTier { name = "Medium", scoreThreshold = 500, probabilities = new float[] { 0.5f, 0.4f, 0.1f } },
        new DifficultyTier { name = "Hard", scoreThreshold = 1500, probabilities = new float[] { 0.3f, 0.5f, 0.2f } },
        new DifficultyTier { name = "Very Hard", scoreThreshold = 3000, probabilities = new float[] { 0.2f, 0.5f, 0.3f } }
    };
    #endregion

    #region Scoring Settings
    [Header("Scoring Settings")]
    [Tooltip("Base score multiplier")]
    [Range(0.5f, 2f)]
    public float scoreMultiplier = 1f;
    
    [Tooltip("Combo timeout (seconds)")]
    [Range(1f, 5f)]
    public float comboTimeout = 2f;
    
    [Tooltip("Max combo multiplier")]
    [Range(2f, 10f)]
    public float maxComboMultiplier = 5f;
    
    [Tooltip("Combo multiplier increment per merge")]
    [Range(0.1f, 1f)]
    public float comboMultiplierIncrement = 0.5f;
    #endregion

    #region Milestone Settings
    [Header("Milestone Bonuses")]
    [Tooltip("Milestone values và bonus points")]
    public MilestoneBonus[] milestoneBonuses = new MilestoneBonus[]
    {
        new MilestoneBonus { value = 64, bonusPoints = 100, showCelebration = true },
        new MilestoneBonus { value = 128, bonusPoints = 200, showCelebration = true },
        new MilestoneBonus { value = 256, bonusPoints = 500, showCelebration = true },
        new MilestoneBonus { value = 512, bonusPoints = 1000, showCelebration = true },
        new MilestoneBonus { value = 1024, bonusPoints = 2000, showCelebration = true },
        new MilestoneBonus { value = 2048, bonusPoints = 5000, showCelebration = true }
    };
    #endregion

    #region Animation Settings
    [Header("Animation Settings")]
    [Tooltip("Ball spawn animation duration")]
    [Range(0.1f, 1f)]
    public float spawnAnimationDuration = 0.2f;
    
    [Tooltip("Ball merge animation duration")]
    [Range(0.1f, 1f)]
    public float mergeAnimationDuration = 0.3f;
    
    [Tooltip("Score popup animation duration")]
    [Range(0.5f, 2f)]
    public float scorePopupDuration = 1f;
    
    [Tooltip("Combo indicator animation duration")]
    [Range(0.2f, 1f)]
    public float comboAnimationDuration = 0.3f;
    #endregion

    #region VFX Settings
    [Header("VFX Settings")]
    [Tooltip("Enable particle effects")]
    public bool enableParticles = true;
    
    [Tooltip("Particle pool size")]
    [Range(10, 100)]
    public int particlePoolSize = 50;
    
    [Tooltip("Screen shake intensity multiplier")]
    [Range(0f, 2f)]
    public float screenShakeIntensity = 1f;
    
    [Tooltip("Enable screen shake")]
    public bool enableScreenShake = true;
    #endregion

    #region Audio Settings
    [Header("Audio Settings")]
    [Tooltip("Default master volume")]
    [Range(0f, 1f)]
    public float defaultMasterVolume = 1f;
    
    [Tooltip("Default BGM volume")]
    [Range(0f, 1f)]
    public float defaultBGMVolume = 0.7f;
    
    [Tooltip("Default SFX volume")]
    [Range(0f, 1f)]
    public float defaultSFXVolume = 0.8f;
    
    [Tooltip("Enable haptic feedback (mobile)")]
    public bool enableHaptics = true;
    #endregion

    #region Performance Settings
    [Header("Performance Settings")]
    [Tooltip("Object pooling enabled")]
    public bool useObjectPooling = true;
    
    [Tooltip("Max active balls at once")]
    [Range(20, 200)]
    public int maxActiveBalls = 100;
    
    [Tooltip("Target frame rate")]
    [Range(30, 120)]
    public int targetFrameRate = 60;
    
    [Tooltip("VSync count (0 = off, 1 = on)")]
    [Range(0, 2)]
    public int vSyncCount = 1;
    #endregion

    #region Helper Methods
    /// <summary>
    /// Get difficulty tier dựa trên current score
    /// </summary>
    public DifficultyTier GetDifficultyTier(int currentScore)
    {
        DifficultyTier currentTier = difficultyTiers[0];
        
        foreach (var tier in difficultyTiers)
        {
            if (currentScore >= tier.scoreThreshold)
            {
                currentTier = tier;
            }
            else
            {
                break;
            }
        }
        
        return currentTier;
    }

    /// <summary>
    /// Get adjusted spawn probabilities dựa trên score
    /// </summary>
    public float[] GetAdjustedSpawnProbabilities(int currentScore)
    {
        DifficultyTier tier = GetDifficultyTier(currentScore);
        return tier.probabilities;
    }

    /// <summary>
    /// Get milestone bonus cho value
    /// </summary>
    public int GetMilestoneBonus(int value)
    {
        foreach (var milestone in milestoneBonuses)
        {
            if (milestone.value == value)
            {
                return milestone.bonusPoints;
            }
        }
        return 0;
    }

    /// <summary>
    /// Check if value is a milestone
    /// </summary>
    public bool IsMilestone(int value)
    {
        foreach (var milestone in milestoneBonuses)
        {
            if (milestone.value == value)
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Apply settings to Unity Physics
    /// </summary>
    public void ApplyPhysicsSettings()
    {
        Physics.gravity = new Vector3(0f, gravity, 0f);
        Time.fixedDeltaTime = physicsTimestep;
        
        Debug.Log($"Applied physics settings - Gravity: {gravity}, Timestep: {physicsTimestep}");
    }

    /// <summary>
    /// Apply performance settings
    /// </summary>
    public void ApplyPerformanceSettings()
    {
        Application.targetFrameRate = targetFrameRate;
        QualitySettings.vSyncCount = vSyncCount;
        
        Debug.Log($"Applied performance settings - FPS: {targetFrameRate}, VSync: {vSyncCount}");
    }

    /// <summary>
    /// Validate settings
    /// </summary>
    public bool ValidateSettings()
    {
        bool valid = true;

        // Validate spawn probabilities sum to 1
        float sum = 0f;
        foreach (float prob in spawnProbabilities)
        {
            sum += prob;
        }
        
        if (!Mathf.Approximately(sum, 1f))
        {
            Debug.LogWarning($"Spawn probabilities don't sum to 1.0 (sum = {sum})");
            valid = false;
        }

        // Validate spawn values and probabilities match
        if (spawnValues.Length != spawnProbabilities.Length)
        {
            Debug.LogError("Spawn values and probabilities arrays have different lengths!");
            valid = false;
        }

        // Validate death line above warning
        if (deathLineHeight <= warningHeight)
        {
            Debug.LogWarning("Death line should be higher than warning line!");
            valid = false;
        }

        // Validate difficulty tiers are sorted
        for (int i = 1; i < difficultyTiers.Length; i++)
        {
            if (difficultyTiers[i].scoreThreshold <= difficultyTiers[i - 1].scoreThreshold)
            {
                Debug.LogWarning("Difficulty tiers should be sorted by score threshold!");
                valid = false;
                break;
            }
        }

        return valid;
    }
    #endregion

    #region Editor Validation
    private void OnValidate()
    {
        // Auto-validate on changes
        ValidateSettings();

        // Clamp values
        spawnHeight = Mathf.Max(5f, spawnHeight);
        deathLineHeight = Mathf.Max(warningHeight + 0.5f, deathLineHeight);
        warningHeight = Mathf.Min(deathLineHeight - 0.5f, warningHeight);
    }
    #endregion
}

/// <summary>
/// Difficulty tier configuration
/// </summary>
[System.Serializable]
public class DifficultyTier
{
    [Tooltip("Tên tier")]
    public string name = "Easy";
    
    [Tooltip("Score threshold để đạt tier này")]
    public int scoreThreshold = 0;
    
    [Tooltip("Spawn probabilities cho tier này [2, 4, 8]")]
    public float[] probabilities = { 0.7f, 0.25f, 0.05f };
}

/// <summary>
/// Milestone bonus configuration
/// </summary>
[System.Serializable]
public class MilestoneBonus
{
    [Tooltip("Ball value")]
    public int value = 64;
    
    [Tooltip("Bonus points khi đạt milestone")]
    public int bonusPoints = 100;
    
    [Tooltip("Show celebration VFX/Animation")]
    public bool showCelebration = true;
}
