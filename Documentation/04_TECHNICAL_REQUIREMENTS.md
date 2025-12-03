# 🔧 TECHNICAL REQUIREMENTS - UNITY SETUP

> **AAA Production Documentation | Part 4 of 28**

---

## 🎯 OBJECTIVES

- ✅ Install Unity 2022.3 LTS correctly
- ✅ Configure essential packages
- ✅ Setup development environment
- ✅ Install required tools
- ✅ Verify system meets requirements

**⏱️ Reading Time:** 15 minutes

---

## 💻 SYSTEM REQUIREMENTS

### Minimum Specifications

```
OS:        Windows 10 (64-bit) / macOS 10.15+
CPU:       Intel Core i5 / AMD Ryzen 5
RAM:       8 GB
GPU:       Integrated graphics (Intel HD 4000+)
Storage:   20 GB free space (SSD recommended)
```

### Recommended Specifications

```
OS:        Windows 11 / macOS 13+
CPU:       Intel Core i7 / AMD Ryzen 7 / Apple M1+
RAM:       16 GB+
GPU:       Dedicated GPU (GTX 1060 / RX 580+)
Storage:   50 GB free space on SSD
```

---

## 🎮 UNITY INSTALLATION

### Step 1: Install Unity Hub

**Download:** https://unity.com/download

**Installation:**
1. Run installer
2. Accept license agreement
3. Install to default location
4. Launch Unity Hub

### Step 2: Install Unity 2022.3 LTS

**Why 2022.3 LTS?**
- ✅ Long-term support (3+ years)
- ✅ Stable, production-ready
- ✅ Latest 2D features
- ✅ Mobile optimization

**Installation Steps:**
```
Unity Hub → Installs → Install Editor
├─ Select: 2022.3.XX LTS (Latest patch)
├─ Add Modules:
│  ├─ ✅ Android Build Support
│  │  ├─ ✅ Android SDK & NDK Tools
│  │  └─ ✅ OpenJDK
│  ├─ ✅ iOS Build Support
│  ├─ ✅ Documentation (Offline)
│  └─ ✅ Language Pack (if needed)
└─ Install
```

**Disk Space:** ~8-12 GB

---

## 📦 REQUIRED PACKAGES

### Core Packages (Built-in)

```
TextMeshPro          3.0.6+    (UI text rendering)
2D Sprite            1.0.0     (Sprite system)
2D Physics           1.0.0     (Physics2D)
Input System         1.5.0+    (New input)
```

### Installation via Package Manager

**Window → Package Manager**

1. **TextMeshPro:**
   - Find: TextMeshPro
   - Click: Import TMP Essentials
   - Import all assets

2. **2D Packages:**
   - Usually pre-installed in 2D template
   - Verify presence

---

## 🛠️ DEVELOPMENT TOOLS

### Code Editor (Required)

**Visual Studio Code (Recommended)**
```
Download: https://code.visualstudio.com/
Extensions:
├─ C# (Microsoft)
├─ Unity Code Snippets
├─ Debugger for Unity
└─ C# XML Documentation Comments
```

**OR JetBrains Rider (Advanced)**
```
Download: https://www.jetbrains.com/rider/
Features:
├─ Best C# IntelliSense
├─ Superior refactoring
├─ Built-in Unity support
└─ (Paid, free for students)
```

### Version Control

**Git:**
```
Windows: https://git-scm.com/
macOS:   brew install git

Configure:
git config --global user.name "Your Name"
git config --global user.email "your@email.com"
```

**Git GUI (Optional):**
- SourceTree (Free)
- GitKraken (Free tier)
- GitHub Desktop (Simple)

### Asset Creation Tools

**Graphics (Optional):**
- Figma (Free, web-based) - UI mockups
- Photoshop (Paid) - Professional
- GIMP (Free) - Alternative
- Aseprite (Paid) - Pixel art

**Audio (Optional):**
- Audacity (Free) - Audio editing
- FL Studio (Paid) - Music creation
- LMMS (Free) - Alternative DAW

---

## ⚙️ UNITY PROJECT SETUP

### Create Project

**Unity Hub → Projects → New Project**

```
Template:     2D (Core)
Project Name: 2048-Ball-Game
Location:     C:/UnityProjects/2048-Ball-Game
Unity Version: 2022.3.XX LTS

✅ Click: Create Project
```

### Initial Configuration

**Edit → Project Settings**

**1. Player Settings:**
```
Company Name:     [Your Studio]
Product Name:     2048 Ball
Version:          0.1.0
Default Icon:     [Upload icon later]

Resolution:
├─ Default Screen: Fullscreen Window
├─ Supported Orientations: Portrait
└─ Aspect Ratio: Free Aspect
```

**2. Quality Settings:**
```
Default Quality Level: Medium

Medium Settings:
├─ Pixel Light Count:    1
├─ Texture Quality:      Full Res
├─ Anisotropic Textures: Per Texture
├─ Anti Aliasing:        2x MSAA
├─ Soft Particles:       ✓
├─ V Sync Count:         Every V Blank
└─ Shadow Resolution:    Medium
```

**3. Physics 2D:**
```
Gravity:          (0, -9.81)
Velocity Iterations: 8
Position Iterations: 3
Sleep Threshold:  0.005
Bounce Threshold: 2

Collision Matrix:
✅ Ball ↔ Ball
✅ Ball ↔ Wall  
✅ Ball ↔ Ground
❌ Ball ↔ UI
```

**4. Audio:**
```
Default Volume:   0.8
Doppler Factor:   1.0
Max Real Voices:  32
Max Virtual Voices: 512
```

---

## 📱 MOBILE SETUP

### Android Configuration

**Build Settings → Android**

```
Minimum API Level:     Android 7.0 (API 24)
Target API Level:      Android 13 (API 33)
Scripting Backend:     IL2CPP
Target Architectures:  ✅ ARM64

Keystore (for release):
└─ Create later in deployment phase
```

**Player Settings → Android:**
```
Configuration:
├─ Scripting Backend:     IL2CPP
├─ API Compatibility:     .NET Standard 2.1
├─ Target Architectures:  ARM64
└─ Managed Stripping:     Medium
```

### iOS Configuration

**Build Settings → iOS**

```
Target SDK:            iOS 13.0+
Architecture:          ARM64
Automatically Sign:    ✓ (Dev only)

For release:
├─ Provisioning Profile
└─ Signing Certificate
```

---

## ✅ VERIFICATION CHECKLIST

### Unity Installation
- [ ] Unity Hub installed & running
- [ ] Unity 2022.3 LTS installed
- [ ] Android Build Support added
- [ ] iOS Build Support added (Mac only)
- [ ] Documentation downloaded

### Project Setup
- [ ] Project created from 2D template
- [ ] Project opens without errors
- [ ] TextMeshPro imported
- [ ] Project settings configured

### Development Tools
- [ ] Code editor installed (VS Code/Rider)
- [ ] Git installed & configured
- [ ] Git GUI installed (optional)
- [ ] Can commit to Git repository

### System Check
- [ ] Unity runs smoothly
- [ ] No performance issues
- [ ] Can build for Android (test)
- [ ] Can build for iOS (Mac only, test)

---

## 🚨 TROUBLESHOOTING

### Unity Won't Start
```
Issue: Unity crashes on launch
Fix:
1. Update graphics drivers
2. Run as administrator
3. Disable antivirus temporarily
4. Reinstall Unity Hub
```

### Android Build Issues
```
Issue: Android SDK not found
Fix:
1. Unity Hub → Installs → Add Modules
2. Check: Android SDK & NDK Tools
3. Verify: Edit → Preferences → External Tools
4. Set Android SDK path if needed
```

### iOS Build Issues (Mac)
```
Issue: Xcode not found
Fix:
1. Install Xcode from App Store
2. Open Xcode, accept license
3. Install Command Line Tools:
   xcode-select --install
```

---

## 📚 RELATED DOCUMENTS

**Previous:** [03_DEVELOPMENT_WORKFLOW.md](03_DEVELOPMENT_WORKFLOW.md)  
**Next:** [05_CODE_ARCHITECTURE.md](05_CODE_ARCHITECTURE.md)

---

## 🎯 KEY TAKEAWAYS

1. **Unity 2022.3 LTS** - Stable, supported
2. **2D Template** - Best starting point
3. **Mobile modules** - Essential for deployment
4. **Configure early** - Settings done now save time later

---

**Status:** ✅ Technical Requirements Complete  
**Next:** [05_CODE_ARCHITECTURE.md](05_CODE_ARCHITECTURE.md)
