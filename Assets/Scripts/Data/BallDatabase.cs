using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Database chứa tất cả BallData assets
/// Singleton để dễ access từ mọi nơi
/// </summary>
public class BallDatabase : MonoBehaviour
{
    #region Singleton
    public static BallDatabase Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadAllBallData();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion

    #region Data
    [Header("Ball Data Assets")]
    [Tooltip("Assign tất cả BallData assets ở đây (2, 4, 8, 16, ...)")]
    [SerializeField] private BallData[] ballDataArray;
    
    private Dictionary<int, BallData> ballDataDict = new Dictionary<int, BallData>();
    #endregion

    #region Initialization
    private void LoadAllBallData()
    {
        ballDataDict.Clear();
        
        if (ballDataArray == null || ballDataArray.Length == 0)
        {
            Debug.LogWarning("No BallData assigned! Loading from Resources...");
            LoadFromResources();
            return;
        }
        
        foreach (BallData data in ballDataArray)
        {
            if (data != null)
            {
                ballDataDict[data.value] = data;
            }
        }
        
        Debug.Log($"Loaded {ballDataDict.Count} ball data entries");
    }

    private void LoadFromResources()
    {
        // Try to load from Resources folder
        BallData[] loadedData = Resources.LoadAll<BallData>("ScriptableObjects/Balls");
        
        if (loadedData.Length > 0)
        {
            ballDataArray = loadedData;
            
            foreach (BallData data in loadedData)
            {
                ballDataDict[data.value] = data;
            }
            
            Debug.Log($"Loaded {ballDataDict.Count} ball data from Resources");
        }
        else
        {
            Debug.LogError("No BallData found! Please create BallData assets.");
        }
    }
    #endregion

    #region Public Methods
    /// <summary>
    /// Lấy BallData cho giá trị cụ thể
    /// </summary>
    public BallData GetBallData(int value)
    {
        if (ballDataDict.TryGetValue(value, out BallData data))
        {
            return data;
        }
        
        Debug.LogWarning($"[BALLDB] No BallData found for value {value}! Available values: {string.Join(", ", GetAllValues())}. Ball will use fallback visuals.");
        return null;
    }

    /// <summary>
    /// Check nếu có BallData cho giá trị này
    /// </summary>
    public bool HasBallData(int value)
    {
        return ballDataDict.ContainsKey(value);
    }

    /// <summary>
    /// Lấy tất cả ball values available
    /// </summary>
    public int[] GetAllValues()
    {
        int[] values = new int[ballDataDict.Count];
        ballDataDict.Keys.CopyTo(values, 0);
        System.Array.Sort(values);
        return values;
    }

    /// <summary>
    /// Lấy giá trị tiếp theo (doubled)
    /// </summary>
    public int GetNextValue(int currentValue)
    {
        return currentValue * 2;
    }

    /// <summary>
    /// Get color for value (nếu không có BallData)
    /// </summary>
    public Color GetColorForValue(int value)
    {
        BallData data = GetBallData(value);
        if (data != null)
        {
            return data.color;
        }
        
        // Fallback colors
        return GetDefaultColor(value);
    }

    private Color GetDefaultColor(int value)
    {
        switch (value)
        {
            case 2: return new Color(0.53f, 0.81f, 0.92f); // Light Blue
            case 4: return new Color(0.25f, 0.41f, 0.88f); // Royal Blue
            case 8: return new Color(0.20f, 0.80f, 0.20f); // Lime Green
            case 16: return new Color(1f, 0.84f, 0f); // Gold
            case 32: return new Color(1f, 0.55f, 0f); // Orange
            case 64: return new Color(1f, 0f, 0f); // Red
            case 128: return new Color(0.58f, 0.44f, 0.86f); // Purple
            case 256: return new Color(1f, 0.08f, 0.58f); // Pink
            case 512: return new Color(0f, 1f, 1f); // Cyan
            case 1024: return new Color(1f, 0.84f, 0f); // Gold
            case 2048: return Color.white;
            default: return Color.magenta;
        }
    }
    #endregion

    #region Editor Helpers
    #if UNITY_EDITOR
    [ContextMenu("Create Default BallData Assets")]
    private void CreateDefaultBallDataAssets()
    {
        // Helper để tạo BallData assets cho các giá trị phổ biến
        int[] values = { 2, 4, 8, 16, 32, 64, 128, 256, 512, 1024, 2048 };
        
        foreach (int value in values)
        {
            BallData data = ScriptableObject.CreateInstance<BallData>();
            data.value = value;
            data.color = GetDefaultColor(value);
            data.scale = 0.5f + (Mathf.Log(value, 2) - 1) * 0.05f;
            data.hasGlow = value >= 128;
            data.glowIntensity = value >= 128 ? 0.5f : 0f;
            data.hasTrail = value >= 512;
            
            string path = $"Assets/ScriptableObjects/Balls/Ball_{value:D4}.asset";
            UnityEditor.AssetDatabase.CreateAsset(data, path);
            
            Debug.Log($"Created BallData asset: {path}");
        }
        
        UnityEditor.AssetDatabase.SaveAssets();
        UnityEditor.AssetDatabase.Refresh();
        
        Debug.Log($"Created {values.Length} BallData assets");
    }

    [ContextMenu("Reload Ball Data")]
    private void DebugReload()
    {
        LoadAllBallData();
    }
    #endif
    #endregion
}
