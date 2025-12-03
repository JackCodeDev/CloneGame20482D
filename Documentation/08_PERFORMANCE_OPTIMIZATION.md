# ⚡ PERFORMANCE OPTIMIZATION - 60 FPS MOBILE TARGET

> **AAA Production Documentation | Part 8 of 28**

---

## 🎯 OBJECTIVES

- ✅ Achieve stable 60 FPS on mobile
- ✅ Minimize GC (Garbage Collection) spikes
- ✅ Optimize memory usage < 150 MB
- ✅ Reduce APK size < 50 MB
- ✅ Profile & debug performance issues

**⏱️ Reading Time:** 25 minutes

---

## 🎯 PERFORMANCE TARGETS

```
CRITICAL (Must-Have):
├─ FPS:              60 (stable, no drops below 55)
├─ Memory:           < 150 MB (runtime peak)
├─ Load Time:        < 2 seconds (cold start)
├─ APK Size:         < 50 MB (download)
└─ Battery:          < 5% per hour

NICE-TO-HAVE:
├─ GC Spikes:        < 10ms (unnoticeable)
├─ Texture Memory:   < 50 MB
├─ Audio Latency:    < 50ms
└─ Input Response:   < 16ms (1 frame)
```

---

## 🚀 OBJECT POOLING (CRITICAL!)

**Problem:** Instantiate/Destroy creates GC spikes

**Solution:** Reuse GameObjects

```csharp
public class BallSpawner : MonoBehaviour
{
    private Dictionary<int, Queue<GameObject>> ballPools = new Dictionary<int, Queue<GameObject>>();
    private const int POOL_SIZE = 50; // Pre-create 50 balls
    
    private void Start()
    {
        // Pre-populate pool
        for (int value = 2; value <= 2048; value *= 2)
        {
            ballPools[value] = new Queue<GameObject>();
            
            for (int i = 0; i < POOL_SIZE; i++)
            {
                GameObject ball = Instantiate(ballPrefab);
                ball.SetActive(false);
                ballPools[value].Enqueue(ball);
            }
        }
    }
    
    public GameObject SpawnBall(int value, Vector3 position)
    {
        GameObject ball = GetFromPool(value);
        ball.transform.position = position;
        ball.SetActive(true);
        
        Ball2D script = ball.GetComponent<Ball2D>();
        script.Initialize(value); // Resets state
        
        return ball;
    }
    
    public void ReturnToPool(GameObject ball, int value)
    {
        Ball2D script = ball.GetComponent<Ball2D>();
        script.ResetState(); // CRITICAL!
        
        ball.SetActive(false);
        ballPools[value].Enqueue(ball);
    }
    
    private GameObject GetFromPool(int value)
    {
        if (ballPools.ContainsKey(value) && ballPools[value].Count > 0)
        {
            return ballPools[value].Dequeue();
        }
        // Pool exhausted, create new
        return Instantiate(ballPrefab);
    }
}
```

**Benefits:**
- ✅ No GC spikes from Destroy()
- ✅ Faster (no Instantiate overhead)
- ✅ Predictable memory usage

---

## 💾 MEMORY OPTIMIZATION

### 1. Component Reference Caching

```csharp
❌ BAD (GetComponent every frame):
private void Update()
{
    if (GetComponent<Rigidbody2D>().linearVelocity.magnitude > threshold)
    {
        // Performance killer!
    }
}

✅ GOOD (Cache in Awake):
private Rigidbody2D rb;
private CircleCollider2D col;
private SpriteRenderer spriteRenderer;

private void Awake()
{
    rb = GetComponent<Rigidbody2D>();
    col = GetComponent<CircleCollider2D>();
    spriteRenderer = GetComponent<SpriteRenderer>();
}

private void Update()
{
    if (rb.linearVelocity.magnitude > threshold)
    {
        // Fast!
    }
}
```

### 2. Avoid Allocations in Update()

```csharp
❌ BAD:
private void Update()
{
    Collider2D[] colliders = Physics2D.OverlapCircleAll(position, radius);
    // Allocates array every frame!
}

✅ GOOD:
private Collider2D[] colliderBuffer = new Collider2D[10];

private void Update()
{
    int count = Physics2D.OverlapCircleNonAlloc(
        position, 
        radius, 
        colliderBuffer
    );
    // Reuses array!
}
```

### 3. String Concatenation

```csharp
❌ BAD:
string result = "";
for (int i = 0; i < 100; i++)
{
    result += i.ToString(); // Creates new string every loop!
}

✅ GOOD:
using System.Text;

StringBuilder sb = new StringBuilder();
for (int i = 0; i < 100; i++)
{
    sb.Append(i);
}
string result = sb.ToString();
```

### 4. Coroutine Best Practices

```csharp
❌ BAD:
private IEnumerator Loop()
{
    while (true)
    {
        yield return new WaitForSeconds(0.1f); // Allocates!
    }
}

✅ GOOD:
private WaitForSeconds wait = new WaitForSeconds(0.1f); // Cache

private IEnumerator Loop()
{
    while (true)
    {
        yield return wait; // Reuse!
    }
}
```

---

## 🎨 RENDERING OPTIMIZATION

### 1. Sprite Atlasing

```
Problem: Each sprite = 1 draw call
Solution: Combine sprites into atlas

Without Atlas:
├─ ball_0002.png → Draw call 1
├─ ball_0004.png → Draw call 2
├─ ball_0008.png → Draw call 3
└─ ... 11 draw calls total

With Atlas:
└─ ball_atlas.png → 1 draw call for all balls!
```

**Create Sprite Atlas:**
1. Window → 2D → Sprite Atlas
2. Create new Sprite Atlas asset
3. Add ball sprites to atlas
4. Build atlas
5. Unity automatically uses atlas at runtime

### 2. UI Batching

```csharp
✅ GOOD: Use same material for all UI elements
- All use TextMeshPro with default material
- All use same UI/Default shader
- Result: Batched into single draw call

❌ BAD: Different materials
- Text uses Material A
- Button uses Material B
- Result: Multiple draw calls
```

### 3. Camera Culling

```csharp
// Disable off-screen objects
private void Update()
{
    bool isVisible = IsVisibleToCamera();
    
    if (!isVisible && gameObject.activeSelf)
    {
        gameObject.SetActive(false); // Save GPU cycles
    }
    else if (isVisible && !gameObject.activeSelf)
    {
        gameObject.SetActive(true);
    }
}
```

---

## ⚙️ PHYSICS OPTIMIZATION

### 1. Collision Matrix

```
Edit → Project Settings → Physics 2D → Collision Matrix

✅ Enable only necessary collisions:
Ball ↔ Ball:     ✓
Ball ↔ Wall:     ✓
Ball ↔ Ground:   ✓
Ball ↔ UI:       ✗ (Disable!)
UI ↔ Wall:       ✗ (Disable!)
```

### 2. Sleep Threshold

```csharp
// Edit → Project Settings → Physics 2D
Sleep Threshold: 0.005 (default)
// Lower = balls sleep sooner = better performance

// Or per-Rigidbody:
rb.sleepMode = RigidbodySleepMode2D.StartAwake;
```

### 3. Fixed Timestep

```csharp
// Edit → Project Settings → Time
Fixed Timestep: 0.02 (50 Hz)
// Default is 0.02 (50 FPS physics)
// Don't change unless needed
```

### 4. Raycasts vs OverlapCircle

```csharp
❌ SLOW:
Collider2D[] all = Physics2D.OverlapCircleAll(position, radius);
// Allocates array

✅ FASTER:
int count = Physics2D.OverlapCircleNonAlloc(position, radius, buffer);
// Reuses buffer

✅ FASTEST (if checking single):
Collider2D hit = Physics2D.OverlapCircle(position, radius);
// No array allocation
```

---

## 📦 BUILD SIZE OPTIMIZATION

### 1. Texture Compression

```
Inspector → Sprite

Format:
├─ Android: ASTC 6x6 (good quality/size balance)
├─ iOS:     PVRTC 4 bits (or ASTC if iOS 12+)
└─ PC:      BC7 (best quality)

Max Size:
├─ Ball sprites:     1024x1024 (sufficient)
├─ UI elements:      512x512
├─ Backgrounds:      2048x2048 (if needed)
└─ Particles:        256x256

Mip Maps:            Disabled (2D sprites don't need)
Filter Mode:         Bilinear (good balance)
```

### 2. Audio Compression

```
Inspector → Audio Clip

Load Type:
├─ SFX (short):      Decompress On Load
├─ Music (long):     Streaming
└─ Ambient:          Compressed In Memory

Compression Format:
├─ Android:          Vorbis (Quality 70%)
├─ iOS:              MP3 (Quality 128 kbps)
└─ PC:               Vorbis (Quality 100%)

Sample Rate:
├─ SFX:              22050 Hz (sufficient)
├─ Music:            44100 Hz (CD quality)
└─ Voice:            22050 Hz
```

### 3. Code Stripping

```
Build Settings → Player Settings → Other Settings

Managed Stripping Level: Medium
// Removes unused code
// Reduces APK size by 20-40%

API Compatibility: .NET Standard 2.1
// Smaller than .NET 4.x

IL2CPP (Release builds):
// Better performance, smaller size
```

---

## 🔍 PROFILING WORKFLOW

### Unity Profiler

```
Window → Analysis → Profiler

Key Areas:
├─ CPU Usage
│  ├─ PlayerLoop (should be < 16ms for 60 FPS)
│  ├─ Rendering (< 4ms)
│  ├─ Scripts (< 4ms)
│  └─ Physics (< 4ms)
│
├─ GPU Usage
│  ├─ Draw Calls (< 50 on mobile)
│  ├─ SetPass Calls (< 30)
│  └─ Batches (< 50)
│
├─ Memory
│  ├─ Total Reserved (< 200 MB)
│  ├─ GC Allocated (watch for spikes)
│  └─ Texture Memory (< 50 MB)
│
└─ Audio
   └─ DSP Load (< 50%)
```

### Deep Profile Mode

```
Profiler → Deep Profile ✓

WARNING: Very slow, use for short sessions
Shows individual function calls
Identify performance bottlenecks
```

### Memory Profiler Package

```
Window → Package Manager
Search: Memory Profiler
Install

Window → Analysis → Memory Profiler
Take Snapshot
Analyze memory usage
Find leaks
```

---

## 📊 OPTIMIZATION CHECKLIST

### Pre-Build Checklist

**Memory:**
- [ ] Object pooling implemented
- [ ] Component references cached
- [ ] No allocations in Update()
- [ ] Coroutine yields cached
- [ ] StringBuilder for string concat

**Rendering:**
- [ ] Sprites in atlas
- [ ] UI batched (same material)
- [ ] Camera culling enabled
- [ ] Off-screen objects disabled
- [ ] Particle systems optimized

**Physics:**
- [ ] Collision matrix optimized
- [ ] Sleep threshold configured
- [ ] Unnecessary colliders removed
- [ ] NonAlloc physics queries

**Build Size:**
- [ ] Textures compressed (ASTC/PVRTC)
- [ ] Audio compressed (Vorbis/MP3)
- [ ] Code stripping enabled (Medium)
- [ ] Unused assets removed

**Testing:**
- [ ] Profiled on target device
- [ ] Stable 60 FPS confirmed
- [ ] No GC spikes > 10ms
- [ ] Memory < 150 MB
- [ ] APK size < 50 MB

---

## 🎯 PERFORMANCE BENCHMARKS

### Good Performance (Target)
```
FPS:                 60 (stable)
Frame Time:          16.6ms
CPU Time:            < 12ms
GPU Time:            < 4ms
Memory:              80-120 MB
GC Spikes:           < 5ms
Draw Calls:          10-30
Batches:             10-30
```

### Poor Performance (Fix Required)
```
FPS:                 < 50
Frame Time:          > 20ms
CPU Time:            > 16ms
GPU Time:            > 8ms
Memory:              > 150 MB
GC Spikes:           > 10ms
Draw Calls:          > 50
Batches:             > 50
```

---

## 📚 RELATED DOCUMENTS

**Previous:** [07_CODE_STANDARDS.md](07_CODE_STANDARDS.md)  
**Next:** [09_ASSET_PIPELINE.md](09_ASSET_PIPELINE.md)  
**Reference:** [19_PERFORMANCE_TESTING.md](19_PERFORMANCE_TESTING.md)

---

## 🎯 KEY TAKEAWAYS

1. **Object pooling** → Eliminate GC spikes
2. **Cache references** → Faster access
3. **Sprite atlasing** → Reduce draw calls
4. **Texture/audio compression** → Smaller build
5. **Profile early, profile often** → Catch issues

---

**Status:** ✅ Performance Optimization Complete  
**Next:** [09_ASSET_PIPELINE.md](09_ASSET_PIPELINE.md)
