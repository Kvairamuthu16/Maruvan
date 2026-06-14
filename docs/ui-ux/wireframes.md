# MARUVAN: UI/UX Design System & Wireframes

## Design Language: "Stone and Shadow"

**Core Principles:**
1. Culturally authentic (Tamil visual grammar, not Western fantasy)
2. Information hierarchy: Show only what's needed, when needed
3. Situational HUD (HUD elements appear/disappear based on context)
4. Touch-first design for mobile, adapted for controller

---

## COLOR PALETTE

| Token | Hex | Usage |
|-------|-----|-------|
| `primary-gold` | #D4A017 | Accent, highlights, active elements |
| `primary-red` | #8B1A1A | Danger, critical alerts, Iron Crown accents |
| `neutral-stone` | #2D2416 | Base background, dark panels |
| `neutral-sand` | #C8A96E | Text, inactive elements |
| `form-eagle` | #E8C547 | Eagle form indicator |
| `form-tiger` | #FF6B1A | Tiger form indicator |
| `form-snake` | #2D8A3A | Snake form indicator |
| `form-monkey` | #8B5E3C | Monkey form indicator |
| `form-wolf` | #7090A0 | Wolf form indicator |
| `form-elephant` | #8080B0 | Elephant form indicator |
| `mythical-glow` | #E040FB | Mythical form indicators |
| `siddhar-pulse` | #00BCD4 | Siddhar Sense, magical elements |

## TYPOGRAPHY

| Style | Font | Size | Usage |
|-------|------|------|-------|
| `heading-large` | Mukta (Tamil friendly) | 32sp | Chapter titles |
| `heading-medium` | Mukta | 24sp | Quest names, menu headers |
| `body` | Noto Sans Tamil | 16sp | Dialogue, descriptions |
| `ui-label` | Mukta | 14sp | HUD labels, stats |
| `ui-small` | Noto Sans Tamil | 12sp | Tooltips, fine print |

---

## HUD WIREFRAMES

### Exploration HUD (Minimal)

```
┌──────────────────────────────────────────────────────────────┐
│                                                              │
│  ┌─────────────────────────────────────────────────────┐   │
│  │  QUEST INDICATOR (top-left corner, minimal)          │   │
│  │  ◈ Investigate the temple → [0/3 clues]              │   │
│  └─────────────────────────────────────────────────────┘   │
│                                                              │
│                    [3D WORLD VIEW]                           │
│                                                              │
│                                                              │
│  ┌───────────────────────────────┐                          │
│  │  FORM INDICATOR               │                          │
│  │  [Peacock feather glyph]      │   No minimap by default  │
│  │  ████████████░░░  82%         │   (Hold △ to show)       │
│  │  Shift Energy                 │                          │
│  └───────────────────────────────┘                          │
│                                                              │
│  ╔═══════════════════════════════════════════════════════╗  │
│  ║  HEALTH RING (subtle kolam ring around camera edge)   ║  │
│  ║  Pulses red when below 25%. Invisible above 50%.      ║  │
│  ╚═══════════════════════════════════════════════════════╝  │
└──────────────────────────────────────────────────────────────┘
```

### Combat HUD (Active)

```
┌──────────────────────────────────────────────────────────────┐
│                                                              │
│  HEALTH BAR (appears in combat):                             │
│  [Kolam pattern health bar, top of screen]                   │
│  ████████████████████░░░░  [78/100]                          │
│                                                              │
│  COMBO COUNTER (floating, near player):                      │
│  ×5  COMBO!                                                  │
│  (Tamil numeral style)                                       │
│                                                              │
│                    [3D WORLD VIEW]                           │
│                                                              │
│  ENEMY HEALTH BARS (appear over each visible enemy):         │
│  [Named enemy] ██████░░  [Boss gets dedicated large bar]     │
│                                                              │
│  PARRY INDICATOR: Subtle flash ring when window opens        │
│  DODGE i-frame: Player outline flickers white                │
│                                                              │
│  ┌────────────────────────────────────────────────────┐     │
│  │  TRANSFORM SHORTCUT    STAMINA BAR                 │     │
│  │  [Wheel icon]          ██████████░░                │     │
│  │                                                    │     │
│  │  [Attack] [Heavy] [Dodge] [Parry] [Transform]      │     │
│  └────────────────────────────────────────────────────┘     │
└──────────────────────────────────────────────────────────────┘
```

### Detection HUD (Stealth)

```
┌──────────────────────────────────────────────────────────────┐
│                                                              │
│  DETECTION INDICATOR (center-top, appears when relevant):    │
│  ┌───────────────────────────────────────┐                  │
│  │  ○ ○ ● ● ●  [5 enemy eyes icons]      │                  │
│  │  [Filled = detecting. Red = spotted]   │                  │
│  └───────────────────────────────────────┘                  │
│                                                              │
│  ENEMY AWARENESS ICONS (above each enemy in view):           │
│  ?  → Suspicious                                             │
│  !  → Investigating                                          │
│  !! → Alert (full orange burst)                              │
│  ⚔  → Combat mode                                           │
│                                                              │
│  NOISE METER (bottom left, appears when making sounds):      │
│  ♩ ░░░░░░░░░  [Quiet]                                        │
│  ♩♩ ████░░░░  [Moderate]                                     │
│  ♩♩♩ ████████ [LOUD - red]                                   │
│                                                              │
│  DISGUISE METER (when disguised):                            │
│  [Iron Crown logo] ██████░░  Suspicion: 60%                  │
└──────────────────────────────────────────────────────────────┘
```

---

## TRANSFORM WHEEL UI

```
         [Eagle]
           ▲
[Wolf] ◄───●───► [Tiger]  
           │
        [Monkey]
   
(Hold transform button → wheel appears, slow-time 0.2×)
(Swipe/tilt toward form icon → highlights)
(Release button → transform to highlighted form)
(Tap center/release without selecting → cancel)

• Forms with no mastery shown as locked (greyed, with lock icon)
• Current form has gold border
• Forms low on Shift Energy show cost warning (orange glow)
• Mythical forms on outer ring (separate press needed to access)
```

---

## MAIN MENU LAYOUT

```
┌──────────────────────────────────────────────────────────────┐
│                                                              │
│         [Animated background: Kanyakumari dawn scene]        │
│         [Waves, birds, temple silhouettes]                   │
│                                                              │
│    ╔══════════════════════════════════════════════╗          │
│    ║  MARUVAN                                     ║          │
│    ║  SHADOW OF THE SIDDHARS                      ║          │
│    ║  [Tamil script subtitle]                     ║          │
│    ╚══════════════════════════════════════════════╝          │
│                                                              │
│         ┌─────────────────────────────────────┐             │
│         │  ▶  NEW GAME                        │             │
│         │  ▶  CONTINUE  [Last save: Chennai]  │             │
│         │  ▶  LOAD GAME                       │             │
│         │  ▶  MULTIPLAYER                     │             │
│         │  ▶  SETTINGS                        │             │
│         │  ▶  GALLERY                         │             │
│         └─────────────────────────────────────┘             │
│                                                              │
│  [Peacock feather animation floating left]                   │
│  [Kolam pattern border, animated, pulsing slowly]            │
│                                                              │
└──────────────────────────────────────────────────────────────┘
```

---

## PAUSE MENU

```
┌──────────────────────────────────────────────────────────────┐
│                                                              │
│  [Blurred game world visible behind stone-tablet overlay]    │
│                                                              │
│  ╔══════════════════════════════════════════╗               │
│  ║   ⊕  RESUME                             ║               │
│  ║   ⊡  MAP                                ║               │
│  ║   📜  QUESTS                             ║               │
│  ║   🦅  FORMS & ABILITIES                 ║               │
│  ║   🎒  INVENTORY                         ║               │
│  ║   ⚙️  SETTINGS                          ║               │
│  ║   💾  SAVE GAME                         ║               │
│  ║   🏠  MAIN MENU                         ║               │
│  ╚══════════════════════════════════════════╝               │
│                                                              │
│  [Stone tablet texture, etched Tamil-style borders]          │
│  [Current quest shown at bottom: "Find the temple fragment"] │
│                                                              │
└──────────────────────────────────────────────────────────────┘
```

---

## MAP SCREEN

```
┌──────────────────────────────────────────────────────────────┐
│ MAP [Region: Madurai] ──────────────────── [Zoom: +/-]      │
│                                                              │
│  [Illustrated map style: hand-painted, aged paper texture]   │
│  [Tamil Nadu geography, stylized]                            │
│                                                              │
│  REGION TABS (left panel):                                   │
│  ┌──────────┐                                               │
│  │ Chennai  │ ← Currently viewing                           │
│  │ Madurai  │                                               │
│  │ Thanjavur│                                               │
│  │ Kodai    │                                               │
│  │ Nilgiris │  [Locked — fog of war]                        │
│  │ Rameswrm │  [Locked]                                     │
│  │ Kanyakum │  [Locked]                                     │
│  └──────────┘                                               │
│                                                              │
│  MAP ICONS:                                                  │
│  ◉ = Fast Travel (Banyan Tree) — unlocked ones gold          │
│  ◈ = Active Quest Location                                   │
│  ◇ = Side Quest                                              │
│  ⚬ = Siddhar Shrine                                          │
│  ✦ = Artifact                                                │
│  🦁 = Creature Encounter                                     │
│  ▲ = Iron Crown Activity                                     │
│                                                              │
│  FILTER: [All] [Quests] [Shrines] [Artifacts] [Creatures]   │
└──────────────────────────────────────────────────────────────┘
```

---

## SKILL TREE SCREEN

```
┌──────────────────────────────────────────────────────────────┐
│ SKILL TREE ─────────────────── [Skill Points: 8]            │
│                                                              │
│ CATEGORY TABS:                                               │
│ [Human] [Eagle] [Tiger] [Snake] [Monkey] [Wolf] [Elephant]  │
│ [Yali]  [Garuda] [Naga] [Peacock]                           │
│                                                              │
│ ┌────────────────────────────────────────────────────────┐  │
│ │  [Kolam geometric pattern used as skill node layout]   │  │
│ │                                                        │  │
│ │     ○──────○──────●──────○                            │  │
│ │     │      │      │      │                            │  │
│ │     ●──────●──────○      ○                            │  │
│ │     │             │                                   │  │
│ │  WARRIOR PATH  SHADOW PATH  EXPLORER PATH             │  │
│ │                                                        │  │
│ │  ● = Unlocked (gold fill)                              │  │
│ │  ○ = Available (stone outline)                         │  │
│ │  ◌ = Locked (faded, lock icon)                         │  │
│ └────────────────────────────────────────────────────────┘  │
│                                                              │
│ [SELECTED SKILL PANEL - right side]                          │
│ ┌──────────────────────┐                                     │
│ │ PARRY MASTER         │                                     │
│ │ Cost: 1 Skill Point  │                                     │
│ │ Parry window +0.05s  │                                     │
│ │ [Unlock] [Cancel]    │                                     │
│ └──────────────────────┘                                     │
└──────────────────────────────────────────────────────────────┘
```

---

## DIALOGUE SYSTEM UI

```
┌──────────────────────────────────────────────────────────────┐
│                                                              │
│    [Characters visible in scene — no cutaway screen]         │
│    [Camera positions dynamically for conversation]           │
│                                                              │
│  ╔══════════════════════════════════════════════════════╗   │
│  ║  [CHARACTER NAME]                                    ║   │
│  ║  [Tamil text]  Dialogue text appears here...         ║   │
│  ║  [Continues scrolling in Tamil script style]         ║   │
│  ╚══════════════════════════════════════════════════════╝   │
│                                                              │
│  CHOICES (when available):                                   │
│  ┌──────────────────────────────────────────────────────┐   │
│  │  [1] "Where did Iron Crown come from?"               │   │
│  │  [2] "What is the Soul Flame exactly?"               │   │
│  │  [3] [Tiger form intimidate] "Tell me now."          │   │
│  │  [4] [Snake form overheard] "I know the truth."      │   │
│  └──────────────────────────────────────────────────────┘   │
│                                                              │
│  [Choices with form requirements show form icon + glow]     │
│  [Dharma impact shown as small ☯ +/- indicator]             │
└──────────────────────────────────────────────────────────────┘
```

---

## MOBILE TOUCH CONTROLS LAYOUT

```
┌──────────────────────────────────────────────────────────────┐
│                                                              │
│         [Game Screen]                                        │
│                                                              │
│                                              [R2] Parry      │
│                                    [△] Transform Wheel       │
│                                                              │
│                                    [□] Heavy Attack          │
│                                    [○] Dodge                 │
│   [Left stick]                     [✕] Light Attack          │
│   Movement                                                   │
│                                                              │
│        [Options] Pause                                       │
│                                                              │
│   GESTURE CONTROLS:                                          │
│   - Two-finger hold: Siddhar Sense                          │
│   - Swipe up (right side): Transform Wheel                  │
│   - Double-tap: Dodge/Roll                                   │
│   - Pinch: Eagle form zoom                                   │
│   - Long press light attack: Charge heavy                    │
│                                                              │
└──────────────────────────────────────────────────────────────┘
```

---

## ACCESSIBILITY SETTINGS

```
┌──────────────────────────────────────────────────────────────┐
│ ACCESSIBILITY                                                │
│                                                              │
│ VISUAL:                                                      │
│   Color Blind Mode: [None] [Deuteranopia] [Protanopia]       │
│                     [Tritanopia] [Custom]                    │
│   UI Scale:         ─────●──────  (75% – 150%)              │
│   High Contrast:    [OFF] [ON]                               │
│   Motion Blur:      [OFF] [ON]                               │
│   Screen Shake:     [OFF] [Low] [Normal]                     │
│                                                              │
│ AUDIO:                                                       │
│   Audio Cues:       [OFF] [ON] (detection events)           │
│   Subtitle Size:    [Small] [Normal] [Large] [Extra Large]   │
│   Speaker Names:    [OFF] [ON]                               │
│   Subtitle BG:      ─────●──────  (opacity)                 │
│                                                              │
│ CONTROLS:                                                    │
│   Auto-Aim Assist:  [None] [Light] [Strong]                  │
│   Auto-Parry:       [OFF] [ON]                               │
│   One-Handed Mode:  [OFF] [ON] (simplified mobile layout)   │
│   Remap Controls:   [Open Remapping Screen]                  │
│                                                              │
│ GAMEPLAY:                                                    │
│   Simplified Combat: [OFF] [ON]                              │
│   Enemy Aggression:  [Normal] [Reduced]                      │
│   Puzzle Hints:      [OFF] [After 3 min] [After 1 min]       │
└──────────────────────────────────────────────────────────────┘
```
