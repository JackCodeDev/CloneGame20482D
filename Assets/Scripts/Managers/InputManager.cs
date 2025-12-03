using UnityEngine;

/// <summary>
/// Quản lý input từ mouse (PC) và touch (Mobile)
/// Convert screen position to world position với bounds checking
/// </summary>
public class InputManager : MonoBehaviour
{
    #region Singleton
    public static InputManager Instance { get; private set; }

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
    [Header("Input Settings")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float raycastDistance = 100f;

    [Header("Bounds Settings")]
    [Tooltip("Horizontal boundaries for ball drop (world space)")]
    [SerializeField] private float minX = -2.5f;
    [SerializeField] private float maxX = 2.5f;
    [SerializeField] private float dropZ = 0f; // Z position for drop (usually 0)
    
    public float MinX => minX;
    public float MaxX => maxX;
    public float DropZ => dropZ;
    #endregion

    #region Input State
    private Vector3 currentInputPosition = Vector3.zero;
    private Vector3 currentWorldPosition = Vector3.zero;
    private bool isInputActive = false;
    private bool wasInputDownThisFrame = false;
    private bool wasInputUpThisFrame = false;
    
    // Touch tracking
    private int currentTouchId = -1;
    
    public Vector3 CurrentInputPosition => currentInputPosition;
    public Vector3 CurrentWorldPosition => currentWorldPosition;
    public bool IsInputActive => isInputActive;
    #endregion

    #region Initialization
    private void Start()
    {
        // Get main camera if not assigned
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                Debug.LogError("InputManager: No main camera found!");
            }
        }
        
        Debug.Log("InputManager initialized");
    }
    #endregion

    #region Update
    private void Update()
    {
        // Reset per-frame flags
        wasInputDownThisFrame = false;
        wasInputUpThisFrame = false;
        
        // Check input based on platform
        #if UNITY_EDITOR || UNITY_STANDALONE
            UpdateMouseInput();
        #elif UNITY_ANDROID || UNITY_IOS
            UpdateTouchInput();
        #else
            // Fallback: try both
            if (Input.touchCount > 0)
                UpdateTouchInput();
            else
                UpdateMouseInput();
        #endif
        
        // Update world position if input is active
        if (isInputActive)
        {
            UpdateWorldPosition();
        }
    }
    #endregion

    #region Mouse Input (PC)
    private void UpdateMouseInput()
    {
        // Check mouse button down
        if (Input.GetMouseButtonDown(0))
        {
            isInputActive = true;
            wasInputDownThisFrame = true;
            currentInputPosition = Input.mousePosition;
            UpdateWorldPosition();
        }
        // Check mouse button held
        else if (Input.GetMouseButton(0))
        {
            isInputActive = true;
            currentInputPosition = Input.mousePosition;
            UpdateWorldPosition();
        }
        // Check mouse button up
        else if (Input.GetMouseButtonUp(0))
        {
            wasInputUpThisFrame = true;
            isInputActive = false;
            currentInputPosition = Input.mousePosition;
            UpdateWorldPosition();
        }
        // No input
        else
        {
            isInputActive = false;
            // Still track position for hover
            currentInputPosition = Input.mousePosition;
            UpdateWorldPosition();
        }
    }
    #endregion

    #region Touch Input (Mobile)
    private void UpdateTouchInput()
    {
        // No touches
        if (Input.touchCount == 0)
        {
            if (isInputActive)
            {
                wasInputUpThisFrame = true;
                isInputActive = false;
            }
            currentTouchId = -1;
            return;
        }
        
        // Get first touch (ignore multi-touch)
        Touch touch = Input.GetTouch(0);
        
        // Handle touch phases
        switch (touch.phase)
        {
            case TouchPhase.Began:
                currentTouchId = touch.fingerId;
                isInputActive = true;
                wasInputDownThisFrame = true;
                currentInputPosition = touch.position;
                UpdateWorldPosition();
                break;
                
            case TouchPhase.Moved:
            case TouchPhase.Stationary:
                if (currentTouchId == touch.fingerId || currentTouchId == -1)
                {
                    currentTouchId = touch.fingerId;
                    isInputActive = true;
                    currentInputPosition = touch.position;
                    UpdateWorldPosition();
                }
                break;
                
            case TouchPhase.Ended:
            case TouchPhase.Canceled:
                if (currentTouchId == touch.fingerId || currentTouchId == -1)
                {
                    wasInputUpThisFrame = true;
                    isInputActive = false;
                    currentInputPosition = touch.position;
                    UpdateWorldPosition();
                    currentTouchId = -1;
                }
                break;
        }
    }
    #endregion

    #region Position Conversion
    /// <summary>
    /// Convert screen position to world position
    /// </summary>
    private void UpdateWorldPosition()
    {
        if (mainCamera == null)
        {
            currentWorldPosition = Vector3.zero;
            return;
        }
        
        // Raycast from screen position
        Ray ray = mainCamera.ScreenPointToRay(currentInputPosition);
        
        // Try raycast to ground
        if (Physics.Raycast(ray, out RaycastHit hit, raycastDistance, groundLayer))
        {
            currentWorldPosition = hit.point;
        }
        else
        {
            // Fallback: project to XZ plane at Y=0
            Plane xzPlane = new Plane(Vector3.up, Vector3.zero);
            if (xzPlane.Raycast(ray, out float distance))
            {
                currentWorldPosition = ray.GetPoint(distance);
            }
        }
        
        // Apply bounds
        currentWorldPosition = ApplyBounds(currentWorldPosition);
    }

    /// <summary>
    /// Apply horizontal bounds to world position
    /// </summary>
    private Vector3 ApplyBounds(Vector3 position)
    {
        // Clamp X position
        position.x = Mathf.Clamp(position.x, minX, maxX);
        
        // Fix Z position
        position.z = dropZ;
        
        return position;
    }
    #endregion

    #region Public Methods
    /// <summary>
    /// Get current input position (screen space)
    /// </summary>
    public Vector2 GetInputPosition()
    {
        return new Vector2(currentInputPosition.x, currentInputPosition.y);
    }

    /// <summary>
    /// Get current world position (clamped to bounds)
    /// </summary>
    public Vector3 GetWorldPosition()
    {
        return currentWorldPosition;
    }

    /// <summary>
    /// Get world position at specific screen position
    /// </summary>
    public Vector3 ScreenToWorldPosition(Vector2 screenPosition)
    {
        if (mainCamera == null)
            return Vector3.zero;
        
        Ray ray = mainCamera.ScreenPointToRay(screenPosition);
        
        // Try raycast
        if (Physics.Raycast(ray, out RaycastHit hit, raycastDistance, groundLayer))
        {
            return ApplyBounds(hit.point);
        }
        
        // Fallback: XZ plane
        Plane xzPlane = new Plane(Vector3.up, Vector3.zero);
        if (xzPlane.Raycast(ray, out float distance))
        {
            Vector3 point = ray.GetPoint(distance);
            return ApplyBounds(point);
        }
        
        return Vector3.zero;
    }

    /// <summary>
    /// Check if input started this frame (tap/click down)
    /// </summary>
    public bool IsInputDown()
    {
        return wasInputDownThisFrame;
    }

    /// <summary>
    /// Check if input ended this frame (tap/click up)
    /// </summary>
    public bool IsInputUp()
    {
        return wasInputUpThisFrame;
    }

    /// <summary>
    /// Check if input is currently active (holding)
    /// </summary>
    public bool IsInputHeld()
    {
        return isInputActive;
    }

    /// <summary>
    /// Get normalized horizontal position (0 = left, 1 = right)
    /// </summary>
    public float GetNormalizedHorizontalPosition()
    {
        float range = maxX - minX;
        if (range <= 0) return 0.5f;
        
        return Mathf.Clamp01((currentWorldPosition.x - minX) / range);
    }

    /// <summary>
    /// Get world position from normalized horizontal position
    /// </summary>
    public Vector3 GetWorldPositionFromNormalized(float normalizedX)
    {
        float worldX = Mathf.Lerp(minX, maxX, normalizedX);
        return new Vector3(worldX, 0f, dropZ);
    }

    /// <summary>
    /// Check if position is within bounds
    /// </summary>
    public bool IsWithinBounds(Vector3 worldPosition)
    {
        return worldPosition.x >= minX && worldPosition.x <= maxX;
    }

    /// <summary>
    /// Manually set bounds (useful for dynamic container sizes)
    /// </summary>
    public void SetBounds(float newMinX, float newMaxX, float newDropZ = 0f)
    {
        minX = newMinX;
        maxX = newMaxX;
        dropZ = newDropZ;
        
        Debug.Log($"Input bounds updated: X [{minX}, {maxX}], Z = {dropZ}");
    }
    #endregion

    #region Keyboard Input (Alternative Controls)
    /// <summary>
    /// Get keyboard arrow keys input (-1 = left, 0 = none, 1 = right)
    /// </summary>
    public float GetKeyboardInput()
    {
        float input = 0f;
        
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            input -= 1f;
        }
        
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            input += 1f;
        }
        
        return input;
    }

    /// <summary>
    /// Check if spacebar pressed (alternative to click)
    /// </summary>
    public bool IsSpacePressed()
    {
        return Input.GetKeyDown(KeyCode.Space);
    }
    #endregion

    #region Gizmos
    private void OnDrawGizmos()
    {
        // Draw bounds in editor
        Gizmos.color = Color.yellow;
        
        Vector3 leftPoint = new Vector3(minX, 0f, dropZ);
        Vector3 rightPoint = new Vector3(maxX, 0f, dropZ);
        
        // Draw boundary lines
        Gizmos.DrawLine(leftPoint + Vector3.up * 10f, leftPoint);
        Gizmos.DrawLine(rightPoint + Vector3.up * 10f, rightPoint);
        
        // Draw horizontal line
        Gizmos.DrawLine(leftPoint + Vector3.up * 5f, rightPoint + Vector3.up * 5f);
        
        // Draw current position when playing
        if (Application.isPlaying && isInputActive)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(currentWorldPosition, 0.2f);
            Gizmos.DrawLine(currentWorldPosition, currentWorldPosition + Vector3.up * 10f);
        }
    }
    #endregion

    #region Debug
    #if UNITY_EDITOR
    [ContextMenu("Test Input Position")]
    private void DebugTestInput()
    {
        Debug.Log($"Input Active: {isInputActive}");
        Debug.Log($"Screen Position: {currentInputPosition}");
        Debug.Log($"World Position: {currentWorldPosition}");
        Debug.Log($"Normalized: {GetNormalizedHorizontalPosition():F2}");
        Debug.Log($"Bounds: [{minX}, {maxX}]");
    }

    [ContextMenu("Test Bounds")]
    private void DebugTestBounds()
    {
        Vector3 testPos1 = new Vector3(-5f, 0f, 0f);
        Vector3 testPos2 = new Vector3(0f, 0f, 0f);
        Vector3 testPos3 = new Vector3(5f, 0f, 0f);
        
        Debug.Log($"Position (-5, 0, 0) clamped: {ApplyBounds(testPos1)}");
        Debug.Log($"Position (0, 0, 0) clamped: {ApplyBounds(testPos2)}");
        Debug.Log($"Position (5, 0, 0) clamped: {ApplyBounds(testPos3)}");
    }
    #endif
    #endregion
}
