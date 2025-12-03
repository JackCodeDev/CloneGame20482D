using UnityEngine;
using System.Collections;

/// <summary>
/// 2D Container with EdgeCollider2D boundaries
/// Manages death line detection and game over state
/// </summary>
public class Container2D : MonoBehaviour
{
    #region Container Settings
    [Header("Container Dimensions")]
    [SerializeField] private float width = 5f;
    [SerializeField] private float height = 10f;
    [SerializeField] private Vector2 center = Vector2.zero;
    
    public float Width => width;
    public float Height => height;
    public Vector2 Center => center;
    public float MinX => center.x - width / 2f;
    public float MaxX => center.x + width / 2f;
    #endregion

    #region Death Line
    [Header("Death Line")]
    [SerializeField] private float deathLineY = 8f;
    [SerializeField] private float warningLineY = 7f;
    [SerializeField] private float checkInterval = 0.5f;
    
    [Header("Death Line Visual")]
    [SerializeField] private LineRenderer deathLineRenderer;
    [SerializeField] private Color normalColor = new Color(1f, 1f, 0f, 0.5f);
    [SerializeField] private Color warningColor = new Color(1f, 0f, 0f, 0.8f);
    [SerializeField] private float lineWidth = 0.1f;
    
    public float DeathLineY => deathLineY;
    public float WarningLineY => warningLineY;
    #endregion

    #region State
    private float highestBallY = 0f;
    private bool isWarning = false;
    private bool isGameOver = false;
    
    public float HighestBallY => highestBallY;
    public bool IsNearFull => highestBallY >= warningLineY;
    public bool IsFull => highestBallY >= deathLineY;
    #endregion

    #region Initialization
    private void Start()
    {
        SetupBoundaries();
        SetupDeathLine();
        ResetContainer();
        
        Debug.Log($"Container2D initialized - Width: {width}, Height: {height}, Death line: Y={deathLineY}");
    }

    private void SetupBoundaries()
    {
        // Get or create EdgeCollider2D
        EdgeCollider2D edge = GetComponent<EdgeCollider2D>();
        if (edge == null)
        {
            edge = gameObject.AddComponent<EdgeCollider2D>();
        }
        
        // Define boundary points (U-shaped container - no top)
        float halfW = width / 2f;
        float bottom = center.y - height / 2f;
        float top = center.y + height / 2f;
        
        // Create U-shape: Left wall -> Bottom -> Right wall
        Vector2[] points = new Vector2[]
        {
            new Vector2(-halfW + center.x, top),           // Top-left
            new Vector2(-halfW + center.x, bottom),        // Bottom-left
            new Vector2(halfW + center.x, bottom),         // Bottom-right
            new Vector2(halfW + center.x, top)             // Top-right
        };
        
        edge.points = points;
        
        // Configure collider
        edge.edgeRadius = 0.01f; // Slight thickness
    }

    private void SetupDeathLine()
    {
        if (deathLineRenderer == null)
        {
            // Create death line object
            GameObject lineObj = new GameObject("DeathLine");
            lineObj.transform.SetParent(transform);
            lineObj.transform.localPosition = Vector3.zero;
            
            deathLineRenderer = lineObj.AddComponent<LineRenderer>();
        }
        
        // Configure LineRenderer for 2D
        deathLineRenderer.positionCount = 2;
        deathLineRenderer.startWidth = lineWidth;
        deathLineRenderer.endWidth = lineWidth;
        
        // Material setup
        deathLineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        deathLineRenderer.startColor = normalColor;
        deathLineRenderer.endColor = normalColor;
        
        // Sorting for 2D
        deathLineRenderer.sortingOrder = 100;
        
        // Set line positions
        float halfW = width / 2f;
        Vector3 pos1 = new Vector3(center.x - halfW, deathLineY, 0);
        Vector3 pos2 = new Vector3(center.x + halfW, deathLineY, 0);
        
        deathLineRenderer.SetPosition(0, pos1);
        deathLineRenderer.SetPosition(1, pos2);
        
        // Optional: Make dashed line
        ConfigureDashedLine();
    }

    private void ConfigureDashedLine()
    {
        // Optional: Create dashed line material
        if (deathLineRenderer != null)
        {
            // Note: Requires shader that supports dashed lines
            // Or use multiple short segments
        }
    }
    #endregion

    #region Status Check
    public void ResetContainer()
    {
        isGameOver = false;
        isWarning = false;
        highestBallY = center.y - height / 2f;
        
        if (deathLineRenderer != null)
        {
            deathLineRenderer.startColor = normalColor;
            deathLineRenderer.endColor = normalColor;
        }
        
        // Start checking
        StartCoroutine(CheckContainerStatus());
    }

    private IEnumerator CheckContainerStatus()
    {
        while (!isGameOver)
        {
            yield return new WaitForSeconds(checkInterval);
            
            UpdateHighestBallPosition();
            UpdateDeathLineColor();
            
            if (IsFull && !isGameOver)
            {
                TriggerGameOver();
            }
        }
    }

    private void UpdateHighestBallPosition()
    {
        highestBallY = center.y - height / 2f; // Reset to bottom
        
        // Find all balls
        Ball2D[] balls = FindObjectsOfType<Ball2D>();
        
        foreach (Ball2D ball in balls)
        {
            if (ball.gameObject.activeSelf && ball.transform.position.y > highestBallY)
            {
                // Only count settled balls
                if (ball.IsSettled)
                {
                    highestBallY = ball.transform.position.y;
                }
            }
        }
    }

    private void UpdateDeathLineColor()
    {
        if (deathLineRenderer == null) return;
        
        // Entering warning zone
        if (IsNearFull && !isWarning)
        {
            isWarning = true;
            StartCoroutine(PulseDeathLine());
        }
        // Leaving warning zone
        else if (!IsNearFull && isWarning)
        {
            isWarning = false;
            StopCoroutine(PulseDeathLine());
            deathLineRenderer.startColor = normalColor;
            deathLineRenderer.endColor = normalColor;
        }
    }

    private IEnumerator PulseDeathLine()
    {
        while (isWarning)
        {
            // Pulse between warning color intensities
            float alpha = Mathf.PingPong(Time.time * 2f, 0.6f) + 0.4f;
            Color color = new Color(warningColor.r, warningColor.g, warningColor.b, alpha);
            
            deathLineRenderer.startColor = color;
            deathLineRenderer.endColor = color;
            
            yield return null;
        }
    }
    #endregion

    #region Game Over
    private void TriggerGameOver()
    {
        isGameOver = true;
        
        Debug.Log("Container full - Game Over!");
        
        // Stop checking
        StopAllCoroutines();
        
        // Flash death line
        StartCoroutine(FlashDeathLine());
        
        // Notify game manager
        GameManager.Instance?.GameOver();
        
        // Show game over UI
        UIManager.Instance?.ShowScreen("GameOver");
    }

    private IEnumerator FlashDeathLine()
    {
        if (deathLineRenderer == null) yield break;
        
        for (int i = 0; i < 6; i++)
        {
            deathLineRenderer.enabled = (i % 2 == 0);
            yield return new WaitForSeconds(0.2f);
        }
        
        deathLineRenderer.enabled = true;
    }

    public void ClearContainer()
    {
        // Remove all balls
        Ball2D[] balls = FindObjectsOfType<Ball2D>();
        foreach (Ball2D ball in balls)
        {
            if (ball.gameObject.activeSelf)
            {
                BallSpawner.Instance?.ReturnBallToPool(ball.gameObject, ball.Value);
            }
        }
        
        ResetContainer();
    }
    #endregion

    #region Debug Visualization
    private void OnDrawGizmos()
    {
        // Tắt để không vẽ khung trắng trong game view
        // Uncomment để debug
        
        /*
        // Draw container bounds
        Gizmos.color = Color.yellow;
        Vector3 size = new Vector3(width, height, 0);
        Gizmos.DrawWireCube(center, size);
        
        // Draw death line
        Gizmos.color = Color.red;
        Vector3 lineStart = new Vector3(center.x - width / 2f, deathLineY, 0);
        Vector3 lineEnd = new Vector3(center.x + width / 2f, deathLineY, 0);
        Gizmos.DrawLine(lineStart, lineEnd);
        
        // Draw warning line
        Gizmos.color = Color.yellow;
        lineStart.y = warningLineY;
        lineEnd.y = warningLineY;
        Gizmos.DrawLine(lineStart, lineEnd);
        
        // Draw center point
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(center, 0.2f);
        */
    }

    private void OnDrawGizmosSelected()
    {
        // Draw fill percentage
        if (Application.isPlaying)
        {
            float fillPercent = (highestBallY - (center.y - height / 2f)) / height;
            Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
            
            float fillHeight = fillPercent * height;
            Vector3 fillCenter = new Vector3(center.x, center.y - height / 2f + fillHeight / 2f, 0);
            Vector3 fillSize = new Vector3(width, fillHeight, 0);
            
            Gizmos.DrawCube(fillCenter, fillSize);
        }
    }
    #endregion

    #region Public API
    /// <summary>
    /// Check if position is within container bounds
    /// </summary>
    public bool IsWithinBounds(Vector2 position)
    {
        float halfW = width / 2f;
        float halfH = height / 2f;
        
        return position.x >= center.x - halfW &&
               position.x <= center.x + halfW &&
               position.y >= center.y - halfH &&
               position.y <= center.y + halfH;
    }

    /// <summary>
    /// Clamp position to container bounds
    /// </summary>
    public Vector2 ClampPosition(Vector2 position)
    {
        float halfW = width / 2f;
        float halfH = height / 2f;
        
        position.x = Mathf.Clamp(position.x, center.x - halfW, center.x + halfW);
        position.y = Mathf.Clamp(position.y, center.y - halfH, center.y + halfH);
        
        return position;
    }

    /// <summary>
    /// Get random position within container
    /// </summary>
    public Vector2 GetRandomPosition()
    {
        float halfW = width / 2f;
        float halfH = height / 2f;
        
        float x = Random.Range(center.x - halfW, center.x + halfW);
        float y = Random.Range(center.y - halfH, center.y + halfH);
        
        return new Vector2(x, y);
    }
    #endregion
}
