# 🎨 ASSET PIPELINE - PROFESSIONAL WORKFLOW

> **AAA Production Documentation | Part 9 of 28**

---

## 🎯 OBJECTIVES

- ✅ Establish professional asset workflow
- ✅ Optimize assets for mobile
- ✅ Organize asset library
- ✅ Implement import pipeline
- ✅ Maintain asset quality standards

**⏱️ Reading Time:** 30 minutes

---

## 🔄 ASSET WORKFLOW OVERVIEW

```
ASSET PIPELINE:

1. CREATION
   ├─ Design in external tool (Figma, Photoshop)
   ├─ Follow specifications (size, format, color)
   └─ Export optimized files

2. IMPORT
   ├─ Add to Unity project (drag & drop)
   ├─ Configure import settings
   └─ Verify quality

3. INTEGRATION
   ├─ Create prefabs/assets
   ├─ Assign to GameObjects
   └─ Test in-game

4. OPTIMIZATION
   ├─ Compress textures (ASTC, PVRTC)
   ├─ Create sprite atlas
   └─ Reduce file sizes

5. VERSION CONTROL
   ├─ Commit to Git
   ├─ Use Git LFS for large files
   └─ Document changes
```

---

## 🎨 VISUAL ASSETS PIPELINE

### Sprite Creation Workflow

**Step 1: Design Specifications**
```
Ball Sprites (11 total):
├─ Size:         512x512px (power of 2)
├─ Format:       PNG with alpha channel
├─ Color Space:  sRGB
├─ Bit Depth:    32-bit (8-bit per channel + alpha)
└─ Naming:       ball_0002.png, ball_0004.png, etc.

UI Elements:
├─ Size:         Varies (but power of 2)
├─ Format:       PNG with alpha
├─ 9-Slice:      If scalable (buttons, panels)
└─ Naming:       ui_button_play.png, ui_panel_bg.png
```

**Step 2: Creation (Figma Example)**
```
1. Create New File (512x512px)
2. Draw Circle (Perfect circle tool)
3. Add Gradient Fill
   ├─ Type: Radial
   ├─ Center: Lighter color
   └─ Edge: Darker color
4. Add Text (Ball value: "2", "4", etc.)
   ├─ Font: Bold, readable
   ├─ Color: White or contrasting
   └─ Center aligned
5. Export Settings
   ├─ Format: PNG
   ├─ Scale: 1x (512x512)
   └─ Transparency: Yes
```

**Step 3: Unity Import**
```
1. Drag PNG → Assets/Art/Sprites/Balls/
2. Select sprite in Project window
3. Inspector Settings:
   ├─ Texture Type: Sprite (2D and UI)
   ├─ Sprite Mode: Single
   ├─ Pixels Per Unit: 100
   ├─ Mesh Type: Tight
   ├─ Filter Mode: Bilinear
   ├─ Max Size: 1024 (will downscale from 512)
   ├─ Compression: None (for now, optimize later)
   └─ Generate Mip Maps: Disabled (2D doesn't need)
4. Click Apply
```

**Step 4: Sprite Atlas Creation**
```
1. Window → 2D → Sprite Atlas
2. Create New Sprite Atlas → "BallAtlas"
3. Add all ball sprites to Objects for Packing
4. Settings:
   ├─ Type: Master
   ├─ Include in Build: ✓
   ├─ Allow Rotation: ✗
   ├─ Tight Packing: ✓
   ├─ Padding: 2 pixels
   └─ Max Size: 2048x2048
5. Click "Pack Preview"
6. Verify all sprites fit
```

**Benefits of Sprite Atlas:**
- ✅ Reduces draw calls (all balls in 1 texture)
- ✅ Better batching
- ✅ Faster rendering
- ✅ Automatic by Unity at runtime

---

## 🔊 AUDIO ASSETS PIPELINE

### Audio Creation Workflow

**Step 1: Sourcing Audio**
```
FREE SOURCES:
├─ Freesound.org (CC0/CC-BY)
├─ Kenney.nl (Free game assets)
├─ Zapsplat.com (Free SFX)
├─ OpenGameArt.org (CC licenses)
└─ YouTube Audio Library (Royalty-free)

PAID SOURCES:
├─ AudioJungle ($2-20 per track)
├─ Epidemic Sound (Subscription)
└─ Artlist (Subscription)

CREATE OWN:
├─ Audacity (Free editor)
├─ FL Studio (Music creation)
└─ LMMS (Free alternative)
```

**Step 2: Audio Specifications**
```
SFX (Short sounds):
├─ Format:       WAV (source), OGG (Unity)
├─ Sample Rate:  48kHz (creation), 22kHz (mobile)
├─ Bit Depth:    16-bit
├─ Channels:     Mono (unless stereo needed)
├─ Duration:     < 2 seconds
└─ Naming:       sfx_ball_drop.wav

Music (Long loops):
├─ Format:       WAV (source), MP3 (Unity)
├─ Sample Rate:  44.1kHz
├─ Bit Depth:    16-bit
├─ Channels:     Stereo
├─ Duration:     2-3 minutes (loop point)
└─ Naming:       bgm_gameplay_01.mp3
```

**Step 3: Audio Editing (Audacity)**
```
1. Import audio file
2. Trim silence (start/end)
3. Normalize volume
   ├─ Effect → Normalize
   └─ Target: -3dB (leaves headroom)
4. Remove noise (if needed)
   ├─ Select noise sample
   ├─ Effect → Noise Reduction → Get Noise Profile
   ├─ Select all
   └─ Effect → Noise Reduction → OK
5. Fade in/out (optional)
   ├─ Select start (0.1s)
   ├─ Effect → Fade In
   ├─ Select end (0.1s)
   └─ Effect → Fade Out
6. Export
   ├─ File → Export → Export Audio
   ├─ Format: WAV (Microsoft) 16-bit PCM
   └─ Save to project folder
```

**Step 4: Unity Import**
```
1. Drag WAV → Assets/Audio/SFX/ or Music/
2. Select audio file in Project
3. Inspector Settings:

FOR SFX (Short, < 2s):
├─ Force To Mono: ✓ (if stereo not needed)
├─ Load Type: Decompress On Load
├─ Compression Format: Vorbis (mobile)
├─ Quality: 70% (good balance)
├─ Sample Rate Setting: Preserve Sample Rate
└─ Preload Audio Data: ✓

FOR MUSIC (Long, > 2s):
├─ Force To Mono: ✗ (keep stereo)
├─ Load Type: Streaming
├─ Compression Format: Vorbis (Android), MP3 (iOS)
├─ Quality: 70%
├─ Sample Rate Setting: Optimize Sample Rate
└─ Preload Audio Data: ✗

4. Click Apply
```

---

## 📊 DATA ASSETS PIPELINE

### ScriptableObject Creation

**Step 1: Define ScriptableObject Class**
```csharp
// Assets/Scripts/Data/BallData.cs
using UnityEngine;

[CreateAssetMenu(fileName = "BallData", menuName = "Game/Ball Data", order = 1)]
public class BallData : ScriptableObject
{
    [Header("Identity")]
    public int value;
    public string displayName;
    
    [Header("Visuals")]
    public Sprite sprite;
    public Color color = Color.white;
    public float scale = 0.8f;
    
    [Header("Physics")]
    public float mass = 1f;
    public float radius = 0.4f;
    public float friction = 0.3f;
    
    [Header("Audio")]
    public AudioClip mergeSound;
    
    [Header("Effects")]
    public bool hasGlow = false;
    public bool hasTrail = false;
}
```

**Step 2: Create Assets**
```
1. In Project window
2. Right-click in Assets/ScriptableObjects/
3. Create → Game → Ball Data
4. Name: Ball_0002
5. Inspector:
   ├─ Value: 2
   ├─ Display Name: "2"
   ├─ Sprite: (drag ball_0002 sprite)
   ├─ Color: #FF3366 (red-pink)
   ├─ Scale: 0.8
   ├─ Mass: 1.0
   ├─ Radius: 0.4
   ├─ Friction: 0.3
   └─ (Leave audio/effects empty for now)
6. Repeat for all 11 ball values
```

**Step 3: Database Setup**
```csharp
// Assets/Scripts/Data/BallDatabase.cs
public class BallDatabase : MonoBehaviour
{
    [SerializeField] private BallData[] ballDataArray;
    private Dictionary<int, BallData> ballDataDict;
    
    private void Awake()
    {
        LoadData();
    }
    
    private void LoadData()
    {
        ballDataDict = new Dictionary<int, BallData>();
        foreach (BallData data in ballDataArray)
        {
            if (data != null)
            {
                ballDataDict[data.value] = data;
            }
        }
    }
    
    public BallData GetBallData(int value)
    {
        return ballDataDict.TryGetValue(value, out BallData data) ? data : null;
    }
}
```

**Step 4: Assign to Database**
```
1. Create empty GameObject "BallDatabase"
2. Add BallDatabase script
3. Inspector:
   ├─ Ball Data Array
   │  ├─ Size: 11
   │  ├─ [0]: Ball_0002
   │  ├─ [1]: Ball_0004
   │  ├─ ... (all 11 balls)
   │  └─ [10]: Ball_2048
   └─ Test in Play mode
```

---

## 🗂️ ASSET ORGANIZATION

### Folder Structure (Enforced)
```
Assets/
├─ Art/
│  ├─ Sprites/
│  │  ├─ Balls/
│  │  │  ├─ ball_0002.png
│  │  │  ├─ ball_0004.png
│  │  │  └─ ... (all ball sprites)
│  │  ├─ UI/
│  │  │  ├─ ui_button_play.png
│  │  │  └─ ui_panel_bg.png
│  │  └─ VFX/
│  │     └─ particle_circle.png
│  │
│  ├─ Materials/
│  ├─ Fonts/
│  └─ Animations/
│
├─ Audio/
│  ├─ Music/
│  │  └─ bgm_gameplay_01.mp3
│  ├─ SFX/
│  │  ├─ Gameplay/
│  │  │  ├─ sfx_ball_drop.wav
│  │  │  └─ sfx_merge_pop.wav
│  │  └─ UI/
│  │     └─ sfx_ui_click.wav
│  └─ Mixers/
│
├─ _Project/
│  ├─ Prefabs/
│  ├─ Scenes/
│  └─ ScriptableObjects/
│     └─ BallData/
│        ├─ Ball_0002.asset
│        └─ ... (all 11)
│
└─ Scripts/ (organized by layer)
```

### Naming Conventions (Strict)
```
SPRITES:
ball_0002.png         Ball sprite value 2
ui_button_play.png    UI play button
vfx_particle_01.png   VFX particle texture
bg_gradient.png       Background gradient

AUDIO:
sfx_ball_drop.wav     SFX for ball drop
sfx_merge_pop.wav     SFX for merge
bgm_gameplay_01.mp3   BGM for gameplay

SCRIPTABLEOBJECTS:
Ball_0002.asset       BallData for value 2
Config_Game.asset     Game configuration

PREFABS:
Ball_Prefab.prefab    Ball GameObject prefab
UI_MainMenu.prefab    Main menu canvas
```

---

## ⚙️ IMPORT SETTINGS TEMPLATES

### Sprite Import Template
```
MOBILE OPTIMIZED:
├─ Texture Type: Sprite (2D and UI)
├─ Sprite Mode: Single
├─ Pixels Per Unit: 100
├─ Mesh Type: Tight
├─ Extrude Edges: 0
├─ Pivot: Center
├─ Filter Mode: Bilinear
├─ Max Size: 1024
├─ Compression: ASTC 6x6 (Android), PVRTC 4 bits (iOS)
├─ Generate Mip Maps: Disabled
└─ Read/Write Enabled: Disabled
```

### Audio Import Template
```
SFX (SHORT):
├─ Force To Mono: ✓
├─ Load Type: Decompress On Load
├─ Compression Format: Vorbis
├─ Quality: 70%
└─ Preload: ✓

MUSIC (LONG):
├─ Force To Mono: ✗
├─ Load Type: Streaming
├─ Compression Format: Vorbis
├─ Quality: 70%
└─ Preload: ✗
```

---

## 📋 ASSET QUALITY CHECKLIST

### Visual Assets
- [ ] Correct size (power of 2)
- [ ] Transparent background (if needed)
- [ ] Correct format (PNG for sprites)
- [ ] Named correctly (lowercase_snake_case)
- [ ] Placed in correct folder
- [ ] Import settings configured
- [ ] Added to sprite atlas (if applicable)
- [ ] Tested in-game
- [ ] Compressed for mobile

### Audio Assets
- [ ] Correct format (WAV for SFX, MP3 for music)
- [ ] Normalized volume (-3dB)
- [ ] Trimmed silence
- [ ] Correct sample rate
- [ ] Named correctly
- [ ] Placed in correct folder
- [ ] Import settings configured
- [ ] Tested in-game
- [ ] Compressed for mobile

### Data Assets
- [ ] ScriptableObject created
- [ ] All fields filled
- [ ] References assigned (sprites, audio)
- [ ] Named correctly
- [ ] Added to database array
- [ ] Tested in-game

---

## 🔄 VERSION CONTROL FOR ASSETS

### Git LFS Setup
```bash
# Install Git LFS
git lfs install

# Track asset types
git lfs track "*.png"
git lfs track "*.jpg"
git lfs track "*.psd"
git lfs track "*.wav"
git lfs track "*.mp3"
git lfs track "*.fbx"

# Commit .gitattributes
git add .gitattributes
git commit -m "Setup Git LFS for assets"
```

### Asset Commit Guidelines
```bash
# Good commit messages for assets
git commit -m "Add ball sprites (values 2-2048)"
git commit -m "Update merge SFX (louder pop sound)"
git commit -m "Optimize UI textures (ASTC compression)"
git commit -m "Add background music track"

# Tag versions
git tag -a v1.0-assets -m "Assets for v1.0 release"
```

---

## 🚀 OPTIMIZATION WORKFLOW

### Pre-Build Asset Optimization
```
1. TEXTURE COMPRESSION
   ├─ Select all sprites
   ├─ Platform: Android
   ├─ Format: ASTC 6x6
   ├─ Apply
   ├─ Platform: iOS
   ├─ Format: PVRTC 4 bits
   └─ Apply

2. AUDIO COMPRESSION
   ├─ Select all audio files
   ├─ Platform: Android
   ├─ Compression: Vorbis 70%
   ├─ Apply
   ├─ Platform: iOS
   ├─ Compression: MP3 70%
   └─ Apply

3. BUILD & TEST
   ├─ Build for Android
   ├─ Check APK size (< 50 MB target)
   ├─ Test on device
   └─ Verify quality acceptable
```

---

## 📊 ASSET METRICS

### Target Sizes
```
SPRITES:
├─ Ball sprites (11):     ~200 KB total (compressed)
├─ UI elements:           ~100 KB total
├─ Backgrounds:           ~50 KB
└─ VFX sprites:           ~50 KB

AUDIO:
├─ SFX (10 files):        ~500 KB total
├─ Music (1 track):       ~2 MB (streaming, doesn't count)
└─ Total audio:           ~2.5 MB

TOTAL ASSETS:             ~3 MB (excellent!)
```

---

## 📚 RELATED DOCUMENTS

**Previous:** [08_PERFORMANCE_OPTIMIZATION.md](08_PERFORMANCE_OPTIMIZATION.md)  
**Next:** [10_VISUAL_ASSETS.md](10_VISUAL_ASSETS.md)  
**Reference:** [02_PRODUCTION_STRUCTURE.md](02_PRODUCTION_STRUCTURE.md)

---

## 🎯 KEY TAKEAWAYS

1. **Consistent workflow** → Quality & efficiency
2. **Proper organization** → Easy to find assets
3. **Optimize early** → Small build size
4. **Version control** → Track changes, collaborate
5. **Quality checks** → Professional polish

---

**Status:** ✅ Asset Pipeline Complete  
**Next:** [10_VISUAL_ASSETS.md](10_VISUAL_ASSETS.md)
