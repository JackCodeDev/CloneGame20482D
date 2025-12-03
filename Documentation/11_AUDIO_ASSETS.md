# 🔊 AUDIO ASSETS - SOUND DESIGN & IMPLEMENTATION

> **AAA Production Documentation | Part 11 of 28**

---

## 🎯 OBJECTIVES

- ✅ Source/create all audio files
- ✅ Implement professional sound design
- ✅ Optimize audio for mobile
- ✅ Set up AudioManager integration
- ✅ Balance audio mix

**⏱️ Reading Time:** 30 minutes

---

## 🎵 REQUIRED AUDIO LIST

### Sound Effects (10 Total)

```
CRITICAL (Must-Have):
1. sfx_ball_drop.wav        - Ball hits surface
2. sfx_merge_pop.wav        - Balls combine (satisfying!)
3. sfx_ball_bounce.wav      - Ball bounces off wall
4. sfx_game_over.wav        - Defeat sound
5. sfx_ui_click.wav         - Button press

RECOMMENDED:
6. sfx_ball_spawn.wav       - Ball appears
7. sfx_combo_x2.wav         - Combo multiplier
8. sfx_high_score.wav       - New record achieved
9. sfx_whoosh.wav           - Screen transition
10. sfx_countdown.wav       - Timer/warning (optional)
```

### Music (Optional but Recommended)

```
1. bgm_gameplay_01.mp3      - Main gameplay loop (2-3 min)
2. bgm_menu.mp3             - Main menu (optional)
```

---

## 🎨 AUDIO SPECIFICATIONS

### SFX (Short Sounds)

```
FORMAT:         WAV (source), Vorbis/MP3 (Unity)
SAMPLE RATE:    48kHz (creation) → 22kHz (mobile)
BIT DEPTH:      16-bit
CHANNELS:       Mono (unless stereo effect needed)
DURATION:       0.1s - 2s
FILE SIZE:      ~50 KB each (compressed)
NAMING:         sfx_[action]_[variant].wav
```

### Music (Long Loops)

```
FORMAT:         WAV/MP3 (source), Vorbis/MP3 (Unity)
SAMPLE RATE:    44.1kHz (CD quality)
BIT DEPTH:      16-bit
CHANNELS:       Stereo
DURATION:       2-3 minutes (seamless loop)
FILE SIZE:      ~2 MB (streaming, doesn't impact load)
NAMING:         bgm_[location]_[variant].mp3
```

---

## 🔍 SOURCING AUDIO (FREE & PAID)

### Free Sources (CC0 / CC-BY)

**1. Freesound.org** ⭐ BEST FREE SOURCE
```
URL:      https://freesound.org/
LICENSE:  CC0 (public domain) or CC-BY (attribution)
QUALITY:  Excellent, professional submissions
SEARCH:   "pop", "bounce", "click", "game"
DOWNLOAD: Free account required

TIPS:
- Filter by license: CC0 (no attribution)
- Filter by type: WAV (highest quality)
- Download highest sample rate available
```

**2. Kenney.nl** ⭐ GAME ASSET SPECIALIST
```
URL:      https://www.kenney.nl/assets
LICENSE:  CC0 (public domain)
QUALITY:  Professional game audio packs
PACKS:    
├─ Interface Sounds (UI clicks)
├─ Impact Sounds (ball drops/bounces)
└─ Digital Audio (game SFX)

DOWNLOAD: Direct, no account needed
```

**3. Zapsplat.com**
```
URL:      https://www.zapsplat.com/
LICENSE:  Free (attribution appreciated)
QUALITY:  High quality, large library
LIMITS:   15 downloads/day (free)
```

**4. OpenGameArt.org**
```
URL:      https://opengameart.org/
LICENSE:  Various CC licenses
QUALITY:  Mixed (check ratings)
FOCUS:    Game-specific assets
```

### Paid Sources (Professional)

**1. AudioJungle**
```
URL:      https://audiojungle.net/
PRICE:    $1-$20 per item
LICENSE:  Royalty-free
QUALITY:  Professional, broadcast-ready
```

**2. Epidemic Sound**
```
URL:      https://www.epidemicsound.com/
PRICE:    $15/month subscription
LICENSE:  Unlimited use, royalty-free
QUALITY:  Excellent, curated library
```

---

## 🎙️ CREATING CUSTOM AUDIO

### Using Audacity (Free Editor)

**Download:** https://www.audacityteam.org/

**EXAMPLE: Create "Pop" Sound (Merge SFX)**

**Step 1: Generate Base Sound**
```
1. Open Audacity
2. Generate → Chirp
   ├─ Waveform: Sine
   ├─ Start Frequency: 800 Hz
   ├─ End Frequency: 200 Hz
   ├─ Duration: 0.15 seconds
   ├─ Start Amplitude: 0.8
   └─ End Amplitude: 0
3. Result: Downward pitch "pop" sound
```

**Step 2: Add Character**
```
1. Select all (Ctrl+A)
2. Effect → Reverb
   ├─ Room Size: 20%
   ├─ Reverb Time: 0.3s
   ├─ Damping: 50%
   └─ Tone Low/High: 100%
3. Adds space/depth
```

**Step 3: Normalize**
```
1. Select all
2. Effect → Normalize
   ├─ Target Peak: -3 dB
   └─ Remove DC offset: ✓
3. Ensures consistent volume
```

**Step 4: Fade Out**
```
1. Select last 0.05 seconds
2. Effect → Fade Out
3. Smooth ending (no click)
```

**Step 5: Export**
```
File → Export → Export Audio
├─ Format: WAV (Microsoft) 16-bit PCM
├─ Sample Rate: 48000 Hz
├─ Channels: Mono
└─ Name: sfx_merge_pop.wav
```

---

## 🎵 MUSIC CONSIDERATIONS

### Loop Creation (Seamless)

**Requirements:**
```
1. TIMING: Exact measure length (e.g., 8 bars)
2. KEY: Ends on same note/chord as starts
3. FADE: Crossfade start/end (prevents click)
4. ENERGY: Consistent throughout (no big intro/outro)
```

**Audacity Loop Workflow:**
```
1. Import music track
2. Find loop points:
   ├─ Start: After intro (if any)
   └─ End: Before outro, on downbeat
3. Selection → Select to Zero Crossings (avoids clicks)
4. Trim to loop section
5. Test loop:
   ├─ Copy loop section
   ├─ Paste multiple times
   ├─ Play → Listen for seamless transition
6. Export loop as WAV/MP3
```

### Music Style (Gameplay)

**GOOD for 2048 Ball:**
- ✅ Chill / Ambient
- ✅ Lofi Hip-Hop
- ✅ Casual Electronic
- ✅ Light Synth

**AVOID:**
- ❌ Heavy/Aggressive (distracting)
- ❌ Vocals (focus-breaking)
- ❌ Complex melodies (cognitive load)
- ❌ Sudden volume changes

**Search Terms:**
- "casual game music"
- "puzzle game bgm"
- "chill synth loop"
- "ambient game music"

---

## 🔧 AUDIO EDITING WORKFLOW

### Standard SFX Processing

**Step 1: Import**
```
1. Drag audio file into Audacity
2. Check waveform (should not clip/peak)
```

**Step 2: Trim Silence**
```
1. View → Zoom to Selection
2. Select silent start
3. Delete (or Effect → Truncate Silence)
4. Repeat for end
```

**Step 3: Normalize Volume**
```
1. Select all (Ctrl+A)
2. Effect → Normalize
   ├─ Peak amplitude: -3 dB (leaves headroom)
   └─ Remove DC offset: ✓
3. Ensures consistent loudness across all SFX
```

**Step 4: Remove Noise (If Needed)**
```
1. Select ~1 second of "silence" (background noise)
2. Effect → Noise Reduction → Get Noise Profile
3. Select all
4. Effect → Noise Reduction
   ├─ Noise reduction: 12 dB
   ├─ Sensitivity: 6
   └─ Frequency smoothing: 3 bands
5. Click OK (preview first!)
```

**Step 5: Add Fade In/Out (Optional)**
```
1. Select first 0.01-0.05s
2. Effect → Fade In
3. Select last 0.01-0.05s
4. Effect → Fade Out
5. Prevents pops/clicks
```

**Step 6: Export**
```
File → Export → Export Audio
├─ Format: WAV (Microsoft) 16-bit PCM
├─ Sample Rate: 48000 Hz
├─ Name: sfx_[name].wav
└─ Save to project Audio folder
```

---

## 📥 UNITY IMPORT & CONFIGURATION

### SFX Import Settings

**For Short Sounds (< 2 seconds):**
```
Select SFX file → Inspector:

LOAD TYPE:
└─ Decompress On Load ← BEST FOR SFX
   (Decompressed in memory, instant playback)

COMPRESSION FORMAT:
├─ Android: Vorbis
├─ iOS: MP3
└─ PC: Vorbis

QUALITY: 70% (good balance)

SAMPLE RATE:
└─ Preserve Sample Rate (or Optimize for 22050 Hz)

ADVANCED:
├─ Force To Mono: ✓ (if stereo not needed, saves 50% memory)
├─ Load In Background: ✗
├─ Preload Audio Data: ✓
└─ Ambisonic: ✗

Click Apply
```

### Music Import Settings

**For Long Tracks (> 2 seconds):**
```
Select BGM file → Inspector:

LOAD TYPE:
└─ Streaming ← BEST FOR MUSIC
   (Streams from disk, saves memory)

COMPRESSION FORMAT:
├─ Android: Vorbis (Quality 70%)
├─ iOS: MP3 (Quality 128 kbps)
└─ PC: Vorbis (Quality 100%)

SAMPLE RATE:
└─ Preserve Sample Rate (44100 Hz for music quality)

ADVANCED:
├─ Force To Mono: ✗ (keep stereo for music!)
├─ Load In Background: ✓ (for large files)
├─ Preload Audio Data: ✗ (streaming handles it)
└─ Ambisonic: ✗

Click Apply
```

---

## 🎚️ AUDIOMANAGER INTEGRATION

### Assign Audio Clips

**GameManager Scene Setup:**
```
1. Select AudioManager GameObject
2. Inspector → AudioManager Script
3. SFX Sounds Array:
   ├─ Size: 10
   ├─ [0] Name: "Drop", Clip: sfx_ball_drop
   ├─ [1] Name: "Merge", Clip: sfx_merge_pop
   ├─ [2] Name: "Bounce", Clip: sfx_ball_bounce
   ├─ [3] Name: "GameOver", Clip: sfx_game_over
   ├─ [4] Name: "Click", Clip: sfx_ui_click
   ├─ [5] Name: "Spawn", Clip: sfx_ball_spawn
   ├─ [6] Name: "Combo", Clip: sfx_combo_x2
   ├─ [7] Name: "HighScore", Clip: sfx_high_score
   ├─ [8] Name: "Whoosh", Clip: sfx_whoosh
   └─ [9] Name: "Countdown", Clip: sfx_countdown

4. Music Tracks Array:
   ├─ Size: 1
   └─ [0] Name: "Gameplay", Clip: bgm_gameplay_01

5. Settings:
   ├─ SFX Pool Size: 10 (simultaneous sounds)
   ├─ Master Volume: 1.0
   ├─ SFX Volume: 1.0
   └─ Music Volume: 0.5 (quieter, background)
```

### Play Audio in Code

```csharp
// Play SFX
AudioManager.Instance?.PlaySFX("Merge");
AudioManager.Instance?.PlaySFX("Drop");
AudioManager.Instance?.PlaySFX("Click");

// Play Music
AudioManager.Instance?.PlayMusic("Gameplay", fadeIn: true);

// Stop Music
AudioManager.Instance?.StopMusic(fadeOut: true);

// Volume Control
AudioManager.Instance?.SetMasterVolume(0.8f);
AudioManager.Instance?.SetSFXVolume(0.9f);
AudioManager.Instance?.SetMusicVolume(0.4f);
```

---

## 🎛️ AUDIO MIXING

### Volume Balancing

**Target Levels (Relative):**
```
MUSIC:           0.4 - 0.5  (Background, not overwhelming)
UI SFX:          0.7 - 0.8  (Crisp, clear)
GAMEPLAY SFX:    0.8 - 1.0  (Prominent, satisfying)
SPECIAL SFX:     0.9 - 1.0  (High score, game over)
```

**In AudioManager:**
```csharp
[System.Serializable]
public class Sound
{
    public string name;
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 1f;  ← Adjust per sound
    [Range(0.1f, 3f)] public float pitch = 1f;
    public bool loop = false;
}
```

### Audio Priority

**Unity AudioSource Priority (0-256):**
```
0   = Highest priority (critical sounds)
128 = Default
256 = Lowest priority (ambient)

SET PRIORITY:
├─ Game Over:    0   (must play)
├─ Merge:        64  (important)
├─ Drop/Bounce:  128 (default)
└─ Ambient:      256 (can be cut off)
```

---

## ✅ AUDIO QUALITY CHECKLIST

### SFX Files
- [ ] All 10 SFX created/sourced
- [ ] Correct format (WAV for source)
- [ ] Trimmed silence (no dead space)
- [ ] Normalized volume (-3dB peak)
- [ ] No clipping/distortion
- [ ] Proper naming (sfx_action.wav)
- [ ] Correct folder (Assets/Audio/SFX/)
- [ ] Import settings configured
- [ ] Tested in-game
- [ ] Volume balanced

### Music Files
- [ ] Gameplay music created/sourced
- [ ] Seamless loop (no click at loop point)
- [ ] Correct format (WAV/MP3)
- [ ] Appropriate style (chill, ambient)
- [ ] Correct length (2-3 minutes)
- [ ] Proper naming (bgm_gameplay.mp3)
- [ ] Correct folder (Assets/Audio/Music/)
- [ ] Import settings (Streaming)
- [ ] Tested in-game
- [ ] Doesn't overpower SFX

---

## 📊 AUDIO BUDGET

### File Sizes (After Compression)

```
SFX (10 files):
├─ Drop:       ~30 KB
├─ Merge:      ~40 KB
├─ Bounce:     ~25 KB
├─ GameOver:   ~60 KB
├─ Click:      ~15 KB
├─ Spawn:      ~30 KB
├─ Combo:      ~45 KB
├─ HighScore:  ~70 KB
├─ Whoosh:     ~35 KB
└─ Countdown:  ~50 KB
TOTAL SFX:     ~400 KB ✅

MUSIC (Streaming):
└─ Gameplay:   ~2 MB (doesn't count toward memory)

TOTAL AUDIO:   ~2.4 MB (Excellent!)
```

---

## 🔊 AUDIO IMPLEMENTATION EXAMPLES

### Ball2D.cs Integration

```csharp
private void OnCollisionEnter2D(Collision2D collision)
{
    // Play drop sound when hitting ground/wall
    if (collision.gameObject.CompareTag("Ground") || 
        collision.gameObject.CompareTag("Wall"))
    {
        float impactForce = collision.relativeVelocity.magnitude;
        if (impactForce > 2f)
        {
            AudioManager.Instance?.PlaySFX("Drop");
        }
        else if (impactForce > 0.5f)
        {
            AudioManager.Instance?.PlaySFX("Bounce");
        }
    }
}

private IEnumerator MergeCoroutine(Ball2D other, Vector3 mergePos)
{
    // Play merge sound
    AudioManager.Instance?.PlaySFX("Merge");
    
    // ... merge animation ...
    
    yield return new WaitForSeconds(0.2f);
    
    // Play combo sound if applicable
    if (GameManager.Instance.ComboCount > 3)
    {
        AudioManager.Instance?.PlaySFX("Combo");
    }
}
```

---

## 📚 RELATED DOCUMENTS

**Previous:** [10_VISUAL_ASSETS.md](10_VISUAL_ASSETS.md)  
**Next:** [12_DATA_MANAGEMENT.md](12_DATA_MANAGEMENT.md)  
**Reference:** [06_SYSTEM_DESIGN.md](06_SYSTEM_DESIGN.md)

---

## 🎯 KEY TAKEAWAYS

1. **10 SFX required** - Core gameplay sounds
2. **Free sources available** - Freesound, Kenney
3. **Proper compression** - Vorbis for mobile
4. **Volume balancing** - Music quieter than SFX
5. **Test early** - Audio impacts feel significantly

---

**Status:** ✅ Audio Assets Complete  
**Next:** [12_DATA_MANAGEMENT.md](12_DATA_MANAGEMENT.md)
