using UnityEngine;

/// <summary>
/// ScriptableObject chứa data cho mỗi loại ball
/// Tạo 1 asset cho mỗi giá trị (2, 4, 8, 16, ...)
/// </summary>
[CreateAssetMenu(fileName = "Ball_", menuName = "2048 Balls/Ball Data", order = 1)]
public class BallData : ScriptableObject
{
    [Header("Ball Properties")]
    [Tooltip("Giá trị của ball (2, 4, 8, 16, ...)")]
    public int value = 2;
    
    [Tooltip("Màu sắc đại diện cho ball này")]
    public Color color = Color.white;
    
    [Tooltip("Scale của ball (càng lớn càng scale nhiều)")]
    [Range(0.4f, 2f)]
    public float scale = 1f;

    [Header("Visuals")]
    [Tooltip("Sprite cho ball (PNG image từ Assets/Art/Sprites/Balls/)")]
    public Sprite sprite;
    
    [Tooltip("Material cho ball (có thể override color)")]
    public Material material;
    
    [Tooltip("Có glow effect không? (cho values >= 128)")]
    public bool hasGlow = false;
    
    [Tooltip("Cường độ glow (emission)")]
    [Range(0f, 2f)]
    public float glowIntensity = 0f;
    
    [Tooltip("Màu glow")]
    public Color glowColor = Color.white;
    
    [Tooltip("Có trail effect không? (cho values >= 512)")]
    public bool hasTrail = false;
    
    [Tooltip("Màu trail")]
    public Color trailColor = Color.white;
    
    [Tooltip("Width của trail")]
    [Range(0.1f, 1f)]
    public float trailWidth = 0.2f;
    
    [Tooltip("Thời gian trail tồn tại")]
    [Range(0.1f, 1f)]
    public float trailTime = 0.3f;

    [Header("Effects")]
    [Tooltip("Particle effect khi merge")]
    public GameObject mergeParticlesPrefab;
    
    [Tooltip("Số lượng particles khi merge")]
    public int mergeParticleCount = 30;
    
    [Tooltip("Kích thước particles")]
    public float mergeParticleSize = 0.2f;
    
    [Tooltip("Số lượng particles khi impact")]
    public int impactParticleCount = 10;
    
    [Tooltip("Sound effect khi merge")]
    public AudioClip mergeSound;
    
    [Tooltip("Thời gian spawn animation")]
    public float spawnAnimationDuration = 0.2f;
    
    [Tooltip("Thời gian merge animation")]
    public float mergeAnimationDuration = 0.3f;

    [Header("Physics")]
    [Tooltip("Mass của ball (ảnh hưởng đến physics)")]
    [Range(0.5f, 5f)]
    public float mass = 1f;
    
    [Tooltip("Bounce factor")]
    [Range(0f, 1f)]
    public float bounciness = 0.3f;
    
    [Tooltip("Friction factor")]
    [Range(0f, 1f)]
    public float friction = 0.3f;
    
    [Header("Collider Settings")]
    [Tooltip("Collider radius multiplier (% của visual size)\n• 1.0 = 100% (bằng sprite)\n• 0.9 = 90% (sát nhau hơn)\n• 0.8 = 80% (rất sát)")]
    [Range(0.5f, 1.2f)]
    public float colliderRadiusMultiplier = 0.9f;
    
    [Tooltip("Override với absolute radius (nếu > 0)\nBỏ qua multiplier, dùng giá trị cố định này")]
    [Range(0f, 1f)]
    public float colliderRadiusAbsolute = 0f;
    
    [Header("Rolling Settings")]
    [Tooltip("Cho phép ball lăn/xoay khi va chạm?\n• TRUE = Lăn tự nhiên (giống game thật)\n• FALSE = Không xoay (số luôn thẳng)")]
    public bool allowRolling = true;
    
    [Tooltip("Tốc độ giảm xoay (0 = lăn mãi, 1 = dừng nhanh)")]
    [Range(0f, 5f)]
    public float angularDrag = 1.5f;

    #region Helper Methods
    /// <summary>
    /// Lấy ball data cho giá trị tiếp theo (doubled)
    /// </summary>
    public int GetNextValue()
    {
        return value * 2;
    }

    /// <summary>
    /// Check if this is a high-value ball
    /// </summary>
    public bool IsHighValue()
    {
        return value >= 128;
    }

    /// <summary>
    /// Check if this is the legendary 2048 ball
    /// </summary>
    public bool IsLegendary()
    {
        return value >= 2048;
    }
    #endregion

    #region Validation
    private void OnValidate()
    {
        // Ensure value is power of 2
        if (value < 2)
            value = 2;
        
        // Auto-calculate mass based on value
        mass = Mathf.Max(0.5f, value / 4f);
        mass = Mathf.Min(mass, 5f); // cap at 5
    }
    #endregion
}
