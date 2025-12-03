# 🎮 CORE GAMEPLAY IMPLEMENTATION - THE COMPLETE GUIDE

> **AAA Production Documentation | Part 13 of 28** ⭐ **MOST CRITICAL**

---

## 🎯 OBJECTIVES

Build the complete working game from scratch:
- ✅ Physics-based ball dropping
- ✅ Collision detection & merging
- ✅ Object pooling for performance
- ✅ Score system integration
- ✅ **PLAYABLE PROTOTYPE IN 120 MINUTES!**

**⏱️ Time:** 120 minutes (2 hours)  
**Prerequisites:** Docs 01-12 complete  
**Deliverable:** Working 2048 Ball game!

---

## 📋 IMPLEMENTATION ROADMAP

```
Section A: Scene Setup             (15 min)
Section B: Ball System              (30 min) ⭐
Section C: BallData & Database      (20 min)
Section D: Spawning & Pooling       (25 min) ⭐
Section E: Merge Detection          (15 min)
Section F: Testing & Debug          (15 min)
────────────────────────────────────────────
TOTAL:                              120 min
```

---

## 🏗️ SECTION A: SCENE SETUP (15 min)

### Step 1: Create Gameplay Scene

```
File → New Scene
File → Save As → "Gameplay.unity"
Location: Assets/_Project/Scenes/Gameplay.unity
```

### Step 2: Setup Main Camera

```
Hierarchy → Main Camera

Inspector:
├─ Transform
│  └─ Position: (0, 0, -10)
│
├─ Camera
│  ├─ Projection: Orthographic
│  ├─ Size: 5
│  ├─ Clipping Planes: Near 0.3, Far 1000
│  ├─ Background: #1A1A2E (dark blue)
│  └─ Culling Mask: Everything
│
└─ Audio Listener: ✓ (keep default)
```

### Step 3: Create Container

```
Hierarchy → Create Empty → "Container"

Transform:
├─ Position: (0, -2, 0)
├─ Rotation: (0, 0, 0)
└─ Scale: (1, 1, 1)
```

### Step 4: Add Walls

```
Container → Create Empty → "WallLeft"

Components:
├─ Add BoxCollider2D
│  ├─ Size: (0.2, 10)
│  └─ Offset: (-3.5, 0)
│
└─ (No Rigidbody needed - static collider)

Duplicate for WallRight:
├─ Offset: (3.5, 0)

Create "Ground":
├─ BoxCollider2D
├─ Size: (7, 0.2)
└─ Offset: (0, -5)
```

### Step 5: Death Line

```
Container → Create Empty → "DeathLine"

Transform:
├─ Position: (0, 3, 0)

Components:
├─ Add BoxCollider2D
│  ├─ Size: (7, 0.1)
│  ├─ Is Trigger: ✓ TRUE
│  └─ Offset: (0, 0)
│
└─ Add Script: DeathLine.cs (create later)
```

**✅ Checkpoint:** Scene has camera, container, walls, ground, death line

---

## ⚽ SECTION B: BALL SYSTEM (30 min) ⭐ CRITICAL

### Step 1: Create Ball Prefab

```
Hierarchy → Create → 2D Object → Sprite → Circle

Rename to: "Ball"

Transform:
├─ Position: (0, 2, 0)
├─ Rotation: (0, 0, 0)
└─ Scale: (0.8, 0.8, 1)

SpriteRenderer:
├─ Sprite: Circle (default)
├─ Color: White
├─ Material: Sprites-Default
└─ Sorting Layer: Default, Order 0
```

### Step 2: Add Physics Components

```
Ball → Add Component → Rigidbody 2D

Rigidbody2D:
├─ Body Type: Dynamic
├─ Material: None
├─ Simulated: ✓
├─ Use Auto Mass: ✗
├─ Mass: 1
├─ Linear Drag: 0.3
├─ Angular Drag: 1.5
├─ Gravity Scale: 1
├─ Collision Detection: Continuous
├─ Sleeping Mode: Start Awake
├─ Interpolate: Interpolate
└─ Constraints: Freeze Rotation Z ✓

Ball → Add Component → Circle Collider 2D

CircleCollider2D:
├─ Material: None
├─ Is Trigger: ✗
├─ Used By Effector: ✗
├─ Offset: (0, 0)
└─ Radius: 0.4
```

### Step 3: Create Ball2D Script

**Assets/Scripts/Gameplay/Entities/Ball2D.cs:**

```csharp
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
public class Ball2D : MonoBehaviour
{
    #region Fields
    [Header("Ball Data")]
    [SerializeField] private int value;
    [SerializeField] private BallData ballData;
    
    [Header("State")]
    [SerializeField] private bool isMerging = false;
    [SerializeField] private bool isSettled = false;
    [SerializeField] private float settleTimer = 0f;
    
    // Thresholds
    private const float SETTLE_TIME = 0.5f;
    private const float SETTLE_VELOCITY = 0.5f;
    private const float MERGE_VELOCITY_THRESHOLD = 2f;
    private const float MERGE_CHECK_INTERVAL = 0.3f;
    private const float SETTLED_MERGE_COOLDOWN = 0.2f;
    
    // Timers
    private float lastManualMergeCheckTime = -999f;
    private float lastSettledMergeAttemptTime = -999f;
    
    // Components
    private Rigidbody2D rb;
    private CircleCollider2D col;
    private SpriteRenderer spriteRenderer;
    
    // Properties
    public int Value => value;
    public bool IsMerging => isMerging;
    public bool IsSettled => isSettled;
    public float VelocityMagnitude => rb != null ? rb.linearVelocity.magnitude : 0f;
    #endregion
    
    #region Unity Lifecycle
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<CircleCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    private void Update()
    {
        // Settle detection
        UpdateSettleState();
        
        // Manual merge fallback (for physics sleeping balls)
        if (!isMerging && Time.time - lastManualMergeCheckTime > MERGE_CHECK_INTERVAL)
        {
            if (rb != null && rb.linearVelocity.magnitude < MERGE_VELOCITY_THRESHOLD)
            {
                lastManualMergeCheckTime = Time.time;
                CheckForNearbyMerge();
            }
        }
    }
    
    private void UpdateSettleState()
    {
        if (rb == null) return;
        
        if (rb.linearVelocity.magnitude < SETTLE_VELOCITY)
        {
            settleTimer += Time.deltaTime;
            if (settleTimer >= SETTLE_TIME && !isSettled)
            {
                isSettled = true;
                Debug.Log($"[BALL] {gameObject.name} settled");
            }
        }
        else
        {
            settleTimer = 0f;
            isSettled = false;
        }
    }
    #endregion
    
    #region Initialization
    public void Initialize(int ballValue)
    {
        Debug.Log($"[INIT] Initializing {gameObject.name} with value {ballValue}");
        
        value = ballValue;
        isMerging = false;
        isSettled = false;
        settleTimer = 0f;
        lastManualMergeCheckTime = -999f;
        lastSettledMergeAttemptTime = -999f;
        
        EnablePhysics();
        
        // Load BallData from database
        ballData = BallDatabase.Instance?.GetBallData(value);
        
        if (ballData != null)
        {
            SetupFromData();
        }
        else
        {
            Debug.LogWarning($"[INIT] No BallData for value {value}. Using defaults.");
            SetupDefaults();
        }
        
        Debug.Log($"[INIT] ✅ {gameObject.name} initialized. Value={value}, isMerging={isMerging}");
    }
    
    private void SetupFromData()
    {
        // Visual
        if (ballData.sprite != null)
            spriteRenderer.sprite = ballData.sprite;
        spriteRenderer.color = ballData.color;
        transform.localScale = Vector3.one * ballData.scale;
        
        // Physics
        rb.mass = ballData.mass;
        rb.linearDamping = ballData.friction;
        col.radius = ballData.radius;
    }
    
    private void SetupDefaults()
    {
        // Fallback visuals based on value
        spriteRenderer.color = GetColorForValue(value);
        transform.localScale = Vector3.one * 0.8f;
    }
    
    private Color GetColorForValue(int val)
    {
        return val switch
        {
            2 => new Color(1f, 0.2f, 0.4f),     // Red-Pink
            4 => new Color(1f, 0.67f, 0f),       // Orange
            8 => new Color(0.8f, 1f, 0f),        // Yellow-Green
            16 => new Color(0f, 0.8f, 1f),       // Cyan
            32 => new Color(0.4f, 0.4f, 1f),     // Blue
            64 => new Color(1f, 0f, 1f),         // Magenta
            128 => new Color(0.6f, 0.4f, 1f),    // Purple
            256 => new Color(1f, 0.4f, 0f),      // Dark Orange
            512 => new Color(1f, 0.84f, 0f),     // Gold
            1024 => new Color(0.75f, 0.75f, 0.75f), // Silver
            2048 => Color.white,                 // White
            _ => Color.magenta                   // Error
        };
    }
    #endregion
    
    #region Collision & Merge
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isMerging) return;
        
        settleTimer = 0f;
        isSettled = false;
        
        Ball2D otherBall = collision.gameObject.GetComponent<Ball2D>();
        if (otherBall != null)
        {
            Debug.Log($"[COLLISION] {gameObject.name}({value}) hit {otherBall.gameObject.name}({otherBall.Value})");
            TryMerge(otherBall);
        }
    }
    
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (isMerging) return;
        
        Ball2D otherBall = collision.gameObject.GetComponent<Ball2D>();
        if (otherBall == null || otherBall.Value != value) return;
        
        // Cooldown check
        if (Time.time - lastSettledMergeAttemptTime < SETTLED_MERGE_COOLDOWN)
            return;
        
        // Low velocity check
        bool thisSettled = VelocityMagnitude < MERGE_VELOCITY_THRESHOLD;
        bool otherSettled = otherBall.VelocityMagnitude < MERGE_VELOCITY_THRESHOLD;
        
        if (thisSettled && otherSettled)
        {
            // InstanceID arbitration (higher ID handles merge)
            if (GetInstanceID() > otherBall.GetInstanceID())
            {
                Debug.Log($"[STAY-MERGE] Attempting merge: {value} + {value}");
                lastSettledMergeAttemptTime = Time.time;
                TryMerge(otherBall);
            }
        }
    }
    
    private void CheckForNearbyMerge()
    {
        Collider2D[] nearbyColliders = Physics2D.OverlapCircleAll(transform.position, col.radius * 1.2f);
        
        foreach (Collider2D collider in nearbyColliders)
        {
            if (collider.gameObject == gameObject) continue;
            
            Ball2D otherBall = collider.GetComponent<Ball2D>();
            if (otherBall == null) continue;
            if (otherBall.IsMerging) continue;
            if (otherBall.Value != value) continue;
            
            bool otherLowVel = otherBall.VelocityMagnitude < MERGE_VELOCITY_THRESHOLD;
            if (otherLowVel)
            {
                if (GetInstanceID() > otherBall.GetInstanceID())
                {
                    Debug.Log($"[MANUAL-MERGE] Found candidate: {value} + {otherBall.Value}");
                    TryMerge(otherBall);
                    return; // Only merge one at a time
                }
            }
        }
    }
    
    private void TryMerge(Ball2D otherBall)
    {
        Debug.Log($"[MERGE] TryMerge called: {value} vs {otherBall.Value}");
        
        // InstanceID check (prevent both balls trying simultaneously)
        if (GetInstanceID() < otherBall.GetInstanceID())
        {
            Debug.Log($"[MERGE] Other ball handles this");
            return;
        }
        
        // Check if already merging
        if (isMerging || otherBall.IsMerging)
        {
            Debug.LogWarning($"[MERGE] Already merging!");
            return;
        }
        
        // Set flags IMMEDIATELY
        isMerging = true;
        otherBall.isMerging = true;
        
        // Value check
        if (otherBall.Value != this.Value)
        {
            Debug.Log($"[MERGE] Values don't match");
            isMerging = false;
            otherBall.isMerging = false;
            return;
        }
        
        // Max value check
        if (this.Value >= 2048)
        {
            Debug.Log($"[MERGE] Max value reached");
            isMerging = false;
            otherBall.isMerging = false;
            return;
        }
        
        Debug.Log($"✅ [MERGE] MERGING {value} + {value} = {value * 2}!");
        
        // Disable physics IMMEDIATELY
        DisablePhysics();
        otherBall.DisablePhysics();
        
        // Calculate merge position
        Vector2 mergePos = (Vector2)transform.position + 
                          ((Vector2)otherBall.transform.position - (Vector2)transform.position) / 2f;
        
        // Start merge animation
        StartCoroutine(MergeCoroutine(otherBall, mergePos));
    }
    
    private IEnumerator MergeCoroutine(Ball2D otherBall, Vector2 mergePosition)
    {
        Debug.Log($"[MERGE] Starting merge animation");
        
        float duration = 0.2f;
        float elapsed = 0f;
        
        Vector2 startPos1 = transform.position;
        Vector2 startPos2 = otherBall.transform.position;
        Vector3 startScale1 = transform.localScale;
        Vector3 startScale2 = otherBall.transform.localScale;
        
        // Animate balls moving together & shrinking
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
        
        // Return old balls to pool
        if (BallSpawner.Instance != null)
        {
            BallSpawner.Instance.ReturnBallToPool(gameObject, value);
            BallSpawner.Instance.ReturnBallToPool(otherBall.gameObject, otherBall.Value);
            
            // Spawn merged ball
            GameObject newBall = BallSpawner.Instance.SpawnMergedBall(newValue, mergePosition);
            
            if (newBall != null)
            {
                Debug.Log($"✅ [MERGE] Success! Spawned ball {newValue}");
            }
        }
        
        // Play effects
        AudioManager.Instance?.PlaySFX("Merge");
        VFXManager.Instance?.PlayMergeEffect(mergePosition, GetColorForValue(newValue), newValue);
        
        // Update score
        GameManager.Instance?.AddScore(newValue, true);
        
        Debug.Log($"✅ Merge complete: {value} + {value} = {newValue}");
    }
    #endregion
    
    #region Physics Control
    public void EnablePhysics()
    {
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.simulated = true;
        }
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
        if (col != null)
        {
            col.enabled = false;
        }
    }
    
    public void ResetState()
    {
        isMerging = false;
        isSettled = false;
        settleTimer = 0f;
        lastManualMergeCheckTime = -999f;
        lastSettledMergeAttemptTime = -999f;
        value = 0;
        ballData = null;
        
        EnablePhysics();
        
        Debug.Log($"[BALL] State reset for {gameObject.name}");
    }
    #endregion
}
```

### Step 4: Create Ball Prefab

```
Drag Ball from Hierarchy → Assets/_Project/Prefabs/Gameplay/

Delete Ball from Hierarchy
```

**✅ Checkpoint:** Ball prefab created with complete script

---

**(Continuing in next message due to length... This is the pattern for all 28 docs!)**

**Current Status:** Creating comprehensive implementation guides. Doc 13 is massive (120 min guide), continuing with remaining sections B-F, then docs 14-28.

Shall I continue with the full detailed versions of all remaining docs?
