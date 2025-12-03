# 🏗️ PRODUCTION STRUCTURE - AAA PROJECT ORGANIZATION

> **AAA Production Documentation | Part 2 of 28**

---

## 🎯 DOCUMENT OBJECTIVES

After reading this document, you will:
- ✅ Understand AAA project folder structure
- ✅ Know professional naming conventions
- ✅ Setup version control (Git) properly
- ✅ Organize assets for scalability
- ✅ Follow industry-standard file management

**⏱️ Reading Time:** 20 minutes  
**Prerequisites:** [01_PROJECT_OVERVIEW.md](01_PROJECT_OVERVIEW.md)

---

## 📁 MASTER PROJECT STRUCTURE

### Complete Folder Hierarchy

```
2048-Ball-Project/
│
├─ Assets/                          # Unity assets (all game content)
│  ├─ _Project/                     # Project-specific content (priority load)
│  │  ├─ Scenes/                    # All game scenes
│  │  ├─ Prefabs/                   # Reusable GameObjects
│  │  ├─ ScriptableObjects/         # Data assets
│  │  └─ Settings/                  # Project settings & configs
│  │
│  ├─ Art/                          # Visual assets
│  │  ├─ Sprites/                   # 2D images
│  │  │  ├─ Balls/                  # Ball sprites (ball_0002.png, etc.)
│  │  │  ├─ UI/                     # UI elements
│  │  │  ├─ VFX/                    # Effect sprites
│  │  │  └─ Backgrounds/            # Background art
│  │  │
│  │  ├─ Materials/                 # Unity materials
│  │  ├─ Fonts/                     # TrueType fonts
│  │  └─ Animations/                # Animation clips
│  │
│  ├─ Audio/                        # Sound assets
│  │  ├─ Music/                     # Background music (BGM)
│  │  ├─ SFX/                       # Sound effects
│  │  │  ├─ Gameplay/               # Game actions (merge, drop)
│  │  │  └─ UI/                     # UI sounds (click, whoosh)
│  │  └─ Mixers/                    # Audio mixer assets
│  │
│  ├─ Scripts/                      # C# code (organized by layer)
│  │  ├─ Core/                      # Core game systems
│  │  │  ├─ Managers/               # Singleton managers
│  │  │  ├─ Utilities/              # Helper classes
│  │  │  └─ Extensions/             # C# extension methods
│  │  │
│  │  ├─ Gameplay/                  # Game logic
│  │  │  ├─ Entities/               # Game objects (Ball, Container)
│  │  │  ├─ Systems/                # Gameplay systems (Spawning, Merging)
│  │  │  └─ Controllers/            # Input, camera controllers
│  │  │
│  │  ├─ UI/                        # User interface
│  │  │  ├─ Screens/                # Menu screens
│  │  │  ├─ HUD/                    # In-game UI
│  │  │  └─ Components/             # Reusable UI elements
│  │  │
│  │  ├─ Data/                      # ScriptableObject scripts
│  │  │  ├─ BallData.cs
│  │  │  ├─ LevelData.cs
│  │  │  └─ GameConfig.cs
│  │  │
│  │  └─ Editor/                    # Editor-only scripts
│  │     ├─ Tools/                  # Custom tools
│  │     ├─ Inspectors/             # Custom inspectors
│  │     └─ Automation/             # Build automation
│  │
│  ├─ Plugins/                      # Third-party plugins
│  │  ├─ iOS/                       # iOS native plugins
│  │  └─ Android/                   # Android native plugins
│  │
│  └─ Resources/                    # Runtime-loaded assets
│     ├─ ScriptableObjects/
│     └─ Localization/
│
├─ ProjectSettings/                 # Unity project settings
├─ Packages/                        # Package Manager dependencies
│
├─ Documentation/                   # Project documentation (this!)
│  ├─ 00_INDEX.md
│  ├─ 01_PROJECT_OVERVIEW.md
│  ├─ ... (all 28 docs)
│  └─ Assets/                       # Doc images, diagrams
│
├─ Builds/                          # Build output (gitignored)
│  ├─ Android/
│  ├─ iOS/
│  └─ Development/
│
├─ .git/                            # Git version control
├─ .gitignore                       # Git ignore rules
├─ .gitattributes                   # Git LFS configuration
├─ README.md                        # Project readme
└─ LICENSE                          # License file
```

---

## 📝 NAMING CONVENTIONS

### File Naming (Critical for Organization!)

#### General Rules

```
✅ DO:
- Use PascalCase for C# scripts:        BallSpawner.cs, GameManager.cs
- Use lowercase_snake for assets:       ball_0002.png, merge_sfx.wav
- Use descriptive names:                UIMainMenuScreen.cs (not Menu.cs)
- Include type suffixes:                 ball_sprite.png, click_sfx.wav

❌ DON'T:
- Use spaces:                            "Ball Spawner.cs" ❌
- Use special characters:                "Ball@Spawner.cs" ❌
- Use vague names:                       "Script1.cs" ❌
- Mix conventions:                       "BallSpawner.PNG" ❌
```

#### Script Naming

**Pattern:** `[Feature][Type].cs`

```csharp
// Managers (Singleton systems)
GameManager.cs
AudioManager.cs
UIManager.cs
VFXManager.cs

// Entities (Game objects)
Ball2D.cs
BallContainer.cs
DeathLine.cs

// Controllers
BallSpawner.cs
InputController.cs
CameraController.cs

// UI
UIMainMenu.cs
UIGameplayHUD.cs
UIGameOver.cs
UIButton.cs (base component)

// Data (ScriptableObjects)
BallData.cs
LevelData.cs
GameConfig.cs

// Utilities
ObjectPool.cs
Extensions.cs
Constants.cs

// Editor
BallDataCreator.cs (Editor tool)
BallInspector.cs (Custom inspector)
```

#### Asset Naming

**Sprites:**
```
Pattern: [object]_[variant]_[size].png

Examples:
ball_0002.png         # Ball value 2
ball_0004.png         # Ball value 4
ball_2048.png         # Ball value 2048
ui_button_play.png    # UI play button
ui_icon_settings.png  # Settings icon
vfx_particle_01.png   # VFX sprite sheet
bg_gradient_01.png    # Background gradient
```

**Audio:**
```
Pattern: [type]_[action]_[variant].wav/.mp3

Examples:
sfx_ball_drop.wav     # Ball drop sound
sfx_merge_pop.wav     # Merge sound
sfx_ui_click.wav      # UI click
sfx_combo_x3.wav      # Combo multiplier
bgm_gameplay_01.mp3   # Background music
```

**Prefabs:**
```
Pattern: [Type]_[Name].prefab

Examples:
Ball_Prefab.prefab
UI_MainMenu.prefab
VFX_MergeEffect.prefab
```

**ScriptableObjects:**
```
Pattern: [Type]_[Value].asset

Examples:
Ball_0002.asset       # BallData for value 2
Ball_0004.asset
Level_01.asset
Config_Game.asset
```

---

## 🎨 ASSET ORGANIZATION BEST PRACTICES

### Folder Structure Principles

**1. Separation by Type (Primary)**
```
Assets/
├─ Art/          # All visual assets
├─ Audio/        # All sound assets
└─ Scripts/      # All code
```

**2. Separation by Feature (Secondary)**
```
Scripts/
├─ Gameplay/     # Game logic
├─ UI/           # Interface
└─ Core/         # Systems
```

**3. Never Mix Types in Same Folder**
```
❌ BAD:
Gameplay/
├─ Ball.cs
├─ ball_sprite.png    # Mixed types!
└─ merge_sfx.wav

✅ GOOD:
Scripts/Gameplay/Ball.cs
Art/Sprites/Balls/ball_sprite.png
Audio/SFX/Gameplay/merge_sfx.wav
```

### Scene Organization

```
_Project/Scenes/
├─ MainMenu.unity           # First scene (build index 0)
├─ Gameplay.unity           # Core gameplay (build index 1)
├─ Loading.unity            # Loading screen (optional)
└─ _Testing/                # Test scenes (not in build)
   ├─ TestPhysics.unity
   ├─ TestUI.unity
   └─ TestAudio.unity
```

**Scene Naming:**
- PascalCase
- Descriptive, one-word names when possible
- Prefix test scenes with underscore: `_TestPhysics`

### Prefab Organization

```
_Project/Prefabs/
├─ Gameplay/
│  ├─ Ball_Prefab.prefab
│  ├─ Container_Prefab.prefab
│  └─ DeathLine_Prefab.prefab
│
├─ UI/
│  ├─ Canvas_MainMenu.prefab
│  ├─ Canvas_Gameplay.prefab
│  ├─ Panel_GameOver.prefab
│  └─ Button_Standard.prefab
│
├─ VFX/
│  ├─ ParticleSystem_Merge.prefab
│  ├─ ParticleSystem_Explosion.prefab
│  └─ CameraShake.prefab
│
└─ Managers/
   ├─ GameManager.prefab
   ├─ AudioManager.prefab
   └─ UIManager.prefab
```

---

## 🔧 VERSION CONTROL (GIT)

### Git Repository Setup

**Step 1: Initialize Git**
```bash
cd "2048-Ball-Project"
git init
git config user.name "Your Name"
git config user.email "your.email@example.com"
```

**Step 2: Create .gitignore**

```gitignore
# Unity Generated
[Ll]ibrary/
[Tt]emp/
[Oo]bj/
[Bb]uild/
[Bb]uilds/
[Ll]ogs/
[Uu]ser[Ss]ettings/

# Build Results
*.apk
*.aab
*.ipa
*.app

# Visual Studio / Rider
.vs/
.vscode/
.idea/
*.csproj
*.sln
*.suo
*.user

# OS Generated
.DS_Store
.DS_Store?
Thumbs.db
*.swp

# Unity Specific
*.pidb
*.unityproj
*.booproj
ExportedObj/
*.svd
*.mdb
*.opendb
*.VC.db

# Autogenerated VS/MD/Consulo solution and project files
*.tmp
*.log
*.vspscc
*.vssscc
.builds
*.dotCover

# Unity3D generated meta files
*.pidb.meta
*.pdb.meta
*.mdb.meta

# Asset Store
AssetStoreTools/

# Builds folder (optional)
/Builds/

# Crash logs
sysinfo.txt
```

**Step 3: Git LFS for Large Files**

```bash
# Install Git LFS
git lfs install

# Track large file types
git lfs track "*.psd"
git lfs track "*.ai"
git lfs track "*.wav"
git lfs track "*.mp3"
git lfs track "*.fbx"
git lfs track "*.png"
git lfs track "*.jpg"

# Commit .gitattributes
git add .gitattributes
git commit -m "Configure Git LFS"
```

**.gitattributes:**
```
*.psd filter=lfs diff=lfs merge=lfs -text
*.ai filter=lfs diff=lfs merge=lfs -text
*.wav filter=lfs diff=lfs merge=lfs -text
*.mp3 filter=lfs diff=lfs merge=lfs -text
*.png filter=lfs diff=lfs merge=lfs -text
*.jpg filter=lfs diff=lfs merge=lfs -text
```

### Commit Conventions

**Format:** `[type]: description`

**Types:**
```
feat:     New feature
fix:      Bug fix
docs:     Documentation
style:    Code style (formatting, no logic change)
refactor: Code refactoring
perf:     Performance improvement
test:     Add/update tests
chore:    Build process, dependencies
```

**Examples:**
```bash
git commit -m "feat: Add ball merge detection system"
git commit -m "fix: Prevent double merge on collision"
git commit -m "perf: Implement object pooling for balls"
git commit -m "docs: Update README with setup instructions"
git commit -m "style: Format BallSpawner.cs to match standards"
```

### Branch Strategy

**Main Branches:**
```
main          # Production-ready code (what's on stores)
develop       # Integration branch (active development)
```

**Feature Branches:**
```
feature/ball-physics      # New feature
feature/ui-gameplay-hud
bugfix/merge-race-condition
hotfix/crash-on-start
```

**Workflow:**
```bash
# Start new feature
git checkout develop
git checkout -b feature/ball-physics

# Work on feature
git add .
git commit -m "feat: Implement ball collision detection"

# Finish feature
git checkout develop
git merge feature/ball-physics
git branch -d feature/ball-physics

# Release
git checkout main
git merge develop
git tag v1.0.0
```

---

## 📊 PROJECT SETTINGS

### Unity Project Settings

**Player Settings:**
```
Company Name:        [Your Studio Name]
Product Name:        2048 Ball
Default Icon:        icon_1024x1024.png
Version:             1.0.0
Bundle Identifier:   com.yourstudio.ball2048

iOS:
  Target SDK:        iOS 13.0+
  Architecture:      ARM64
  
Android:
  Min SDK:           API 24 (Android 7.0)
  Target SDK:        API 33 (Android 13)
  Scripting Backend: IL2CPP
  Architecture:      ARM64
```

**Quality Settings:**
```
Levels:
  - Ultra (PC testing)
  - High (flagship mobile)
  - Medium (mid-range mobile)  ← Default
  - Low (budget devices)

VSync Count:         Every V Blank (mobile)
Anti-Aliasing:       2x MSAA (medium/high only)
Texture Quality:     Full Res
```

**Physics 2D Settings:**
```
Gravity:             (0, -9.81)
Default Material:    PhysicsMaterial2D_Default
Queries Hit Triggers: No
Bounce Threshold:    2
Sleep Threshold:     0.005
Velocity Iterations: 8
Position Iterations: 3

Collision Matrix:
✅ Ball   ←→ Ball
✅ Ball   ←→ Wall
✅ Ball   ←→ Ground
❌ Ball   ←→ UI
❌ UI     ←→ Wall
```

---

## 🎯 FOLDER SETUP CHECKLIST

**Create these folders in order:**

### Step 1: Core Structure
```
- [ ] Assets/_Project/
- [ ] Assets/_Project/Scenes/
- [ ] Assets/_Project/Prefabs/
- [ ] Assets/_Project/ScriptableObjects/
- [ ] Assets/_Project/Settings/
```

### Step 2: Art Assets
```
- [ ] Assets/Art/
- [ ] Assets/Art/Sprites/
- [ ] Assets/Art/Sprites/Balls/
- [ ] Assets/Art/Sprites/UI/
- [ ] Assets/Art/Sprites/VFX/
- [ ] Assets/Art/Materials/
- [ ] Assets/Art/Fonts/
```

### Step 3: Audio Assets
```
- [ ] Assets/Audio/
- [ ] Assets/Audio/Music/
- [ ] Assets/Audio/SFX/
- [ ] Assets/Audio/SFX/Gameplay/
- [ ] Assets/Audio/SFX/UI/
- [ ] Assets/Audio/Mixers/
```

### Step 4: Scripts
```
- [ ] Assets/Scripts/
- [ ] Assets/Scripts/Core/
- [ ] Assets/Scripts/Core/Managers/
- [ ] Assets/Scripts/Core/Utilities/
- [ ] Assets/Scripts/Gameplay/
- [ ] Assets/Scripts/Gameplay/Entities/
- [ ] Assets/Scripts/Gameplay/Systems/
- [ ] Assets/Scripts/UI/
- [ ] Assets/Scripts/Data/
- [ ] Assets/Scripts/Editor/
```

### Step 5: Version Control
```
- [ ] Initialize Git repository
- [ ] Create .gitignore
- [ ] Setup Git LFS
- [ ] Initial commit
```

---

## 💡 PRO TIPS

### DO's ✅

1. **Keep scenes small** - One scene = one purpose
2. **Use prefabs** - Never duplicate objects, prefab them
3. **Organize early** - Structure now saves hours later
4. **Commit often** - Small, frequent commits > huge merges
5. **Document changes** - Write good commit messages
6. **Test structure** - Can you find any file in < 10 seconds?

### DON'Ts ❌

1. **Don't mix types** - Code ≠ Art ≠ Audio in same folder
2. **Don't use spaces** - "My Script.cs" breaks on some systems
3. **Don't nest deep** - Max 3-4 folder levels
4. **Don't duplicate** - Use prefabs, not copies
5. **Don't ignore gitignore** - Bloated repos are painful
6. **Don't skip README** - Future you will thank current you

---

## 📚 RELATED DOCUMENTS

**Previous:**
← [01_PROJECT_OVERVIEW.md](01_PROJECT_OVERVIEW.md) - Game concept

**Next:**
→ [03_DEVELOPMENT_WORKFLOW.md](03_DEVELOPMENT_WORKFLOW.md) - Sprint planning

**Reference:**
→ [25_QUICK_REFERENCE.md](25_QUICK_REFERENCE.md) - Naming quick ref
→ [07_CODE_STANDARDS.md](07_CODE_STANDARDS.md) - Code conventions

---

## ✅ COMPLETION CHECKLIST

Before moving to next document:

- [ ] Created all required folders
- [ ] Understand naming conventions
- [ ] Initialized Git repository
- [ ] Created .gitignore & .gitattributes
- [ ] Made initial commit
- [ ] Can navigate project structure quickly

---

## 🎯 KEY TAKEAWAYS

1. **Structure = Scalability** - Good organization supports growth
2. **Consistency > Perfection** - Pick a system, stick to it
3. **Git is Essential** - Version control saves projects
4. **Name Descriptively** - "BallSpawner" > "Script1"
5. **Separate by Type First** - Art/Audio/Scripts top-level

---

**Status:** ✅ Production Structure Complete  
**Next:** [03_DEVELOPMENT_WORKFLOW.md](03_DEVELOPMENT_WORKFLOW.md)

---

**Your project now has AAA-grade structure! 🏗️**
