# 📊 DATA MANAGEMENT - SCRIPTABLEOBJECTS & PERSISTENCE

> **AAA Production Documentation | Part 12 of 28**

---

## 🎯 OBJECTIVES

- ✅ Implement ScriptableObject data system
- ✅ Create BallData assets (11 total)
- ✅ Build BallDatabase singleton
- ✅ Set up save/load system
- ✅ Manage game configuration

**⏱️ Reading Time:** 25 minutes

---

## 🎨 SCRIPTABLEOBJECT PATTERN

### Why ScriptableObjects?

**Benefits:**
```
✅ DATA-DRIVEN DESIGN
├─ Separate data from code
├─ Easy to edit (no code changes)
├─ Designer-friendly
└─ Reusable across scenes

✅ PERFORMANCE
├─ Shared in memory (not duplicated)
├─ Fast to access
└─ No runtime instantiation

✅ ORGANIZATION
├─ Clean project structure
├─ Easy to find/edit
└─ Version control friendly
```

**vs Prefab Data:**
```
PREFAB (❌ Not ideal for pure data):
├─ Requires GameObject instantiation
├─ Duplicated in memory
└─ Harder to access

SCRIPTABLEOBJECT (✅ Perfect):
├─ Pure data asset
├─ Single shared instance
└─ Direct access from anywhere
```

---

## 🎮 BALLDATA SCRIPTABLEOBJECT

### Complete Implementation

```csharp
// Assets/Scripts/Data/BallData.cs
using UnityEngine;

[CreateAssetMenu(fileName = "BallData", menuName = "Game/Ball Data", order = 1)]
public class BallData : ScriptableObject
{
    [Header("Identity")]
    [Tooltip("Ball value (2, 4, 8, 16, etc.)")]
    public int value;
    
    [Tooltip("Display name (optional, for UI)")]
    public string displayName;
    
    [Header("Visuals")]
    [Tooltip("Ball sprite")]
    public Sprite sprite;
    
    [Tooltip("Ball color (for tinting or effects)")]
    public Color color = Color.white;
    
    [Tooltip("Ball scale multiplier")]
    [Range(0.1f, 2f)]
    public float scale = 0.8f;
    
    [Header("Physics")]
    [Tooltip("Rigidbody2D mass")]
    [Range(0.1f, 10f)]
    public float mass = 1f;
    
    [Tooltip("CircleCollider2D radius")]
    [Range(0.1f, 1f)]
    public float radius = 0.4f;
    
    [Tooltip("Linear drag (air resistance)")]
    [Range(0f, 5f)]
    public float friction = 0.3f;
    
    [Header("Audio")]
    [Tooltip("Sound played when balls merge (optional)")]
    public AudioClip mergeSound;
    
    [Header("Visual Effects")]
    [Tooltip("Enable glow effect")]
    public bool hasGlow = false;
    
    [Tooltip("Enable trail effect")]
    public bool hasTrail = false;
    
    [Tooltip("Particle color for merge effect")]
    public Color particleColor = Color.white;
    
    [Header("Gameplay (Advanced)")]
    [Tooltip("Score awarded for creating this ball")]
    public int scoreValue = 0; // Auto-calculated from value
    
    [Tooltip("Rarity (for special balls)")]
    [Range(0f, 1f)]
    public float spawnChance = 1f;
    
    /// <summary>
    /// Calculate score value (auto-fill in inspector)
    /// </summary>
    private void OnValidate()
    {
        if (scoreValue == 0)
        {
            scoreValue = value; // Score = ball value by default
        }
        
        if (string.IsNullOrEmpty(displayName))
        {
            displayName = value.ToString();
        }
        
        if (particleColor == Color.white && color != Color.white)
        {
            particleColor = color; // Match ball color
        }
    }
}
```

---

## 🗂️ CREATE ALL BALLDATA ASSETS

### Manual Creation (11 Assets)

**Step 1: Create First Asset**
```
1. Project window → Assets/ScriptableObjects/BallData/
2. Right-click → Create → Game → Ball Data
3. Name: "Ball_0002"
4. Inspector → Fill in values:
   ├─ Value: 2
   ├─ Display Name: "2"
   ├─ Sprite: (drag ball_0002 sprite)
   ├─ Color: #FF3366 (red-pink)
   ├─ Scale: 0.8
   ├─ Mass: 1.0
   ├─ Radius: 0.4
   ├─ Friction: 0.3
   └─ (Leave audio/effects empty for now)
```

**Step 2: Duplicate & Modify**
```
1. Duplicate Ball_0002 (Ctrl+D)
2. Rename: Ball_0004
3. Update values:
   ├─ Value: 4
   ├─ Display Name: "4"
   ├─ Sprite: ball_0004
   ├─ Color: #FFAA00 (orange)
   └─ (Keep physics same for consistency)
4. Repeat for all 11 values
```

**All 11 BallData Assets:**
```
Ball_0002.asset    Value: 2      Color: #FF3366 (Red-Pink)
Ball_0004.asset    Value: 4      Color: #FFAA00 (Orange)
Ball_0008.asset    Value: 8      Color: #CCFF00 (Yellow-Green)
Ball_0016.asset    Value: 16     Color: #00CCFF (Cyan)
Ball_0032.asset    Value: 32     Color: #6666FF (Blue)
Ball_0064.asset    Value: 64     Color: #FF00FF (Magenta)
Ball_0128.asset    Value: 128    Color: #9966FF (Purple)
Ball_0256.asset    Value: 256    Color: #FF6600 (Dark Orange)
Ball_0512.asset    Value: 512    Color: #FFD700 (Gold)
Ball_1024.asset    Value: 1024   Color: #C0C0C0 (Silver)
Ball_2048.asset    Value: 2048   Color: #FFFFFF (White/Special)
```

---

### Automated Creation (Editor Script)

```csharp
// Assets/Scripts/Editor/BallDataCreator.cs
#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

public class BallDataCreator : EditorWindow
{
    [MenuItem("Tools/Create All BallData Assets")]
    public static void CreateAllBallData()
    {
        string[] colors = new string[]
        {
            "#FF3366", "#FFAA00", "#CCFF00", "#00CCFF", "#6666FF",
            "#FF00FF", "#9966FF", "#FF6600", "#FFD700", "#C0C0C0", "#FFFFFF"
        };
        
        string folderPath = "Assets/ScriptableObjects/BallData";
        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            AssetDatabase.CreateFolder("Assets/ScriptableObjects", "BallData");
        }
        
        int value = 2;
        for (int i = 0; i < 11; i++)
        {
            string assetPath = $"{folderPath}/Ball_{value:D4}.asset";
            
            // Check if already exists
            BallData existing = AssetDatabase.LoadAssetAtPath<BallData>(assetPath);
            if (existing != null)
            {
                Debug.Log($"Ball_{value:D4} already exists, skipping.");
                value *= 2;
                continue;
            }
            
            // Create new BallData
            BallData data = ScriptableObject.CreateInstance<BallData>();
            data.value = value;
            data.displayName = value.ToString();
            
            // Parse color
            if (ColorUtility.TryParseHtmlString(colors[i], out Color color))
            {
                data.color = color;
                data.particleColor = color;
            }
            
            // Default physics
            data.scale = 0.8f;
            data.mass = 1f;
            data.radius = 0.4f;
            data.friction = 0.3f;
            data.scoreValue = value;
            
            // Create asset
            AssetDatabase.CreateAsset(data, assetPath);
            Debug.Log($"Created: Ball_{value:D4}");
            
            value *= 2;
        }
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log("✅ All BallData assets created!");
    }
}
#endif
```

**Usage:**
```
1. Save script in Assets/Scripts/Editor/
2. Unity menu → Tools → Create All BallData Assets
3. All 11 assets created automatically!
4. Manually assign sprites (can't auto-assign)
```

---

## 🗄️ BALLDATABASE SINGLETON

### Complete Implementation

```csharp
// Assets/Scripts/Data/BallDatabase.cs
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class BallDatabase : MonoBehaviour
{
    #region Singleton
    private static BallDatabase instance;
    public static BallDatabase Instance => instance;
    
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        
        LoadBallData();
    }
    #endregion
    
    #region Data
    [Header("Ball Data")]
    [SerializeField] private BallData[] ballDataArray;
    
    private Dictionary<int, BallData> ballDataDict = new Dictionary<int, BallData>();
    #endregion
    
    #region Initialization
    private void LoadBallData()
    {
        ballDataDict.Clear();
        
        if (ballDataArray == null || ballDataArray.Length == 0)
        {
            Debug.LogError("[DATABASE] No BallData assigned! Please assign in Inspector.");
            return;
        }
        
        foreach (BallData data in ballDataArray)
        {
            if (data != null)
            {
                ballDataDict[data.value] = data;
                Debug.Log($"[DATABASE] Loaded BallData: {data.value}");
            }
        }
        
        Debug.Log($"[DATABASE] ✅ Loaded {ballDataDict.Count} ball types");
    }
    #endregion
    
    #region Public API
    /// <summary>
    /// Get BallData for specified value
    /// </summary>
    public BallData GetBallData(int value)
    {
        if (ballDataDict.TryGetValue(value, out BallData data))
        {
            return data;
        }
        
        Debug.LogWarning($"[DATABASE] ⚠️ No BallData found for value {value}");
        return null;
    }
    
    /// <summary>
    /// Check if BallData exists for value
    /// </summary>
    public bool HasBallData(int value)
    {
        return ballDataDict.ContainsKey(value);
    }
    
    /// <summary>
    /// Get all available ball values
    /// </summary>
    public int[] GetAllValues()
    {
        return ballDataDict.Keys.OrderBy(v => v).ToArray();
    }
    
    /// <summary>
    /// Get next ball value (for merging)
    /// </summary>
    public int GetNextValue(int currentValue)
    {
        int nextValue = currentValue * 2;
        
        if (HasBallData(nextValue))
        {
            return nextValue;
        }
        
        Debug.LogWarning($"[DATABASE] No next value for {currentValue}");
        return currentValue; // Return same if no next exists
    }
    
    /// <summary>
    /// Get maximum ball value
    /// </summary>
    public int GetMaxValue()
    {
        return ballDataDict.Keys.Max();
    }
    
    /// <summary>
    /// Get minimum ball value
    /// </summary>
    public int GetMinValue()
    {
        return ballDataDict.Keys.Min();
    }
    #endregion
    
    #region Editor Helpers
#if UNITY_EDITOR
    [ContextMenu("Reload Ball Data")]
    private void ReloadData()
    {
        LoadBallData();
    }
    
    [ContextMenu("Validate All BallData")]
    private void ValidateData()
    {
        foreach (BallData data in ballDataArray)
        {
            if (data == null)
            {
                Debug.LogWarning("Null BallData in array!");
                continue;
            }
            
            if (data.sprite == null)
                Debug.LogWarning($"Ball {data.value}: Missing sprite!");
            
            if (data.value <= 0)
                Debug.LogWarning($"Ball {data.value}: Invalid value!");
        }
        
        Debug.Log("✅ BallData validation complete");
    }
#endif
    #endregion
}
```

---

## 💾 SAVE/LOAD SYSTEM

### PlayerPrefs Implementation

```csharp
// Assets/Scripts/Data/SaveSystem.cs
using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    private static SaveSystem instance;
    public static SaveSystem Instance => instance;
    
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
    
    #region High Score
    private const string KEY_HIGH_SCORE = "HighScore";
    
    public void SaveHighScore(int score)
    {
        int currentHigh = LoadHighScore();
        if (score > currentHigh)
        {
            PlayerPrefs.SetInt(KEY_HIGH_SCORE, score);
            PlayerPrefs.Save();
            Debug.Log($"[SAVE] New high score saved: {score}");
        }
    }
    
    public int LoadHighScore()
    {
        return PlayerPrefs.GetInt(KEY_HIGH_SCORE, 0);
    }
    #endregion
    
    #region Settings
    private const string KEY_MASTER_VOLUME = "MasterVolume";
    private const string KEY_SFX_VOLUME = "SFXVolume";
    private const string KEY_MUSIC_VOLUME = "MusicVolume";
    private const string KEY_VIBRATION = "Vibration";
    
    public void SaveSettings(float masterVol, float sfxVol, float musicVol, bool vibration)
    {
        PlayerPrefs.SetFloat(KEY_MASTER_VOLUME, masterVol);
        PlayerPrefs.SetFloat(KEY_SFX_VOLUME, sfxVol);
        PlayerPrefs.SetFloat(KEY_MUSIC_VOLUME, musicVol);
        PlayerPrefs.SetInt(KEY_VIBRATION, vibration ? 1 : 0);
        PlayerPrefs.Save();
    }
    
    public void LoadSettings(out float masterVol, out float sfxVol, out float musicVol, out bool vibration)
    {
        masterVol = PlayerPrefs.GetFloat(KEY_MASTER_VOLUME, 1f);
        sfxVol = PlayerPrefs.GetFloat(KEY_SFX_VOLUME, 1f);
        musicVol = PlayerPrefs.GetFloat(KEY_MUSIC_VOLUME, 0.5f);
        vibration = PlayerPrefs.GetInt(KEY_VIBRATION, 1) == 1;
    }
    #endregion
    
    #region Statistics
    private const string KEY_TOTAL_GAMES = "TotalGames";
    private const string KEY_TOTAL_MERGES = "TotalMerges";
    
    public void IncrementGamesPlayed()
    {
        int count = PlayerPrefs.GetInt(KEY_TOTAL_GAMES, 0) + 1;
        PlayerPrefs.SetInt(KEY_TOTAL_GAMES, count);
        PlayerPrefs.Save();
    }
    
    public void IncrementTotalMerges()
    {
        int count = PlayerPrefs.GetInt(KEY_TOTAL_MERGES, 0) + 1;
        PlayerPrefs.SetInt(KEY_TOTAL_MERGES, count);
        PlayerPrefs.Save();
    }
    
    public int GetTotalGames() => PlayerPrefs.GetInt(KEY_TOTAL_GAMES, 0);
    public int GetTotalMerges() => PlayerPrefs.GetInt(KEY_TOTAL_MERGES, 0);
    #endregion
    
    #region Utility
    [ContextMenu("Clear All Data")]
    public void ClearAllData()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("[SAVE] All data cleared!");
    }
    #endregion
}
```

---

## ⚙️ GAME CONFIGURATION

### GameConfig ScriptableObject

```csharp
// Assets/Scripts/Data/GameConfig.cs
using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Game/Game Config", order = 0)]
public class GameConfig : ScriptableObject
{
    [Header("Physics")]
    [Tooltip("Gravity multiplier")]
    public float gravityScale = 1f;
    
    [Tooltip("Ball spawn height above container")]
    public float spawnHeight = 3f;
    
    [Header("Gameplay")]
    [Tooltip("Maximum balls allowed in play")]
    public int maxBalls = 100;
    
    [Tooltip("Object pool size per ball value")]
    public int poolSize = 50;
    
    [Tooltip("Merge animation duration")]
    public float mergeAnimDuration = 0.2f;
    
    [Tooltip("Spawn animation duration")]
    public float spawnAnimDuration = 0.3f;
    
    [Header("Scoring")]
    [Tooltip("Enable combo system")]
    public bool enableCombos = true;
    
    [Tooltip("Combo multiplier per 5 combos")]
    [Range(0f, 1f)]
    public float comboMultiplier = 0.2f; // 20% per 5 combos
    
    [Header("Debug")]
    [Tooltip("Show debug logs")]
    public bool debugMode = false;
    
    [Tooltip("Show gizmos in scene")]
    public bool showGizmos = true;
}
```

---

## 📚 RELATED DOCUMENTS

**Previous:** [11_AUDIO_ASSETS.md](11_AUDIO_ASSETS.md)  
**Next:** [13_CORE_GAMEPLAY_IMPLEMENTATION.md](13_CORE_GAMEPLAY_IMPLEMENTATION.md)  
**Implementation:** [06_SYSTEM_DESIGN.md](06_SYSTEM_DESIGN.md)

---

## 🎯 KEY TAKEAWAYS

1. **ScriptableObjects** → Data-driven design
2. **BallDatabase** → Centralized data access
3. **PlayerPrefs** → Simple save system
4. **GameConfig** → Tweakable parameters
5. **Editor tools** → Automated creation

---

**Status:** ✅ Data Management Complete  
**Next:** [13_CORE_GAMEPLAY_IMPLEMENTATION.md](13_CORE_GAMEPLAY_IMPLEMENTATION.md) (Already created!)

Then: [14_UI_SYSTEM_IMPLEMENTATION.md](14_UI_SYSTEM_IMPLEMENTATION.md)
