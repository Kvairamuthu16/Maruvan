# MARUVAN: AI Architecture Design Document

## Overview

Maruvan's AI operates on three hierarchical layers that communicate bidirectionally. The architecture is designed to be computationally efficient on mobile while producing intelligent, believable behavior.

```
┌───────────────────────────────────────────────────────────────────┐
│                    DIRECTOR AI (World Layer)                       │
│  Utility AI — manages global threat level, pacing, DDA           │
│  Update: 1 Hz                                                     │
└────────────────────────┬──────────────────────────────────────────┘
                         │ signals threat level, event triggers
┌────────────────────────▼──────────────────────────────────────────┐
│                  STRATEGIC AI (Group Layer)                        │
│  GOAP — manages enemy squads, coordinates flanking, calls         │
│  Update: 10 Hz                                                    │
└────────────────────────┬──────────────────────────────────────────┘
                         │ issues orders to individuals
┌────────────────────────▼──────────────────────────────────────────┐
│                  TACTICAL AI (Individual Layer)                    │
│  Behavior Trees — handles individual enemy decisions              │
│  Update: 60 Hz (nearby) → 5 Hz (distant)                         │
└───────────────────────────────────────────────────────────────────┘
```

---

## BEHAVIOR TREE ARCHITECTURE

### Core Node Types

```csharp
// Base node interface
public abstract class BTNode
{
    public abstract BTStatus Tick(Blackboard bb);
}

// Composite nodes
public class Sequence  : BTComposite { }  // AND — all must succeed
public class Selector  : BTComposite { }  // OR  — first success wins
public class Parallel  : BTComposite { }  // concurrent execution

// Decorator nodes
public class Inverter  : BTDecorator { }  // flip result
public class Repeater  : BTDecorator { }  // repeat N times
public class Cooldown  : BTDecorator { }  // time-gate

// Leaf nodes (action/condition)
public class ConditionNode : BTNode { }
public class ActionNode    : BTNode { }
```

### Standard Enemy Behavior Tree

```
ROOT (Selector)
├── [DEAD?] → Die()
├── [COMBAT STATE] (Sequence)
│   ├── HasTarget?
│   ├── (Selector)
│   │   ├── InAttackRange? → Attack()
│   │   ├── LineOfSight? → MoveTo(Target)
│   │   └── MoveToLastKnown()
│   └── UpdateLastKnownPosition()
├── [ALERT STATE] (Sequence)
│   ├── Suspicion >= 100?
│   ├── AlertAllies()
│   └── (Selector)
│       ├── LineOfSight? → TransitionToCombat()
│       └── MoveToLastKnown() → StartSearch()
├── [INVESTIGATE STATE] (Sequence)
│   ├── Suspicion >= 25?
│   ├── MoveToInterestPoint()
│   └── LookAround(3s) → DecaySuspicion()
└── [PATROL STATE] (Sequence)
    ├── GetNextPatrolPoint()
    ├── MoveTo(PatrolPoint)
    └── Wait(PatrolWaitTime)
```

---

## BLACKBOARD SYSTEM

The Blackboard is a shared data store per AI agent. All behavior tree nodes read/write from it.

```csharp
public class Blackboard
{
    // Perception
    public Transform Player { get; set; }
    public bool HasLineOfSight { get; set; }
    public Vector3 LastKnownPlayerPos { get; set; }
    public AnimalForm LastSeenPlayerForm { get; set; }
    public float SuspicionLevel { get; set; }
    public float AlertCooldown { get; set; }
    
    // Self state
    public float CurrentHealth { get; set; }
    public bool IsLockedDown { get; set; }
    public bool HasCover { get; set; }
    public Vector3 CoverPosition { get; set; }
    
    // Group state (written by Strategic AI)
    public AIGroupOrder CurrentOrder { get; set; }
    public Vector3 FlankingTarget { get; set; }
    public bool ShouldRetreat { get; set; }
    public bool IsPointman { get; set; }
    
    // Memory
    public float TimePlayerInSight { get; set; }
    public int PlayerAttackCount { get; set; }
    public List<string> RecentPlayerActions { get; set; }
}
```

---

## GOAP (Goal-Oriented Action Planning) — Group Layer

### Goals (Priority-ordered)
1. **Survive** (self-preservation)
2. **Capture/Eliminate Threat** (combat objective)
3. **Protect Asset** (guard objective)
4. **Search and Clear** (post-combat)
5. **Patrol Perimeter** (idle)

### Actions (with preconditions and effects)

| Action | Preconditions | Effects | Cost |
|--------|--------------|---------|------|
| Flank Left | GroupSize≥2, PlayerKnown | FlankPositionReached | 2 |
| Suppress | HasAmmo, LineOfSight | PlayerSuppressed | 1 |
| Advance | PlayerSuppressed or Cover | CloserToPlayer | 2 |
| CallBackup | RadioAvailable | ReinforcementsArriving | 3 |
| Retreat | Health<30% | SafeDistance | 1 |
| ThrowGrenade | HasGrenade, Player>5m | PlayerDisplaced | 2 |
| HoldPosition | Cover, WaitForFlank | Holding | 1 |

### Example GOAP Plan (Eliminate Threat with 3 agents)
```
Goal: Player eliminated
Plan:
  Agent1: HoldPosition (suppress player)
  Agent2: Flank Left
  Agent3: CallBackup
  → (backup arrives)
  Agent1: Advance
  Agent2: Advance (flanked position)
  Agent3: ThrowGrenade
```

---

## DYNAMIC DIFFICULTY ADJUSTMENT (DDA)

### Director AI monitors:
- Player deaths per hour
- Average combat duration
- Form variety usage (punishes single-form reliance)
- Mission completion times
- Suspicion triggers per stealth section

### Adjustment Parameters (invisible to player)
```
if (PlayerDeathsLastHour > 3):
    EnemyDamage *= 0.85
    PatrolGaps += 20%
    ParryWindowBonus += 0.05s

if (PlayerDeathsLastHour == 0 && PlayTime > 4h):
    EnemyAggression += 15%
    SquadCoordination += 1 tier
    AddEliteToNextEncounter()

if (StealthMissionsAvoided > 3):
    ForceStealthSection = true (corridor design)
    
if (SingleFormUsageRate > 80%):
    AddFormWeaknessEnemy = true (counters overused form)
```

---

## WILDLIFE AI

### Behavior Rules

| Encounter | Eagle | Tiger | Snake | Monkey | Wolf | Elephant |
|-----------|-------|-------|-------|--------|------|----------|
| Deer | Flee | Flee | Flee | Flee | Flee | Ignore |
| Birds | Scatter | Ignore | Ignore | Chase | Ignore | Ignore |
| Wild wolf | Approach | Flee | Flee | Flee | Pack greeting | Flee |
| Wild elephant | Ignore | Flee | Flee | Ignore | Flee | Greet |
| Bear | Flee | Standoff | Flee | Flee | Flee | Flee |

### Pack Communication (Wolf Specific)
```
WolfPackBehavior:
  LeadWolf → AlphaHowl → PackGathers(15s)
  Player Wolf Howl → WolvesWithin300m → Respond?
    If answered: PackFollows for 5 minutes
    If no response: Area has no wolf pack
    
  Pack combat coordination:
    - 1 wolf: Harass/distract
    - 2 wolves: Pincer
    - 3+ wolves: Full pack assault, some bite-and-hold
```

---

## CREATURE AI (Magical)

### Makara
- Peaceful unless harmed
- Recognizes Maruvargal medallion → submissive/friendly
- Water-bound: Stays within 50m of large water bodies
- Health: 3× standard, immune to animal forms (only human can interact peacefully)

### Naga (non-boss)
- Territorial — attacks anything in underground temple zones
- Responds to Snake form: Neutral, then friendly after Rameswaram ritual
- Coordinated attack with tunneling (appears from ground in multiple spots)

### Magical Elephant (Haunted of Thanjavur)
- Hostile due to Iron Crown trauma
- Responds to Elephant form: Calms slightly
- Music stimulus: Wolf hearing + specific tone sequence → fully calm
- Cannot be killed (story protection)

---

## NPC CIVILIAN AI

### Civilian States
```
Default → Aware (player in animal form) → Fleeing → (safe distance) → Calling police
                                                     
Tiger/Elephant/Yali → immediate panic flee, scatter in all directions
Eagle/Garuda → civilians point upward, some take photos (non-hostile)
Snake → civilians run from ground, alert others
Monkey → civilians watch, some try to shoo away
Human → completely normal interaction
```

### Social Reaction System
- NPCs remember form used in their vicinity
- If Arul uses Tiger in public, that area has heightened police patrols for 10 minutes
- Merchants refuse to trade if player is in animal form
- Temple priests in sacred zones treat Monkey form as tolerated (sacred animal)

---

## ANIMATION INTEGRATION

### Behavior → Animation Bridge
```csharp
public class AIAnimationBridge : MonoBehaviour
{
    // Called by BT leaf nodes
    public void SetMovementSpeed(float speed) { /* nav agent → animator */ }
    public void TriggerAttack(string attackId) { /* attack animation */ }
    public void SetAwarenessTier(int tier) { /* idle pose changes */ }
    public void PlayReaction(string reactionId) { /* surprise, fear, etc. */ }
}
```

### Motion Matching
- Locomotion uses motion matching for organic, natural movement
- Patrol animations vary by time-of-day (alert soldiers = more rigid posture at night)
- Injury animations: Enemies limp below 30% HP, cover differently

---

## ANTI-CHEESE SYSTEMS

### Tunnel Vision Prevention
- If player stays in same spot > 20s, enemies gain bonus detection
- Guaranteed flank attempt if player stays in cover > 30s

### Form Abuse Prevention
- Eagle form: Enemies can call helicopters/drones after sustained aerial dominance
- Snake form: After 3 vent-route uses in same mission, guards place grates
- Tiger form: High-value enemies have tranq snipers after first Tiger combat

### Cheese Memory
- Enemy reports feed into Director AI
- If player uses same tactic 3× in sequence: introduce counter at attempt 4
