# MARUVAN: SHADOW OF THE SIDDHARS
## Complete Game Design Document v1.0

---

## TABLE OF CONTENTS

1. [Executive Summary](#1-executive-summary)
2. [Core Vision & Pillars](#2-core-vision--pillars)
3. [Target Audience & Markets](#3-target-audience--markets)
4. [Story Overview](#4-story-overview)
5. [World Design](#5-world-design)
6. [Character System](#6-character-system)
7. [Shapeshifting System](#7-shapeshifting-system)
8. [Combat System](#8-combat-system)
9. [Stealth & Espionage System](#9-stealth--espionage-system)
10. [AI Architecture](#10-ai-architecture)
11. [Exploration & Traversal](#11-exploration--traversal)
12. [Progression & RPG Systems](#12-progression--rpg-systems)
13. [Crafting & Artifacts](#13-crafting--artifacts)
14. [Investigation System](#14-investigation-system)
15. [Dialogue & Narrative Systems](#15-dialogue--narrative-systems)
16. [Audio Design](#16-audio-design)
17. [UI/UX Design](#17-uiux-design)
18. [Multiplayer & Live Service](#18-multiplayer--live-service)
19. [Monetization Strategy](#19-monetization-strategy)
20. [Accessibility](#20-accessibility)
21. [Performance & Platform Targets](#21-performance--platform-targets)
22. [Production Milestones](#22-production-milestones)

---

## 1. EXECUTIVE SUMMARY

**Game Title:** Maruvan: Shadow of the Siddhars  
**Genre:** Open-World Fantasy-Thriller Action RPG  
**Platforms:** Android, iOS/iPadOS (Primary) | PC, PlayStation, Xbox (Future)  
**Engine:** Unity 6 HDRP  
**Target Rating:** T (Teen) — ESRB / 12+ PEGI  
**Monetization:** Cosmetic-only, Battle Pass, Seasonal Events  
**Development Phase:** Pre-Production → Alpha (18-month roadmap)

### Elevator Pitch
*"Become the last shapeshifter of Tamil legend — transform between human, animal, and mythical forms to infiltrate enemy strongholds, unravel conspiracies, and decide the fate of an ancient power that could reshape humanity."*

### Comparable Titles
| Game | What We Borrow |
|------|---------------|
| Assassin's Creed | Stealth, parkour, historical setting |
| Ghost of Tsushima | Combat fluidity, cultural authenticity, cinematography |
| Black Myth: Wukong | Transformation mechanics, mythological depth |
| Horizon Forbidden West | Open world, creature system, crafting |
| Genshin Impact | Live service, character-switching, mobile excellence |

---

## 2. CORE VISION & PILLARS

### Design Philosophy
Every system must serve one or more of the seven pillars. No feature enters production that doesn't map to a pillar.

| Pillar | Description | Primary Systems |
|--------|-------------|-----------------|
| **Transformation** | Shape-shifting is the heartbeat — every form changes how players think | Shapeshifting System, Form Mastery |
| **Espionage** | Information is power — infiltrate, observe, deceive | Stealth, Disguise, Dialogue |
| **Exploration** | Tamil Nadu is a living world worth discovering | Open World, Fast Travel, Landmarks |
| **Combat** | Fluid, brutal, mythologically grounded | Combat, Abilities, Finishers |
| **Investigation** | Truth is hidden — find it | Evidence, Witness, Deduction |
| **Story** | Cinematic, emotionally resonant, culturally proud | Narrative, Choices, Endings |
| **Progression** | Mastery feels earned, not purchased | Skill Trees, Form Upgrades, Artifacts |

### Target Quality Bar
- Visual: Console-quality on high-end mobile (iPhone 15 Pro, Samsung S24 Ultra)
- Gameplay: Responsive ≤ 16ms input latency
- Story: 40+ hours main campaign, 80+ hours completionist
- Audio: Dolby Atmos spatial audio support

---

## 3. TARGET AUDIENCE & MARKETS

### Primary Demographics
| Segment | Age | Profile |
|---------|-----|---------|
| Tamil Diaspora | 16–35 | Culturally connected, smartphone-first |
| Indian Mobile Gamer | 13–28 | Action RPG fans, live service players |
| SEA RPG Player | 18–35 | Fantasy RPG enthusiasts |
| Global Action RPG Fan | 18–30 | Genshin/Wukong crossover audience |

### Key Markets (Priority Order)
1. India (Tamil Nadu, urban metros)
2. Sri Lanka, Malaysia, Singapore (Tamil diaspora)
3. Southeast Asia (Indonesia, Thailand)
4. Middle East (UAE, Qatar — large Tamil workforce)
5. UK, Canada, USA, Australia (diaspora)
6. Europe (Germany, France — growing RPG market)

### Localization
- Full audio: Tamil (primary), English, Hindi
- Text/subtitles: 14 languages at launch

---

## 4. STORY OVERVIEW

### Logline
*The last shapeshifter of an ancient Tamil lineage must infiltrate the modern world's most dangerous conspiracy before an immortality-seeking cult weaponizes a divine fire that has burned since the age of the Siddhars.*

### Main Characters

#### Arul Varman (Player Character)
- **Age:** 24
- **Background:** Raised as an ordinary college student in Chennai, secretly trained by his grandfather (a hidden Maruvargal Elder)
- **Personality:** Curious, morally conflicted, fiercely protective of the innocent
- **Arc:** From reactive survivor → proactive guardian → mythological champion
- **Voice:** Tamil primary, English secondary

#### Supporting Cast
| Character | Role | Arc |
|-----------|------|-----|
| **Kaviya** | Intelligence analyst, ally | Hidden Iron Crown informant → sacrificial redemption |
| **Murugesan** | Arul's grandfather, Elder | Mentor → revealed to have made a dark bargain |
| **Siddha Vayu** | Last living Siddhar spirit | Guide locked inside the Vayulingam artifact |
| **Director Ramanathan** | Iron Crown's face — respectable politician | Villain revealed by Act 2 |
| **Kaali** | Iron Crown's enforcer, augmented shapeshifter | Boss → anti-hero by Act 3 |

### Story Structure

#### Act 1: The Awakening (Chapters 1–5)
- Arul discovers his heritage after grandfather is assassinated
- First shapeshifting (Eagle form, emergency activation)
- Encounters Iron Crown operatives in Chennai
- Discovers the Soul Flame exists inside a network of Siddhar temples

#### Act 2: The Hunt (Chapters 6–12)
- Travels to Madurai, Thanjavur, Kodaikanal, Nilgiris
- Uncovers Iron Crown's 30-year infiltration of government and temples
- Unlocks Tiger, Snake, Wolf, Monkey forms
- Key betrayal: Kaviya is revealed as double agent

#### Act 3: The Reckoning (Chapters 13–18)
- Race to Rameswaram — gateway to the Siddhar Realm
- Kaali switches sides after learning Iron Crown plans to discard him
- Mythical forms unlocked (Yali, Garuda)
- Director Ramanathan achieves partial Soul Flame access — becomes Asura

#### Act 4: The Convergence (Chapters 19–22)
- Kanyakumari: Three-way conflict — Iron Crown, ancient Asura freed by misuse, Arul's allies
- Final choice determines which of three endings plays

### The Three Endings

**Ending A: The Guardian's Burden**
Arul seals the Soul Flame within himself permanently — gains full mythical power but can never live a normal life. Humanity is saved, Arul becomes the eternal Maruvargal guardian. *Bittersweet.*

**Ending B: The Sacrifice**
Arul destroys the Soul Flame, eliminating the threat forever — but Maruvargal lineage dies with it. Returns to ordinary life. *Melancholic but hopeful.*

**Ending C: The New Order**
Arul shares a controlled fragment of Soul Flame with trusted allies, creating a new circle of Maruvargal. Sets up franchise sequel. *Optimistic, sets up Season 2.*

---

## 5. WORLD DESIGN

### World Scale
- Explorable area: ~80 km² (comparable to Ghost of Tsushima)
- Seamless open world, no loading screens within regions
- Dynamic environment: weather, time-of-day, seasonal events

### Regions

#### 5.1 Chennai Neo City
**Theme:** Cyberpunk corporate espionage meets ancient temple undercity  
**Gameplay Focus:** Stealth, investigation, parkour, social engineering  
**Key Locations:**
- Neon-lit Marina Strip (public area, social hub)
- Iron Crown's Meridian Tower (Act 1 target)
- Ancient Kapaleeswara temple ruins beneath the metro system
- Marina Beach — open area, civilian density, escape mechanics

#### 5.2 Madurai
**Theme:** Living temple city with hidden magical infrastructure  
**Gameplay Focus:** Puzzle-solving, portal mechanics, aerial exploration  
**Key Locations:**
- Meenakshi Amman temple (massive, multi-level dungeon beneath)
- Thirumalai Nayakkar Mahal (enemy stronghold)
- Vaigai River — Snake form espionage routes

#### 5.3 Thanjavur
**Theme:** Lost Chola technology and ancient weapon caches  
**Gameplay Focus:** Archaeological investigation, puzzle dungeons  
**Key Locations:**
- Brihadeeswarar temple — hidden Siddhar laboratory beneath
- Chola ruins — Elephant form required for environmental puzzles
- Iron Crown excavation sites — active enemy zones

#### 5.4 Kodaikanal
**Theme:** Mystical forest refuge, creature sanctuary  
**Gameplay Focus:** Creature rescue, Wolf form tracking, nature traversal  
**Key Locations:**
- Kodai Lake — Naga Guardian territory
- Bear Shola Falls — hidden Maruvargal training grounds
- Pillar Rocks — Eagle form scouting hub

#### 5.5 Nilgiris
**Theme:** Enemy-controlled highland strongholds  
**Gameplay Focus:** Tiger combat, Wolf stealth, full assault missions  
**Key Locations:**
- Iron Crown Research Station (major mid-game raid)
- Mukurthi National Park — sanctuary for magical creatures
- Ooty surveillance tower — communications blackout mission

#### 5.6 Rameswaram
**Theme:** Ancient sea gateway, mystical crossroads  
**Gameplay Focus:** Underwater exploration, Naga form, ancient puzzles  
**Key Locations:**
- Pamban bridge — dramatic confrontation set piece
- Agnitheertham — sacred fire related to Soul Flame
- Adam's Bridge ruins — gateway to alternate realm

#### 5.7 Kanyakumari
**Theme:** Convergence of three seas, final battlefield  
**Gameplay Focus:** All forms combined, multi-phase boss arena  
**Key Locations:**
- Vivekananda Rock Memorial (endgame boss arena)
- Thiruvalluvar Statue (climactic aerial battle)
- Kumari Amman temple (final Soul Flame ceremony site)

### Dynamic World Systems

**Weather System:**
- Chennai: Monsoon cycles, cyclone warnings
- Kodaikanal/Nilgiris: Mist, fog, dense rain
- Rameswaram/Kanyakumari: Sea storms, calm dawn light

**Day/Night Effects:**
- Enemy patrol density changes
- Certain magical areas only activate at specific times
- Animal forms gain/lose effectiveness (Eagle at dawn, Wolf at midnight)

**Ecosystem:**
- Animals react to Arul's forms (Eagle scatters birds, Tiger causes herbivores to flee)
- Real-time wildlife interactions
- Poaching side-quest chains (Arul protects endangered species)

---

## 6. CHARACTER SYSTEM

### Human Form Capabilities

#### Parkour System
- Wall runs (up to 3 steps)
- Ledge grabs with inertia-aware recovery
- Brachiation (swinging from branches, ropes)
- Vault over obstacles
- Silent landing (crouch + hold)
- Pipe/gutter climbing in urban environments

#### Stealth Capabilities
- Cover-to-cover movement
- Corner peeking
- Distraction throwing (rocks, devices)
- Disguise system (steal enemy uniforms)
- Sound masking (move near environmental noise)

#### Investigation Tools
- Augmented vision (Siddhar-gifted sense, reveals hidden information)
- Photo evidence system (in-game camera)
- Tracking scent trails (activates Wolf form sense even in human form)
- Dialogue investigation trees

#### Human Combat
- 4-direction light/heavy attack system
- Parry window (tight, requires precision — Ghost of Tsushima inspired)
- Dodge with i-frames
- Environmental interaction (use furniture, throw objects)

---

## 7. SHAPESHIFTING SYSTEM

### Transformation Mechanics

**Shift Energy:** A resource that depletes during sustained transformation. Recharges through:
- Meditation spots (world anchors)
- Defeating enemies while in form
- Consuming Siddhar herbs (crafted items)
- Story-unlocked passive regeneration upgrades

**Transformation Speed:**
- Base: 2.0 seconds (cancelable into dodge)
- Mastery Level 3: 1.2 seconds
- Mastery Level 5 (max): 0.6 seconds (near-instant)

**Mid-Combat Switching:**
- Players can switch forms during combat with cooldown
- "Form Clash" mechanic: switching at the right moment triggers bonus effect
- Certain enemy types are weak/resistant to specific forms

### Animal Forms

#### Eagle (Shyena Rupa)
| Attribute | Value |
|-----------|-------|
| Unlock | Act 1, Chapter 1 (emergency) |
| Speed | Very High (aerial) |
| Combat | Low |
| Stealth | Medium (altitude-dependent) |
| Special | Telescopic vision, thermal detection, dive bombing |

**Abilities:**
- *Sky Eye:* Hold to enter slow-time aerial survey mode, tag enemies through rooftops
- *Talon Strike:* Dive bomb a single target, interrupt actions
- *Storm Rider:* Ride thermals for free flight bursts
- *Screech:* Distract/stun enemies in a radius

**Traversal:** Full 3D flight. Speed-height tradeoff. Cloud cover provides stealth.

---

#### Tiger (Puli Rupa)
| Attribute | Value |
|-----------|-------|
| Unlock | Act 2, Chapter 6 |
| Speed | Very High (ground) |
| Combat | Very High |
| Stealth | High (jungle/grass) |
| Special | Pounce, roar, drag, predator instinct |

**Abilities:**
- *Death Pounce:* Long-range leap to target, instant mount/pin
- *Tiger's Roar:* AoE fear effect — civilians flee, weak enemies rout
- *Predator Sense:* Heartbeat detection through walls (limited range)
- *Mangle:* Hold attack — brutal kill that drops enhanced loot

---

#### Snake (Naga Rupa)
| Attribute | Value |
|-----------|-------|
| Unlock | Act 2, Chapter 7 |
| Speed | Low |
| Combat | Medium (venom) |
| Stealth | Very High |
| Special | Through-walls movement, venom injection, constrict |

**Abilities:**
- *Shadow Slither:* Pass through ventilation shafts, pipes, under doors
- *Venom Spit:* Ranged blind/slow debuff on enemies
- *Constrict:* Grapple and incapacitate a target silently
- *Shed Skin:* Leave decoy that distracts enemies for 8 seconds

---

#### Monkey (Kapi Rupa)
| Attribute | Value |
|-----------|-------|
| Unlock | Act 2, Chapter 8 |
| Speed | High (traversal) |
| Combat | Low-Medium |
| Stealth | Low |
| Special | Extreme parkour, tool use, theft, social camouflage in temples |

**Abilities:**
- *Temple Jumper:* Super-agile traversal, triple jumps, wall-to-wall bouncing
- *Pickpocket:* Steal items, keycards, weapons from unaware NPCs
- *Chaos Throw:* Grab and throw any small environmental object
- *Blend In:* In sacred/temple zones, NPCs ignore monkey presence

---

#### Wolf (Ootai Rupa)
| Attribute | Value |
|-----------|-------|
| Unlock | Act 2, Chapter 9 |
| Speed | High (ground) |
| Combat | High |
| Stealth | Medium |
| Special | Pack call, scent tracking, howl communication |

**Abilities:**
- *Scent Trail:* Follow blood/scent trails to hidden objectives
- *Pack Howl:* Call 2 wild wolves to assist in combat (temporary)
- *Lunge Bite:* Interrupt enemy attacks with jaw clamp
- *Night Runner:* Speed and stealth bonuses during night cycle

---

#### Elephant (Yanai Rupa)
| Attribute | Value |
|-----------|-------|
| Unlock | Act 3, Chapter 13 |
| Speed | Low-Medium |
| Combat | Extreme |
| Stealth | None |
| Special | Environmental destruction, vehicle stopping, wall breaching |

**Abilities:**
- *Charge:* Unstoppable dash that destroys cover and launches enemies
- *Stomp:* Ground AoE shockwave
- *Trunk Grab:* Pick up and throw enemies or objects
- *Ancient Memory:* Temporary invulnerability (channeled, from mythological lore)

---

### Mythical Forms

#### Yali (Mythical Predator)
**Lore:** Part-lion, part-elephant — the guardian of Tamil temples  
**Unlock:** Act 3 — Thanjavur Siddhar ritual  
**Power Level:** Extremely High  

**Abilities:**
- *Warden's Fury:* Multi-hit ground shockwave chain
- *Guardian Aura:* Allies gain damage resistance while near Yali form
- *Devour Fear:* Consume an enemy's will — they fight for Arul temporarily
- *Stone Breaker:* Destroy otherwise indestructible obstacles

---

#### Garuda (Mythical Eagle-Being)
**Lore:** Divine bird-being, enemy of the Nagas, servant of cosmic order  
**Unlock:** Act 3 — Rameswaram ritual  
**Power Level:** Extremely High  

**Abilities:**
- *Lightning Dive:* Electrically charged dive bomb with AoE
- *Sacred Wind:* Dispel all magical effects in radius (removes enemy buffs, revives traps)
- *Naga Bane:* Bonus damage against serpentine enemies and Naga Guardian bosses
- *Celestial Sight:* See through all illusions and reveal hidden enemies/paths

---

#### Naga Guardian (Serpent Deity)
**Lore:** Ancient serpent protector of underground temples  
**Unlock:** Act 4 — Rameswaram underwater cavern  

**Abilities:**
- *Tsunami Call:* Massive water wave in all directions
- *Temple Bind:* Root all enemies in range with divine vines
- *Venom Cloud:* Persistent AoE damage zone
- *Ancient Shield:* Absorb any one lethal hit (cooldown 3 minutes)

---

#### Shadow Peacock (Mayil Rupa)
**Lore:** Murugan's celestial vahana — swift, deadly, illusionary  
**Unlock:** Act 4 — Kanyakumari sacred grove  

**Abilities:**
- *Mirror Dance:* Create 3 illusory copies that fight alongside
- *Divine Vel:* Ranged spear attack, pierces through multiple targets
- *Thousand Eyes:* Reveals all hidden enemies within 200m simultaneously
- *Transcendence:* Brief invulnerability + damage amplification

---

## 8. COMBAT SYSTEM

### Combat Philosophy
Combat should feel like *music* — rhythm, timing, escalation, and resolution. Each form has a distinct tempo.

### Universal Combat Mechanics

#### Attack System
- **Light Attack:** Fast, low damage, chainable (tap)
- **Heavy Attack:** Slow, high damage, breaks guard (hold)
- **Magical Strike:** Costs Shift Energy, form-specific (swipe + tap)
- **Combo System:** 3-5 hit strings unlock combo finishers

#### Defensive System
- **Parry:** Tight timing window (0.2s) — perfect parry stuns enemy, opens finisher
- **Dodge:** 0.5s i-frame window, direction-aware
- **Block:** Sustained guard, drains stamina
- **Roll Dodge:** Extended i-frame at cost of repositioning

#### Crowd Control
- **Stagger:** Enough hits break enemy stance, create openings
- **Launch:** Some attacks send enemies airborne for air combos
- **Ground Pound:** Follow-up on downed enemies

### Enemy Categories

| Tier | Examples | Behavior |
|------|----------|----------|
| **Grunt** | Iron Crown soldiers, thugs | Patrol, simple attacks, coordinate with nearby allies |
| **Specialist** | Snipers, hackers, shields | Unique mechanics, must be countered specifically |
| **Elite** | Augmented operatives | Multiple attacks, resistances, adaptive tactics |
| **Commander** | Unit leaders | Call reinforcements, direct subordinates |
| **Boss** | Named characters | Multi-phase, arena-specific mechanics |
| **Mythical Boss** | Asura forms, Corrupted creatures | Massive scale, form-specific weaknesses |

### Boss Design Philosophy
Each boss has 3 phases. Phase transitions involve:
1. Cutscene that reveals a new vulnerability
2. Environmental change (arena evolves)
3. New attack pattern introduction

**Example — Kaali (Act 2 Final Boss):**
- Phase 1: Augmented human — fast melee, shield bashes
- Phase 2: Stolen Tiger form — requires Snake or Wolf counter-form
- Phase 3: Corrupted hybrid — fire/ice hybrid, environmental hazards, dodge-heavy

---

## 9. STEALTH & ESPIONAGE SYSTEM

### Detection Framework
```
ENEMY STATE MACHINE:
Unaware → Suspicious → Alert → Combat → Search → Return
```

**Sound Propagation:**
- Human footsteps on stone: 8m radius
- Human footsteps on grass: 3m radius  
- Snake form slither: 1m radius
- Distraction rock throw: 15m attraction radius

**Vision Cones:**
- Standard enemy: 45° cone, 15m range
- Sniper: 15° cone, 60m range
- Camera: 30° cone, 25m range
- Detection quality degrades in fog/rain

**Awareness Levels:**
| Level | Indicator | Enemy Behavior |
|-------|-----------|---------------|
| 0 | None | Normal patrol |
| 1 | ? | Investigate sound/sight |
| 2 | ! | Move to last known position |
| 3 | !! | Active search, call friends |
| 4 | Combat | Full engagement |

### Disguise System
- Steal enemy uniforms (different tiers unlock different zones)
- Monkey form can steal keycards
- Suspicious actions raise disguise suspicion meter
- NPCs who know Arul personally will see through disguise

### Animal Form Infiltration
- Snake: Bypass locked doors, air vents, security grids
- Monkey: Blend in sacred temple spaces, steal from NPCs
- Eagle: Survey from altitude without triggering ground AI
- Wolf: Track scent to hidden objectives behind locked areas

---

## 10. AI ARCHITECTURE

### Three-Layer AI System

**Layer 1: Tactical AI (Individual)**
- Behavior Trees with reactive leaf nodes
- Covers: patrol, attack, dodge, retreat, use cover
- 60 Hz update rate

**Layer 2: Strategic AI (Group)**
- GOAP (Goal-Oriented Action Planning)
- Groups of 3–8 enemies coordinate
- Flanking, covering fire, fallback positions
- 10 Hz update rate

**Layer 3: Director AI (World)**
- Utility AI meta-layer
- Adjusts difficulty dynamically (DDA — Dynamic Difficulty Adjustment)
- Controls reinforcement calls, escape route closure, patrol density
- 1 Hz update rate

### AI Memory System
- Enemies remember Arul's last known form
- Information shared across patrol groups in range
- Communications disrupted if comms tower is destroyed (mission mechanic)

### Wildlife AI
- Animals react appropriately to Arul's forms
- Prey animals flee Tiger/Eagle
- Predator animals are neutral to Eagle, fearful of Elephant
- Wolf form can befriend wild wolves through howl ritual

---

## 11. EXPLORATION & TRAVERSAL

### Fast Travel
- Sacred Banyan Tree network — "Vayumarga" (air paths)
- Unlock by meditating at each tree
- 15-second cinematic transition (skippable after first view)

### Points of Interest
| Type | Count | Discovery |
|------|-------|-----------|
| Main Story Locations | 22 | Quest-marked |
| Side Quest Hubs | 40 | Exploration |
| Siddhar Shrines | 78 | Eagle scouting |
| Hidden Artifacts | 120 | Investigation sense |
| Magical Creatures | 35 | Wolf tracking |
| Iron Crown Caches | 60 | Intelligence gathering |

### Underwater Exploration
- Naga Guardian form required for deep zones
- Oxygen system in human form (limited)
- Unique underwater temples, puzzles, and lore

---

## 12. PROGRESSION & RPG SYSTEMS

### Experience System
- XP from: combat, exploration, quests, investigations, creature rescues
- Level cap: 50 (raises with content updates)
- Every level grants 1 Skill Point + 1 Form Mastery Token

### Skill Trees

#### Human Mastery Tree
```
COMBAT BRANCH:
Warrior's Rhythm → Parry Master → Counter Strike → Lethal Finisher
            ↓
        Iron Stance → Stamina Well → Unstoppable

STEALTH BRANCH:
Shadow Step → Silent Takedown → Ghost Walk → Phantom
        ↓
    Pickpocket → Social Engineer → Master of Disguise

PARKOUR BRANCH:
Freerunner → Wall Master → Aerial Hunter → Rooftop Ghost
        ↓
    Vault Strike → Dive Attack → Apex Predator Entry
```

#### Form Mastery Trees (per animal)
Each form has a 5-tier mastery tree:
- Tier 1: Unlock basic abilities
- Tier 2: Enhance base stats in form
- Tier 3: Cross-form synergies (e.g., Eagle vision carries to human form briefly)
- Tier 4: Unlock second special ability
- Tier 5: Unlock form-specific finisher + cosmetic aura

---

## 13. CRAFTING & ARTIFACTS

### Crafting Materials
- **Herbs:** Siddhar herbs found in forests — potions, Shift Energy items
- **Metals:** Chola artifacts, iron parts — weapons, tools
- **Crystals:** Soul Flame fragments — power upgrades
- **Feathers/Scales/Pelts:** Harvested (ethically, from dead enemies or natural finds) — equipment

### Artifact System
- 7 Major Siddhar Artifacts, each tied to a region
- Finding all 7 unlocks Shadow Peacock form
- Minor artifacts: weapon upgrades, passive buffs

---

## 14. INVESTIGATION SYSTEM

### Siddhar Sense
- Slow time, highlight interactive elements
- Reveals hidden passages, enemy positions, lore items
- Costs Shift Energy (encourages strategic use)

### Evidence Board
- In-game system accessible from menu
- Automatically populated as Arul discovers clues
- Player can manually connect threads to unlock deductions
- Correct deductions grant bonus XP and skip optional investigation steps

### Witness Interrogation
- Optional: Intimidate (Tiger presence), Persuade (dialogue), Bribe (currency), Spy (Snake form eavesdrop)

---

## 15. DIALOGUE & NARRATIVE SYSTEMS

### Dialogue Philosophy
- Branching dialogue with meaningful choices
- Tamil proverbs woven into conversation naturally
- NPC reactions to Arul's current form (NPCs fear Tiger form in human areas)

### Choice System
- Major choices tracked as "Dharma Points"
- Dharma influences NPC attitudes, faction relationships, and ending eligibility
- No "good/evil" binary — choices have complex consequences

### Cinematic System
- Key story moments use motion-captured, fully voiced cinematics
- Side quests use in-engine dialogue with animation
- Dynamic camera system adapts to environment

---

## 16. AUDIO DESIGN

### Music System

#### Instrument Palette
| Instrument | Usage Context |
|-----------|---------------|
| Nadaswaram | Boss encounters, major reveals |
| Thavil | Combat escalation, chase sequences |
| Veena | Meditation, emotional story moments |
| Udukkai | Stealth, tension building |
| Mridangam | Combat rhythm system cues |
| Kanjira | Light exploration, bird calls |
| Modern Orchestra | Epic set pieces, credits |
| Electronic Layers | Chennai Neo City, Iron Crown themes |

#### Adaptive Music System
- 4 intensity layers: Exploration → Tension → Combat → Climax
- Seamless transitions using horizontal re-sequencing
- Form-specific musical themes (Eagle: ascending strings, Tiger: low brass)

### Sound Design
- 3D spatial audio (HRTF-based)
- Form transformation: unique audio signature per form
- Environmental audio: temple acoustics, forest ambiance, sea waves
- Enemy VO: Tamil dialogue for Indian soldiers, English for Iron Crown agents

---

## 17. UI/UX DESIGN

### Design Language
**"Stone and Shadow"** — carved stone aesthetics with digital overlays

#### HUD Elements
- **Shift Energy Meter:** Stylized peacock feather — segments deplete and fill
- **Health:** Kolam pattern ring around the camera edge (subtle)
- **Detection Meter:** Appears only when relevant (situational HUD)
- **Minimap:** Off by default (exploration encouraged); activated by holding button
- **Active Quest Tracker:** Corner, minimal, Tamil-styled typography

#### Mobile-First Touch Design
- Left thumb: Movement joystick (auto-positioned)
- Right thumb: Attack, dodge (gesture-based)
- Swipe up: Transform (quick transform wheel)
- Double tap: Dodge/roll
- Two-finger hold: Siddhar Sense activation
- Pinch: Camera zoom (Eagle vision)

#### Menu System
- Pause menu: Stone tablet aesthetic
- Inventory: Artifact museum layout
- Map: Hand-drawn, illuminated manuscript style
- Skill Tree: Kolam pattern geometry

---

## 18. MULTIPLAYER & LIVE SERVICE

### Phase Roadmap

| Phase | Timeline | Features |
|-------|----------|----------|
| Phase 1 | Launch | Single-player story, social profile, achievements |
| Phase 2 | Month 3 | Friends, guilds, leaderboards, seasonal events |
| Phase 3 | Month 9 | Co-op missions (2-player synchronous) |
| Phase 4 | Month 18 | Shared world zones, 4-player raids |

### Seasonal Events
- **Pongal Festival (January):** Harvest-themed missions, Cow form costume, special Kolam puzzles
- **Tamil New Year (April):** New story chapter drops, double XP
- **Deepavali (October):** Night missions, firecracker combat tools, special Peacock skins
- **Chola War Event (August):** PvE raid — assault Iron Crown fortresses

### Guild System
- Create guilds (Kootams)
- Guild missions with cooperative objectives
- Guild leaderboards (regional + global)
- Guild cosmetics (banners, emblems)

---

## 19. MONETIZATION STRATEGY

### Philosophy: Cosmetic-Only, Never Pay-to-Win

### Revenue Streams

| Stream | Price Point | Contents |
|--------|-------------|----------|
| **Shadow Pass (Season)** | ₹299 / $4.99/month | 60-tier track, cosmetics, currency |
| **Character Skins** | ₹149–₹599 / $1.99–$7.99 | Alternate Arul outfits |
| **Animal Skins** | ₹99–₹499 / $1.49–$6.99 | Alternate form visuals (gold Tiger, white Eagle) |
| **Visual Effects** | ₹99–₹299 / $1.49–$3.99 | Transformation effects, aura effects |
| **Emotes** | ₹49–₹149 / $0.99–$1.99 | Social animations |
| **Name Plates** | ₹49–₹99 / $0.99–$1.49 | Profile customizations |

### Currency System
- **Vel Coins:** Premium currency (purchased)
- **Karma Points:** Earned in-game (unlimited, used for crafting)
- Vel Coins never directly purchase power — only cosmetics

### Anti-predatory Measures
- No loot boxes (individual item purchases only)
- No stamina gates or energy systems
- No gameplay locked behind payment
- Full story accessible to free players

---

## 20. ACCESSIBILITY

| Feature | Details |
|---------|---------|
| **Color Blind Mode** | Deuteranopia, Protanopia, Tritanopia presets + custom |
| **UI Scaling** | 75%–150% text and icon scaling |
| **Subtitle Options** | Size, background opacity, speaker name display |
| **Audio Cues** | Enemy detection + combat events have audio cues for hearing-impaired |
| **Control Remapping** | Full remapping on all platforms |
| **One-Handed Mode** | Simplified control scheme for mobile |
| **High Contrast Mode** | Enemy and objective highlights enhanced |
| **Auto-aim Assist** | Adjustable, 3 levels + full aim |
| **Simplified Combat** | Optional auto-parry, reduced enemy aggression |
| **Language** | 14 text languages, 3 full audio languages |

---

## 21. PERFORMANCE & PLATFORM TARGETS

### Mobile Targets

| Device Tier | Frame Rate | Resolution | Quality |
|-------------|-----------|------------|---------|
| High-end (iPhone 15 Pro, S24 Ultra) | 60 FPS | Native | Ultra |
| Mid-range (iPhone 13, A54) | 30–60 FPS | Dynamic | High |
| Budget (iPhone 11, A34) | 30 FPS | Scaled | Medium |

### Optimization Strategies
- GPU-driven rendering (Unity 6 Batch Renderer Groups)
- Dynamic resolution scaling (TAAU)
- LOD systems: 4 tiers, auto-scaled by GPU headroom
- Texture streaming with mip-bias tuning per device tier
- Animal forms use dedicated optimized rigs
- Occlusion culling: Baked for interiors, dynamic for open world

---

## 22. PRODUCTION MILESTONES

| Milestone | Timeline | Key Deliverables |
|-----------|----------|-----------------|
| **M0: Greenlight** | Month 0 | GDD approved, team formed, tech stack confirmed |
| **M1: Vertical Slice** | Month 4 | Chennai district playable, 1 boss, Eagle + Tiger forms |
| **M2: Alpha** | Month 10 | 3 regions, full combat, all animal forms, multiplayer stub |
| **M3: Beta** | Month 15 | Full campaign Acts 1–3, multiplayer Phase 1, store |
| **M4: Launch** | Month 18 | Full game, all 4 acts, all forms, live service active |
| **M5: Season 1** | Month 21 | Co-op missions, 2 new side quest chains, Pongal event |

---

*Document Version: 1.0 | Classification: Internal — Development Use Only*  
*Game Title: Maruvan: Shadow of the Siddhars*  
*Studio: [Studio Name TBD]*
