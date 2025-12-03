using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Quản lý tất cả visual effects: particles, screen shake, etc.
/// </summary>
public class VFXManager : MonoBehaviour
{
    #region Singleton
    public static VFXManager Instance { get; private set; }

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

    #region Prefabs
    [Header("VFX Prefabs")]
    [SerializeField] private GameObject mergeParticlesPrefab;
    [SerializeField] private GameObject spawnSparklesPrefab;
    [SerializeField] private GameObject impactDustPrefab;
    [SerializeField] private GameObject fireworksPrefab;
    [SerializeField] private GameObject shockwavePrefab;
    #endregion

    #region Object Pooling
    [Header("Pooling")]
    [SerializeField] private int poolSize = 10;
    
    private Dictionary<string, Queue<GameObject>> vfxPools = new Dictionary<string, Queue<GameObject>>();
    private Transform poolParent;
    #endregion

    #region Initialization
    private void Start()
    {
        // Create pool parent
        GameObject poolObj = new GameObject("VFX_Pool");
        poolParent = poolObj.transform;
        poolParent.SetParent(transform);
        
        // Initialize pools
        InitializePool("Merge", mergeParticlesPrefab);
        InitializePool("Spawn", spawnSparklesPrefab);
        InitializePool("Impact", impactDustPrefab);
        InitializePool("Shockwave", shockwavePrefab);
    }

    private void InitializePool(string key, GameObject prefab)
    {
        if (prefab == null) return;
        
        Queue<GameObject> queue = new Queue<GameObject>();
        
        for (int i = 0; i < poolSize / 4; i++)
        {
            GameObject obj = Instantiate(prefab, poolParent);
            obj.SetActive(false);
            queue.Enqueue(obj);
        }
        
        vfxPools[key] = queue;
    }
    #endregion

    #region VFX Methods
    /// <summary>
    /// Play merge effect
    /// </summary>
    public void PlayMergeEffect(Vector3 position, Color color, int value)
    {
        // Particles
        GameObject particles = GetFromPool("Merge", mergeParticlesPrefab);
        if (particles != null)
        {
            particles.transform.position = position;
            
            ParticleSystem ps = particles.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                var main = ps.main;
                main.startColor = color;
                
                // Scale emission based on value
                var emission = ps.emission;
                int burstCount = Mathf.Min(30 + (value / 10), 100);
                emission.SetBursts(new ParticleSystem.Burst[] {
                    new ParticleSystem.Burst(0f, burstCount)
                });
                
                ps.Play();
            }
            
            particles.SetActive(true);
            
            // Return to pool after done
            StartCoroutine(ReturnToPoolAfterDelay(particles, "Merge", 2f));
        }
        
        // Shockwave for high values
        if (value >= 64)
        {
            PlayShockwave(position, value / 64f);
        }
        
        // Fireworks for 2048
        if (value == 2048)
        {
            PlayFireworks(position);
        }
    }

    /// <summary>
    /// Play spawn sparkles
    /// </summary>
    public void PlaySpawnEffect(Vector3 position)
    {
        GameObject sparkles = GetFromPool("Spawn", spawnSparklesPrefab);
        if (sparkles != null)
        {
            sparkles.transform.position = position;
            
            ParticleSystem ps = sparkles.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                ps.Play();
            }
            
            sparkles.SetActive(true);
            
            StartCoroutine(ReturnToPoolAfterDelay(sparkles, "Spawn", 1f));
        }
    }

    /// <summary>
    /// Play impact dust
    /// </summary>
    public void PlayImpactDust(Vector3 position, Vector3 normal)
    {
        GameObject dust = GetFromPool("Impact", impactDustPrefab);
        if (dust != null)
        {
            dust.transform.position = position;
            dust.transform.rotation = Quaternion.LookRotation(normal);
            
            ParticleSystem ps = dust.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                ps.Play();
            }
            
            dust.SetActive(true);
            
            StartCoroutine(ReturnToPoolAfterDelay(dust, "Impact", 1f));
        }
    }

    /// <summary>
    /// Play shockwave effect
    /// </summary>
    public void PlayShockwave(Vector3 position, float intensity = 1f)
    {
        GameObject shockwave = GetFromPool("Shockwave", shockwavePrefab);
        if (shockwave != null)
        {
            shockwave.transform.position = position;
            shockwave.transform.localScale = Vector3.one;
            shockwave.SetActive(true);
            
            // Animate shockwave (you can use a separate script or animator)
            StartCoroutine(AnimateShockwave(shockwave, intensity));
        }
    }

    private System.Collections.IEnumerator AnimateShockwave(GameObject shockwave, float intensity)
    {
        float duration = 0.3f;
        float elapsed = 0f;
        
        Vector3 startScale = Vector3.one * 0.1f;
        Vector3 endScale = Vector3.one * (2f * intensity);
        
        MeshRenderer renderer = shockwave.GetComponent<MeshRenderer>();
        Material mat = renderer?.material;
        Color startColor = mat != null ? mat.color : Color.white;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            
            shockwave.transform.localScale = Vector3.Lerp(startScale, endScale, t);
            
            if (mat != null)
            {
                Color color = startColor;
                color.a = Mathf.Lerp(1f, 0f, t);
                mat.color = color;
            }
            
            yield return null;
        }
        
        ReturnToPool(shockwave, "Shockwave");
    }

    /// <summary>
    /// Play fireworks for milestone (2048)
    /// </summary>
    public void PlayFireworks(Vector3 position)
    {
        if (fireworksPrefab != null)
        {
            // Spawn multiple fireworks
            for (int i = 0; i < 5; i++)
            {
                Vector3 offset = new Vector3(
                    Random.Range(-3f, 3f),
                    Random.Range(2f, 5f),
                    0f
                );
                
                GameObject firework = Instantiate(fireworksPrefab, position + offset, Quaternion.identity);
                Destroy(firework, 3f);
            }
        }
    }
    #endregion

    #region Object Pooling
    private GameObject GetFromPool(string key, GameObject prefab)
    {
        if (!vfxPools.ContainsKey(key))
        {
            vfxPools[key] = new Queue<GameObject>();
        }
        
        Queue<GameObject> pool = vfxPools[key];
        
        if (pool.Count > 0)
        {
            GameObject obj = pool.Dequeue();
            return obj;
        }
        else
        {
            // Pool empty, create new
            if (prefab != null)
            {
                GameObject obj = Instantiate(prefab, poolParent);
                return obj;
            }
        }
        
        return null;
    }

    private void ReturnToPool(GameObject obj, string key)
    {
        if (obj == null) return;
        
        obj.SetActive(false);
        obj.transform.position = Vector3.zero;
        
        if (!vfxPools.ContainsKey(key))
        {
            vfxPools[key] = new Queue<GameObject>();
        }
        
        vfxPools[key].Enqueue(obj);
    }

    private System.Collections.IEnumerator ReturnToPoolAfterDelay(GameObject obj, string key, float delay)
    {
        yield return new WaitForSeconds(delay);
        ReturnToPool(obj, key);
    }
    #endregion

    #region Debug
    #if UNITY_EDITOR
    [ContextMenu("Test Merge Effect")]
    private void DebugTestMerge()
    {
        PlayMergeEffect(Vector3.zero, Color.red, 64);
    }

    [ContextMenu("Test Fireworks")]
    private void DebugTestFireworks()
    {
        PlayFireworks(Vector3.zero);
    }
    #endif
    #endregion
}
