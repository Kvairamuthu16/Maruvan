# MARUVAN: Multiplayer & Live Service Roadmap

## Design Principle
Multiplayer must **never** compromise the single-player story experience. 
All multiplayer features are additive, not extractive.

---

## PHASE 1: SOCIAL FOUNDATION (Launch — Month 0)

### Features
- **Player Profile:** Avatar, display name, form showcase, achievement gallery
- **Friend System:** Add friends by username/ID, send/receive requests
- **Achievement System:** 150+ achievements across story, combat, exploration, social
- **Leaderboards (Async):**
  - Weekly: Most enemies defeated
  - Weekly: Fastest story chapter completion
  - All-time: Total form transformations
  - Regional: Per-country leaderboards

### Technical Implementation
- REST API for friend management (Maruvan.Social service)
- Redis sorted sets for leaderboard storage
- WebSocket for real-time friend status (online/offline/in-quest)
- Profile data served from CDN for load reduction

---

## PHASE 2: GUILD SYSTEM (Month 3)

### Kootam (Guild) System
- Create or join a Kootam (up to 30 members)
- Kootam emblem (customizable)
- Kootam Hall: Shared social space accessible from any hub
- Kootam XP: Members contribute XP from quests; Kootam levels up (1–30)
- Kootam Levels unlock: More member slots, exclusive cosmetics, better event rewards

### Guild Missions (Async Co-op)
- Daily and weekly guild objectives
- Members independently complete their portion
- Combined progress tracked on guild board
- Examples:
  - "Total Snake form infiltrations this week: 0/500"
  - "Defeat Iron Crown commanders: 0/100"
  - Completion rewards distributed to all participating members

### Seasonal Guild Events
- Competitive: Guild vs. guild leaderboards
- Rankings reset monthly
- Top 3 guilds get exclusive cosmetic banners

### Technical Implementation
- Guild state stored in PostgreSQL (social schema)
- Mission progress via event-sourced messages (Azure Service Bus)
- Kootam Hall implemented as a separate scene loaded over existing region

---

## PHASE 3: CO-OP MISSIONS (Month 9)

### Design Philosophy
Co-op does not allow players into the main story campaign with a partner.
Instead, co-op has dedicated "Maruvargal Operations" — parallel missions that assume both players are active Maruvargal.

### Co-op Structure
- 2-player synchronous co-op
- Each player plays as a different form variant of the same character (cosmetically)
- OR: One player as Arul, one as Kaali (post-main-story unlock)

### Operation Types

#### Raid Operations (30–45 minutes)
- Large Iron Crown compounds requiring coordinated assault
- Split objectives: Player A takes comms, Player B takes power grid
- Rendezvous moments: Both forms required simultaneously for specific mechanics
- Example: "Operation Nilgiris Storm" — assault Iron Crown Research Station 7

#### Extraction Operations (20–30 minutes)
- Timed missions: Extract a target from a fortified location
- One player infiltrates (Snake/Monkey preferred), one player provides overwatch (Eagle preferred)
- Communication system: In-game ping system for coordination without voice required

#### Creature Rescue (20–25 minutes)
- Free multiple magical creatures simultaneously across a wide area
- Each player coordinates different capture zones
- Reunion mechanic: Both players must be present at extraction for full reward

### Technical Architecture
- Relay-based P2P with dedicated server fallback
- State authority: Server-authoritative for position, health, enemy state
- Latency tolerance: Lag compensation up to 150ms for combat
- Session: Private (friends only) or public matchmaking
- Region-based matchmaking: India, SEA, Europe, Americas

---

## PHASE 4: SHARED WORLD (Month 18)

### World Events
- Scheduled global events visible to all players in same region instance
- Examples:
  - "Iron Crown Convoy Attack" — 8 players intercept a convoy across a highway
  - "Creature Stampede" — magical creatures are fleeing from a forest fire; players guide them
  - "Ancient Awakening" — a Siddhar shrine activates; players race to protect it from Iron Crown

### Shared World Zones
- Dedicated "Maruvargal Sanctuary" hub where players can:
  - Show off cosmetics (up to 20 players visible simultaneously)
  - Trade crafting materials
  - Access co-op mission boards
  - Watch replays of other players' impressive form combos

### Roguelite Mode: "The Siddhar's Trial"
- 4-player co-op dungeon
- Procedurally generated from modular temple rooms
- Weekly rotating modifiers (enemy types, hazards)
- 5 bosses in sequence
- Time-limited rewards
- No story spoilers — set in a parallel mythological time

---

## LIVE SERVICE CALENDAR

### Season Structure
- Season length: 3 months
- Each season has a narrative theme (expands world lore)
- Season Pass: 60 tiers, cosmetic only

### Year 1 Season Plan

| Season | Theme | Key Features |
|--------|-------|-------------|
| S1 (Launch) | "The Awakening" | Story campaign, Phase 1 social |
| S2 (Month 3) | "Chola's Shadow" | Guild system, Thanjavur lore expansion, Pongal event |
| S3 (Month 6) | "Monsoon War" | New side quest chain, seasonal raid, Tamil New Year event |
| S4 (Month 9) | "The Sea's Memory" | Co-op operations, Rameswaram expansion content |
| S5 (Month 12) | "Sacred Flame" | New mythical creature encounters, Deepavali event |
| S6 (Month 15) | "Iron and Gold" | Chola War event, new Iron Crown faction variant |
| S7 (Month 18) | "The New Maruvargal" | Shared world launch, Kanyakumari expansion |

### Festival Events (Always Free)

**Pongal Festival (January)**
- 2-week event
- New quest: "The Harvest Guardian" — protect crop fields from Iron Crown
- Reward: Pongal-themed Arul outfit (traditional vest + dhoti)
- Time-limited: Cow form cosmetic (appears to be a cow to village NPCs)
- Kolam pattern decoration on all hub areas

**Tamil New Year / Puthandu (April)**
- Week-long event
- New story vignette with Siddha Vayu (10 minutes)
- Double XP weekend
- Exclusive Puthandu medallion (visual effect on Maruvargal medallion)

**Deepavali (October)**
- 3-week event
- Night-only missions with special lighting effects
- Firecracker weapon (distraction tool, beautifully visual)
- Shadow Peacock — Deepavali color variant (fire red/gold)

**Karthigai Deepam (November)**
- 2-week event
- Lantern festival lighting across all regions
- Fire-related side quests (protect sacred flames from Iron Crown)
- Reward: Flame aura for any form

---

## ANTI-TOXICITY SYSTEMS

- **Auto-mute:** Repeated report triggers temporary communication mute
- **No text chat in co-op:** Ping-based communication only (no harassment vectors)
- **Guild moderation tools:** Guild leaders can remove members, mute, promote
- **Safe Harbor mode:** New players (first 10 hours) placed in protected matchmaking pools
- **Report system:** In-game reports reviewed by moderation team + AI filter

---

## ANTI-CHEAT ARCHITECTURE

- **Server-authoritative:** All damage calculations, position validation, and form state managed server-side
- **Anomaly detection:** Statistical analysis of impossible damage values, movement speeds, kill rates
- **BattlEye-style integration:** Kernel-level optional for PC/console release
- **Mobile:** Device fingerprinting, jailbreak/root detection, memory reading detection
- **Economy:** Server-side validation of all currency transactions; client can never award itself currency

---

*See also: GDD.md (Live Events section), backend architecture for technical implementation*
