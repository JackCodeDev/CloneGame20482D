using UnityEngine;
using System.Collections;

/// <summary>
/// Điều khiển việc drop ball - preview, aim, và drop
/// Workflow: Preview → Move (trái/phải) → Drop (nhả chuột) → Wait settled → Next ball
/// </summary>
public class BallDropController : MonoBehaviour
{
    #region Singleton
    public static BallDropController Instance { get; private set; }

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

    #region Settings
    [Header("Drop Settings")]
    [SerializeField] private float dropHeight = 4.5f;
    [SerializeField] private float containerWidth = 6.6f;  // Mở rộng phạm vi kéo bóng (default: 4.5)
    [SerializeField] private float edgeMargin = 0.2f;  // Khoảng cách từ edge (càng nhỏ = càng rộng)
    [SerializeField] private bool autoSpawnFirstBall = false;
    [SerializeField] private float autoSpawnDelay = 0.5f;
    [SerializeField] private bool randomFirstBallPosition = false;
    
    [Header("Preview Ball")]
    [SerializeField] private GameObject previewBallObject;
    [SerializeField] private SpriteRenderer previewRenderer;
    [SerializeField] private float previewAlpha = 0.7f;
    
    [Header("Aim Line")]
    [SerializeField] private LineRenderer aimLine;
    [SerializeField] private float aimLineLength = 7f;
    [SerializeField] private Color aimLineColor = new Color(1f, 1f, 1f, 0.5f);
    
    [Header("Drop Indicator")]
    [SerializeField] private GameObject dropIndicator;
    [SerializeField] private float indicatorGroundY = -4f;
    [SerializeField] private float indicatorAlpha = 0.6f;
    [SerializeField] private bool animateIndicator = true;
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float pulseScale = 0.2f;
    
    [Header("Input Settings")]
    [SerializeField] private bool useMouseControl = true;
    [SerializeField] private bool useTouchControl = true;
    [SerializeField] private float moveSpeed = 10f;
    #endregion

    #region State
    private bool canDrop = true;
    private bool isDragging = false;
    private bool waitingForSettle = false;
    
    private Vector3 currentPreviewPosition;
    private float targetX = 0f;
    
    private GameObject lastDroppedBall;
    private Ball2D lastDroppedBallScript;
    #endregion

    #region Initialization
    private void Start()
    {
        InitializePreviewBall();
        SetupAimLine();
        SetupDropIndicator();
        
        // Start with first preview
        UpdatePreviewBallVisual();
        
        // Auto spawn first ball if enabled
        if (autoSpawnFirstBall)
        {
            StartCoroutine(AutoSpawnFirstBall());
        }
    }

    private IEnumerator AutoSpawnFirstBall()
    {
        Debug.Log($"AutoSpawnFirstBall coroutine started. Waiting {autoSpawnDelay} seconds...");
        
        // Wait a bit for everything to initialize
        yield return new WaitForSeconds(autoSpawnDelay);
        
        Debug.Log("Auto spawn delay complete. Checking BallSpawner...");
        
        if (BallSpawner.Instance == null)
        {
            Debug.LogError("Cannot auto spawn: BallSpawner.Instance is null!");
            yield break;
        }
        
        // Determine drop position
        float dropX = 0f;
        
        if (randomFirstBallPosition)
        {
            // Random position within bounds
            float halfWidth = containerWidth / 2f;
            dropX = Random.Range(-halfWidth + edgeMargin, halfWidth - edgeMargin);
        }
        
        Vector3 dropPos = new Vector3(dropX, dropHeight, 0f);
        
        Debug.Log($"Auto-spawning first ball at position: {dropPos}");
        
        GameObject ball = BallSpawner.Instance.SpawnNextBall(dropPos);
        
        if (ball != null)
        {
            lastDroppedBall = ball;
            lastDroppedBallScript = ball.GetComponent<Ball2D>();
            
            Debug.Log($"First ball spawned successfully: {ball.name}");
            
            // Wait for ball to settle
            StartCoroutine(WaitForBallSettle());
        }
        else
        {
            Debug.LogError("Failed to spawn first ball! SpawnNextBall returned null.");
        }
    }

    private void InitializePreviewBall()
    {
        if (previewBallObject == null)
        {
            // Create preview ball if doesn't exist
            previewBallObject = new GameObject("PreviewBall");
            previewBallObject.transform.SetParent(transform);
            
            previewRenderer = previewBallObject.AddComponent<SpriteRenderer>();
            previewRenderer.sortingOrder = 100; // On top
        }
        
        // Set initial position
        currentPreviewPosition = new Vector3(0f, dropHeight, 0f);
        previewBallObject.transform.position = currentPreviewPosition;
        
        // Make semi-transparent
        if (previewRenderer != null)
        {
            Color color = previewRenderer.color;
            color.a = previewAlpha;
            previewRenderer.color = color;
        }
    }

    private void SetupAimLine()
    {
        if (aimLine == null)
        {
            GameObject lineObj = new GameObject("AimLine");
            lineObj.transform.SetParent(transform);
            aimLine = lineObj.AddComponent<LineRenderer>();
        }
        
        // Setup line renderer
        aimLine.positionCount = 2;
        aimLine.startWidth = 0.05f;
        aimLine.endWidth = 0.05f;
        aimLine.material = new Material(Shader.Find("Sprites/Default"));
        aimLine.startColor = aimLineColor;
        aimLine.endColor = aimLineColor;
        aimLine.sortingOrder = 99;
        
        aimLine.enabled = false;
    }

    private void SetupDropIndicator()
    {
        if (dropIndicator == null)
        {
            // Create drop indicator if doesn't exist
            dropIndicator = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            dropIndicator.name = "DropIndicator";
            dropIndicator.transform.SetParent(transform);
            
            // Remove collider (chỉ visual)
            Destroy(dropIndicator.GetComponent<Collider>());
            Destroy(dropIndicator.GetComponent<Collider2D>());
            
            // Setup renderer
            Renderer rend = dropIndicator.GetComponent<Renderer>();
            if (rend != null)
            {
                rend.material = new Material(Shader.Find("Sprites/Default"));
                Color color = Color.white;
                color.a = indicatorAlpha;
                rend.material.color = color;
            }
            
            // Flatten to make it look like a circle on ground
            dropIndicator.transform.localScale = new Vector3(0.8f, 0.1f, 0.8f);
        }
        
        // Set initial position
        dropIndicator.transform.position = new Vector3(0f, indicatorGroundY, 0f);
        
        // Hide initially
        dropIndicator.SetActive(false);
    }
    #endregion

    #region Update Loop
    private void Update()
    {
        if (!canDrop || waitingForSettle) return;
        
        // Handle input
        HandleInput();
        
        // Update preview position
        UpdatePreviewPosition();
        
        // Update aim line
        UpdateAimLine();
        
        // Update drop indicator
        UpdateDropIndicator();
    }

    private void HandleInput()
    {
        if (!useMouseControl) return;
        
        try
        {
            // Mouse/Touch input (Legacy Input System)
            if (Input.GetMouseButton(0))
            {
                isDragging = true;
                
                // Get mouse position in world space
                Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                
                // Clamp X to container width
                float halfWidth = containerWidth / 2f;
                targetX = Mathf.Clamp(mousePos.x, -halfWidth + edgeMargin, halfWidth - edgeMargin);
                
                // Show aim line
                if (aimLine != null)
                    aimLine.enabled = true;
            }
            
            // Check for release (drop ball)
            if (Input.GetMouseButtonUp(0) && isDragging)
            {
                DropBall();
                isDragging = false;
                
                // Hide aim line
                if (aimLine != null)
                    aimLine.enabled = false;
            }
            
            // If not pressing, ensure dragging is false
            if (!Input.GetMouseButton(0))
            {
                isDragging = false;
                
                // Hide aim line
                if (aimLine != null)
                    aimLine.enabled = false;
            }
        }
        catch (System.InvalidOperationException)
        {
            // New Input System detected - disable mouse control to prevent spam
            Debug.LogError("Input System conflict! Go to: Edit → Project Settings → Player → Active Input Handling → Set to 'Both' or 'Input Manager (Old)'");
            useMouseControl = false;
        }
        
        // Keyboard control (for testing) - also uses legacy Input
        try
        {
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                targetX -= moveSpeed * Time.deltaTime;
            }
            if (Input.GetKey(KeyCode.RightArrow))
            {
                targetX += moveSpeed * Time.deltaTime;
            }
        }
        catch (System.InvalidOperationException)
        {
            // Already logged above
        }
        
        // Clamp target X
        float halfW = containerWidth / 2f;
        targetX = Mathf.Clamp(targetX, -halfW + edgeMargin, halfW - edgeMargin);
    }

    private void UpdatePreviewPosition()
    {
        // Smooth move to target X
        currentPreviewPosition.x = Mathf.Lerp(currentPreviewPosition.x, targetX, Time.deltaTime * 15f);
        currentPreviewPosition.y = dropHeight;
        
        if (previewBallObject != null)
        {
            previewBallObject.transform.position = currentPreviewPosition;
        }
    }

    private void UpdateAimLine()
    {
        if (aimLine == null || !aimLine.enabled) return;
        
        // Line from preview to bottom
        Vector3 start = currentPreviewPosition;
        Vector3 end = new Vector3(currentPreviewPosition.x, dropHeight - aimLineLength, 0f);
        
        aimLine.SetPosition(0, start);
        aimLine.SetPosition(1, end);
    }

    private void UpdateDropIndicator()
    {
        if (dropIndicator == null) return;
        
        // Show/hide indicator based on dragging
        if (isDragging)
        {
            if (!dropIndicator.activeSelf)
                dropIndicator.SetActive(true);
            
            // Update position (follow preview X, fixed Y at ground)
            Vector3 indicatorPos = new Vector3(currentPreviewPosition.x, indicatorGroundY, 0f);
            dropIndicator.transform.position = indicatorPos;
            
            // Animate pulse effect
            if (animateIndicator)
            {
                float pulse = Mathf.Sin(Time.time * pulseSpeed) * pulseScale + 1f;
                dropIndicator.transform.localScale = new Vector3(0.8f * pulse, 0.1f, 0.8f * pulse);
            }
        }
        else
        {
            // Hide when not dragging
            if (dropIndicator.activeSelf)
                dropIndicator.SetActive(false);
        }
    }
    #endregion

    #region Ball Drop
    public void DropBall()
    {
        if (!canDrop || waitingForSettle)
        {
            Debug.LogWarning($"Cannot drop ball - canDrop: {canDrop}, waitingForSettle: {waitingForSettle}");
            return;
        }
        
        Debug.Log($"DropBall called - canDrop: {canDrop}, waitingForSettle: {waitingForSettle}");
        
        // Hide preview and aim line
        if (previewBallObject != null)
            previewBallObject.SetActive(false);
        
        if (aimLine != null)
            aimLine.enabled = false;
        
        // Spawn ball at current position
        Vector3 dropPosition = currentPreviewPosition;
        lastDroppedBall = BallSpawner.Instance?.SpawnNextBall(dropPosition);
        
        if (lastDroppedBall != null)
        {
            lastDroppedBallScript = lastDroppedBall.GetComponent<Ball2D>();
            
            // Wait for ball to settle
            StartCoroutine(WaitForBallSettle());
            
            // Play drop sound
            AudioManager.Instance?.PlaySFX("BallDrop");
            
            Debug.Log($"Ball dropped at X: {dropPosition.x:F2}");
        }
    }

    private IEnumerator WaitForBallSettle()
    {
        canDrop = false;
        waitingForSettle = true;
        Debug.Log("WaitForBallSettle() started");
        
        // Wait a bit before checking (giảm để nhanh hơn)
        yield return new WaitForSeconds(0.1f);
        
        // Wait for ball to settle (stop moving)
        if (lastDroppedBallScript != null)
        {
            Debug.Log("Waiting for ball to settle...");
            float waitTime = 0f;
            
            // Wait until ball is settled
            while (lastDroppedBallScript != null && !lastDroppedBallScript.IsSettled)
            {
                yield return new WaitForSeconds(0.1f);
                waitTime += 0.1f;
                
                if (waitTime > 5f)
                {
                    Debug.LogWarning("Ball settle timeout after 5 seconds!");
                    break;
                }
            }
            
            Debug.Log($"Ball settled after {waitTime:F1}s");
            
            // Additional wait for safety (giảm để nhanh hơn)
            yield return new WaitForSeconds(0.1f);
        }
        else
        {
            Debug.LogWarning("lastDroppedBallScript is NULL! Using fallback wait");
            // Fallback: wait fixed time if no ball script (giảm để nhanh hơn)
            yield return new WaitForSeconds(1.0f);
        }
        
        // Ball has settled, prepare next ball
        Debug.Log("Calling PrepareNextBall()...");
        PrepareNextBall();
    }

    private void PrepareNextBall()
    {
        Debug.Log("PrepareNextBall() called");
        
        waitingForSettle = false;
        
        // Update preview ball visual
        UpdatePreviewBallVisual();
        
        // Show preview again
        if (previewBallObject != null)
        {
            previewBallObject.SetActive(true);
            Debug.Log("Preview ball set active");
        }
        else
        {
            Debug.LogError("Preview ball object is NULL!");
        }
        
        // Re-enable dropping
        canDrop = true;
        
        Debug.Log($"Ready for next drop! canDrop={canDrop}, waitingForSettle={waitingForSettle}");
    }
    #endregion

    #region Preview Ball Visual
    public void UpdatePreviewBallVisual()
    {
        if (previewRenderer == null)
        {
            Debug.LogWarning("Preview renderer is null!");
            return;
        }
        
        if (BallSpawner.Instance == null)
        {
            Debug.LogError("BallSpawner.Instance is null! Make sure BallSpawner exists in scene.");
            return;
        }
        
        int nextValue = BallSpawner.Instance.NextBallValue;
        
        // Fix: If nextValue is invalid (0 or negative), default to 2
        if (nextValue <= 0)
        {
            Debug.LogWarning($"Invalid nextValue: {nextValue}. Defaulting to 2. Check BallSpawner.");
            nextValue = 2;
        }
        
        Debug.Log($"Updating preview ball visual for value: {nextValue}");
        
        // Get ball data
        if (BallDatabase.Instance == null)
        {
            Debug.LogError("BallDatabase.Instance is null! Make sure BallDatabase is initialized.");
            return;
        }
        
        BallData data = BallDatabase.Instance.GetBallData(nextValue);
        
        if (data == null)
        {
            Debug.LogError($"BallData for value {nextValue} not found!");
            return;
        }
        
        Debug.Log($"Found BallData for value {nextValue}, sprite: {(data.sprite != null ? data.sprite.name : "NULL")}");
        
        // Set sprite
        if (data.sprite != null)
        {
            previewRenderer.sprite = data.sprite;
            Debug.Log($"Set preview sprite to: {data.sprite.name}");
        }
        else
        {
            Debug.LogWarning($"BallData {nextValue} has no sprite assigned!");
        }
        
        // Set scale
        previewBallObject.transform.localScale = Vector3.one * data.scale;
        
        // Set color (semi-transparent)
        Color color = Color.white;
        color.a = previewAlpha;
        previewRenderer.color = color;
        
        Debug.Log($"Preview ball updated: Value={nextValue}, Scale={data.scale}, Alpha={previewAlpha}");
    }
    #endregion

    #region Public Methods
    public void EnableDropping()
    {
        canDrop = true;
        
        if (previewBallObject != null)
            previewBallObject.SetActive(true);
    }

    public void DisableDropping()
    {
        canDrop = false;
        
        if (previewBallObject != null)
            previewBallObject.SetActive(false);
        
        if (aimLine != null)
            aimLine.enabled = false;
    }

    public bool CanDrop => canDrop && !waitingForSettle;
    public bool IsWaitingForSettle => waitingForSettle;
    #endregion

    #region Gizmos
    #if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        // Draw drop zone
        Gizmos.color = Color.yellow;
        float halfWidth = containerWidth / 2f;
        Vector3 left = new Vector3(-halfWidth + edgeMargin, dropHeight, 0f);
        Vector3 right = new Vector3(halfWidth - edgeMargin, dropHeight, 0f);
        Gizmos.DrawLine(left, right);
        
        // Draw current target
        Gizmos.color = Color.red;
        Vector3 target = new Vector3(targetX, dropHeight, 0f);
        Gizmos.DrawWireSphere(target, 0.3f);
    }
    #endif
    #endregion
}
