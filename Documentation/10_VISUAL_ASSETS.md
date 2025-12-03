# 🎨 VISUAL ASSETS - SPRITES & UI CREATION

> **AAA Production Documentation | Part 10 of 28**

---

## 🎯 OBJECTIVES

- ✅ Create all ball sprites (11 total)
- ✅ Design UI elements
- ✅ Implement visual consistency
- ✅ Export optimized graphics
- ✅ Set up sprite atlas

**⏱️ Reading Time:** 45 minutes

---

## ⚽ BALL SPRITES (11 Required)

### Technical Specifications

```
SIZE:           512x512 pixels (power of 2)
FORMAT:         PNG with alpha channel
COLOR SPACE:    sRGB
BIT DEPTH:      32-bit (RGBA)
STYLE:          Circular gradient with number text
NAMING:         ball_0002.png, ball_0004.png, etc.
```

### Color Palette (Distinctive & Vibrant)

```
Ball 2:      #FF3366    RGB(255, 51, 102)     Red-Pink
Ball 4:      #FFAA00    RGB(255, 170, 0)      Orange
Ball 8:      #CCFF00    RGB(204, 255, 0)      Yellow-Green
Ball 16:     #00CCFF    RGB(0, 204, 255)      Cyan
Ball 32:     #6666FF    RGB(102, 102, 255)    Blue
Ball 64:     #FF00FF    RGB(255, 0, 255)      Magenta
Ball 128:    #9966FF    RGB(153, 102, 255)    Purple
Ball 256:    #FF6600    RGB(255, 102, 0)      Dark Orange
Ball 512:    #FFD700    RGB(255, 215, 0)      Gold
Ball 1024:   #C0C0C0    RGB(192, 192, 192)    Silver
Ball 2048:   #FFFFFF    RGB(255, 255, 255)    White/Rainbow
```

---

## 🎨 CREATION METHOD 1: FIGMA (Recommended - Free)

### Setup Figma Project

**Step 1: Create New File**
```
1. Go to figma.com (free account)
2. Create new file "2048 Ball Sprites"
3. Create frame: 512x512px
4. Name frame: "Ball 2"
```

**Step 2: Draw Ball Base**
```
1. Select Ellipse tool (O)
2. Hold Shift, drag to create perfect circle
3. Size: 480x480px (leaves 16px padding)
4. Center in frame (use alignment tools)
5. Remove stroke
```

**Step 3: Create Gradient Fill**
```
1. Select circle
2. Fill → Gradient
3. Type: Radial
4. Gradient stops:
   ├─ Stop 1 (Center): Lighter shade (e.g., #FF6699 for Ball 2)
   ├─ Stop 2 (Mid):    Base color (#FF3366)
   └─ Stop 3 (Edge):   Darker shade (#CC0033)
5. Adjust gradient position:
   ├─ Center: Top-left (for light source effect)
   └─ Radius: Cover entire circle
```

**Step 4: Add Inner Shadow (Depth)**
```
1. Select circle
2. Effects → Inner Shadow
3. Settings:
   ├─ Color: Black, 20% opacity
   ├─ X: 0, Y: 5
   ├─ Blur: 10
   └─ Spread: 0
```

**Step 5: Add Text (Ball Value)**
```
1. Text tool (T)
2. Click in center, type "2"
3. Font settings:
   ├─ Font: Inter Bold (or similar bold sans-serif)
   ├─ Size: 180px (adjust for readability)
   ├─ Weight: Bold or Extra Bold
   ├─ Color: White (#FFFFFF)
   └─ Alignment: Center
4. Add text effects (optional):
   ├─ Drop Shadow: Black, 30% opacity, Y:2, Blur:4
   └─ Makes text pop against gradient
```

**Step 6: Add Highlight (Shine Effect)**
```
1. Draw ellipse on top-left of ball
2. Size: 120x100px
3. Fill: White (#FFFFFF)
4. Opacity: 30%
5. Blur: 20px (Layer → Blur)
6. Creates glossy, 3D effect
```

**Step 7: Export**
```
1. Select entire frame
2. Export settings (bottom right):
   ├─ Format: PNG
   ├─ Scale: 1x (512x512)
   ├─ Transparency: ✓
   └─ Name: ball_0002
3. Click Export
4. Save to project folder
```

**Step 8: Create Remaining 10 Balls**
```
1. Duplicate "Ball 2" frame (Cmd/Ctrl + D)
2. Rename to "Ball 4"
3. Change gradient colors (use palette above)
4. Update text to "4"
5. Adjust text size if needed (bigger numbers = smaller font)
6. Repeat for all 11 values

TIPS:
- Ball 512+: Reduce font size to fit (140px)
- Ball 2048: Consider rainbow gradient or special effect
- Keep consistent style across all balls
```

---

## 🎨 CREATION METHOD 2: AI GENERATION

### Using DALL-E / Midjourney / Stable Diffusion

**Prompt Template:**
```
"A glossy 3D sphere with a radial gradient from [LIGHT_COLOR] 
to [DARK_COLOR], with the number [VALUE] in white bold text 
centered on the sphere, on transparent background, 512x512, 
game asset style, vibrant colors, modern UI design"

Examples:

Ball 2:
"A glossy 3D sphere with radial gradient from light pink (#FF6699) 
to dark red (#CC0033), with number 2 in white bold text, 
transparent background, 512x512, game asset"

Ball 16:
"A glossy 3D sphere with radial gradient from light cyan (#66DDFF) 
to deep cyan (#0099CC), with number 16 in white bold text, 
transparent background, 512x512, game asset"
```

**Post-Processing:**
```
1. AI generates image
2. Remove background (if not transparent):
   ├─ Use remove.bg (free online tool)
   └─ Or Photoshop: Select → Subject → Delete background
3. Resize to exactly 512x512px (if needed)
4. Adjust colors/contrast (optional)
5. Export as PNG
```

---

## 🎨 CREATION METHOD 3: PHOTOSHOP/GIMP

### Photoshop Workflow

**Step 1: New Document**
```
File → New
├─ Width: 512px
├─ Height: 512px
├─ Resolution: 72 ppi
├─ Color Mode: RGB, 8-bit
└─ Background: Transparent
```

**Step 2: Draw Circle**
```
1. Ellipse Tool (U)
2. Hold Shift, draw from corner (perfect circle)
3. Size: 480x480px
4. Center using Move tool + alignment
```

**Step 3: Add Gradient**
```
1. Double-click layer → Gradient Overlay
2. Settings:
   ├─ Style: Radial
   ├─ Angle: 135° (top-left to bottom-right)
   ├─ Scale: 100%
   └─ Colors: Light to dark (use palette)
3. Click OK
```

**Step 4: Add Effects**
```
Inner Shadow:
├─ Blend Mode: Multiply
├─ Opacity: 30%
├─ Angle: 120°
├─ Distance: 5px
└─ Size: 10px

Outer Glow (optional):
├─ Blend Mode: Normal
├─ Opacity: 50%
├─ Color: Same as ball color
└─ Size: 10px
```

**Step 5: Add Text**
```
1. Type Tool (T)
2. Click center, type value
3. Font: Arial Black or Impact
4. Size: 180pt (adjust as needed)
5. Color: White
6. Layer → Layer Style → Drop Shadow
   ├─ Distance: 3px
   ├─ Size: 5px
   └─ Opacity: 70%
```

**Step 6: Add Highlight**
```
1. New Layer
2. Ellipse Tool, draw small oval on top-left
3. Fill: White
4. Filter → Blur → Gaussian Blur (15px)
5. Opacity: 40%
```

**Step 7: Export**
```
File → Export → Export As
├─ Format: PNG
├─ Transparency: ✓
├─ Width: 512px
└─ Save
```

---

## 🖼️ UI ELEMENTS

### Button Sprites

**Play Button (ui_button_play.png)**
```
SIZE:       256x128px (landscape)
STYLE:      Rounded rectangle
COLORS:     
├─ Normal:  Green gradient (#44CC44 → #228822)
├─ Hover:   Lighter (#66EE66 → #44AA44)
└─ Pressed: Darker (#229922 → #116611)

CONTENT:
├─ Text: "PLAY" (white, bold, centered)
└─ Icon: Play triangle (optional)

EXPORT:
└─ 3 versions or 1 sprite sheet
```

**Restart Button (ui_button_restart.png)**
```
SIZE:       128x128px (square)
STYLE:      Circular
COLOR:      Blue (#4488FF)
ICON:       Circular arrow (restart symbol)
```

**Settings Button (ui_button_settings.png)**
```
SIZE:       128x128px (square)
STYLE:      Circular
COLOR:      Gray (#888888)
ICON:       Gear/cog symbol
```

### Panel Backgrounds

**Game Over Panel (ui_panel_gameover.png)**
```
SIZE:       512x384px
STYLE:      Rounded rectangle
COLOR:      Semi-transparent dark (#000000, 80% opacity)
BORDER:     2px white outline (optional)
CORNER:     Radius 20px
```

**HUD Background (ui_hud_bg.png)**
```
SIZE:       1024x128px (top bar)
STYLE:      Rounded bottom corners
COLOR:      Semi-transparent black (#000000, 50%)
GRADIENT:   Top to bottom fade
```

### Icons

**Sound On/Off (ui_icon_sound.png)**
```
SIZE:       64x64px
STYLE:      Simple icon
VERSIONS:   
├─ Sound On:  Speaker with waves
└─ Sound Off: Speaker with X
COLOR:      White (will be tinted in-game)
```

**Home Icon (ui_icon_home.png)**
```
SIZE:       64x64px
STYLE:      House shape
COLOR:      White
```

---

## 🎨 BACKGROUND & EFFECTS

### Background Gradient (bg_gradient.png)

```
SIZE:       1080x1920px (portrait)
TYPE:       Simple gradient
COLORS:     
├─ Top:     Dark blue (#1A1A2E)
├─ Middle:  Purple-blue (#16213E)
└─ Bottom:  Dark blue-black (#0F0F1E)

PURPOSE:    Game background (static)
TILE:       No (full screen)
```

### Particle Sprites (vfx_particle_circle.png)

```
SIZE:       64x64px
STYLE:      Soft circle (blurred edges)
COLOR:      White (will be tinted)
OPACITY:    Gradient from center (opaque) to edge (transparent)

USAGE:      Merge particle effect
```

---

## 📐 SPRITE SHEET ORGANIZATION

### Sprite Atlas Setup

**Create Sprite Atlas:**
```
1. Window → 2D → Sprite Atlas
2. Create → Sprite Atlas
3. Name: BallAtlas
4. Objects for Packing:
   ├─ Add all 11 ball sprites
   └─ (or entire Balls folder)
5. Settings:
   ├─ Type: Master
   ├─ Include in Build: ✓
   ├─ Allow Rotation: ✗ (keep upright)
   ├─ Tight Packing: ✓
   ├─ Padding: 2 pixels
   └─ Max Texture Size: 2048x2048
6. Pack Preview → Verify all fit
7. Unity handles atlas at runtime automatically
```

**Benefits:**
- ✅ All balls in 1 texture = 1 draw call
- ✅ Better batching
- ✅ Faster rendering
- ✅ Reduced memory

---

## ✅ VISUAL QUALITY CHECKLIST

### Ball Sprites
- [ ] All 11 values created (2, 4, 8, 16, 32, 64, 128, 256, 512, 1024, 2048)
- [ ] Correct size (512x512px)
- [ ] Transparent background
- [ ] Distinct colors (easy to differentiate)
- [ ] Readable text/numbers
- [ ] Consistent style (gradient, shine, shadow)
- [ ] High quality (no pixelation)
- [ ] Proper file naming (ball_0002.png format)

### UI Elements
- [ ] All buttons created (Play, Restart, Settings, etc.)
- [ ] Consistent style (matches game aesthetic)
- [ ] Proper sizing (not too small on mobile)
- [ ] Clear icons/text
- [ ] Multiple states (normal, hover, pressed) if needed
- [ ] Proper file naming (ui_button_play.png format)

### Effects
- [ ] Particle sprites created
- [ ] Background created
- [ ] All effects optimized for mobile

---

## 🔄 UNITY IMPORT WORKFLOW

### Import All Sprites

**Step 1: Import to Unity**
```
1. Drag all PNG files to Assets/Art/Sprites/
2. Organize into subfolders:
   ├─ Balls/
   ├─ UI/
   ├─ VFX/
   └─ Backgrounds/
```

**Step 2: Configure Import Settings**
```
Select all ball sprites → Inspector:
├─ Texture Type: Sprite (2D and UI)
├─ Sprite Mode: Single
├─ Pixels Per Unit: 100
├─ Mesh Type: Tight
├─ Filter Mode: Bilinear
├─ Max Size: 1024
├─ Compression: None (optimize later)
└─ Generate Mip Maps: Disabled

Click "Apply"
```

**Step 3: Test in Scene**
```
1. Drag ball_0002 into Scene
2. Verify appearance
3. Adjust scale if needed
4. Delete test object
```

---

## 📊 FILE SIZE TARGETS

```
INDIVIDUAL SPRITES:
├─ Ball sprite (512x512):    ~80 KB uncompressed
├─ UI button (256x128):      ~20 KB
├─ Icon (64x64):             ~3 KB
└─ Background (1080x1920):   ~200 KB

TOTAL UNCOMPRESSED:          ~1.5 MB
AFTER COMPRESSION:           ~400 KB (ASTC/PVRTC)

EXCELLENT! Within mobile budget.
```

---

## 🎨 STYLE GUIDELINES

### Visual Consistency Rules

**DO:**
- ✅ Use same gradient style for all balls
- ✅ Use same font for all numbers
- ✅ Keep highlight/shadow consistent
- ✅ Use color palette provided
- ✅ Center text properly
- ✅ Use power-of-2 dimensions

**DON'T:**
- ❌ Mix styles (some flat, some 3D)
- ❌ Use random fonts
- ❌ Make colors too similar
- ❌ Use odd dimensions (513x512)
- ❌ Forget transparency
- ❌ Make text unreadable

---

## 📚 RELATED DOCUMENTS

**Previous:** [09_ASSET_PIPELINE.md](09_ASSET_PIPELINE.md)  
**Next:** [11_AUDIO_ASSETS.md](11_AUDIO_ASSETS.md)  
**Reference:** [13_CORE_GAMEPLAY_IMPLEMENTATION.md](13_CORE_GAMEPLAY_IMPLEMENTATION.md)

---

## 🎯 KEY TAKEAWAYS

1. **11 ball sprites** required (2 → 2048)
2. **Distinctive colors** → Easy recognition
3. **Consistent style** → Professional look
4. **Sprite atlas** → Performance boost
5. **Quality + optimization** → Best of both worlds

---

**Status:** ✅ Visual Assets Complete  
**Next:** [11_AUDIO_ASSETS.md](11_AUDIO_ASSETS.md)
