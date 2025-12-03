using UnityEngine;

/// <summary>
/// Debug tool to inspect all balls in the scene
/// </summary>
public class BallDebugger : MonoBehaviour
{
    [ContextMenu("Debug All Balls")]
    public void DebugAllBalls()
    {
        Debug.Log("========== BALL DEBUGGER ==========");
        
        Ball2D[] allBalls = FindObjectsOfType<Ball2D>();
        Debug.Log($"Total Ball2D objects in scene: {allBalls.Length}");
        
        int activeBalls = 0;
        int settledBalls = 0;
        int mergingBalls = 0;
        int colliderDisabledBalls = 0;
        int physicsDisabledBalls = 0;
        
        foreach (Ball2D ball in allBalls)
        {
            if (!ball.gameObject.activeInHierarchy)
                continue;
            
            activeBalls++;
            
            bool isSettled = ball.IsSettled;
            bool isMerging = ball.IsMerging;
            
            if (isSettled) settledBalls++;
            if (isMerging) mergingBalls++;
            
            // Check components
            Rigidbody2D rb = ball.GetComponent<Rigidbody2D>();
            CircleCollider2D col = ball.GetComponent<CircleCollider2D>();
            
            bool physicsEnabled = rb != null && rb.simulated;
            bool colliderEnabled = col != null && col.enabled;
            
            if (!physicsEnabled) physicsDisabledBalls++;
            if (!colliderEnabled) colliderDisabledBalls++;
            
            // Log each ball
            string status = $"Ball {ball.gameObject.name} (Value={ball.Value}):";
            status += $"\n  - Position: {ball.transform.position}";
            status += $"\n  - Active: {ball.gameObject.activeSelf}";
            status += $"\n  - Settled: {isSettled}";
            status += $"\n  - Merging: {isMerging}";
            status += $"\n  - Velocity: {ball.VelocityMagnitude:F2}";
            status += $"\n  - Physics: {(physicsEnabled ? "ENABLED" : "DISABLED")}";
            status += $"\n  - Collider: {(colliderEnabled ? "ENABLED" : "DISABLED")}";
            
            if (isMerging)
            {
                Debug.LogWarning($"⚠️ {status} ← STUCK MERGING!");
            }
            else if (!colliderEnabled)
            {
                Debug.LogWarning($"⚠️ {status} ← COLLIDER DISABLED!");
            }
            else if (!physicsEnabled)
            {
                Debug.LogWarning($"⚠️ {status} ← PHYSICS DISABLED!");
            }
            else
            {
                Debug.Log(status);
            }
        }
        
        Debug.Log("\n========== SUMMARY ==========");
        Debug.Log($"Total balls: {allBalls.Length}");
        Debug.Log($"Active balls: {activeBalls}");
        Debug.Log($"Settled balls: {settledBalls}");
        Debug.Log($"Merging balls: {mergingBalls} {(mergingBalls > 0 ? "← PROBLEM!" : "")}");
        Debug.Log($"Physics disabled: {physicsDisabledBalls} {(physicsDisabledBalls > 0 ? "← PROBLEM!" : "")}");
        Debug.Log($"Collider disabled: {colliderDisabledBalls} {(colliderDisabledBalls > 0 ? "← PROBLEM!" : "")}");
        Debug.Log("==============================\n");
    }
    
    [ContextMenu("Fix Stuck Balls")]
    public void FixStuckBalls()
    {
        Debug.Log("========== FIXING STUCK BALLS ==========");
        
        Ball2D[] allBalls = FindObjectsOfType<Ball2D>();
        int fixedCount = 0;
        
        foreach (Ball2D ball in allBalls)
        {
            if (!ball.gameObject.activeInHierarchy)
                continue;
            
            bool needsFix = false;
            
            // Check if stuck
            if (ball.IsMerging)
            {
                Debug.LogWarning($"Fixing stuck merging ball: {ball.gameObject.name}");
                // Force reset via re-initialization
                ball.Initialize(ball.Value);
                needsFix = true;
            }
            
            // Check collider
            CircleCollider2D col = ball.GetComponent<CircleCollider2D>();
            if (col != null && !col.enabled)
            {
                Debug.LogWarning($"Re-enabling collider for: {ball.gameObject.name}");
                col.enabled = true;
                needsFix = true;
            }
            
            // Check physics
            Rigidbody2D rb = ball.GetComponent<Rigidbody2D>();
            if (rb != null && !rb.simulated)
            {
                Debug.LogWarning($"Re-enabling physics for: {ball.gameObject.name}");
                ball.EnablePhysics();
                needsFix = true;
            }
            
            if (needsFix)
                fixedCount++;
        }
        
        Debug.Log($"Fixed {fixedCount} stuck balls!");
        Debug.Log("==============================\n");
    }
}
