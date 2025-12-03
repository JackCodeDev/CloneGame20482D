using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Core GameManager - Singleton pattern
/// Quản lý game state, score, và lifecycle
/// </summary>
public partial class GameManager : MonoBehaviour
{
    #region Singleton
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Initialize();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion

    #region References
    [Header("Manager References")]
    [SerializeField] private UIManager uiManager;
    [SerializeField] private AudioManager audioManager;
    
    [Header("Gameplay References")]
    [SerializeField] private BallSpawner ballSpawner;
    [SerializeField] private Container2D container;
    [SerializeField] private DropController dropController;
    
    // Public accessors
    public UIManager UIManager => uiManager;
    public AudioManager AudioManager => audioManager;
    public BallSpawner BallSpawner => ballSpawner;
    public Container2D Container => container;
    public DropController DropController => dropController;
    #endregion

    #region Game State
    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver
    }

    [Header("Game State")]
    [SerializeField] private GameState currentState = GameState.MainMenu;
    public GameState CurrentState => currentState;

    public bool IsPlaying => currentState == GameState.Playing;
    public bool IsPaused => currentState == GameState.Paused;
    #endregion

    #region Score System
    [Header("Score")]
    [SerializeField] private int currentScore = 0;
    [SerializeField] private int bestScore = 0;
    [SerializeField] private int comboCount = 0;
    [SerializeField] private float comboTimer = 0f;
    [SerializeField] private float comboTimeWindow = 2f; // seconds

    public int CurrentScore => currentScore;
    public int BestScore => bestScore;
    public int ComboCount => comboCount;
    #endregion

    #region Events
    public event Action OnGameStart;
    public event Action OnGamePause;
    public event Action OnGameResume;
    public event Action OnGameOver;
    public event Action<int> OnScoreChanged;
    public event Action<int> OnComboChanged;
    public event Action<int> OnMilestoneReached; // value reached (64, 128, etc.)
    #endregion

    #region Initialization
    private void Initialize()
    {
        // Auto-find references if not set
        FindReferences();
        
        LoadGameData();
        Debug.Log("GameManager initialized");
    }
    
    /// <summary>
    /// Auto-find references if not manually assigned
    /// </summary>
    private void FindReferences()
    {
        // Find managers (usually in DontDestroyOnLoad)
        if (uiManager == null)
            uiManager = FindObjectOfType<UIManager>();
        
        if (audioManager == null)
            audioManager = FindObjectOfType<AudioManager>();
        
        // Find gameplay objects (in scene)
        if (ballSpawner == null)
            ballSpawner = FindObjectOfType<BallSpawner>();
        
        if (container == null)
            container = FindObjectOfType<Container2D>();
        
        if (dropController == null)
            dropController = FindObjectOfType<DropController>();
        
        // Log warnings for missing references
        if (uiManager == null) Debug.LogWarning("UIManager not found!");
        if (audioManager == null) Debug.LogWarning("AudioManager not found!");
    }
    #endregion

    #region Game Flow
    public void StartGame()
    {
        Debug.Log("Starting new game...");
        
        // Reset game state
        currentScore = 0;
        comboCount = 0;
        comboTimer = 0f;
        
        // Change state
        currentState = GameState.Playing;
        
        // Notify listeners
        OnGameStart?.Invoke();
        OnScoreChanged?.Invoke(currentScore);
        
        // Load gameplay scene if needed
        if (SceneManager.GetActiveScene().name != "Gameplay")
        {
            SceneManager.LoadScene("Gameplay");
        }
    }

    public void PauseGame()
    {
        if (currentState != GameState.Playing) return;
        
        Debug.Log("Game paused");
        currentState = GameState.Paused;
        Time.timeScale = 0f; // Pause physics
        
        OnGamePause?.Invoke();
    }

    public void ResumeGame()
    {
        if (currentState != GameState.Paused) return;
        
        Debug.Log("Game resumed");
        currentState = GameState.Playing;
        Time.timeScale = 1f; // Resume physics
        
        OnGameResume?.Invoke();
    }

    public void RestartGame()
    {
        Debug.Log("Restarting game...");
        
        // Reset time scale
        Time.timeScale = 1f;
        
        // Reload scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        
        // Start new game
        StartGame();
    }

    public void GameOver()
    {
        if (currentState == GameState.GameOver) return;
        
        Debug.Log($"Game Over! Final Score: {currentScore}");
        
        currentState = GameState.GameOver;
        
        // Check and update best score
        if (currentScore > bestScore)
        {
            bestScore = currentScore;
            Debug.Log($"New Best Score: {bestScore}");
        }
        
        // Save data
        SaveGameData();
        
        // Notify listeners
        OnGameOver?.Invoke();
    }

    public void ReturnToMainMenu()
    {
        Debug.Log("Returning to main menu...");
        
        // Reset time scale
        Time.timeScale = 1f;
        
        currentState = GameState.MainMenu;
        
        // Load main menu scene
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        SaveGameData();
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
    #endregion

    #region Score Management
    /// <summary>
    /// Add score from merge
    /// </summary>
    public void AddScore(int points, bool isCombo = false)
    {
        if (!IsPlaying) return;
        
        int multiplier = 1;
        
        if (isCombo)
        {
            // Reset combo timer
            comboTimer = comboTimeWindow;
            comboCount++;
            
            // Calculate multiplier (max x5)
            multiplier = Mathf.Min(comboCount, 5);
            
            OnComboChanged?.Invoke(comboCount);
            
            Debug.Log($"Combo x{multiplier}!");
        }
        
        // Add score with multiplier
        int scoreToAdd = points * multiplier;
        currentScore += scoreToAdd;
        
        // Notify listeners
        OnScoreChanged?.Invoke(currentScore);
        
        Debug.Log($"+{scoreToAdd} points (Total: {currentScore})");
    }

    /// <summary>
    /// Called when reaching milestone values (64, 128, 256, etc.)
    /// </summary>
    public void ReachedMilestone(int value, bool isFirstTime = false)
    {
        Debug.Log($"Milestone reached: {value}" + (isFirstTime ? " (First time!)" : ""));
        
        if (isFirstTime)
        {
            // Bonus points for first time
            int bonus = GetMilestoneBonus(value);
            currentScore += bonus;
            
            OnScoreChanged?.Invoke(currentScore);
            
            Debug.Log($"Bonus: +{bonus} points!");
        }
        
        OnMilestoneReached?.Invoke(value);
    }

    private int GetMilestoneBonus(int value)
    {
        // Bonus points based on milestone value
        switch (value)
        {
            case 64: return 100;
            case 128: return 250;
            case 256: return 500;
            case 512: return 1000;
            case 1024: return 2500;
            case 2048: return 5000;
            case 4096: return 10000;
            default: return value; // fallback
        }
    }

    private void Update()
    {
        if (!IsPlaying) return;
        
        // Update combo timer
        if (comboTimer > 0f)
        {
            comboTimer -= Time.deltaTime;
            
            if (comboTimer <= 0f)
            {
                // Combo ended
                if (comboCount > 0)
                {
                    Debug.Log($"Combo ended at x{comboCount}");
                    comboCount = 0;
                    OnComboChanged?.Invoke(0);
                }
            }
        }
    }
    #endregion

    #region Save/Load
    [System.Serializable]
    public class SaveData
    {
        public int bestScore;
        public int totalGamesPlayed;
        public int highestBallValue;
        
        // Settings
        public float masterVolume = 1f;
        public float bgmVolume = 0.7f;
        public float sfxVolume = 0.8f;
        public bool hapticsEnabled = true;
        
        // Stats
        public int totalMerges;
        public int totalDrops;
        public string lastPlayed;
    }

    private const string SAVE_KEY = "GameSave_v1";

    public void SaveGameData()
    {
        SaveData data = new SaveData
        {
            bestScore = bestScore,
            totalGamesPlayed = PlayerPrefs.GetInt("TotalGames", 0) + 1,
            highestBallValue = PlayerPrefs.GetInt("HighestBall", 2),
            lastPlayed = System.DateTime.Now.ToString()
        };
        
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(SAVE_KEY, json);
        PlayerPrefs.SetInt("TotalGames", data.totalGamesPlayed);
        PlayerPrefs.Save();
        
        Debug.Log("Game data saved");
    }

    public void LoadGameData()
    {
        if (PlayerPrefs.HasKey(SAVE_KEY))
        {
            string json = PlayerPrefs.GetString(SAVE_KEY);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            
            bestScore = data.bestScore;
            
            Debug.Log($"Game data loaded - Best Score: {bestScore}");
        }
        else
        {
            Debug.Log("No save data found, starting fresh");
            bestScore = 0;
        }
    }

    public void ResetAllData()
    {
        PlayerPrefs.DeleteAll();
        bestScore = 0;
        currentScore = 0;
        Debug.Log("All data reset");
    }
    #endregion

    #region Editor Helpers
    #if UNITY_EDITOR
    [ContextMenu("Find All References")]
    private void EditorFindReferences()
    {
        FindReferences();
        Debug.Log("References found and assigned!");
    }
    
    [ContextMenu("Add 100 Score")]
    private void DebugAddScore()
    {
        AddScore(100);
    }

    [ContextMenu("Trigger Game Over")]
    private void DebugGameOver()
    {
        GameOver();
    }

    [ContextMenu("Reset Save Data")]
    private void DebugResetSave()
    {
        ResetAllData();
    }
    #endif
    #endregion
}
