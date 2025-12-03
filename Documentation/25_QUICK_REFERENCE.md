# ⚡ QUICK REFERENCE - CHEAT SHEET

> **AAA Production Documentation | Part 25 of 28**

---

## 🎯 COMMON VALUES

### Ball Values
```
2, 4, 8, 16, 32, 64, 128, 256, 512, 1024, 2048
```

### Ball Colors (Hex)
```
Ball 2:    #FF3366 (red-pink)
Ball 4:    #FFAA00 (orange)
Ball 8:    #CCFF00 (yellow-green)
Ball 16:   #00CCFF (cyan)
Ball 32:   #6666FF (blue)
Ball 64:   #FF00FF (magenta)
Ball 128:  #9966FF (purple)
Ball 256:  #FF6600 (dark orange)
Ball 512:  #FFD700 (gold)
Ball 1024: #C0C0C0 (silver)
Ball 2048: #FFFFFF (white)
```

### Physics Settings
```
Gravity:              (0, -9.81)
Ball Mass:            1.0
Linear Drag:          0.3
Angular Drag:         1.5
Collider Radius:      0.4
Velocity Threshold:   0.5
Merge Threshold:      2.0
```

### Performance Targets
```
FPS:           60 (stable)
Memory:        < 150 MB
Load Time:     < 2 seconds
APK Size:      < 50 MB
Crash Rate:    < 0.1%
```

---

## 📁 FOLDER STRUCTURE (Quick)

```
Assets/
├─ _Project/Scenes/
├─ Art/Sprites/Balls/
├─ Audio/SFX/Gameplay/
├─ Scripts/
│  ├─ Core/Managers/
│  ├─ Gameplay/Entities/
│  └─ UI/Screens/
└─ Resources/ScriptableObjects/
```

---

## 🔤 NAMING CONVENTIONS

```
Scripts:      PascalCase         GameManager.cs
Variables:    camelCase          ballValue
Constants:    UPPER_SNAKE        MAX_BALLS
Private:      _camelCase         _ballPool
Files:        snake_case         ball_0002.png
Prefabs:      Type_Name          Ball_Prefab.prefab
```

---

## ⌨️ KEYBOARD SHORTCUTS

```
UNITY EDITOR:
Ctrl+N         New scene
Ctrl+S         Save
Ctrl+D         Duplicate
Ctrl+Shift+S   Save as
F             Frame selected
Ctrl+P        Play/Stop
Ctrl+Shift+P  Pause

VISUAL STUDIO CODE:
Ctrl+Space    IntelliSense
Ctrl+.        Quick actions
F12           Go to definition
Ctrl+K+C      Comment
Ctrl+K+U      Uncomment
```

---

## 🐛 COMMON ISSUES

**Balls not merging?**
→ Check BallData assets exist
→ Verify Physics2D collision matrix
→ Check console for "No BallData found"

**Pool errors?**
→ Ensure ResetState() called on return
→ Check pool size sufficient
→ Verify Initialize() called on spawn

**Performance drops?**
→ Check FPS in Stats window
→ Profile with Unity Profiler
→ Reduce particle counts
→ Optimize sprite atlasing

---

## ✅ PRE-BUILD CHECKLIST

```
- [ ] No console errors
- [ ] 60 FPS stable
- [ ] All assets imported
- [ ] Audio working
- [ ] UI responsive
- [ ] Builds without errors
- [ ] Tested on device
```

---

**Status:** ✅ Quick Reference Complete  
**Use:** Keep this open while developing!
