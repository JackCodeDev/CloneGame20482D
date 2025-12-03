using System.Collections;
using UnityEngine;

/// <summary>
/// 2D Ball controller using SpriteRenderer and Rigidbody2D
/// Optimized for mobile 2D physics with sprite-based visuals
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
public class Ball2D : MonoBehaviour
{
    #region Properties
    [Header("Ball Data")]
    [SerializeField] private BallData ballData;
    [SerializeField] private int value;
    
    public int Value => value;
    public BallData Data => ballData;
    #endregion

    #region State
    [Header("State")]
    [SerializeField] private bool isMerging = false;
    [SerializeField] private bool isSettled = false;
    [SerializeField] private float settleTimer = 0f;
    [SerializeField] private float settleThreshold = 0.5f;  // Thời gian cần đứng yên
    [SerializeField] private float settleVelocityThreshold = 0.5f;  // Increased from 0.2 - dễ settle hơn khi nhiều balls
    [SerializeField] private float manualMergeVelocityThreshold = 2f;  // For manual merge check - very relaxed!
    
    private float lastSettledMergeAttemptTime = -999f;  // Track last OnCollisionStay merge attempt
    private const float SETTLED_MERGE_COOLDOWN = 0.2f;  // Only try settled merge every 0.2s (reduced from 0.5s)
    
    public bool IsMerging => isMerging;
    public bool IsSettled => isSettled;
    #endregion

    #region Components
    private Rigidbody2D rb;
    private CircleCollider2D col;
    private SpriteRenderer spriteRenderer;
    private TrailRenderer trail;
    
    // Helper to check velocity from outside
    public float VelocityMagnitude => rb != null ? rb.linearVelocity.magnitude : 0f;
    #endregion

    #region Number Display
    [Header("Number Display")]
    [SerializeField] private Canvas numberCanvas;
    [SerializeField] private TMPro.TextMeshProUGUI numberText;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<CircleCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        trail = GetComponent<TrailRenderer>();
        
        // Find number display components
        numberCanvas = GetComponentInChildren<Canvas>();
        numberText = GetComponentInChildren<TMPro.TextMeshProUGUI>();
    }

    private void Start()
    {
        if (ballData != null)
        {
            InitializeFromData(ballData);
        }
    }

    private void Update()
    {
        // Track settle time
        if (rb != null && rb.linearVelocity.magnitude < settleVelocityThreshold)
        {
            settleTimer += Time.deltaTime;
            
            if (settleTimer >= settleThreshold && !isSettled)
            {
                isSettled = true;
                OnSettled();
                Debug.Log($"{gameObject.name}({value}) marked as SETTLED at velocity {rb.linearVelocity.magnitude:F3}");
            }
        }
        else
        {
            if (isSettled)
            {
                isSettled = false;
                Debug.Log($"{gameObject.name}({value}) UN-SETTLED due to velocity {rb.linearVelocity.magnitude:F3}");
            }
            else
            {
                // Ball is still moving, reset timer
                settleTimer = 0f;
            }
        }
        
        // Make number always face up (no rotation)
        if (numberCanvas != null)
        {
            numberCanvas.transform.rotation = Quaternion.identity;
        }
        
        // CRITICAL: Manual merge check for settled balls
        // This is a fallback when OnCollisionStay doesn't fire (physics sleep)
        // ALSO checks even if not fully settled - just needs low-ish velocity!
        if (!isMerging && Time.time - lastManualMergeCheckTime > MANUAL_MERGE_CHECK_INTERVAL)
        {
            // Check if velocity is below manual merge threshold (very relaxed!)
            if (rb != null && rb.linearVelocity.magnitude < manualMergeVelocityThreshold)
            {
                lastManualMergeCheckTime = Time.time;
                CheckForNearbyMerge();
            }
        }
    }
    
    private float lastManualMergeCheckTime = -999f;
    private const float MANUAL_MERGE_CHECK_INTERVAL = 0.3f;  // Check every 0.3s (reduced from 0.5s for faster merges)
    
    private void CheckForNearbyMerge()
    {
        // Find all nearby Ball2D objects
        float searchRadius = col != null ? col.radius * 2.2f : 1f;
        Collider2D[] nearbyColliders = Physics2D.OverlapCircleAll(transform.position, searchRadius);
        
        int ballsFound = 0;
        int candidatesFound = 0;
        
        foreach (Collider2D otherCollider in nearbyColliders)
        {
            if (otherCollider.gameObject == gameObject)
                continue;  // Skip self
            
            Ball2D otherBall = otherCollider.GetComponent<Ball2D>();
            if (otherBall == null)
                continue;  // Not a ball
            
            ballsFound++;
            
            // Check merge conditions - RELAXED: Don't require fully settled, just low-ish velocity!
            bool otherLowVelocity = otherBall.VelocityMagnitude < manualMergeVelocityThreshold;
            if (!otherBall.IsMerging && otherLowVelocity && otherBall.Value == value)
            {
                candidatesFound++;
                
                // Both balls nearly settled (low velocity), same value, close together
                float distance = Vector2.Distance(transform.position, otherBall.transform.position);
                float mergeDistance = (col != null ? col.radius : 0.5f) * 2.1f;  // Slightly more than 2x radius
                
                if (distance < mergeDistance)
                {
                    Debug.Log($"[MANUAL-MERGE] Detected nearby settled balls: {gameObject.name}({value}) and {otherBall.gameObject.name}({otherBall.Value}) - distance={distance:F2}, myID={GetInstanceID()}, otherID={otherBall.GetInstanceID()}");
                    
                    // Only higher InstanceID attempts merge
                    if (GetInstanceID() > otherBall.GetInstanceID())
                    {
                        Debug.Log($"[MANUAL-MERGE] This ball (ID={GetInstanceID()}) will attempt merge");
                        TryMerge(otherBall);
                    }
                    else
                    {
                        Debug.Log($"[MANUAL-MERGE] Other ball (ID={otherBall.GetInstanceID()}) should handle merge");
                    }
                    
                    return;  // Only try one merge per check
                }
                else
                {
                    Debug.Log($"[MANUAL-MERGE] Ball {otherBall.gameObject.name}({otherBall.Value}) too far: distance={distance:F2}, mergeDistance={mergeDistance:F2}");
                }
            }
        }
        
        // Debug: Log if no candidates found
        if (ballsFound > 0 && candidatesFound == 0)
        {
            Debug.Log($"[MANUAL-MERGE] {gameObject.name}({value}) found {ballsFound} nearby balls but 0 candidates (low velocity, same value)");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // CRITICAL: If already merging, ignore ALL collisions!
        // This prevents queued collision events from firing after merge starts
        if (isMerging)
        {
            Debug.Log($"[{gameObject.name}] Collision ignored - already merging");
            return;
        }
        
        // Reset settle state on any collision
        settleTimer = 0f;
        isSettled = false;
        
        Debug.Log($"[{gameObject.name}] Collision with {collision.gameObject.name}");
        
        // Check for merge
        Ball2D otherBall = collision.gameObject.GetComponent<Ball2D>();
        
        if (otherBall != null)
        {
            Debug.Log($"[{gameObject.name} Value={value}] collided with [{otherBall.gameObject.name} Value={otherBall.Value}] - isMerging={isMerging}, other.isMerging={otherBall.IsMerging}");
            
            // ALWAYS call TryMerge - it will handle all checks internally
            // This prevents race conditions from check-then-act pattern
            TryMerge(otherBall);
        }
        
        // Play impact effects
        PlayImpactEffect(collision);
    }
    
    private void OnCollisionStay2D(Collision2D collision)
    {
        // Ignore if merging
        if (isMerging)
            return;
        
        // Keep resetting settle if still colliding with force
        if (rb != null && rb.linearVelocity.magnitude > settleVelocityThreshold)
        {
            settleTimer = 0f;
            isSettled = false;
        }
        
        // CRITICAL: Try merge even if balls are settled and touching!
        // This handles cases where balls settle into contact without triggering OnCollisionEnter2D
        // Use cooldown to prevent spamming TryMerge every frame
        Ball2D otherBall = collision.gameObject.GetComponent<Ball2D>();
        if (otherBall != null && !isMerging && !otherBall.IsMerging && value == otherBall.Value)
        {
            // Only proceed if same value (skip if different, but DON'T return - let other collision events process)
            
            // Check cooldown to prevent spam
            float timeSinceLastAttempt = Time.time - lastSettledMergeAttemptTime;
            if (timeSinceLastAttempt < SETTLED_MERGE_COOLDOWN)
                return;
            
            // Check if both balls are nearly settled (low velocity) - VERY RELAXED!
            float thisVel = VelocityMagnitude;
            float otherVel = otherBall.VelocityMagnitude;
            bool thisNearlySettled = thisVel < manualMergeVelocityThreshold;  // Use configurable threshold
            bool otherNearlySettled = otherVel < manualMergeVelocityThreshold;
            
            // Debug log for diagnostics (only if velocities are somewhat low)
            if (thisVel < manualMergeVelocityThreshold * 1.5f && otherVel < manualMergeVelocityThreshold * 1.5f)
            {
                Debug.Log($"[STAY] {gameObject.name}({value}) touching {otherBall.gameObject.name}({otherBall.Value}) - thisVel={thisVel:F2}, otherVel={otherVel:F2}, settled={thisNearlySettled && otherNearlySettled}");
            }
            
            if (thisNearlySettled && otherNearlySettled)
            {
                // Only attempt if THIS ball has higher InstanceID (prevent both balls trying)
                if (GetInstanceID() > otherBall.GetInstanceID())
                {
                    Debug.Log($"[MERGE] Nearly-settled balls touching - attempting merge: {value} + {otherBall.Value} (vel: {thisVel:F2}, {otherVel:F2})");
                    lastSettledMergeAttemptTime = Time.time;
                    TryMerge(otherBall);
                }
            }
        }
    }
    #endregion

    #region Initialization
    /// <summary>
    /// Initialize ball from BallData ScriptableObject
    /// </summary>
    public void InitializeFromData(BallData data)
    {
        ballData = data;
        value = data.value;
        
        SetupVisuals();
        SetupPhysics();
        SetupEffects();
        
        // Play spawn animation
        if (gameObject.activeInHierarchy)
        {
            StartCoroutine(SpawnAnimation());
        }
    }

    /// <summary>
    /// Initialize with specific value (finds BallData from database)
    /// </summary>
    public void Initialize(int ballValue)
    {
        Debug.Log($"[INIT] Initializing {gameObject.name} with value {ballValue}");
        
        value = ballValue;
        
        // Reset state
        isSettled = false;
        isMerging = false;
        settleTimer = 0f;
        lastSettledMergeAttemptTime = -999f;  // Reset cooldown timer
        lastManualMergeCheckTime = -999f;  // Reset manual merge check timer
        
        // Enable physics and collider (in case disabled from previous merge)
        EnablePhysics();
        
        ballData = BallDatabase.Instance?.GetBallData(value);
        
        if (ballData != null)
        {
            Debug.Log($"[INIT] ✅ Found BallData for value {value}. Initializing from data.");
            InitializeFromData(ballData);
        }
        else
        {
            Debug.LogWarning($"[INIT] ⚠️ No BallData for value {value}. Using fallback visuals.");
            SetupBasicVisuals();
            SetupPhysics();
        }
        
        // Verify value was set correctly
        Debug.Log($"[INIT] ✅ {gameObject.name} initialized. Value={this.value}, isMerging={isMerging}");
    }
    #endregion

    #region Visual Setup
    private void SetupVisuals()
    {
        if (ballData == null) return;
        
        // Set scale
        transform.localScale = Vector3.one * ballData.scale;
        
        // Set sprite and color
        if (spriteRenderer != null)
        {
            // Assign sprite từ BallData (ball-2.png, ball-4.png, etc.)
            if (ballData.sprite != null)
            {
                spriteRenderer.sprite = ballData.sprite;
                
                // Dùng sprite gốc, KHÔNG tint màu (giữ nguyên màu trong PNG)
                spriteRenderer.color = Color.white;
            }
            else
            {
                // Fallback: Nếu không có sprite, dùng color để tô màu
                spriteRenderer.color = ballData.color;
            }
            
            spriteRenderer.sortingOrder = 10;
        }
        
        // Setup number display
        UpdateNumberDisplay();
        
        // Setup name for debugging
        gameObject.name = $"Ball2D_{value}";
    }

    private void SetupBasicVisuals()
    {
        Color color = GetColorForValue(value);
        float scale = GetScaleForValue(value);
        
        transform.localScale = Vector3.one * scale;
        
        if (spriteRenderer != null)
        {
            spriteRenderer.color = color;
            spriteRenderer.sortingOrder = 10;
        }
        
        UpdateNumberDisplay();
        gameObject.name = $"Ball2D_{value}";
    }

    private void UpdateNumberDisplay()
    {
        if (numberText != null)
        {
            numberText.text = value.ToString();
            
            // Scale text based on number of digits
            if (value >= 1000)
            {
                numberText.fontSize = 60;
            }
            else if (value >= 100)
            {
                numberText.fontSize = 72;
            }
            else
            {
                numberText.fontSize = 84;
            }
        }
    }

    private Color GetColorForValue(int val)
    {
        // Fallback colors matching mobile game reference
        switch (val)
        {
            case 2: return new Color(1f, 0.2f, 0.4f); // Red-Pink #FF3366
            case 4: return new Color(1f, 0.67f, 0f); // Orange #FFAA00
            case 8: return new Color(0.8f, 1f, 0f); // Yellow-Green #CCFF00
            case 16: return new Color(0f, 0.8f, 1f); // Cyan #00CCFF
            case 32: return new Color(0.4f, 0.4f, 1f); // Blue #6666FF
            case 64: return new Color(1f, 0f, 1f); // Magenta #FF00FF
            case 128: return new Color(0.6f, 0.4f, 1f); // Purple #9966FF
            case 256: return new Color(1f, 0.4f, 0f); // Dark Orange #FF6600
            case 512: return new Color(1f, 0.84f, 0f); // Gold #FFD700
            case 1024: return new Color(0.75f, 0.75f, 0.75f); // Silver #C0C0C0
            case 2048: return Color.white; // White #FFFFFF
            default: return Color.magenta; // Error color
        }
    }

    private float GetScaleForValue(int val)
    {
        float baseScale = 0.5f;
        float increment = 0.05f;
        int power = (int)Mathf.Log(val, 2) - 1;
        return baseScale + (power * increment);
    }
    #endregion

    #region Physics Setup
    private void SetupPhysics()
    {
        if (rb == null) return;
        
        if (ballData != null)
        {
            rb.mass = ballData.mass;
            rb.linearDamping = ballData.friction;
            rb.angularDamping = ballData.angularDrag;
        }
        else
        {
            rb.mass = 1f;
            rb.linearDamping = 0.3f;
            rb.angularDamping = 1.5f;
        }
        
        // 2D physics settings
        rb.gravityScale = 1f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        
        // Rolling constraint (cho phép lăn hoặc giữ thẳng)
        if (ballData != null && ballData.allowRolling)
        {
            // Cho phép ball lăn tự nhiên
            rb.constraints = RigidbodyConstraints2D.None;
        }
        else
        {
            // Freeze rotation - số luôn thẳng (giống game mobile)
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
        
        // Circle collider
        if (col != null)
        {
            float colliderRadius;
            float visualRadius = 0.5f; // Sprite default radius
            
            if (ballData != null)
            {
                // Ưu tiên dùng absolute radius nếu được set
                if (ballData.colliderRadiusAbsolute > 0f)
                {
                    colliderRadius = ballData.colliderRadiusAbsolute;
                }
                else
                {
                    // Dùng multiplier từ BallData
                    colliderRadius = visualRadius * ballData.colliderRadiusMultiplier;
                }
            }
            else
            {
                // Fallback: 90% của visual
                colliderRadius = visualRadius * 0.9f;
            }
            
            col.radius = colliderRadius;
        }
    }

    public void EnablePhysics()
    {
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.simulated = true;
        }
        
        // Re-enable collider
        if (col != null)
        {
            col.enabled = true;
        }
    }

    public void DisablePhysics()
    {
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.simulated = false;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
        
        // CRITICAL: Disable collider to prevent collision during merge!
        if (col != null)
        {
            col.enabled = false;
        }
    }
    
    /// <summary>
    /// Reset all state flags - CRITICAL for object pooling!
    /// Called when ball is returned to pool to ensure clean state for reuse
    /// </summary>
    public void ResetState()
    {
        // Reset state flags
        isMerging = false;
        isSettled = false;
        settleTimer = 0f;
        lastSettledMergeAttemptTime = -999f;
        
        // Reset value to 0 (will be set by Initialize)
        value = 0;
        ballData = null;
        
        // Reset physics
        EnablePhysics();
        
        Debug.Log($"[BALL] State reset for {gameObject.name}");
    }
    #endregion

    #region Effects Setup
    private void SetupEffects()
    {
        if (ballData == null) return;
        
        // Trail effect
        if (trail != null && ballData.hasTrail)
        {
            trail.enabled = true;
            trail.time = ballData.trailTime;
            trail.widthMultiplier = ballData.trailWidth;
            trail.startColor = ballData.trailColor;
            trail.endColor = new Color(ballData.trailColor.r, ballData.trailColor.g, ballData.trailColor.b, 0f);
        }
        else if (trail != null)
        {
            trail.enabled = false;
        }
    }
    #endregion

    #region Merge Logic
    private void TryMerge(Ball2D otherBall)
    {
        Debug.Log($"[MERGE] TryMerge called: {value} vs {otherBall.Value}");
        
        // CRITICAL: Check InstanceID FIRST to ensure only one ball handles merge
        // This prevents race condition where both balls try to merge simultaneously
        if (GetInstanceID() < otherBall.GetInstanceID())
        {
            Debug.Log($"[MERGE] Other ball will handle merge (InstanceID: {GetInstanceID()} < {otherBall.GetInstanceID()})");
            return;
        }
        
        // IMMEDIATELY mark as merging to block other ball's simultaneous TryMerge!
        // This MUST happen before any other checks to prevent race window
        if (isMerging || otherBall.IsMerging)
        {
            Debug.LogWarning($"[MERGE] Already merging! This={isMerging}, Other={otherBall.IsMerging}. Aborting.");
            return;
        }
        
        // Set flags NOW to prevent race
        isMerging = true;
        otherBall.isMerging = true;
        
        Debug.Log($"[MERGE] Flags set! Proceeding with merge checks...");
        
        // Check if same value
        if (otherBall.Value != this.Value)
        {
            Debug.Log($"[MERGE] Values don't match: {value} != {otherBall.Value}");
            // Reset flags before returning
            isMerging = false;
            otherBall.isMerging = false;
            return;
        }
        
        // Check if can merge (not at max value)
        if (this.Value >= 2048)
        {
            Debug.Log($"[MERGE] Max value reached: {value}");
            // Reset flags before returning
            isMerging = false;
            otherBall.isMerging = false;
            return;
        }
        
        Debug.Log($"✅ [MERGE] MERGING {value} + {value} = {value * 2}!");
        
        // CRITICAL: Disable physics IMMEDIATELY to prevent further collisions!
        // This must happen BEFORE starting the coroutine
        DisablePhysics();
        otherBall.DisablePhysics();
        Debug.Log($"[MERGE] Physics disabled immediately to prevent re-collision");
        
        // Calculate merge position (midpoint)
        Vector2 mergePos = (Vector2)transform.position + ((Vector2)otherBall.transform.position - (Vector2)transform.position) / 2f;
        
        // Start merge coroutine
        StartCoroutine(MergeCoroutine(otherBall, mergePos));
    }

    private IEnumerator MergeCoroutine(Ball2D otherBall, Vector2 mergePosition)
    {
        Debug.Log($"[MERGE] MergeCoroutine started for {value} + {value}");
        Debug.Log($"[MERGE] Physics already disabled, starting animation...");
        
        // Move both balls to merge position
        float duration = 0.2f;
        float elapsed = 0f;
        
        Vector2 startPos1 = transform.position;
        Vector2 startPos2 = otherBall.transform.position;
        
        Vector3 startScale1 = transform.localScale;
        Vector3 startScale2 = otherBall.transform.localScale;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            
            if (this != null)
            {
                transform.position = Vector2.Lerp(startPos1, mergePosition, t);
                transform.localScale = Vector3.Lerp(startScale1, Vector3.zero, t);
            }
            
            if (otherBall != null)
            {
                otherBall.transform.position = Vector2.Lerp(startPos2, mergePosition, t);
                otherBall.transform.localScale = Vector3.Lerp(startScale2, Vector3.zero, t);
            }
            
            yield return null;
        }
        
        Debug.Log($"[MERGE] Animation complete");
        
        // Calculate new value
        int newValue = value * 2;
        
        // Check BallSpawner
        if (BallSpawner.Instance == null)
        {
            Debug.LogError("[MERGE] BallSpawner.Instance is NULL! Cannot complete merge!");
            yield break;
        }
        
        Debug.Log($"[MERGE] Returning balls to pool: {gameObject.name} and {otherBall.gameObject.name}");
        
        // Return balls to pool
        BallSpawner.Instance.ReturnBallToPool(gameObject, value);
        BallSpawner.Instance.ReturnBallToPool(otherBall.gameObject, otherBall.Value);
        
        Debug.Log($"[MERGE] Spawning merged ball value {newValue} at {mergePosition}");
        
        // Spawn new merged ball
        GameObject newBall = BallSpawner.Instance.SpawnMergedBall(newValue, mergePosition);
        
        if (newBall != null)
        {
            Debug.Log($"[MERGE] ✅ Merged ball spawned: {newBall.name}");
        }
        else
        {
            Debug.LogError($"[MERGE] ❌ Failed to spawn merged ball!");
        }
        
        // Play merge effects
        AudioManager.Instance?.PlaySFX("Merge");
        
        // Get color for merged ball
        Color mergeColor = GetColorForValue(newValue);
        VFXManager.Instance?.PlayMergeEffect(mergePosition, mergeColor, newValue);
        
        // Update score
        GameManager.Instance?.AddScore(newValue, true);
        
        Debug.Log($"✅ Merged complete: {value} + {value} = {newValue}");
    }
    #endregion

    #region Animation & Effects
    private IEnumerator SpawnAnimation()
    {
        Vector3 targetScale = transform.localScale;
        transform.localScale = Vector3.zero;
        
        float duration = 0.3f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            
            // Smooth bounce animation
            transform.localScale = Vector3.Lerp(Vector3.zero, targetScale, Mathf.SmoothStep(0, 1, t));
            
            yield return null;
        }
        
        transform.localScale = targetScale;
    }

    private void OnSettled()
    {
        Debug.Log($"Ball {value} settled");
        BallSpawner.Instance?.OnBallSettled();
    }

    private void PlayImpactEffect(Collision2D collision)
    {
        // Play sound based on impact force
        float impactForce = collision.relativeVelocity.magnitude;
        
        if (impactForce > 2f)
        {
            AudioManager.Instance?.PlaySFX("BallImpact");
        }
        
        // Optional: Spawn particle effect at impact point
        if (collision.contactCount > 0)
        {
            Vector2 impactPoint = collision.contacts[0].point;
            // VFXManager.Instance?.PlayImpactEffect(impactPoint);
        }
    }
    #endregion

    #region Helper Methods
    /// <summary>
    /// Load sprite for specific ball value (if using sprite atlas)
    /// </summary>
    private Sprite LoadBallSprite(int val)
    {
        // Load from Resources or Sprite Atlas
        string spriteName = $"ball_{val:D4}";
        Sprite sprite = Resources.Load<Sprite>($"Sprites/Balls/{spriteName}");
        
        if (sprite == null)
        {
            Debug.LogWarning($"Ball sprite not found: {spriteName}");
        }
        
        return sprite;
    }
    #endregion
    
    #region Editor Gizmos
    #if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        // Vẽ collider radius (màu xanh lá)
        if (col != null)
        {
            UnityEditor.Handles.color = new Color(0f, 1f, 0f, 0.3f);
            UnityEditor.Handles.DrawWireDisc(transform.position, Vector3.forward, col.radius * transform.localScale.x);
            
            UnityEditor.Handles.color = new Color(0f, 1f, 0f, 0.1f);
            UnityEditor.Handles.DrawSolidDisc(transform.position, Vector3.forward, col.radius * transform.localScale.x);
        }
        
        // Vẽ visual radius (màu vàng)
        float visualRadius = 0.5f * transform.localScale.x;
        UnityEditor.Handles.color = new Color(1f, 1f, 0f, 0.5f);
        UnityEditor.Handles.DrawWireDisc(transform.position, Vector3.forward, visualRadius);
        
        // Label
        UnityEditor.Handles.Label(
            transform.position + Vector3.up * 0.6f,
            $"Ball {value}\nCollider: {(col != null ? col.radius : 0):F2}\nVisual: {visualRadius:F2}",
            new GUIStyle()
            {
                normal = { textColor = Color.white },
                alignment = UnityEngine.TextAnchor.MiddleCenter
            }
        );
    }
    #endif
    #endregion
}
