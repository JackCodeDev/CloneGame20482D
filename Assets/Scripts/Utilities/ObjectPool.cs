using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Generic object pooling system
/// Reuse GameObjects thay vì Instantiate/Destroy để optimize performance
/// </summary>
public class ObjectPool : MonoBehaviour
{
    #region Singleton
    public static ObjectPool Instance { get; private set; }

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

    #region Pool Data Structure
    /// <summary>
    /// Pool cho một loại GameObject cụ thể
    /// </summary>
    private class Pool
    {
        public GameObject prefab;
        public Transform parent;
        public Queue<GameObject> availableObjects;
        public HashSet<GameObject> activeObjects;
        public int initialSize;
        public int maxSize;
        public bool autoExpand;

        public Pool(GameObject prefab, Transform parent, int initialSize, int maxSize, bool autoExpand)
        {
            this.prefab = prefab;
            this.parent = parent;
            this.initialSize = initialSize;
            this.maxSize = maxSize;
            this.autoExpand = autoExpand;
            this.availableObjects = new Queue<GameObject>();
            this.activeObjects = new HashSet<GameObject>();
        }

        public int TotalCount => availableObjects.Count + activeObjects.Count;
        public int AvailableCount => availableObjects.Count;
        public int ActiveCount => activeObjects.Count;
    }

    private Dictionary<string, Pool> pools = new Dictionary<string, Pool>();
    #endregion

    #region Settings
    [Header("Pool Settings")]
    [SerializeField] private Transform poolsParent;
    [SerializeField] private int defaultPoolSize = 10;
    [SerializeField] private int defaultMaxSize = 100;
    [SerializeField] private bool defaultAutoExpand = true;

    public Transform PoolsParent => poolsParent;
    #endregion

    #region Initialization
    private void Start()
    {
        // Create pools parent if not assigned
        if (poolsParent == null)
        {
            GameObject poolsObj = new GameObject("ObjectPools");
            poolsObj.transform.SetParent(transform);
            poolsParent = poolsObj.transform;
        }

        Debug.Log("ObjectPool initialized");
    }
    #endregion

    #region Pool Creation
    /// <summary>
    /// Create a new pool for a prefab
    /// </summary>
    public void CreatePool(string poolName, GameObject prefab, int initialSize = -1, int maxSize = -1, bool autoExpand = true)
    {
        if (pools.ContainsKey(poolName))
        {
            Debug.LogWarning($"Pool '{poolName}' already exists!");
            return;
        }

        if (prefab == null)
        {
            Debug.LogError($"Cannot create pool '{poolName}' - prefab is null!");
            return;
        }

        // Use default values if not specified
        if (initialSize < 0) initialSize = defaultPoolSize;
        if (maxSize < 0) maxSize = defaultMaxSize;

        // Create pool parent
        GameObject poolParentObj = new GameObject($"Pool_{poolName}");
        poolParentObj.transform.SetParent(poolsParent);

        // Create pool
        Pool pool = new Pool(prefab, poolParentObj.transform, initialSize, maxSize, autoExpand);
        pools[poolName] = pool;

        // Pre-warm pool
        for (int i = 0; i < initialSize; i++)
        {
            GameObject obj = CreateNewObject(pool);
            obj.SetActive(false);
            pool.availableObjects.Enqueue(obj);
        }

        Debug.Log($"Created pool '{poolName}' with {initialSize} objects (max: {maxSize}, auto-expand: {autoExpand})");
    }

    /// <summary>
    /// Create pool with prefab name as pool name
    /// </summary>
    public void CreatePool(GameObject prefab, int initialSize = -1, int maxSize = -1, bool autoExpand = true)
    {
        if (prefab == null)
        {
            Debug.LogError("Cannot create pool - prefab is null!");
            return;
        }

        CreatePool(prefab.name, prefab, initialSize, maxSize, autoExpand);
    }

    private GameObject CreateNewObject(Pool pool)
    {
        GameObject obj = Instantiate(pool.prefab, pool.parent);
        obj.name = $"{pool.prefab.name}_{pool.TotalCount}";
        return obj;
    }
    #endregion

    #region Get Object
    /// <summary>
    /// Get object from pool
    /// </summary>
    public GameObject Get(string poolName)
    {
        if (!pools.ContainsKey(poolName))
        {
            Debug.LogError($"Pool '{poolName}' does not exist! Create it first with CreatePool()");
            return null;
        }

        Pool pool = pools[poolName];

        // Try to get from available objects
        if (pool.availableObjects.Count > 0)
        {
            GameObject obj = pool.availableObjects.Dequeue();
            pool.activeObjects.Add(obj);
            obj.SetActive(true);
            return obj;
        }

        // Pool empty - check if can expand
        if (pool.autoExpand && pool.TotalCount < pool.maxSize)
        {
            GameObject obj = CreateNewObject(pool);
            pool.activeObjects.Add(obj);
            obj.SetActive(true);
            
            Debug.Log($"Pool '{poolName}' expanded (now {pool.TotalCount}/{pool.maxSize})");
            return obj;
        }

        // Cannot expand - reuse oldest active object (risky!)
        if (pool.autoExpand)
        {
            Debug.LogWarning($"Pool '{poolName}' at max capacity ({pool.maxSize}). Consider increasing maxSize.");
        }
        else
        {
            Debug.LogWarning($"Pool '{poolName}' is empty and auto-expand is disabled!");
        }

        return null;
    }

    /// <summary>
    /// Get object from pool at specific position
    /// </summary>
    public GameObject Get(string poolName, Vector3 position, Quaternion rotation)
    {
        GameObject obj = Get(poolName);
        if (obj != null)
        {
            obj.transform.position = position;
            obj.transform.rotation = rotation;
        }
        return obj;
    }

    /// <summary>
    /// Get object from pool at position with parent
    /// </summary>
    public GameObject Get(string poolName, Vector3 position, Quaternion rotation, Transform parent)
    {
        GameObject obj = Get(poolName, position, rotation);
        if (obj != null)
        {
            obj.transform.SetParent(parent);
        }
        return obj;
    }
    #endregion

    #region Return Object
    /// <summary>
    /// Return object to pool
    /// </summary>
    public void Return(string poolName, GameObject obj)
    {
        if (obj == null)
        {
            Debug.LogWarning("Cannot return null object to pool!");
            return;
        }

        if (!pools.ContainsKey(poolName))
        {
            Debug.LogError($"Pool '{poolName}' does not exist!");
            return;
        }

        Pool pool = pools[poolName];

        // Check if object is actually from this pool
        if (!pool.activeObjects.Contains(obj))
        {
            Debug.LogWarning($"Object '{obj.name}' is not from pool '{poolName}'!");
            return;
        }

        // Deactivate and return to pool
        obj.SetActive(false);
        obj.transform.SetParent(pool.parent);
        obj.transform.localPosition = Vector3.zero;
        obj.transform.localRotation = Quaternion.identity;

        pool.activeObjects.Remove(obj);
        pool.availableObjects.Enqueue(obj);
    }

    /// <summary>
    /// Return object to pool after a delay
    /// </summary>
    public void ReturnAfterDelay(string poolName, GameObject obj, float delay)
    {
        if (obj != null)
        {
            StartCoroutine(ReturnAfterDelayCoroutine(poolName, obj, delay));
        }
    }

    private System.Collections.IEnumerator ReturnAfterDelayCoroutine(string poolName, GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        Return(poolName, obj);
    }
    #endregion

    #region Pool Management
    /// <summary>
    /// Check if pool exists
    /// </summary>
    public bool HasPool(string poolName)
    {
        return pools.ContainsKey(poolName);
    }

    /// <summary>
    /// Get pool statistics
    /// </summary>
    public void GetPoolStats(string poolName, out int total, out int available, out int active)
    {
        if (pools.ContainsKey(poolName))
        {
            Pool pool = pools[poolName];
            total = pool.TotalCount;
            available = pool.AvailableCount;
            active = pool.ActiveCount;
        }
        else
        {
            total = available = active = 0;
        }
    }

    /// <summary>
    /// Clear pool (destroy all objects)
    /// </summary>
    public void ClearPool(string poolName)
    {
        if (!pools.ContainsKey(poolName))
        {
            Debug.LogWarning($"Pool '{poolName}' does not exist!");
            return;
        }

        Pool pool = pools[poolName];

        // Destroy all objects
        foreach (GameObject obj in pool.availableObjects)
        {
            if (obj != null) Destroy(obj);
        }

        foreach (GameObject obj in pool.activeObjects)
        {
            if (obj != null) Destroy(obj);
        }

        // Clear collections
        pool.availableObjects.Clear();
        pool.activeObjects.Clear();

        // Destroy pool parent
        if (pool.parent != null)
        {
            Destroy(pool.parent.gameObject);
        }

        // Remove from dictionary
        pools.Remove(poolName);

        Debug.Log($"Pool '{poolName}' cleared and removed");
    }

    /// <summary>
    /// Clear all pools
    /// </summary>
    public void ClearAllPools()
    {
        List<string> poolNames = new List<string>(pools.Keys);
        
        foreach (string poolName in poolNames)
        {
            ClearPool(poolName);
        }

        Debug.Log("All pools cleared");
    }

    /// <summary>
    /// Warm up pool (pre-create objects)
    /// </summary>
    public void WarmUp(string poolName, int count)
    {
        if (!pools.ContainsKey(poolName))
        {
            Debug.LogError($"Pool '{poolName}' does not exist!");
            return;
        }

        Pool pool = pools[poolName];

        for (int i = 0; i < count && pool.TotalCount < pool.maxSize; i++)
        {
            GameObject obj = CreateNewObject(pool);
            obj.SetActive(false);
            pool.availableObjects.Enqueue(obj);
        }

        Debug.Log($"Pool '{poolName}' warmed up with {count} additional objects (now {pool.TotalCount})");
    }

    /// <summary>
    /// Shrink pool (remove unused objects)
    /// </summary>
    public void ShrinkPool(string poolName, int targetSize)
    {
        if (!pools.ContainsKey(poolName))
        {
            Debug.LogWarning($"Pool '{poolName}' does not exist!");
            return;
        }

        Pool pool = pools[poolName];

        int removeCount = pool.AvailableCount - targetSize;
        if (removeCount <= 0) return;

        for (int i = 0; i < removeCount; i++)
        {
            if (pool.availableObjects.Count > 0)
            {
                GameObject obj = pool.availableObjects.Dequeue();
                if (obj != null) Destroy(obj);
            }
        }

        Debug.Log($"Pool '{poolName}' shrunk by {removeCount} objects (now {pool.TotalCount})");
    }
    #endregion

    #region Utility Methods
    /// <summary>
    /// Get all pool names
    /// </summary>
    public string[] GetAllPoolNames()
    {
        string[] names = new string[pools.Count];
        pools.Keys.CopyTo(names, 0);
        return names;
    }

    /// <summary>
    /// Print all pool statistics
    /// </summary>
    public void PrintPoolStats()
    {
        Debug.Log("=== Object Pool Statistics ===");
        
        foreach (var kvp in pools)
        {
            Pool pool = kvp.Value;
            Debug.Log($"Pool '{kvp.Key}': Total={pool.TotalCount}, Available={pool.AvailableCount}, Active={pool.ActiveCount}, Max={pool.maxSize}");
        }
        
        Debug.Log("==============================");
    }

    /// <summary>
    /// Get total number of pooled objects across all pools
    /// </summary>
    public int GetTotalPooledObjects()
    {
        int total = 0;
        foreach (var pool in pools.Values)
        {
            total += pool.TotalCount;
        }
        return total;
    }
    #endregion

    #region Debug
    #if UNITY_EDITOR
    [ContextMenu("Print All Pool Stats")]
    private void DebugPrintStats()
    {
        PrintPoolStats();
    }

    [ContextMenu("Clear All Pools")]
    private void DebugClearAll()
    {
        if (Application.isPlaying)
        {
            ClearAllPools();
        }
        else
        {
            Debug.Log("Enter Play Mode to clear pools");
        }
    }

    private void OnValidate()
    {
        // Ensure default values are valid
        if (defaultPoolSize < 1) defaultPoolSize = 1;
        if (defaultMaxSize < defaultPoolSize) defaultMaxSize = defaultPoolSize;
    }
    #endif
    #endregion
}

/// <summary>
/// Extension methods for easier pooling
/// </summary>
public static class ObjectPoolExtensions
{
    /// <summary>
    /// Return this GameObject to specified pool
    /// </summary>
    public static void ReturnToPool(this GameObject obj, string poolName)
    {
        if (ObjectPool.Instance != null)
        {
            ObjectPool.Instance.Return(poolName, obj);
        }
        else
        {
            Debug.LogError("ObjectPool instance not found!");
        }
    }

    /// <summary>
    /// Return this GameObject to pool after delay
    /// </summary>
    public static void ReturnToPoolAfterDelay(this GameObject obj, string poolName, float delay)
    {
        if (ObjectPool.Instance != null)
        {
            ObjectPool.Instance.ReturnAfterDelay(poolName, obj, delay);
        }
        else
        {
            Debug.LogError("ObjectPool instance not found!");
        }
    }
}
