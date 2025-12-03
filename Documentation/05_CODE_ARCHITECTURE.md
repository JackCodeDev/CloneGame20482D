# 🏛️ CODE ARCHITECTURE - SOLID PRINCIPLES & DESIGN PATTERNS

> **AAA Production Documentation | Part 5 of 28**

---

## 🎯 OBJECTIVES

- ✅ Understand SOLID principles in Unity context
- ✅ Implement design patterns (Singleton, Pool, Observer, Factory)
- ✅ Create maintainable, scalable codebase
- ✅ Layer architecture properly
- ✅ Follow AAA code organization standards

**⏱️ Reading Time:** 30 minutes  
**Prerequisites:** [04_TECHNICAL_REQUIREMENTS.md](04_TECHNICAL_REQUIREMENTS.md)

---

## 🎨 SOLID PRINCIPLES FOR UNITY

### S - Single Responsibility Principle

**"A class should have only one reason to change."**

**❌ BAD Example:**
```csharp
public class Ball : MonoBehaviour
{
    // Ball does EVERYTHING!
    public void UpdatePhysics() { }
    public void PlaySound() { }
    public void SaveScore() { }
    public void ShowUI() { }
    // Too many responsibilities!
}
```

**✅ GOOD Example:**
```csharp
public class Ball2D : MonoBehaviour
{
    // Only handles ball behavior
    public void Initialize(int value) { }
    public void TryMerge(Ball2D other) { }
    private void UpdatePhysics() { }
}

public class AudioManager : MonoBehaviour
{
    // Only handles audio
    public void PlaySFX(string clipName) { }
    public void PlayMusic(string musicName) { }
}

public class GameManager : MonoBehaviour
{
    // Only handles game state
    public void AddScore(int points) { }
    public void GameOver() { }
}
```

**In 2048 Ball:**
- `Ball2D` → Ball behavior only
- `BallSpawner` → Spawning & pooling only
- `GameManager` → Game state only
- `AudioManager` → Audio only

---

### O - Open/Closed Principle

**"Open for extension, closed for modification."**

**Use ScriptableObjects for Data:**

```csharp
[CreateAssetMenu(fileName = "BallData", menuName = "Game/Ball Data")]
public class BallData : ScriptableObject
{
    public int value;
    public Sprite sprite;
    public Color color;
    public float mass;
    public float radius;
}
```

**Extend without modifying Ball2D:**
```csharp
// Add new ball types by creating new BallData assets
// No need to change Ball2D.cs code!

Ball_0002.asset → value: 2, color: red
Ball_0004.asset → value: 4, color: orange
Ball_Special.asset → value: 99, color: gold (new type!)
```

**Use inheritance for variations:**
```csharp
public class Ball2D : MonoBehaviour { }
public class SpecialBall : Ball2D 
{
    // Extends base ball with new behavior
    public override void OnMerge() 
    {
        base.OnMerge();
        // Add special effect
    }
}
```

---

### L - Liskov Substitution Principle

**"Subclasses should be substitutable for their base classes."**

```csharp
public interface IBall
{
    int Value { get; }
    void Initialize(int value);
    void TryMerge(IBall other);
}

public class Ball2D : MonoBehaviour, IBall
{
    public int Value => value;
    public void Initialize(int value) { /* ... */ }
    public void TryMerge(IBall other) { /* ... */ }
}

// Any IBall can be used interchangeably
public void ProcessBall(IBall ball)
{
    ball.Initialize(2);
    // Works with Ball2D, SpecialBall, or any IBall
}
```

---

### I - Interface Segregation Principle

**"Don't force classes to implement interfaces they don't use."**

**❌ BAD (Fat Interface):**
```csharp
public interface IGameObject
{
    void Move();
    void Attack();
    void Jump();
    void Swim();
    // Ball doesn't need all of these!
}
```

**✅ GOOD (Specific Interfaces):**
```csharp
public interface IMergeable
{
    void Merge(IMergeable other);
}

public interface IPoolable
{
    void ResetState();
}

public class Ball2D : MonoBehaviour, IMergeable, IPoolable
{
    public void Merge(IMergeable other) { /* ... */ }
    public void ResetState() { /* ... */ }
}
```

---

### D - Dependency Inversion Principle

**"Depend on abstractions, not concretions."**

**❌ BAD (Tight Coupling):**
```csharp
public class Ball2D : MonoBehaviour
{
    private AudioManager audioManager; // Depends on concrete class
    
    void Merge()
    {
        audioManager.PlayMergeSound(); // Tightly coupled!
    }
}
```

**✅ GOOD (Loose Coupling):**
```csharp
public interface IAudioService
{
    void PlayMergeSound();
}

public class Ball2D : MonoBehaviour
{
    private IAudioService audioService;
    
    void Merge()
    {
        audioService?.PlayMergeSound(); // Depends on abstraction
    }
}

public class AudioManager : MonoBehaviour, IAudioService
{
    public void PlayMergeSound() { /* ... */ }
}
```

---

## 🎭 DESIGN PATTERNS

### 1. Singleton Pattern (Manager Classes)

**Use for:** Game-wide managers (GameManager, AudioManager, etc.)

```csharp
public class GameManager : MonoBehaviour
{
    private static GameManager instance;
    public static GameManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<GameManager>();
                if (instance == null)
                {
                    GameObject go = new GameObject("GameManager");
                    instance = go.AddComponent<GameManager>();
                }
            }
            return instance;
        }
    }
    
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    // Game state
    private int score = 0;
    private bool isGameOver = false;
    
    public void AddScore(int points)
    {
        score += points;
        OnScoreChanged?.Invoke(score);
    }
    
    public event System.Action<int> OnScoreChanged;
}
```

**Usage:**
```csharp
GameManager.Instance.AddScore(10);
```

---

### 2. Object Pool Pattern (Performance)

**Use for:** Balls (created/destroyed frequently)

```csharp
public class BallSpawner : MonoBehaviour
{
    private Dictionary<int, Queue<GameObject>> ballPools = new Dictionary<int, Queue<GameObject>>();
    
    public GameObject SpawnBall(int value, Vector3 position)
    {
        GameObject ball = GetBallFromPool(value);
        ball.transform.position = position;
        ball.SetActive(true);
        
        Ball2D ballScript = ball.GetComponent<Ball2D>();
        ballScript.Initialize(value);
        
        return ball;
    }
    
    public void ReturnBallToPool(GameObject ball, int value)
    {
        Ball2D ballScript = ball.GetComponent<Ball2D>();
        ballScript.ResetState(); // CRITICAL!
        
        ball.SetActive(false);
        
        if (!ballPools.ContainsKey(value))
            ballPools[value] = new Queue<GameObject>();
            
        ballPools[value].Enqueue(ball);
    }
    
    private GameObject GetBallFromPool(int value)
    {
        if (ballPools.ContainsKey(value) && ballPools[value].Count > 0)
        {
            return ballPools[value].Dequeue();
        }
        return CreateNewBall(value);
    }
    
    private GameObject CreateNewBall(int value)
    {
        GameObject ball = Instantiate(ballPrefab);
        ball.name = $"Ball_{value}";
        return ball;
    }
}
```

**Benefits:**
- ✅ No GC spikes (no Destroy/Instantiate spam)
- ✅ Better performance (reuse objects)
- ✅ Predictable memory usage

---

### 3. Observer Pattern (Events)

**Use for:** Decoupled communication between systems

```csharp
// Event definitions
public class GameEvents
{
    // Score events
    public static event System.Action<int> OnScoreChanged;
    public static event System.Action<int> OnHighScoreBeaten;
    
    // Ball events
    public static event System.Action<int, Vector3> OnBallMerged;
    public static event System.Action<int> OnBallSpawned;
    
    // Game state events
    public static event System.Action OnGameOver;
    public static event System.Action OnGameRestart;
    
    // Invoke methods
    public static void ScoreChanged(int newScore) 
    {
        OnScoreChanged?.Invoke(newScore);
    }
    
    public static void BallMerged(int value, Vector3 position)
    {
        OnBallMerged?.Invoke(value, position);
    }
}
```

**Usage (Publisher):**
```csharp
public class GameManager : MonoBehaviour
{
    private void AddScore(int points)
    {
        score += points;
        GameEvents.ScoreChanged(score); // Publish event
    }
}
```

**Usage (Subscriber):**
```csharp
public class UIManager : MonoBehaviour
{
    private void OnEnable()
    {
        GameEvents.OnScoreChanged += UpdateScoreDisplay;
        GameEvents.OnBallMerged += ShowMergeEffect;
    }
    
    private void OnDisable()
    {
        GameEvents.OnScoreChanged -= UpdateScoreDisplay;
        GameEvents.OnBallMerged -= ShowMergeEffect;
    }
    
    private void UpdateScoreDisplay(int newScore)
    {
        scoreText.text = $"Score: {newScore}";
    }
    
    private void ShowMergeEffect(int value, Vector3 position)
    {
        // Show VFX
    }
}
```

**Benefits:**
- ✅ Loose coupling (systems don't know about each other)
- ✅ Easy to add new listeners
- ✅ Clean separation of concerns

---

### 4. Factory Pattern (Ball Creation)

**Use for:** Creating different ball types

```csharp
public class BallFactory
{
    private BallDatabase database;
    private GameObject ballPrefab;
    
    public GameObject CreateBall(int value, Vector3 position)
    {
        // Get data
        BallData data = database.GetBallData(value);
        if (data == null) return null;
        
        // Create ball
        GameObject ball = Object.Instantiate(ballPrefab, position, Quaternion.identity);
        
        // Initialize
        Ball2D ballScript = ball.GetComponent<Ball2D>();
        ballScript.InitializeFromData(data);
        
        return ball;
    }
}
```

---

### 5. State Pattern (Game States)

**Use for:** Game state management (Menu, Playing, Paused, GameOver)

```csharp
public enum GameState
{
    MainMenu,
    Playing,
    Paused,
    GameOver
}

public class GameManager : MonoBehaviour
{
    private GameState currentState;
    
    public void ChangeState(GameState newState)
    {
        // Exit current state
        ExitState(currentState);
        
        // Change state
        currentState = newState;
        
        // Enter new state
        EnterState(newState);
    }
    
    private void EnterState(GameState state)
    {
        switch (state)
        {
            case GameState.MainMenu:
                Time.timeScale = 1f;
                UIManager.Instance?.ShowMainMenu();
                break;
                
            case GameState.Playing:
                Time.timeScale = 1f;
                UIManager.Instance?.ShowGameplayHUD();
                break;
                
            case GameState.Paused:
                Time.timeScale = 0f;
                UIManager.Instance?.ShowPauseMenu();
                break;
                
            case GameState.GameOver:
                Time.timeScale = 0f;
                UIManager.Instance?.ShowGameOver(score);
                break;
        }
    }
    
    private void ExitState(GameState state)
    {
        // Cleanup for state
    }
}
```

---

## 🏗️ ARCHITECTURE LAYERS

### Layer 1: Core (Foundation)

```
Assets/Scripts/Core/
├─ Managers/
│  ├─ GameManager.cs        (Game state, score)
│  ├─ AudioManager.cs       (Sound system)
│  ├─ UIManager.cs          (Screen management)
│  └─ InputManager.cs       (Input handling)
│
├─ Utilities/
│  ├─ ObjectPool.cs         (Generic pool)
│  ├─ Extensions.cs         (Helper extensions)
│  └─ Constants.cs          (Game constants)
│
└─ Events/
   └─ GameEvents.cs         (Event definitions)
```

### Layer 2: Gameplay (Game Logic)

```
Assets/Scripts/Gameplay/
├─ Entities/
│  ├─ Ball2D.cs             (Ball behavior)
│  └─ BallContainer.cs      (Container logic)
│
├─ Systems/
│  ├─ BallSpawner.cs        (Spawning & pooling)
│  └─ MergeSystem.cs        (Merge logic - optional)
│
└─ Controllers/
   └─ CameraController.cs   (Camera effects)
```

### Layer 3: UI (User Interface)

```
Assets/Scripts/UI/
├─ Screens/
│  ├─ UIMainMenu.cs         (Main menu)
│  ├─ UIGameplayHUD.cs      (In-game UI)
│  └─ UIGameOver.cs         (Game over screen)
│
└─ Components/
   └─ UIButton.cs           (Reusable button)
```

### Layer 4: Data (Configuration)

```
Assets/Scripts/Data/
├─ BallData.cs              (ScriptableObject)
├─ BallDatabase.cs          (Data manager)
└─ GameConfig.cs            (Global config)
```

**Dependency Flow:**
```
UI → Core ← Gameplay
      ↓
    Data
```

---

## 📐 CODE ORGANIZATION EXAMPLE

### GameManager (Singleton + Observer + State)

```csharp
using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    #region Singleton
    private static GameManager instance;
    public static GameManager Instance => instance;
    
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        
        Initialize();
    }
    #endregion
    
    #region State
    private GameState currentState;
    
    public void ChangeState(GameState newState)
    {
        if (currentState == newState) return;
        
        ExitState(currentState);
        currentState = newState;
        EnterState(newState);
        
        OnGameStateChanged?.Invoke(newState);
    }
    #endregion
    
    #region Score System
    private int score = 0;
    private int highScore = 0;
    
    public int Score => score;
    public int HighScore => highScore;
    
    public void AddScore(int points, bool fromMerge = false)
    {
        score += points;
        
        if (score > highScore)
        {
            highScore = score;
            OnHighScoreBeaten?.Invoke(highScore);
        }
        
        OnScoreChanged?.Invoke(score);
    }
    
    public void ResetScore()
    {
        score = 0;
        OnScoreChanged?.Invoke(score);
    }
    #endregion
    
    #region Events
    public event Action<int> OnScoreChanged;
    public event Action<int> OnHighScoreBeaten;
    public event Action<GameState> OnGameStateChanged;
    public event Action OnGameOver;
    #endregion
    
    #region Initialization
    private void Initialize()
    {
        LoadHighScore();
        ChangeState(GameState.MainMenu);
    }
    
    private void LoadHighScore()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }
    
    public void SaveHighScore()
    {
        PlayerPrefs.SetInt("HighScore", highScore);
        PlayerPrefs.Save();
    }
    #endregion
    
    #region Game Control
    public void StartGame()
    {
        ResetScore();
        ChangeState(GameState.Playing);
    }
    
    public void PauseGame()
    {
        ChangeState(GameState.Paused);
    }
    
    public void ResumeGame()
    {
        ChangeState(GameState.Playing);
    }
    
    public void EndGame()
    {
        SaveHighScore();
        ChangeState(GameState.GameOver);
        OnGameOver?.Invoke();
    }
    #endregion
}
```

---

## ✅ ARCHITECTURE CHECKLIST

**Before writing any code:**

- [ ] Does this class have a single responsibility?
- [ ] Can I extend it without modifying existing code?
- [ ] Are my dependencies injected (not hardcoded)?
- [ ] Do I need a Singleton? (Only for managers!)
- [ ] Should this be pooled? (Created/destroyed often?)
- [ ] Can I use events instead of direct references?
- [ ] Is data separated into ScriptableObjects?
- [ ] Is the code layer properly organized?

---

## 📚 RELATED DOCUMENTS

**Previous:** [04_TECHNICAL_REQUIREMENTS.md](04_TECHNICAL_REQUIREMENTS.md)  
**Next:** [06_SYSTEM_DESIGN.md](06_SYSTEM_DESIGN.md)  
**Reference:** [07_CODE_STANDARDS.md](07_CODE_STANDARDS.md)

---

## 🎯 KEY TAKEAWAYS

1. **SOLID principles** → Clean, maintainable code
2. **Singleton** → Use for managers only
3. **Object Pooling** → Performance-critical
4. **Observer pattern** → Decouple systems
5. **Layer architecture** → Clear separation of concerns

---

**Status:** ✅ Code Architecture Complete  
**Next:** [06_SYSTEM_DESIGN.md](06_SYSTEM_DESIGN.md)
