using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Debug manager cho testing và development
/// Provides cheat codes và debug functions
/// </summary>
public class DebugManager : MonoBehaviour
{
    #region Singleton
    public static DebugManager Instance { get; private set; }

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

    #region Settings
    [Header("Debug Settings")]
    [SerializeField] private bool enableDebugControls = true;
    [SerializeField] private KeyCode spawnBallKey = KeyCode.Alpha1;
    [SerializeField] private KeyCode clearBallsKey = KeyCode.C;
    [SerializeField] private KeyCode addScoreKey = KeyCode.S;
    [SerializeField] private KeyCode gameOverKey = KeyCode.G;
    [SerializeField] private KeyCode toggleUIKey = KeyCode.F1;

    [Header("Spawn Settings")]
    [SerializeField] private int[] availableValues = { 2, 4, 8, 16, 32, 64, 128, 256, 512, 1024, 2048 };
    [SerializeField] private int currentValueIndex = 0;
    
    public bool DebugEnabled => enableDebugControls;
    #endregion

    #region State
    private bool debugUIVisible = true;
    private List<GameObject> spawnedDebugBalls = new List<GameObject>();
    #endregion

    #region Update
    private void Update()
    {
        if (!enableDebugControls) return;

        HandleKeyboardInput();
    }

    private void HandleKeyboardInput()
    {
        // Toggle Debug UI
        if (Input.GetKeyDown(toggleUIKey))
        {
            ToggleDebugUI();
        }

        // Spawn specific ball value
        if (Input.GetKeyDown(spawnBallKey))
        {
            SpawnDebugBall(availableValues[currentValueIndex]);
        }

        // Cycle through ball values (Up/Down arrows)
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            CycleBallValue(1);
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            CycleBallValue(-1);
        }

        // Clear all balls
        if (Input.GetKeyDown(clearBallsKey))
        {
            ClearAllBalls();
        }

        // Add score
        if (Input.GetKeyDown(addScoreKey))
        {
            AddDebugScore(100);
        }

        // Trigger game over
        if (Input.GetKeyDown(gameOverKey))
        {
            TriggerGameOver();
        }

        // Number keys 1-9 for quick spawn
        for (int i = 0; i < 9 && i < availableValues.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                SpawnDebugBall(availableValues[i]);
            }
        }
    }
    #endregion

    #region Debug Functions
    /// <summary>
    /// Spawn ball with specific value at drop position
    /// </summary>
    public void SpawnDebugBall(int value)
    {
        if (BallSpawner.Instance == null)
        {
            Debug.LogWarning("BallSpawner not found!");
            return;
        }

        // Get spawn position (from DropController or default)
        Vector3 spawnPos = Vector3.zero;
        
        if (DropController.Instance != null)
        {
            spawnPos = DropController.Instance.CurrentDropPosition;
        }
        else
        {
            // Default spawn position
            spawnPos = new Vector3(0f, 10f, 0f);
        }

        // Spawn ball via BallSpawner
        GameObject ball = BallSpawner.Instance.SpawnBall(value, spawnPos);
        
        if (ball != null)
        {
            spawnedDebugBalls.Add(ball);
            Debug.Log($"[DEBUG] Spawned ball: {value} at {spawnPos}");
        }
    }

    /// <summary>
    /// Clear all balls from scene
    /// </summary>
    public void ClearAllBalls()
    {
        if (BallSpawner.Instance != null)
        {
            BallSpawner.Instance.ClearAllBalls();
        }

        // Also clear debug-spawned balls
        foreach (GameObject ball in spawnedDebugBalls)
        {
            if (ball != null)
            {
                Destroy(ball);
            }
        }
        spawnedDebugBalls.Clear();

        Debug.Log("[DEBUG] Cleared all balls");
    }

    /// <summary>
    /// Add score for testing
    /// </summary>
    public void AddDebugScore(int amount)
    {
        if (GameManager.Instance != null)
        {
            // Access current score and add to it
            int currentScore = GameManager.Instance.CurrentScore;
            GameManager.Instance.AddScore(amount);
            
            Debug.Log($"[DEBUG] Added {amount} score (Total: {currentScore + amount})");
        }
        else
        {
            Debug.LogWarning("GameManager not found!");
        }
    }

    /// <summary>
    /// Trigger game over for testing
    /// </summary>
    public void TriggerGameOver()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
            Debug.Log("[DEBUG] Triggered Game Over");
        }
        else
        {
            Debug.LogWarning("GameManager not found!");
        }
    }

    /// <summary>
    /// Cycle through available ball values
    /// </summary>
    public void CycleBallValue(int direction)
    {
        currentValueIndex += direction;
        
        // Wrap around
        if (currentValueIndex < 0)
            currentValueIndex = availableValues.Length - 1;
        else if (currentValueIndex >= availableValues.Length)
            currentValueIndex = 0;

        Debug.Log($"[DEBUG] Selected ball value: {availableValues[currentValueIndex]}");
    }

    /// <summary>
    /// Toggle debug UI visibility
    /// </summary>
    public void ToggleDebugUI()
    {
        debugUIVisible = !debugUIVisible;
        
        // Notify DebugUI component
        DebugUI debugUI = FindObjectOfType<DebugUI>();
        if (debugUI != null)
        {
            debugUI.SetVisible(debugUIVisible);
        }

        Debug.Log($"[DEBUG] Debug UI: {(debugUIVisible ? "ON" : "OFF")}");
    }

    /// <summary>
    /// Get current ball count in scene
    /// </summary>
    public int GetBallCount()
    {
        GameObject[] balls = GameObject.FindGameObjectsWithTag("Ball");
        return balls.Length;
    }

    /// <summary>
    /// Set time scale for slow motion testing
    /// </summary>
    public void SetTimeScale(float scale)
    {
        Time.timeScale = Mathf.Clamp(scale, 0f, 2f);
        Debug.Log($"[DEBUG] Time scale: {Time.timeScale}");
    }

    /// <summary>
    /// Spawn multiple balls at once (stress test)
    /// </summary>
    public void SpawnMultipleBalls(int count, int value)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 randomPos = new Vector3(
                Random.Range(-2f, 2f),
                10f + i * 0.5f,
                0f
            );
            
            SpawnDebugBall(value);
        }

        Debug.Log($"[DEBUG] Spawned {count} balls of value {value}");
    }
    #endregion

    #region Public Getters
    public int CurrentSelectedValue => availableValues[currentValueIndex];
    public bool IsDebugUIVisible => debugUIVisible;
    #endregion

    #region Debug Info
    private void OnGUI()
    {
        if (!enableDebugControls || !debugUIVisible) return;

        // Debug help text (top-right corner)
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 12;
        style.normal.textColor = Color.yellow;
        style.alignment = TextAnchor.UpperRight;

        string helpText = $"[DEBUG MODE]\n" +
                         $"F1: Toggle UI\n" +
                         $"1-9: Spawn Ball\n" +
                         $"↑↓: Cycle Values\n" +
                         $"C: Clear Balls\n" +
                         $"S: +100 Score\n" +
                         $"G: Game Over\n" +
                         $"\nSelected: {availableValues[currentValueIndex]}";

        GUI.Label(new Rect(Screen.width - 200, 10, 190, 200), helpText, style);
    }
    #endregion
}

/// <summary>
/// Singleton helper for DropController reference
/// </summary>
public partial class DropController
{
    public static DropController Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
}
