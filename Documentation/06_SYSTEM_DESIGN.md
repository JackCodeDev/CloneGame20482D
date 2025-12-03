# ⚙️ SYSTEM DESIGN - COMPLETE BREAKDOWN

> **AAA Production Documentation | Part 6 of 28**

---

## 🎯 OBJECTIVES

- ✅ Understand all game systems
- ✅ Learn system communication patterns
- ✅ Design scalable architecture
- ✅ Implement manager systems
- ✅ Create data-driven gameplay

**⏱️ Reading Time:** 45 minutes

---

## 🎮 SYSTEM OVERVIEW

```
GAME SYSTEMS HIERARCHY:

Core Systems (Always Active)
├─ GameManager        (State, score, lifecycle)
├─ AudioManager       (Music, SFX)
├─ UIManager          (Screen management)
└─ InputManager       (Touch/mouse input)

Gameplay Systems (During Play)
├─ BallSpawner        (Creation, pooling)
├─ PhysicsSystem      (2D physics config)
└─ ScoreSystem        (Points, combos)

Data Systems (Always Available)
├─ BallDatabase       (Ball data lookup)
└─ SaveSystem         (Persistence)

Visual Systems (Effects)
├─ VFXManager         (Particles)
└─ CameraEffects      (Shake, transitions)
```

---

## 🎯 CORE SYSTEMS

### 1. GameManager (Central Controller)

**Responsibilities:**
- Game state management (Menu, Playing, Paused, GameOver)
- Score tracking & high score
- Game lifecycle (Start, Pause, Resume, End)
- Global event broadcasting

**Complete Implementation:**

```csharp
using UnityEngine;
using System;

public enum GameState
{
    MainMenu,
    Playing,
    Paused,
    GameOver
}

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
    }
    #endregion
    
    #region State
    [Header("Game State")]
    [SerializeField] private GameState currentState = GameState.MainMenu;
    public GameState CurrentState => currentState;
    
    public event Action<GameState> OnStateChanged;
    
    public void ChangeState(GameState newState)
    {
        if (currentState == newState) return;
        
        Debug.Log($"[GAME] State: {currentState} → {newState}");
        
        ExitState(currentState);
        currentState = newState;
        EnterState(newState);
        
        OnStateChanged?.Invoke(newState);
    }
    
    private void EnterState(GameState state)
    {
        switch (state)
        {
            case GameState.MainMenu:
                Time.timeScale = 1f;
                break;
                
            case GameState.Playing:
                Time.timeScale = 1f;
                break;
                
            case GameState.Paused:
                Time.timeScale = 0f;
                break;
                
            case GameState.GameOver:
                Time.timeScale = 0f;
                SaveHighScore();
                break;
        }
    }
    
    private void ExitState(GameState state)
    {
        // Cleanup if needed
    }
    #endregion
    
    #region Score
    [Header("Score")]
    private int currentScore = 0;
    private int highScore = 0;
    private int comboCount = 0;
    
    public int CurrentScore => currentScore;
    public int HighScore => highScore;
    public int ComboCount => comboCount;
    
    public event Action<int> OnScoreChanged;
    public event Action<int> OnHighScoreBeaten;
    public event Action<int> OnComboChanged;
    
    private void Start()
    {
        LoadHighScore();
    }
    
    public void AddScore(int points, bool fromMerge = false)
    {
        if (currentState != GameState.Playing) return;
        
        // Combo multiplier
        if (fromMerge)
        {
            comboCount++;
            points *= (1 + comboCount / 5); // +20% per 5 combos
            OnComboChanged?.Invoke(comboCount);
        }
        
        currentScore += points;
        OnScoreChanged?.Invoke(currentScore);
        
        // High score check
        if (currentScore > highScore)
        {
            highScore = currentScore;
            OnHighScoreBeaten?.Invoke(highScore);
        }
        
        Debug.Log($"[SCORE] +{points} | Total: {currentScore} | Combo: x{comboCount}");
    }
    
    public void ResetCombo()
    {
        comboCount = 0;
        OnComboChanged?.Invoke(comboCount);
    }
    
    private void LoadHighScore()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        Debug.Log($"[SAVE] Loaded high score: {highScore}");
    }
    
    private void SaveHighScore()
    {
        if (currentScore > PlayerPrefs.GetInt("HighScore", 0))
        {
            PlayerPrefs.SetInt("HighScore", currentScore);
            PlayerPrefs.Save();
            Debug.Log($"[SAVE] New high score: {currentScore}");
        }
    }
    #endregion
    
    #region Game Control
    public event Action OnGameStarted;
    public event Action OnGamePaused;
    public event Action OnGameResumed;
    public event Action OnGameEnded;
    
    public void StartGame()
    {
        currentScore = 0;
        comboCount = 0;
        
        ChangeState(GameState.Playing);
        OnGameStarted?.Invoke();
        
        Debug.Log("[GAME] Game started!");
    }
    
    public void PauseGame()
    {
        if (currentState != GameState.Playing) return;
        
        ChangeState(GameState.Paused);
        OnGamePaused?.Invoke();
    }
    
    public void ResumeGame()
    {
        if (currentState != GameState.Paused) return;
        
        ChangeState(GameState.Playing);
        OnGameResumed?.Invoke();
    }
    
    public void EndGame()
    {
        if (currentState == GameState.GameOver) return;
        
        SaveHighScore();
        ChangeState(GameState.GameOver);
        OnGameEnded?.Invoke();
        
        Debug.Log($"[GAME] Game Over! Final Score: {currentScore}");
    }
    
    public void RestartGame()
    {
        // Reload scene or reset state
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }
    
    public void QuitToMenu()
    {
        ChangeState(GameState.MainMenu);
    }
    #endregion
}
```

---

### 2. AudioManager (Sound System)

**Responsibilities:**
- Play SFX (one-shot sounds)
- Play/stop music (looping)
- Volume control
- Audio pooling for performance

```csharp
using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class Sound
{
    public string name;
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 1f;
    [Range(0.1f, 3f)] public float pitch = 1f;
    public bool loop = false;
}

public class AudioManager : MonoBehaviour
{
    #region Singleton
    private static AudioManager instance;
    public static AudioManager Instance => instance;
    
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        
        InitializeAudioSources();
    }
    #endregion
    
    #region Audio Configuration
    [Header("Audio Clips")]
    [SerializeField] private Sound[] sfxSounds;
    [SerializeField] private Sound[] musicTracks;
    
    [Header("Settings")]
    [SerializeField] private int sfxPoolSize = 10;
    [Range(0f, 1f)] [SerializeField] private float masterVolume = 1f;
    [Range(0f, 1f)] [SerializeField] private float sfxVolume = 1f;
    [Range(0f, 1f)] [SerializeField] private float musicVolume = 0.5f;
    
    private AudioSource musicSource;
    private Queue<AudioSource> sfxPool = new Queue<AudioSource>();
    private Dictionary<string, Sound> sfxDictionary = new Dictionary<string, Sound>();
    private Dictionary<string, Sound> musicDictionary = new Dictionary<string, Sound>();
    #endregion
    
    #region Initialization
    private void InitializeAudioSources()
    {
        // Music source
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        
        // SFX pool
        for (int i = 0; i < sfxPoolSize; i++)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            sfxPool.Enqueue(source);
        }
        
        // Build dictionaries
        foreach (Sound sound in sfxSounds)
        {
            sfxDictionary[sound.name] = sound;
        }
        
        foreach (Sound music in musicTracks)
        {
            musicDictionary[music.name] = music;
        }
        
        // Load saved volumes
        LoadVolumeSettings();
    }
    #endregion
    
    #region SFX
    public void PlaySFX(string soundName)
    {
        if (!sfxDictionary.ContainsKey(soundName))
        {
            Debug.LogWarning($"[AUDIO] SFX not found: {soundName}");
            return;
        }
        
        Sound sound = sfxDictionary[soundName];
        PlaySFXClip(sound.clip, sound.volume, sound.pitch);
    }
    
    public void PlaySFXClip(AudioClip clip, float volume = 1f, float pitch = 1f)
    {
        if (clip == null) return;
        
        AudioSource source = GetAvailableSFXSource();
        source.clip = clip;
        source.volume = volume * sfxVolume * masterVolume;
        source.pitch = pitch;
        source.Play();
    }
    
    private AudioSource GetAvailableSFXSource()
    {
        // Find available source
        foreach (AudioSource source in sfxPool)
        {
            if (!source.isPlaying)
            {
                return source;
            }
        }
        
        // All busy, reuse first
        AudioSource firstSource = sfxPool.Dequeue();
        sfxPool.Enqueue(firstSource);
        return firstSource;
    }
    #endregion
    
    #region Music
    public void PlayMusic(string musicName, bool fadeIn = false)
    {
        if (!musicDictionary.ContainsKey(musicName))
        {
            Debug.LogWarning($"[AUDIO] Music not found: {musicName}");
            return;
        }
        
        Sound music = musicDictionary[musicName];
        
        if (fadeIn)
        {
            StartCoroutine(FadeInMusic(music, 1f));
        }
        else
        {
            musicSource.clip = music.clip;
            musicSource.volume = music.volume * musicVolume * masterVolume;
            musicSource.loop = music.loop;
            musicSource.Play();
        }
    }
    
    public void StopMusic(bool fadeOut = false)
    {
        if (fadeOut)
        {
            StartCoroutine(FadeOutMusic(0.5f));
        }
        else
        {
            musicSource.Stop();
        }
    }
    
    private System.Collections.IEnumerator FadeInMusic(Sound music, float duration)
    {
        musicSource.clip = music.clip;
        musicSource.volume = 0f;
        musicSource.loop = music.loop;
        musicSource.Play();
        
        float targetVolume = music.volume * musicVolume * masterVolume;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(0f, targetVolume, elapsed / duration);
            yield return null;
        }
    }
    
    private System.Collections.IEnumerator FadeOutMusic(float duration)
    {
        float startVolume = musicSource.volume;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / duration);
            yield return null;
        }
        
        musicSource.Stop();
    }
    #endregion
    
    #region Volume Control
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        UpdateMusicVolume();
        SaveVolumeSettings();
    }
    
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        SaveVolumeSettings();
    }
    
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        UpdateMusicVolume();
        SaveVolumeSettings();
    }
    
    private void UpdateMusicVolume()
    {
        if (musicSource.isPlaying && musicSource.clip != null)
        {
            string currentMusic = "";
            foreach (var kvp in musicDictionary)
            {
                if (kvp.Value.clip == musicSource.clip)
                {
                    currentMusic = kvp.Key;
                    break;
                }
            }
            
            if (!string.IsNullOrEmpty(currentMusic))
            {
                musicSource.volume = musicDictionary[currentMusic].volume * musicVolume * masterVolume;
            }
        }
    }
    
    private void LoadVolumeSettings()
    {
        masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
    }
    
    private void SaveVolumeSettings()
    {
        PlayerPrefs.SetFloat("MasterVolume", masterVolume);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.Save();
    }
    #endregion
}
```

---

## 🎲 GAMEPLAY SYSTEMS

### BallSpawner (Already detailed in doc 13)

Key functions:
- Object pooling
- Spawn ball at position
- Return ball to pool
- Next ball generation

### PhysicsSystem Configuration

```csharp
public class PhysicsConfig : MonoBehaviour
{
    [Header("Physics 2D Settings")]
    [SerializeField] private Vector2 gravity = new Vector2(0, -9.81f);
    [SerializeField] private int velocityIterations = 8;
    [SerializeField] private int positionIterations = 3;
    [SerializeField] private float bounceThreshold = 2f;
    [SerializeField] private float sleepThreshold = 0.005f;
    
    private void Awake()
    {
        ApplyPhysicsSettings();
    }
    
    private void ApplyPhysicsSettings()
    {
        Physics2D.gravity = gravity;
        Physics2D.velocityIterations = velocityIterations;
        Physics2D.positionIterations = positionIterations;
        Physics2D.bounceThreshold = bounceThreshold;
        Physics2D.sleepThreshold = sleepThreshold;
        
        Debug.Log("[PHYSICS] Physics 2D settings applied");
    }
}
```

---

## 📊 DATA SYSTEMS

### BallDatabase (ScriptableObject Manager)

```csharp
using UnityEngine;
using System.Collections.Generic;

public class BallDatabase : MonoBehaviour
{
    private static BallDatabase instance;
    public static BallDatabase Instance => instance;
    
    [SerializeField] private BallData[] ballDataArray;
    private Dictionary<int, BallData> ballDataDict = new Dictionary<int, BallData>();
    
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        
        LoadBallData();
    }
    
    private void LoadBallData()
    {
        ballDataDict.Clear();
        
        foreach (BallData data in ballDataArray)
        {
            if (data != null)
            {
                ballDataDict[data.value] = data;
            }
        }
        
        Debug.Log($"[DATABASE] Loaded {ballDataDict.Count} ball types");
    }
    
    public BallData GetBallData(int value)
    {
        if (ballDataDict.TryGetValue(value, out BallData data))
        {
            return data;
        }
        
        Debug.LogWarning($"[DATABASE] No BallData found for value {value}");
        return null;
    }
    
    public bool HasBallData(int value)
    {
        return ballDataDict.ContainsKey(value);
    }
    
    public int GetNextValue(int currentValue)
    {
        return currentValue * 2;
    }
}
```

---

## 🎨 VISUAL SYSTEMS

### VFXManager (Particle Effects)

```csharp
public class VFXManager : MonoBehaviour
{
    private static VFXManager instance;
    public static VFXManager Instance => instance;
    
    [SerializeField] private ParticleSystem mergeEffectPrefab;
    [SerializeField] private ParticleSystem spawnEffectPrefab;
    
    private Queue<ParticleSystem> effectPool = new Queue<ParticleSystem>();
    
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }
    
    public void PlayMergeEffect(Vector3 position, Color color, int value)
    {
        ParticleSystem effect = Instantiate(mergeEffectPrefab, position, Quaternion.identity);
        
        var main = effect.main;
        main.startColor = color;
        
        effect.Play();
        Destroy(effect.gameObject, main.duration);
    }
    
    public void PlaySpawnEffect(Vector3 position)
    {
        ParticleSystem effect = Instantiate(spawnEffectPrefab, position, Quaternion.identity);
        effect.Play();
        Destroy(effect.gameObject, effect.main.duration);
    }
}
```

---

## 📚 RELATED DOCUMENTS

**Previous:** [05_CODE_ARCHITECTURE.md](05_CODE_ARCHITECTURE.md)  
**Next:** [07_CODE_STANDARDS.md](07_CODE_STANDARDS.md)

---

**Status:** ✅ System Design Complete  
**Next:** [07_CODE_STANDARDS.md](07_CODE_STANDARDS.md)
