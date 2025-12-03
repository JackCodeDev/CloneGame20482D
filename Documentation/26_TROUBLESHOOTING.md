# 🔧 TROUBLESHOOTING GUIDE

> **AAA Production Documentation | Part 26 of 28**

---

## 🎯 COMMON ISSUES & SOLUTIONS

### ❌ ISSUE: Balls Not Merging

**Symptoms:**
- Balls of same value touch but don't merge
- Works first few times, then stops
- Console shows "Values don't match" despite being same

**Solutions:**

**1. Missing BallData Assets**
```
Problem: No BallData for higher values
Check: Console for "No BallData found for value X"
Fix:
  ├─ Create BallData assets (Ball_0002 to Ball_2048)
  ├─ BallDatabase → Right-click → "Create Default BallData Assets"
  └─ Verify: BallDatabase.ballDataArray has 11 entries
```

**2. Object Pool State Not Reset**
```
Problem: Pooled balls have stale isMerging=true
Check: Console after merge for "Already merging!"
Fix:
  ├─ Ensure Ball2D.ResetState() exists
  ├─ BallSpawner.ReturnBallToPool() calls ResetState()
  └─ Verify: Console shows "State reset" when pooling
```

**3. Physics2D Collision Matrix**
```
Problem: Ball layer not set to collide
Check: Edit → Project Settings → Physics 2D
Fix:
  ├─ Ensure "Ball" layer exists
  ├─ Collision Matrix: Ball ✓ Ball
  └─ Ball prefab Layer = "Ball"
```

**4. Collider Disabled After Merge**
```
Problem: Collider stays disabled after pool return
Check: Ball Inspector → CircleCollider2D enabled?
Fix:
  ├─ BallSpawner.ReturnBallToPool()
  ├─ Add: col.enabled = true;
  └─ Or call: ball.EnablePhysics()
```

---

### ❌ ISSUE: Game Performance Slow

**Symptoms:**
- FPS drops below 60
- Stuttering during gameplay
- Long load times

**Solutions:**

**1. Too Many Active GameObjects**
```
Problem: Not using object pooling
Check: Hierarchy has 100+ balls
Fix:
  ├─ Implement object pooling
  ├─ Set pool size: 50-100
  └─ Return balls to pool after merge
```

**2. GC Spikes**
```
Problem: Memory allocations in Update()
Check: Profiler → CPU → GC.Collect spikes
Fix:
  ├─ Cache component references in Awake()
  ├─ Avoid string concatenation (use StringBuilder)
  ├─ No "new" in Update()
  └─ Use object pooling
```

**3. Unoptimized Sprites**
```
Problem: Large texture sizes
Check: Sprite import settings
Fix:
  ├─ Max Size: 2048 → 1024 or 512
  ├─ Compression: ASTC (Android), PVRTC (iOS)
  └─ Mip Maps: Disabled for 2D
```

---

### ❌ ISSUE: Build Fails

**Symptoms:**
- Android build errors
- iOS build errors
- Build succeeds but crashes on device

**Solutions:**

**1. Android SDK Not Found**
```
Error: "Android SDK not found"
Fix:
  ├─ Unity Hub → Installs → Add Modules
  ├─ Check: Android Build Support
  ├─ Check: Android SDK & NDK Tools
  └─ Restart Unity
```

**2. iOS Build Requires Mac**
```
Error: "iOS build requires macOS"
Fix:
  ├─ iOS builds ONLY on Mac
  ├─ Install Xcode from App Store
  ├─ Open Xcode, accept license
  └─ xcode-select --install (Terminal)
```

**3. Scripting Backend Error**
```
Error: IL2CPP build failed
Fix:
  ├─ Build Settings → Player Settings
  ├─ Scripting Backend: IL2CPP
  ├─ API Compatibility: .NET Standard 2.1
  └─ Clean build: Delete Library/ folder
```

---

### ❌ ISSUE: UI Not Responsive

**Symptoms:**
- Buttons don't work
- Text doesn't update
- UI elements misaligned

**Solutions:**

**1. EventSystem Missing**
```
Problem: No EventSystem in scene
Check: Hierarchy → EventSystem?
Fix:
  ├─ Hierarchy → Right-click → UI → Event System
  └─ Should be auto-created with first Canvas
```

**2. Button OnClick Not Assigned**
```
Problem: Click doesn't call method
Check: Button Inspector → OnClick() list
Fix:
  ├─ Drag GameObject with script to OnClick()
  ├─ Select method from dropdown
  └─ Test: Click should highlight in Inspector
```

**3. Canvas Scaler Wrong**
```
Problem: UI too big/small on device
Check: Canvas → CanvasScaler component
Fix:
  ├─ UI Scale Mode: Scale With Screen Size
  ├─ Reference Resolution: 1080x1920
  └─ Match: 0.5 (balanced)
```

---

### ❌ ISSUE: Audio Not Playing

**Symptoms:**
- No sound effects
- Music doesn't play
- Audio cuts out

**Solutions:**

**1. AudioListener Missing**
```
Problem: No AudioListener in scene
Check: Main Camera → AudioListener component?
Fix:
  ├─ Main Camera → Add Component → Audio Listener
  └─ Should be on camera by default
```

**2. Audio Clips Not Assigned**
```
Problem: AudioManager has null clips
Check: AudioManager Inspector → Audio Clips array
Fix:
  ├─ Drag SFX files into clips array
  ├─ Name them correctly (e.g., "Merge", "Drop")
  └─ AudioManager.PlaySFX("Merge") matches name
```

**3. Volume Set to 0**
```
Problem: Master volume muted
Check: Edit → Project Settings → Audio
Fix:
  ├─ Master Volume: 1.0
  ├─ AudioSource volume: 1.0
  └─ Check device volume!
```

---

## 🚨 EMERGENCY FIXES

### Project Won't Open
```
1. Delete Library/ folder
2. Delete Temp/ folder
3. Reopen in Unity Hub
4. Wait for reimport
```

### Scripts Won't Compile
```
1. Check Console for errors
2. Fix errors top-to-bottom
3. Assets → Reimport All (last resort)
```

### Scene Corrupted
```
1. Open backup scene
2. Or: Git checkout previous commit
3. Or: Recreate from prefabs
```

---

## 📞 GETTING HELP

**Resources:**
- Unity Manual: https://docs.unity3d.com/
- Unity Forums: https://forum.unity.com/
- Stack Overflow: stackoverflow.com/questions/tagged/unity3d
- Unity Discord: discord.gg/unity

**Before Asking:**
- [ ] Check Console for errors
- [ ] Try solutions in this doc
- [ ] Search Google for error message
- [ ] Provide Unity version, platform, error log

---

**Status:** ✅ Troubleshooting Guide Complete  
**Use:** Reference when stuck!
