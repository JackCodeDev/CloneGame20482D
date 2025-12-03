# 📖 GLOSSARY - TECHNICAL TERMS

> **AAA Production Documentation | Part 27 of 28**

---

## 🎮 GAME DEVELOPMENT TERMS

**AAA (Triple-A)**  
Highest quality tier in game development. Professional production standards, polish, and budget.

**Agile/Scrum**  
Iterative development methodology. Work in sprints, deliver playable builds frequently.

**Asset**  
Any game resource: sprites, audio, prefabs, scripts, etc.

**Build**  
Compiled game executable for specific platform (APK for Android, IPA for iOS).

**Collision Detection**  
System to detect when game objects touch/overlap.

**Coroutine**  
Unity function that can pause execution and resume later. Used for animations, timers.

**Game Loop**  
Core cycle: Input → Update → Render → Repeat.

**GameObject**  
Basic entity in Unity. Container for Components.

**Prefab**  
Reusable GameObject template. Changes to prefab affect all instances.

**Sprite**  
2D image/texture used for visual elements.

---

## 💻 UNITY TERMS

**Canvas**  
Container for UI elements. Renders UI to screen.

**Component**  
Modular piece of functionality attached to GameObject (Rigidbody2D, Script, etc.).

**Inspector**  
Unity panel showing GameObject properties and components.

**Hierarchy**  
Unity panel showing all GameObjects in scene.

**Project Window**  
Shows all assets in project folder structure.

**Scene**  
Game level/screen. Contains GameObjects.

**ScriptableObject**  
Data container asset. Stores configuration separate from GameObjects.

**Serialization**  
Converting data to format that can be saved/loaded.

---

## 🔧 PROGRAMMING TERMS

**Singleton Pattern**  
Design pattern ensuring only one instance of class exists. Used for managers.

**Object Pooling**  
Reusing GameObjects instead of destroying/creating. Improves performance.

**SOLID Principles**  
5 principles for clean code:
- Single Responsibility
- Open/Closed
- Liskov Substitution
- Interface Segregation  
- Dependency Inversion

**Callback**  
Function passed as parameter to be called later.

**Event**  
Signal sent when something happens. Other code can subscribe/listen.

**Null Reference**  
Error when trying to use object that doesn't exist.

---

## 📱 MOBILE TERMS

**APK (Android Package)**  
Android app installation file.

**IPA (iOS App Store Package)**  
iOS app installation file.

**API Level**  
Android version number (API 24 = Android 7.0).

**IL2CPP**  
Unity scripting backend that converts C# to C++ for better performance.

**ARM64**  
64-bit processor architecture used in modern mobile devices.

---

## 🎨 VISUAL TERMS

**Sprite Atlas**  
Single texture combining multiple sprites. Reduces draw calls.

**Pixel Per Unit (PPU)**  
How many pixels in sprite = 1 Unity unit.

**Draw Call**  
GPU instruction to render something. Fewer = better performance.

**Z-Order/Sorting Order**  
Which sprites render in front of others.

**Alpha**  
Transparency value (0 = invisible, 1 = opaque).

---

## 🔊 AUDIO TERMS

**SFX (Sound Effects)**  
Short audio clips for game actions.

**BGM (Background Music)**  
Looping music track.

**AudioSource**  
Component that plays audio.

**AudioClip**  
Audio file asset.

**Compression**  
Reducing audio file size. Vorbis for mobile.

---

## 🧪 TESTING TERMS

**QA (Quality Assurance)**  
Testing to find bugs and ensure quality.

**Regression Testing**  
Re-testing old features after changes to ensure nothing broke.

**Edge Case**  
Unusual scenario that might break game (e.g., 100 balls at once).

**Smoke Test**  
Quick test to verify basic functionality works.

---

## 📊 PERFORMANCE TERMS

**FPS (Frames Per Second)**  
How many times screen updates per second. 60 FPS = smooth.

**GC (Garbage Collection)**  
Automatic memory cleanup. Can cause stutters if too frequent.

**Profiler**  
Tool to measure performance (CPU, GPU, memory usage).

**Memory Leak**  
When game uses more memory over time and doesn't release it.

**Optimization**  
Making game run faster/smoother.

---

## 🚀 DEPLOYMENT TERMS

**Build Pipeline**  
Automated process to create builds.

**Keystore**  
Security file for signing Android apps.

**Provisioning Profile**  
iOS file linking app to developer account.

**Bundle Identifier**  
Unique app ID (e.g., com.yourstudio.ball2048).

**Code Signing**  
Security process required for iOS builds.

---

**Status:** ✅ Glossary Complete  
**Use:** Look up unfamiliar terms!
