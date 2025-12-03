# 📝 CODE STANDARDS - STYLE GUIDE & CONVENTIONS

> **AAA Production Documentation | Part 7 of 28**

---

## 🎯 OBJECTIVES

- ✅ Master C# naming conventions
- ✅ Follow consistent code formatting
- ✅ Write clean, readable code
- ✅ Document code properly
- ✅ Apply best practices

**⏱️ Reading Time:** 20 minutes

---

## 🔤 NAMING CONVENTIONS

### Classes & Structs (PascalCase)
```csharp
✅ CORRECT:
public class GameManager { }
public class Ball2D { }
public struct BallData { }

❌ WRONG:
public class gameManager { }
public class ball_2d { }
public struct balldata { }
```

### Methods & Properties (PascalCase)
```csharp
✅ CORRECT:
public void SpawnBall() { }
public int CurrentScore { get; set; }
public bool IsGameOver() { }

❌ WRONG:
public void spawnBall() { }
public int current_score { get; set; }
public bool is_game_over() { }
```

### Variables & Parameters (camelCase)
```csharp
✅ CORRECT:
private int ballValue;
private float mergeDelay;
public void Initialize(int startValue) { }

❌ WRONG:
private int BallValue;
private float merge_delay;
public void Initialize(int StartValue) { }
```

### Private Fields (_camelCase with underscore)
```csharp
✅ CORRECT:
private int _score;
private bool _isInitialized;
private Transform _cachedTransform;

❌ WRONG:
private int score;
private bool isInitialized;
private Transform cachedTransform;
```

### Constants (UPPER_SNAKE_CASE)
```csharp
✅ CORRECT:
private const int MAX_BALLS = 100;
private const float MERGE_DURATION = 0.2f;
public const string GAME_VERSION = "1.0.0";

❌ WRONG:
private const int maxBalls = 100;
private const float MergeDuration = 0.2f;
```

### Interfaces (I prefix + PascalCase)
```csharp
✅ CORRECT:
public interface IMergeable { }
public interface IPoolable { }
public interface IAudioService { }

❌ WRONG:
public interface Mergeable { }
public interface poolable { }
```

### Events (On prefix + PascalCase)
```csharp
✅ CORRECT:
public event Action OnScoreChanged;
public event Action<int> OnBallMerged;
public event Action OnGameOver;

❌ WRONG:
public event Action ScoreChanged;
public event Action<int> BallMerged;
```

---

## 🎨 CODE FORMATTING

### Indentation & Spacing
```csharp
✅ CORRECT: (4 spaces, no tabs)
public class Ball2D : MonoBehaviour
{
    private int value;
    
    public void Initialize(int ballValue)
    {
        value = ballValue;
        
        if (value > 0)
        {
            SetupBall();
        }
    }
}

❌ WRONG:
public class Ball2D : MonoBehaviour
{
  private int value; // 2 spaces
        public void Initialize(int ballValue) { // inconsistent
value = ballValue; // no indent
if(value>0){SetupBall();} // no spaces
}
}
```

### Braces Style (K&R - Opening on same line)
```csharp
✅ CORRECT:
public void Method() {
    // Code here
}

if (condition) {
    // Code
} else {
    // Code
}

❌ WRONG:
public void Method()
{
    // Opening brace on new line for methods is also acceptable
    // But be consistent!
}
```

**Unity Standard:** Opening brace on new line for classes/methods, same line for control structures.

```csharp
✅ UNITY STYLE:
public class Ball2D : MonoBehaviour
{
    public void Initialize()
    {
        if (condition) {
            // Code
        }
    }
}
```

### Line Length
```csharp
Maximum 120 characters per line

✅ CORRECT:
string message = "This is a reasonably short line that fits within 120 characters";

❌ TOO LONG:
string message = "This is an extremely long line that goes on and on and on and exceeds the recommended 120 character limit making it hard to read";

✅ BREAK INTO MULTIPLE LINES:
string message = "This is a long message that we break " +
                 "into multiple lines for better readability " +
                 "and maintainability";
```

### Blank Lines
```csharp
✅ CORRECT:
public class Ball2D : MonoBehaviour
{
    // Blank line before regions
    #region Fields
    private int value;
    private bool isMerging;
    #endregion
    
    // Blank line between regions
    #region Unity Lifecycle
    private void Awake()
    {
        Initialize();
    }
    
    // Blank line between methods
    private void Update()
    {
        CheckForMerge();
    }
    #endregion
    
    // Blank line before new region
    #region Public Methods
    public void Merge()
    {
        // Method body
    }
    #endregion
}
```

---

## 📚 CODE DOCUMENTATION

### XML Documentation Comments
```csharp
✅ CORRECT:
/// <summary>
/// Initializes the ball with the specified value and loads corresponding data.
/// </summary>
/// <param name="ballValue">The numeric value for this ball (2, 4, 8, etc.)</param>
/// <returns>True if initialization succeeded, false otherwise</returns>
public bool Initialize(int ballValue)
{
    // Implementation
}

/// <summary>
/// Attempts to merge this ball with another ball of the same value.
/// Uses InstanceID arbitration to prevent race conditions.
/// </summary>
/// <param name="otherBall">The ball to merge with</param>
public void TryMerge(Ball2D otherBall)
{
    // Implementation
}
```

### Inline Comments
```csharp
✅ CORRECT: (Explain WHY, not WHAT)
// InstanceID arbitration prevents both balls from trying to merge simultaneously
if (GetInstanceID() < otherBall.GetInstanceID())
{
    return; // Let the other ball handle the merge
}

// Set flags IMMEDIATELY to prevent race conditions
isMerging = true;
otherBall.isMerging = true;

❌ WRONG: (States obvious)
// Set i to 0
int i = 0;

// Loop through balls
for (int j = 0; j < balls.Length; j++)
{
    // Do something
}
```

### TODO/FIXME/OPTIMIZE Tags
```csharp
✅ CORRECT:
// TODO: Implement power-up system
// FIXME: Merge sometimes fails with high ball count
// OPTIMIZE: Cache Physics2D.OverlapCircle results
// HACK: Temporary workaround for Unity bug #12345

NOTE: Use issue tracker for production code, not comments!
```

---

## 🏗️ CODE ORGANIZATION

### File Structure
```csharp
// 1. Using statements (alphabetical)
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 2. Namespace (optional)
namespace BallGame.Gameplay
{
    // 3. Class documentation
    /// <summary>
    /// Represents a single ball in the 2048 Ball game.
    /// </summary>
    public class Ball2D : MonoBehaviour
    {
        // 4. Constants
        private const float MERGE_DURATION = 0.2f;
        
        // 5. Serialized fields
        [SerializeField] private int value;
        
        // 6. Private fields
        private bool isMerging;
        private Rigidbody2D rb;
        
        // 7. Properties
        public int Value => value;
        public bool IsMerging => isMerging;
        
        // 8. Unity lifecycle methods
        private void Awake() { }
        private void Start() { }
        private void Update() { }
        
        // 9. Public methods
        public void Initialize() { }
        public void TryMerge() { }
        
        // 10. Private methods
        private void SetupPhysics() { }
        private void ResetState() { }
    }
}
```

### Regions (Group Related Code)
```csharp
public class Ball2D : MonoBehaviour
{
    #region Singleton (if applicable)
    private static Ball2D instance;
    public static Ball2D Instance => instance;
    #endregion
    
    #region Serialized Fields
    [SerializeField] private int value;
    [SerializeField] private BallData ballData;
    #endregion
    
    #region Private Fields
    private bool isMerging;
    private Rigidbody2D rb;
    #endregion
    
    #region Properties
    public int Value => value;
    public bool IsMerging => isMerging;
    #endregion
    
    #region Unity Lifecycle
    private void Awake() { }
    private void Update() { }
    #endregion
    
    #region Initialization
    public void Initialize() { }
    #endregion
    
    #region Merge System
    public void TryMerge() { }
    private IEnumerator MergeCoroutine() { }
    #endregion
    
    #region Physics
    private void EnablePhysics() { }
    private void DisablePhysics() { }
    #endregion
}
```

---

## ✨ BEST PRACTICES

### 1. Cache Component References
```csharp
✅ CORRECT:
private Rigidbody2D rb;
private CircleCollider2D col;

private void Awake()
{
    rb = GetComponent<Rigidbody2D>();
    col = GetComponent<CircleCollider2D>();
}

private void Update()
{
    if (rb.linearVelocity.magnitude > threshold)
    {
        // Use cached reference
    }
}

❌ WRONG:
private void Update()
{
    if (GetComponent<Rigidbody2D>().linearVelocity.magnitude > threshold)
    {
        // GetComponent every frame! Performance killer!
    }
}
```

### 2. Early Returns
```csharp
✅ CORRECT:
public void TryMerge(Ball2D other)
{
    if (other == null) return;
    if (isMerging) return;
    if (other.Value != Value) return;
    
    // Main logic here
    DoMerge(other);
}

❌ WRONG:
public void TryMerge(Ball2D other)
{
    if (other != null)
    {
        if (!isMerging)
        {
            if (other.Value == Value)
            {
                // Deep nesting!
                DoMerge(other);
            }
        }
    }
}
```

### 3. Use Null-Conditional Operator
```csharp
✅ CORRECT:
AudioManager.Instance?.PlaySFX("Merge");
GameManager.Instance?.AddScore(points);

❌ WRONG:
if (AudioManager.Instance != null)
{
    AudioManager.Instance.PlaySFX("Merge");
}
```

### 4. Prefer const over magic numbers
```csharp
✅ CORRECT:
private const float MERGE_DURATION = 0.2f;
private const int MAX_BALLS = 100;

yield return new WaitForSeconds(MERGE_DURATION);

❌ WRONG:
yield return new WaitForSeconds(0.2f); // Magic number!
```

### 5. Use StringBuilder for String Concatenation
```csharp
✅ CORRECT (for loops):
using System.Text;

StringBuilder sb = new StringBuilder();
for (int i = 0; i < 100; i++)
{
    sb.Append($"Ball {i}, ");
}
string result = sb.ToString();

❌ WRONG:
string result = "";
for (int i = 0; i < 100; i++)
{
    result += $"Ball {i}, "; // Creates new string each loop!
}
```

### 6. Avoid Allocations in Update()
```csharp
✅ CORRECT:
private Collider2D[] nearbyColliders = new Collider2D[10]; // Reusable array

private void Update()
{
    int count = Physics2D.OverlapCircleNonAlloc(
        transform.position, 
        radius, 
        nearbyColliders
    );
}

❌ WRONG:
private void Update()
{
    Collider2D[] colliders = Physics2D.OverlapCircleAll(
        transform.position, 
        radius
    ); // Allocates every frame!
}
```

---

## 🚨 COMMON MISTAKES TO AVOID

### 1. Not Checking for Null
```csharp
❌ WRONG:
Ball2D ball = GetComponent<Ball2D>();
ball.Initialize(2); // NullReferenceException if component missing!

✅ CORRECT:
Ball2D ball = GetComponent<Ball2D>();
if (ball != null)
{
    ball.Initialize(2);
}

// OR
Ball2D ball = GetComponent<Ball2D>();
ball?.Initialize(2);
```

### 2. Using == for Floats
```csharp
❌ WRONG:
if (velocity.magnitude == 0f) // Rarely exactly 0!

✅ CORRECT:
private const float EPSILON = 0.001f;
if (velocity.magnitude < EPSILON)
```

### 3. Not Unsubscribing from Events
```csharp
❌ WRONG:
private void OnEnable()
{
    GameManager.OnScoreChanged += UpdateScore;
}
// Memory leak! Event still subscribed after disable

✅ CORRECT:
private void OnEnable()
{
    GameManager.OnScoreChanged += UpdateScore;
}

private void OnDisable()
{
    GameManager.OnScoreChanged -= UpdateScore;
}
```

---

## 📋 CODE REVIEW CHECKLIST

Before committing code:

- [ ] Follows naming conventions
- [ ] Properly formatted (4 spaces, consistent braces)
- [ ] No lines > 120 characters
- [ ] XML comments on public methods
- [ ] No magic numbers (use const)
- [ ] Component references cached
- [ ] No allocations in Update()
- [ ] Null checks where needed
- [ ] Events unsubscribed in OnDisable()
- [ ] No compiler warnings
- [ ] Tested in Unity (no errors)

---

## 📚 RELATED DOCUMENTS

**Previous:** [06_SYSTEM_DESIGN.md](06_SYSTEM_DESIGN.md)  
**Next:** [08_PERFORMANCE_OPTIMIZATION.md](08_PERFORMANCE_OPTIMIZATION.md)  
**Reference:** [25_QUICK_REFERENCE.md](25_QUICK_REFERENCE.md)

---

## 🎯 KEY TAKEAWAYS

1. **Consistent naming** → Readability
2. **Proper formatting** → Maintainability
3. **Good comments** → Understanding
4. **Best practices** → Performance & quality
5. **Code review** → Catch mistakes early

---

**Status:** ✅ Code Standards Complete  
**Next:** [08_PERFORMANCE_OPTIMIZATION.md](08_PERFORMANCE_OPTIMIZATION.md)
