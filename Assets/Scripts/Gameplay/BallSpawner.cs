using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Spawns balls và quản lý object pooling
/// </summary>
public class BallSpawner : MonoBehaviour
{
    #region Singleton
    public static BallSpawner Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion

    #region Spawn Settings
    [Header("Spawn Settings")]
    [SerializeField] private GameObject ballPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float spawnHeight = 4.5f;
    
    [Header("Spawn Probabilities")]
    [Tooltip("Xác suất spawn cho mỗi giá trị [2, 4, 8]")]
    [SerializeField] private float[] spawnProbabilities = { 0.7f, 0.25f, 0.05f };
    [SerializeField] private int[] spawnValues = { 2, 4, 8 };
    #endregion

    #region Next Ball
    [Header("Next Ball Preview")]
    [SerializeField] private int nextBallValue = 2;
    [SerializeField] private GameObject nextBallPreviewObject;
    
    public int NextBallValue => nextBallValue;
    #endregion

    #region Object Pooling
    [Header("Object Pooling")]
    [SerializeField] private int poolSize = 20;
    [SerializeField] private Transform poolParent;
    
    private Dictionary<int, Queue<GameObject>> ballPools = new Dictionary<int, Queue<GameObject>>();
    #endregion

    #region State
    private bool canSpawn = true;
    private int ballsInPlay = 0;
    #endregion

    #region Initialization
    private void Start()
    {
        InitializePools();
        GenerateNextBall();
    }

    private void InitializePools()
    {
        if (poolParent == null)
        {
            GameObject poolObj = new GameObject("BallPool");
            poolParent = poolObj.transform;
        }
        
        // Create pools for common values (2, 4, 8, 16, 32)
        int[] commonValues = { 2, 4, 8, 16, 32 };
        
        foreach (int value in commonValues)
        {
            Queue<GameObject> queue = new Queue<GameObject>();
            
            // Pre-warm pool
            for (int i = 0; i < poolSize / commonValues.Length; i++)
            {
                GameObject ball = CreateNewBall(value);
                ball.SetActive(false);
                ball.transform.SetParent(poolParent);
                queue.Enqueue(ball);
            }
            
            ballPools[value] = queue;
        }
        
        Debug.Log($"Ball pools initialized with {poolSize} balls");
    }
    #endregion

    #region Spawn Methods
    /// <summary>
    /// Spawn ball tại vị trí cho trước
    /// </summary>
    public GameObject SpawnBall(int value, Vector3 position)
    {
        GameObject ballObj = GetBallFromPool(value);
        
        if (ballObj == null)
        {
            Debug.LogWarning($"Failed to spawn ball with value {value}");
            return null;
        }
        
        // Set position
        ballObj.transform.position = position;
        ballObj.transform.rotation = Quaternion.identity;
        
        // Initialize ball
        Ball2D ballScript = ballObj.GetComponent<Ball2D>();
        if (ballScript != null)
        {
            BallData data = BallDatabase.Instance?.GetBallData(value);
            if (data != null)
            {
                Debug.Log($"[SPAWN] Initializing ball {value} with BallData");
                ballScript.InitializeFromData(data);
            }
            else
            {
                Debug.LogWarning($"[SPAWN] BallData not found for value {value}! Using fallback initialization.");
                ballScript.Initialize(value);
            }
            
            ballScript.EnablePhysics();
        }
        
        // Activate
        ballObj.SetActive(true);
        ballsInPlay++;
        
        // Play spawn sound
        AudioManager.Instance?.PlaySFX("BallSpawn");
        
        Debug.Log($"Spawned ball {value} at {position}");
        
        return ballObj;
    }

    /// <summary>
    /// Spawn ball từ merge (không từ drop)
    /// </summary>
    public GameObject SpawnMergedBall(int value, Vector3 position)
    {
        GameObject ballObj = SpawnBall(value, position);
        
        // Give slight upward velocity
        if (ballObj != null)
        {
            Rigidbody2D rb = ballObj.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.up * 0.5f;
            }
        }
        
        return ballObj;
    }

    /// <summary>
    /// Spawn next ball tại drop position
    /// </summary>
    public GameObject SpawnNextBall(Vector3 dropPosition)
    {
        if (!canSpawn)
        {
            Debug.LogWarning("Cannot spawn - cooldown active");
            return null;
        }
        
        // Use dropPosition Y if provided, otherwise use default spawnHeight
        float useHeight = dropPosition.y > 0 ? dropPosition.y : spawnHeight;
        Vector3 spawnPos = new Vector3(dropPosition.x, useHeight, dropPosition.z);
        
        // Spawn ball with next value
        GameObject ball = SpawnBall(nextBallValue, spawnPos);
        
        if (ball != null)
        {
            // Generate new next ball
            GenerateNextBall();
            
            // Start cooldown
            StartCoroutine(SpawnCooldown());
        }
        
        return ball;
    }
    #endregion

    #region Next Ball Generation
    /// <summary>
    /// Generate next ball value dựa trên probabilities
    /// </summary>
    public void GenerateNextBall()
    {
        nextBallValue = GetRandomBallValue();
        
        // Update preview
        UpdateNextBallPreview();
        
        Debug.Log($"Next ball: {nextBallValue}");
    }

    private int GetRandomBallValue()
    {
        // Adjust probabilities based on current score (difficulty scaling)
        float[] adjustedProbs = GetAdjustedProbabilities();
        
        float random = Random.Range(0f, 1f);
        float cumulative = 0f;
        
        for (int i = 0; i < adjustedProbs.Length; i++)
        {
            cumulative += adjustedProbs[i];
            if (random <= cumulative)
            {
                return spawnValues[i];
            }
        }
        
        // Fallback
        return spawnValues[0];
    }

    private float[] GetAdjustedProbabilities()
    {
        int currentScore = GameManager.Instance?.CurrentScore ?? 0;
        
        // Difficulty tiers
        if (currentScore < 500)
        {
            // Easy: 70% 2, 25% 4, 5% 8
            return new float[] { 0.7f, 0.25f, 0.05f };
        }
        else if (currentScore < 1500)
        {
            // Medium: 50% 2, 40% 4, 10% 8
            return new float[] { 0.5f, 0.4f, 0.1f };
        }
        else if (currentScore < 3000)
        {
            // Hard: 30% 2, 50% 4, 20% 8
            return new float[] { 0.3f, 0.5f, 0.2f };
        }
        else
        {
            // Very Hard: 20% 2, 50% 4, 30% 8
            return new float[] { 0.2f, 0.5f, 0.3f };
        }
    }

    private void UpdateNextBallPreview()
    {
        if (nextBallPreviewObject != null)
        {
            // Update preview ball visual
            Ball2D previewBall = nextBallPreviewObject.GetComponent<Ball2D>();
            if (previewBall != null)
            {
                BallData data = BallDatabase.Instance?.GetBallData(nextBallValue);
                if (data != null)
                {
                    previewBall.InitializeFromData(data);
                    previewBall.DisablePhysics();
                }
            }
        }
        
        // Notify UI
        UIManager.Instance?.UpdateNextBallPreview(nextBallValue);
    }
    #endregion

    #region Object Pooling
    private GameObject GetBallFromPool(int value)
    {
        // Check if pool exists for this value
        if (!ballPools.ContainsKey(value))
        {
            // Create new pool
            ballPools[value] = new Queue<GameObject>();
        }
        
        Queue<GameObject> pool = ballPools[value];
        
        // Get from pool or create new
        GameObject ball;
        
        if (pool.Count > 0)
        {
            ball = pool.Dequeue();
            Debug.Log($"[POOL] Got ball {value} from pool. Pool size now: {pool.Count}");
        }
        else
        {
            // Pool empty, create new
            Debug.LogWarning($"[POOL] Pool empty for value {value}! Creating new ball. Total balls in play: {ballsInPlay}");
            ball = CreateNewBall(value);
        }
        
        return ball;
    }

    private GameObject CreateNewBall(int value)
    {
        if (ballPrefab == null)
        {
            Debug.LogError("Ball prefab not assigned!");
            return null;
        }
        
        GameObject ball = Instantiate(ballPrefab, poolParent);
        ball.name = $"Ball_{value}";
        
        return ball;
    }

    public void ReturnBallToPool(GameObject ball, int value)
    {
        if (ball == null)
        {
            Debug.LogWarning($"[POOL] Tried to return NULL ball!");
            return;
        }
        
        Debug.Log($"[POOL] Returning ball {value} ({ball.name}) to pool");
        
        // CRITICAL: Reset Ball2D component state BEFORE deactivating!
        Ball2D ballScript = ball.GetComponent<Ball2D>();
        if (ballScript != null)
        {
            // Reset all state flags to prevent reused ball having stale state
            ballScript.ResetState();
            Debug.Log($"[POOL] Reset Ball2D state for {ball.name}");
        }
        
        // Deactivate
        ball.SetActive(false);
        
        // Reset transform
        ball.transform.position = Vector3.zero;
        ball.transform.rotation = Quaternion.identity;
        ball.transform.localScale = Vector3.one;
        
        // Reset physics
        Rigidbody2D rb = ball.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.isKinematic = false;
            rb.simulated = true;
        }
        
        // Re-enable collider
        CircleCollider2D col = ball.GetComponent<CircleCollider2D>();
        if (col != null)
        {
            col.enabled = true;
        }
        
        // Return to pool
        if (!ballPools.ContainsKey(value))
        {
            ballPools[value] = new Queue<GameObject>();
        }
        
        ballPools[value].Enqueue(ball);
        
        ballsInPlay--;
        
        Debug.Log($"[POOL] Ball {value} returned. Pool size now: {ballPools[value].Count}, balls in play: {ballsInPlay}");
    }
    #endregion

    #region State Management
    public void OnBallSettled()
    {
        // Called by Ball when it stops moving
        // Can be used to enable next spawn
    }
    
    // Debug method to check pool status
    [ContextMenu("Debug Pool Status")]
    public void DebugPoolStatus()
    {
        Debug.Log("=== POOL STATUS ===");
        Debug.Log($"Total balls in play: {ballsInPlay}");
        
        foreach (var kvp in ballPools)
        {
            Debug.Log($"Pool[{kvp.Key}]: {kvp.Value.Count} balls available");
        }
        
        // Count active balls
        Ball2D[] activeBalls = FindObjectsOfType<Ball2D>();
        Debug.Log($"Active Ball2D objects in scene: {activeBalls.Length}");
        
        int mergingCount = 0;
        foreach (var ball in activeBalls)
        {
            if (ball.IsMerging)
            {
                mergingCount++;
                Debug.LogWarning($"Ball {ball.gameObject.name} (value={ball.Value}) is STUCK in merging state!");
            }
        }
        
        Debug.Log($"Balls stuck merging: {mergingCount}");
        Debug.Log("===================");
    }

    private IEnumerator SpawnCooldown()
    {
        canSpawn = false;
        yield return new WaitForSeconds(0.5f);
        canSpawn = true;
    }

    public void EnableSpawning()
    {
        canSpawn = true;
    }

    public void DisableSpawning()
    {
        canSpawn = false;
    }
    #endregion

    #region Cleanup
    public void ClearAllBalls()
    {
        // Find all active balls
        Ball2D[] balls = FindObjectsOfType<Ball2D>();
        
        foreach (Ball2D ball in balls)
        {
            if (ball.gameObject.activeSelf)
            {
                ReturnBallToPool(ball.gameObject, ball.Value);
            }
        }
        
        ballsInPlay = 0;
        
        Debug.Log("All balls cleared");
    }
    #endregion

    #region Debug
    #if UNITY_EDITOR
    [ContextMenu("Spawn Ball (2)")]
    private void DebugSpawn2()
    {
        if (spawnPoint != null)
            SpawnBall(2, spawnPoint.position);
    }

    [ContextMenu("Spawn Ball (4)")]
    private void DebugSpawn4()
    {
        if (spawnPoint != null)
            SpawnBall(4, spawnPoint.position);
    }

    [ContextMenu("Clear All Balls")]
    private void DebugClearBalls()
    {
        ClearAllBalls();
    }
    #endif
    #endregion
}
