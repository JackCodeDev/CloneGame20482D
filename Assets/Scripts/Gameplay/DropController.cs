using System.Collections;
using UnityEngine;

/// <summary>
/// Quản lý drop ball mechanics
/// Visualize aim line và handle ball dropping
/// </summary>
public partial class DropController : MonoBehaviour
{
    #region References
    [Header("References")]
    [SerializeField] private Transform dropPoint;
    [SerializeField] private LineRenderer aimLine;
    [SerializeField] private GameObject dropIndicator; // Visual indicator at drop point
    #endregion

    #region Settings
    [Header("Drop Settings")]
    [SerializeField] private float dropHeight = 10f;
    [SerializeField] private float dropCooldown = 0.3f;
    [SerializeField] private bool autoDropOnRelease = true;

    [Header("Aim Line Settings")]
    [SerializeField] private bool showAimLine = true;
    [SerializeField] private float aimLineLength = 8f;
    [SerializeField] private int aimLineSegments = 20;
    [SerializeField] private Color aimLineColor = new Color(1f, 1f, 1f, 0.5f);
    [SerializeField] private float aimLineWidth = 0.1f;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 10f; // For smooth movement
    [SerializeField] private bool useSmoothing = true;
    #endregion

    #region State
    private bool canDrop = true;
    private bool isAiming = false;
    private Vector3 targetPosition = Vector3.zero;
    private Vector3 currentDropPosition = Vector3.zero;
    
    public bool CanDrop => canDrop;
    public bool IsAiming => isAiming;
    public Vector3 CurrentDropPosition => currentDropPosition;
    #endregion

    #region Initialization
    private void Start()
    {
        InitializeDropPoint();
        InitializeAimLine();
        InitializeIndicator();
        
        // Set initial position to center
        if (InputManager.Instance != null)
        {
            float centerX = (InputManager.Instance.MinX + InputManager.Instance.MaxX) / 2f;
            targetPosition = new Vector3(centerX, dropHeight, InputManager.Instance.DropZ);
            currentDropPosition = targetPosition;
            
            if (dropPoint != null)
            {
                dropPoint.position = currentDropPosition;
            }
        }
        
        Debug.Log("DropController initialized");
    }

    private void InitializeDropPoint()
    {
        if (dropPoint == null)
        {
            // Create drop point
            GameObject dpObj = new GameObject("DropPoint");
            dpObj.transform.SetParent(transform);
            dropPoint = dpObj.transform;
        }
        
        dropPoint.position = new Vector3(0f, dropHeight, 0f);
    }

    private void InitializeAimLine()
    {
        if (aimLine == null)
        {
            // Create aim line
            GameObject lineObj = new GameObject("AimLine");
            lineObj.transform.SetParent(transform);
            aimLine = lineObj.AddComponent<LineRenderer>();
        }
        
        // Configure LineRenderer
        aimLine.positionCount = 2;
        aimLine.startWidth = aimLineWidth;
        aimLine.endWidth = aimLineWidth;
        aimLine.startColor = aimLineColor;
        aimLine.endColor = aimLineColor;
        aimLine.material = new Material(Shader.Find("Sprites/Default"));
        aimLine.sortingOrder = 10;
        
        // Start hidden
        aimLine.enabled = showAimLine;
    }

    private void InitializeIndicator()
    {
        if (dropIndicator != null)
        {
            dropIndicator.SetActive(true);
        }
    }
    #endregion

    #region Update
    private void Update()
    {
        if (!enabled) return;
        
        // Check if game is playing
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        {
            isAiming = false;
            UpdateAimLineVisibility(false);
            return;
        }
        
        HandleInput();
        UpdateDropPointPosition();
        UpdateAimLine();
        UpdateIndicator();
    }
    #endregion

    #region Input Handling
    private void HandleInput()
    {
        if (InputManager.Instance == null) return;
        
        // Check if input is active
        if (InputManager.Instance.IsInputHeld() || InputManager.Instance.IsInputDown())
        {
            isAiming = true;
            
            // Get target position from input
            targetPosition = InputManager.Instance.GetWorldPosition();
            targetPosition.y = dropHeight; // Keep at drop height
            
            // Show aim line
            UpdateAimLineVisibility(true);
        }
        
        // Check for release (drop ball)
        if (InputManager.Instance.IsInputUp())
        {
            if (autoDropOnRelease && isAiming && canDrop)
            {
                DropBall();
            }
            
            isAiming = false;
            UpdateAimLineVisibility(false);
        }
        
        // Alternative: Keyboard controls
        float keyInput = InputManager.Instance.GetKeyboardInput();
        if (Mathf.Abs(keyInput) > 0.01f)
        {
            isAiming = true;
            MoveWithKeyboard(keyInput);
            UpdateAimLineVisibility(true);
        }
        
        // Spacebar to drop
        if (InputManager.Instance.IsSpacePressed() && canDrop)
        {
            DropBall();
        }
    }

    private void MoveWithKeyboard(float input)
    {
        if (InputManager.Instance == null) return;
        
        // Move target position
        float moveAmount = input * moveSpeed * Time.deltaTime;
        targetPosition.x += moveAmount;
        
        // Clamp to bounds
        targetPosition.x = Mathf.Clamp(targetPosition.x, 
            InputManager.Instance.MinX, 
            InputManager.Instance.MaxX);
    }
    #endregion

    #region Drop Point Movement
    private void UpdateDropPointPosition()
    {
        if (dropPoint == null) return;
        
        // Smooth movement or instant
        if (useSmoothing)
        {
            currentDropPosition = Vector3.Lerp(
                currentDropPosition,
                targetPosition,
                moveSpeed * Time.deltaTime
            );
        }
        else
        {
            currentDropPosition = targetPosition;
        }
        
        dropPoint.position = currentDropPosition;
    }
    #endregion

    #region Aim Line
    private void UpdateAimLine()
    {
        if (aimLine == null || !aimLine.enabled) return;
        
        Vector3 startPos = currentDropPosition;
        Vector3 endPos = startPos + Vector3.down * aimLineLength;
        
        aimLine.SetPosition(0, startPos);
        aimLine.SetPosition(1, endPos);
    }

    private void UpdateAimLineVisibility(bool visible)
    {
        if (aimLine != null && showAimLine)
        {
            aimLine.enabled = visible;
        }
    }
    #endregion

    #region Indicator
    private void UpdateIndicator()
    {
        if (dropIndicator == null) return;
        
        // Position indicator at drop point
        dropIndicator.transform.position = currentDropPosition;
        
        // Optional: Pulse animation when aiming
        if (isAiming && canDrop)
        {
            float pulse = 1f + Mathf.Sin(Time.time * 5f) * 0.1f;
            dropIndicator.transform.localScale = Vector3.one * pulse;
        }
        else
        {
            dropIndicator.transform.localScale = Vector3.one;
        }
        
        // Show/hide based on state
        dropIndicator.SetActive(canDrop);
    }
    #endregion

    #region Drop Ball
    /// <summary>
    /// Drop ball at current position
    /// </summary>
    public void DropBall()
    {
        if (!canDrop)
        {
            Debug.LogWarning("Cannot drop - cooldown active");
            return;
        }
        
        if (BallSpawner.Instance == null)
        {
            Debug.LogError("BallSpawner not found!");
            return;
        }
        
        // Spawn ball at drop position
        Vector3 spawnPos = currentDropPosition;
        GameObject ball = BallSpawner.Instance.SpawnNextBall(spawnPos);
        
        if (ball != null)
        {
            Debug.Log($"Ball dropped at {spawnPos}");
            
            // Play drop sound
            AudioManager.Instance?.PlaySFX("BallDrop");
            
            // Haptic feedback
            HapticManager.Instance?.OnBallDrop();
            
            // Start cooldown
            StartCoroutine(DropCooldownCoroutine());
            
            // Visual feedback
            StartCoroutine(DropFeedback());
        }
    }

    private IEnumerator DropCooldownCoroutine()
    {
        canDrop = false;
        yield return new WaitForSeconds(dropCooldown);
        canDrop = true;
    }

    private IEnumerator DropFeedback()
    {
        // Quick scale animation on indicator
        if (dropIndicator == null) yield break;
        
        Vector3 originalScale = dropIndicator.transform.localScale;
        
        // Scale down
        float duration = 0.1f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            dropIndicator.transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, t);
            yield return null;
        }
        
        // Scale back up
        elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            dropIndicator.transform.localScale = Vector3.Lerp(Vector3.zero, originalScale, t);
            yield return null;
        }
        
        dropIndicator.transform.localScale = originalScale;
    }
    #endregion

    #region Public Methods
    /// <summary>
    /// Enable dropping
    /// </summary>
    public void EnableDropping()
    {
        canDrop = true;
    }

    /// <summary>
    /// Disable dropping
    /// </summary>
    public void DisableDropping()
    {
        canDrop = false;
        isAiming = false;
        UpdateAimLineVisibility(false);
    }

    /// <summary>
    /// Set drop height
    /// </summary>
    public void SetDropHeight(float height)
    {
        dropHeight = height;
        targetPosition.y = height;
        currentDropPosition.y = height;
    }

    /// <summary>
    /// Reset to center position
    /// </summary>
    public void ResetPosition()
    {
        if (InputManager.Instance != null)
        {
            float centerX = (InputManager.Instance.MinX + InputManager.Instance.MaxX) / 2f;
            targetPosition = new Vector3(centerX, dropHeight, InputManager.Instance.DropZ);
            currentDropPosition = targetPosition;
            
            if (dropPoint != null)
            {
                dropPoint.position = currentDropPosition;
            }
        }
    }

    /// <summary>
    /// Set aim line visibility
    /// </summary>
    public void SetAimLineVisible(bool visible)
    {
        showAimLine = visible;
        if (aimLine != null)
        {
            aimLine.enabled = visible && isAiming;
        }
    }

    /// <summary>
    /// Set aim line color
    /// </summary>
    public void SetAimLineColor(Color color)
    {
        aimLineColor = color;
        if (aimLine != null)
        {
            aimLine.startColor = color;
            aimLine.endColor = color;
        }
    }
    #endregion

    #region Game Events
    private void OnEnable()
    {
        // Subscribe to game events
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStart += HandleGameStart;
            GameManager.Instance.OnGamePause += HandleGamePause;
            GameManager.Instance.OnGameResume += HandleGameResume;
            GameManager.Instance.OnGameOver += HandleGameOver;
        }
    }

    private void OnDisable()
    {
        // Unsubscribe from events
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStart -= HandleGameStart;
            GameManager.Instance.OnGamePause -= HandleGamePause;
            GameManager.Instance.OnGameResume -= HandleGameResume;
            GameManager.Instance.OnGameOver -= HandleGameOver;
        }
    }

    private void HandleGameStart()
    {
        EnableDropping();
        ResetPosition();
    }

    private void HandleGamePause()
    {
        DisableDropping();
    }

    private void HandleGameResume()
    {
        EnableDropping();
    }

    private void HandleGameOver()
    {
        DisableDropping();
    }
    #endregion

    #region Gizmos
    private void OnDrawGizmos()
    {
        // Draw drop point
        if (dropPoint != null)
        {
            Gizmos.color = canDrop ? Color.green : Color.red;
            Gizmos.DrawWireSphere(dropPoint.position, 0.3f);
        }
        
        // Draw drop zone
        if (Application.isPlaying && InputManager.Instance != null)
        {
            Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
            Vector3 center = new Vector3(
                (InputManager.Instance.MinX + InputManager.Instance.MaxX) / 2f,
                dropHeight / 2f,
                InputManager.Instance.DropZ
            );
            Vector3 size = new Vector3(
                InputManager.Instance.MaxX - InputManager.Instance.MinX,
                dropHeight,
                0.5f
            );
            Gizmos.DrawCube(center, size);
        }
    }
    #endregion

    #region Debug
    #if UNITY_EDITOR
    [ContextMenu("Test Drop")]
    private void DebugTestDrop()
    {
        if (Application.isPlaying)
        {
            DropBall();
        }
        else
        {
            Debug.Log("Enter Play Mode to test drop");
        }
    }

    [ContextMenu("Reset Position")]
    private void DebugResetPosition()
    {
        ResetPosition();
    }

    [ContextMenu("Toggle Aim Line")]
    private void DebugToggleAimLine()
    {
        showAimLine = !showAimLine;
        if (aimLine != null)
        {
            aimLine.enabled = showAimLine;
        }
    }
    #endif
    #endregion
}
