using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Extension methods cho các Unity types
/// Giúp code gọn và dễ đọc hơn
/// </summary>
public static class Extensions
{
    #region Vector3 Extensions
    
    /// <summary>
    /// Set X component
    /// </summary>
    public static Vector3 SetX(this Vector3 vector, float x)
    {
        return new Vector3(x, vector.y, vector.z);
    }

    /// <summary>
    /// Set Y component
    /// </summary>
    public static Vector3 SetY(this Vector3 vector, float y)
    {
        return new Vector3(vector.x, y, vector.z);
    }

    /// <summary>
    /// Set Z component
    /// </summary>
    public static Vector3 SetZ(this Vector3 vector, float z)
    {
        return new Vector3(vector.x, vector.y, z);
    }

    /// <summary>
    /// Add to X component
    /// </summary>
    public static Vector3 AddX(this Vector3 vector, float x)
    {
        return new Vector3(vector.x + x, vector.y, vector.z);
    }

    /// <summary>
    /// Add to Y component
    /// </summary>
    public static Vector3 AddY(this Vector3 vector, float y)
    {
        return new Vector3(vector.x, vector.y + y, vector.z);
    }

    /// <summary>
    /// Add to Z component
    /// </summary>
    public static Vector3 AddZ(this Vector3 vector, float z)
    {
        return new Vector3(vector.x, vector.y, vector.z + z);
    }

    /// <summary>
    /// Flatten to XZ plane (Y = 0)
    /// </summary>
    public static Vector3 Flatten(this Vector3 vector)
    {
        return new Vector3(vector.x, 0f, vector.z);
    }

    /// <summary>
    /// Get random point in sphere around this position
    /// </summary>
    public static Vector3 RandomPointInSphere(this Vector3 center, float radius)
    {
        return center + Random.insideUnitSphere * radius;
    }

    /// <summary>
    /// Get random point on sphere surface around this position
    /// </summary>
    public static Vector3 RandomPointOnSphere(this Vector3 center, float radius)
    {
        return center + Random.onUnitSphere * radius;
    }

    /// <summary>
    /// Clamp vector components
    /// </summary>
    public static Vector3 Clamp(this Vector3 vector, float min, float max)
    {
        return new Vector3(
            Mathf.Clamp(vector.x, min, max),
            Mathf.Clamp(vector.y, min, max),
            Mathf.Clamp(vector.z, min, max)
        );
    }

    /// <summary>
    /// Clamp each component separately
    /// </summary>
    public static Vector3 Clamp(this Vector3 vector, Vector3 min, Vector3 max)
    {
        return new Vector3(
            Mathf.Clamp(vector.x, min.x, max.x),
            Mathf.Clamp(vector.y, min.y, max.y),
            Mathf.Clamp(vector.z, min.z, max.z)
        );
    }

    /// <summary>
    /// Check if vector is approximately equal to another
    /// </summary>
    public static bool Approximately(this Vector3 vector, Vector3 other, float tolerance = 0.01f)
    {
        return Vector3.Distance(vector, other) < tolerance;
    }

    /// <summary>
    /// Convert to Vector2 (X, Y)
    /// </summary>
    public static Vector2 ToVector2XY(this Vector3 vector)
    {
        return new Vector2(vector.x, vector.y);
    }

    /// <summary>
    /// Convert to Vector2 (X, Z)
    /// </summary>
    public static Vector2 ToVector2XZ(this Vector3 vector)
    {
        return new Vector2(vector.x, vector.z);
    }

    #endregion

    #region Vector2 Extensions

    /// <summary>
    /// Set X component
    /// </summary>
    public static Vector2 SetX(this Vector2 vector, float x)
    {
        return new Vector2(x, vector.y);
    }

    /// <summary>
    /// Set Y component
    /// </summary>
    public static Vector2 SetY(this Vector2 vector, float y)
    {
        return new Vector2(vector.x, y);
    }

    /// <summary>
    /// Convert to Vector3 (X, Y, 0)
    /// </summary>
    public static Vector3 ToVector3XY(this Vector2 vector, float z = 0f)
    {
        return new Vector3(vector.x, vector.y, z);
    }

    /// <summary>
    /// Convert to Vector3 (X, 0, Y)
    /// </summary>
    public static Vector3 ToVector3XZ(this Vector2 vector, float y = 0f)
    {
        return new Vector3(vector.x, y, vector.y);
    }

    /// <summary>
    /// Rotate vector2 by angle (degrees)
    /// </summary>
    public static Vector2 Rotate(this Vector2 vector, float degrees)
    {
        float radians = degrees * Mathf.Deg2Rad;
        float cos = Mathf.Cos(radians);
        float sin = Mathf.Sin(radians);
        return new Vector2(
            vector.x * cos - vector.y * sin,
            vector.x * sin + vector.y * cos
        );
    }

    #endregion

    #region Transform Extensions

    /// <summary>
    /// Set X position
    /// </summary>
    public static void SetX(this Transform transform, float x)
    {
        Vector3 pos = transform.position;
        pos.x = x;
        transform.position = pos;
    }

    /// <summary>
    /// Set Y position
    /// </summary>
    public static void SetY(this Transform transform, float y)
    {
        Vector3 pos = transform.position;
        pos.y = y;
        transform.position = pos;
    }

    /// <summary>
    /// Set Z position
    /// </summary>
    public static void SetZ(this Transform transform, float z)
    {
        Vector3 pos = transform.position;
        pos.z = z;
        transform.position = pos;
    }

    /// <summary>
    /// Set local X position
    /// </summary>
    public static void SetLocalX(this Transform transform, float x)
    {
        Vector3 pos = transform.localPosition;
        pos.x = x;
        transform.localPosition = pos;
    }

    /// <summary>
    /// Set local Y position
    /// </summary>
    public static void SetLocalY(this Transform transform, float y)
    {
        Vector3 pos = transform.localPosition;
        pos.y = y;
        transform.localPosition = pos;
    }

    /// <summary>
    /// Set local Z position
    /// </summary>
    public static void SetLocalZ(this Transform transform, float z)
    {
        Vector3 pos = transform.localPosition;
        pos.z = z;
        transform.localPosition = pos;
    }

    /// <summary>
    /// Reset transform (position, rotation, scale)
    /// </summary>
    public static void Reset(this Transform transform)
    {
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one;
    }

    /// <summary>
    /// Destroy all children
    /// </summary>
    public static void DestroyChildren(this Transform transform)
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Object.Destroy(transform.GetChild(i).gameObject);
        }
    }

    /// <summary>
    /// Destroy all children immediately (for Editor)
    /// </summary>
    public static void DestroyChildrenImmediate(this Transform transform)
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Object.DestroyImmediate(transform.GetChild(i).gameObject);
        }
    }

    /// <summary>
    /// Get all children transforms
    /// </summary>
    public static Transform[] GetChildren(this Transform transform)
    {
        Transform[] children = new Transform[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            children[i] = transform.GetChild(i);
        }
        return children;
    }

    /// <summary>
    /// Find child by name recursively
    /// </summary>
    public static Transform FindDeep(this Transform transform, string name)
    {
        Transform result = transform.Find(name);
        if (result != null) return result;

        foreach (Transform child in transform)
        {
            result = child.FindDeep(name);
            if (result != null) return result;
        }

        return null;
    }

    #endregion

    #region Color Extensions

    /// <summary>
    /// Set alpha channel
    /// </summary>
    public static Color WithAlpha(this Color color, float alpha)
    {
        return new Color(color.r, color.g, color.b, alpha);
    }

    /// <summary>
    /// Set red channel
    /// </summary>
    public static Color WithRed(this Color color, float red)
    {
        return new Color(red, color.g, color.b, color.a);
    }

    /// <summary>
    /// Set green channel
    /// </summary>
    public static Color WithGreen(this Color color, float green)
    {
        return new Color(color.r, green, color.b, color.a);
    }

    /// <summary>
    /// Set blue channel
    /// </summary>
    public static Color WithBlue(this Color color, float blue)
    {
        return new Color(color.r, color.g, blue, color.a);
    }

    /// <summary>
    /// Multiply alpha
    /// </summary>
    public static Color MultiplyAlpha(this Color color, float multiplier)
    {
        return new Color(color.r, color.g, color.b, color.a * multiplier);
    }

    /// <summary>
    /// Convert to hex string
    /// </summary>
    public static string ToHex(this Color color)
    {
        return ColorUtility.ToHtmlStringRGBA(color);
    }

    /// <summary>
    /// Get inverted color
    /// </summary>
    public static Color Inverted(this Color color)
    {
        return new Color(1f - color.r, 1f - color.g, 1f - color.b, color.a);
    }

    #endregion

    #region GameObject Extensions

    /// <summary>
    /// Get or add component
    /// </summary>
    public static T GetOrAddComponent<T>(this GameObject gameObject) where T : Component
    {
        T component = gameObject.GetComponent<T>();
        if (component == null)
        {
            component = gameObject.AddComponent<T>();
        }
        return component;
    }

    /// <summary>
    /// Check if has component
    /// </summary>
    public static bool HasComponent<T>(this GameObject gameObject) where T : Component
    {
        return gameObject.GetComponent<T>() != null;
    }

    /// <summary>
    /// Set layer recursively
    /// </summary>
    public static void SetLayerRecursively(this GameObject gameObject, int layer)
    {
        gameObject.layer = layer;
        foreach (Transform child in gameObject.transform)
        {
            child.gameObject.SetLayerRecursively(layer);
        }
    }

    #endregion

    #region Float Extensions

    /// <summary>
    /// Remap value from one range to another
    /// </summary>
    public static float Remap(this float value, float fromMin, float fromMax, float toMin, float toMax)
    {
        return (value - fromMin) / (fromMax - fromMin) * (toMax - toMin) + toMin;
    }

    /// <summary>
    /// Check if approximately equal
    /// </summary>
    public static bool Approximately(this float value, float other, float tolerance = 0.01f)
    {
        return Mathf.Abs(value - other) < tolerance;
    }

    /// <summary>
    /// Clamp between 0 and 1
    /// </summary>
    public static float Clamp01(this float value)
    {
        return Mathf.Clamp01(value);
    }

    #endregion

    #region Random Extensions

    /// <summary>
    /// Random float between min and max
    /// </summary>
    public static float RandomBetween(float min, float max)
    {
        return Random.Range(min, max);
    }

    /// <summary>
    /// Random int between min and max (inclusive)
    /// </summary>
    public static int RandomBetween(int min, int max)
    {
        return Random.Range(min, max + 1);
    }

    /// <summary>
    /// Random bool with probability
    /// </summary>
    public static bool RandomBool(float probability = 0.5f)
    {
        return Random.value < probability;
    }

    /// <summary>
    /// Random sign (-1 or 1)
    /// </summary>
    public static int RandomSign()
    {
        return Random.value < 0.5f ? -1 : 1;
    }

    /// <summary>
    /// Random element from array
    /// </summary>
    public static T RandomElement<T>(this T[] array)
    {
        if (array == null || array.Length == 0)
        {
            Debug.LogWarning("Cannot get random element from empty array!");
            return default(T);
        }
        return array[Random.Range(0, array.Length)];
    }

    /// <summary>
    /// Random element from list
    /// </summary>
    public static T RandomElement<T>(this List<T> list)
    {
        if (list == null || list.Count == 0)
        {
            Debug.LogWarning("Cannot get random element from empty list!");
            return default(T);
        }
        return list[Random.Range(0, list.Count)];
    }

    /// <summary>
    /// Shuffle array
    /// </summary>
    public static void Shuffle<T>(this T[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            int randomIndex = Random.Range(i, array.Length);
            T temp = array[i];
            array[i] = array[randomIndex];
            array[randomIndex] = temp;
        }
    }

    /// <summary>
    /// Shuffle list
    /// </summary>
    public static void Shuffle<T>(this List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int randomIndex = Random.Range(i, list.Count);
            T temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    #endregion

    #region Collection Extensions

    /// <summary>
    /// Check if collection is null or empty
    /// </summary>
    public static bool IsNullOrEmpty<T>(this T[] array)
    {
        return array == null || array.Length == 0;
    }

    /// <summary>
    /// Check if list is null or empty
    /// </summary>
    public static bool IsNullOrEmpty<T>(this List<T> list)
    {
        return list == null || list.Count == 0;
    }

    /// <summary>
    /// Get last element of array
    /// </summary>
    public static T Last<T>(this T[] array)
    {
        if (array.IsNullOrEmpty())
        {
            Debug.LogWarning("Cannot get last element from empty array!");
            return default(T);
        }
        return array[array.Length - 1];
    }

    /// <summary>
    /// Get last element of list
    /// </summary>
    public static T Last<T>(this List<T> list)
    {
        if (list.IsNullOrEmpty())
        {
            Debug.LogWarning("Cannot get last element from empty list!");
            return default(T);
        }
        return list[list.Count - 1];
    }

    #endregion

    #region String Extensions

    /// <summary>
    /// Check if string is null or empty
    /// </summary>
    public static bool IsNullOrEmpty(this string str)
    {
        return string.IsNullOrEmpty(str);
    }

    /// <summary>
    /// Check if string is null, empty, or whitespace
    /// </summary>
    public static bool IsNullOrWhiteSpace(this string str)
    {
        return string.IsNullOrWhiteSpace(str);
    }

    /// <summary>
    /// Truncate string to max length
    /// </summary>
    public static string Truncate(this string str, int maxLength, string suffix = "...")
    {
        if (str.IsNullOrEmpty() || str.Length <= maxLength)
            return str;
        
        return str.Substring(0, maxLength) + suffix;
    }

    #endregion

    #region Rigidbody Extensions

    /// <summary>
    /// Set velocity X component
    /// </summary>
    public static void SetVelocityX(this Rigidbody rb, float x)
    {
        Vector3 vel = rb.linearVelocity;
        vel.x = x;
        rb.linearVelocity = vel;
    }

    /// <summary>
    /// Set velocity Y component
    /// </summary>
    public static void SetVelocityY(this Rigidbody rb, float y)
    {
        Vector3 vel = rb.linearVelocity;
        vel.y = y;
        rb.linearVelocity = vel;
    }

    /// <summary>
    /// Set velocity Z component
    /// </summary>
    public static void SetVelocityZ(this Rigidbody rb, float z)
    {
        Vector3 vel = rb.linearVelocity;
        vel.z = z;
        rb.linearVelocity = vel;
    }

    /// <summary>
    /// Reset velocity and angular velocity
    /// </summary>
    public static void ResetVelocity(this Rigidbody rb)
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    #endregion

    #region Camera Extensions

    /// <summary>
    /// Check if point is visible in camera
    /// </summary>
    public static bool IsPointVisible(this Camera camera, Vector3 worldPoint)
    {
        Vector3 viewportPoint = camera.WorldToViewportPoint(worldPoint);
        return viewportPoint.x >= 0f && viewportPoint.x <= 1f &&
               viewportPoint.y >= 0f && viewportPoint.y <= 1f &&
               viewportPoint.z > 0f;
    }

    /// <summary>
    /// Get mouse position in world space
    /// </summary>
    public static Vector3 GetMouseWorldPosition(this Camera camera, float z = 0f)
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = z;
        return camera.ScreenToWorldPoint(mousePos);
    }

    #endregion

    #region Easing Functions (Bonus)

    /// <summary>
    /// Ease In Quad
    /// </summary>
    public static float EaseInQuad(float t)
    {
        return t * t;
    }

    /// <summary>
    /// Ease Out Quad
    /// </summary>
    public static float EaseOutQuad(float t)
    {
        return t * (2f - t);
    }

    /// <summary>
    /// Ease In Out Quad
    /// </summary>
    public static float EaseInOutQuad(float t)
    {
        return t < 0.5f ? 2f * t * t : -1f + (4f - 2f * t) * t;
    }

    /// <summary>
    /// Ease In Cubic
    /// </summary>
    public static float EaseInCubic(float t)
    {
        return t * t * t;
    }

    /// <summary>
    /// Ease Out Cubic
    /// </summary>
    public static float EaseOutCubic(float t)
    {
        return (--t) * t * t + 1f;
    }

    /// <summary>
    /// Ease In Out Cubic
    /// </summary>
    public static float EaseInOutCubic(float t)
    {
        return t < 0.5f ? 4f * t * t * t : (t - 1f) * (2f * t - 2f) * (2f * t - 2f) + 1f;
    }

    #endregion
}
