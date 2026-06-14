# MARUVAN: Shadow of the Siddhars
### Production-Ready Game Architecture v1.0

> *"The last shapeshifter of Tamil legend — transform, infiltrate, and decide the fate of humanity."*

---

## PROJECT OVERVIEW

**Genre:** Open-World Fantasy-Thriller Action RPG  
**Engine:** Unity 6 HDRP  
**Platforms:** Android, iOS (Primary) | PC, PlayStation, Xbox (Future)  
**Backend:** .NET 10, Azure AKS, PostgreSQL, Redis  
**Status:** Pre-Production Architecture Complete

---

## DELIVERABLES INDEX

### Game Design Documents
| Document | Path | Status |
|----------|------|--------|
| **Master GDD** | [docs/GDD.md](docs/GDD.md) | ✅ Complete |
| **Story: All 22 Chapters** | [docs/story/chapters.md](docs/story/chapters.md) | ✅ Complete |
| **Boss Designs (8 bosses)** | [docs/story/boss-designs.md](docs/story/boss-designs.md) | ✅ Complete |
| **Side Quests (15+ quests)** | [docs/story/side-quests.md](docs/story/side-quests.md) | ✅ Complete |
| **World Design (7 regions)** | [docs/world/world-design.md](docs/world/world-design.md) | ✅ Complete |
| **Skill Trees** | [docs/systems/skill-trees.md](docs/systems/skill-trees.md) | ✅ Complete |
| **AI Architecture** | [docs/systems/ai-architecture.md](docs/systems/ai-architecture.md) | ✅ Complete |
| **UI/UX Wireframes** | [docs/ui-ux/wireframes.md](docs/ui-ux/wireframes.md) | ✅ Complete |
| **Multiplayer Roadmap** | [docs/multiplayer/roadmap.md](docs/multiplayer/roadmap.md) | ✅ Complete |
| **Monetization Strategy** | [docs/monetization/strategy.md](docs/monetization/strategy.md) | ✅ Complete |
| **Production Milestones** | [docs/production/milestones.md](docs/production/milestones.md) | ✅ Complete |
| **Performance Optimization** | [docs/production/performance-optimization.md](docs/production/performance-optimization.md) | ✅ Complete |
| **Database Schema** | [docs/production/database-schema.sql](docs/production/database-schema.sql) | ✅ Complete |

### Unity 6 Source Code (C#)
| Script | Path | Description |
|--------|------|-------------|
| **GameManager** | [src/unity/Assets/Scripts/Core/GameManager.cs](src/unity/Assets/Scripts/Core/GameManager.cs) | Core singleton, state machine |
| **GameConfigSO** | [src/unity/Assets/Scripts/Core/GameConfigSO.cs](src/unity/Assets/Scripts/Core/GameConfigSO.cs) | Game configuration ScriptableObject |
| **PlayerController** | [src/unity/Assets/Scripts/Player/PlayerController.cs](src/unity/Assets/Scripts/Player/PlayerController.cs) | Movement, parkour, input |
| **PlayerStats** | [src/unity/Assets/Scripts/Player/PlayerStats.cs](src/unity/Assets/Scripts/Player/PlayerStats.cs) | Health, XP, leveling |
| **ShapeshiftingSystem** | [src/unity/Assets/Scripts/Shapeshifting/ShapeshiftingSystem.cs](src/unity/Assets/Scripts/Shapeshifting/ShapeshiftingSystem.cs) | Core transformation mechanic |
| **FormDefinition** | [src/unity/Assets/Scripts/Shapeshifting/FormDefinition.cs](src/unity/Assets/Scripts/Shapeshifting/FormDefinition.cs) | ScriptableObject per form |
| **CombatController** | [src/unity/Assets/Scripts/Combat/CombatController.cs](src/unity/Assets/Scripts/Combat/CombatController.cs) | Attack, parry, dodge, combos |
| **StealthSystem** | [src/unity/Assets/Scripts/Stealth/StealthSystem.cs](src/unity/Assets/Scripts/Stealth/StealthSystem.cs) | Detection, noise, disguise |
| **EnemyAIController** | [src/unity/Assets/Scripts/AI/EnemyAIController.cs](src/unity/Assets/Scripts/AI/EnemyAIController.cs) | Full enemy AI with behavior tree |
| **SpawnSystem** | [src/unity/Assets/Scripts/World/SpawnSystem.cs](src/unity/Assets/Scripts/World/SpawnSystem.cs) | Enemy spawning & reinforcements |
| **QuestSystem** | [src/unity/Assets/Scripts/Systems/QuestSystem.cs](src/unity/Assets/Scripts/Systems/QuestSystem.cs) | Quest state, objectives, Dharma |
| **SaveSystem** | [src/unity/Assets/Scripts/Systems/SaveSystem.cs](src/unity/Assets/Scripts/Systems/SaveSystem.cs) | JSON save/load, auto-save |
| **AudioManager** | [src/unity/Assets/Scripts/Audio/AudioManager.cs](src/unity/Assets/Scripts/Audio/AudioManager.cs) | Adaptive music, spatial audio |
| **UIManager** | [src/unity/Assets/Scripts/UI/UIManager.cs](src/unity/Assets/Scripts/UI/UIManager.cs) | HUD, menus, UI toolkit |
| **AnalyticsService** | [src/unity/Assets/Scripts/Analytics/AnalyticsService.cs](src/unity/Assets/Scripts/Analytics/AnalyticsService.cs) | Event tracking, session metrics |

### Backend Microservices (.NET 10)
| Service | Path | Responsibility |
|---------|------|---------------|
| **API Gateway** | [src/backend/src/Maruvan.ApiGateway](src/backend/src/Maruvan.ApiGateway) | YARP routing, auth, rate limiting |
| **Identity Service** | [src/backend/src/Maruvan.Identity](src/backend/src/Maruvan.Identity) | Auth, JWT, player accounts |
| **Progression Service** | [src/backend/src/Maruvan.Progression](src/backend/src/Maruvan.Progression) | XP, levels, forms, quests |
| **Social Service** | [src/backend/src/Maruvan.Social](src/backend/src/Maruvan.Social) | Guilds, friends, leaderboards |
| **Analytics Service** | [src/backend/src/Maruvan.Analytics](src/backend/src/Maruvan.Analytics) | Event ingestion, dashboards |
| **Game Session Service** | [src/backend/src/Maruvan.GameSession](src/backend/src/Maruvan.GameSession) | Multiplayer co-op sessions |
| **Shared Kernel** | [src/backend/src/Maruvan.SharedKernel](src/backend/src/Maruvan.SharedKernel) | Domain primitives, Result<T> |

### Infrastructure
| File | Path | Description |
|------|------|-------------|
| **CI/CD Pipeline** | [.github/workflows/ci-cd.yml](.github/workflows/ci-cd.yml) | Full GitHub Actions pipeline |
| **K8s Namespace** | [infrastructure/k8s/namespace.yaml](infrastructure/k8s/namespace.yaml) | Kubernetes namespaces |
| **Identity Deployment** | [infrastructure/k8s/identity-deployment.yaml](infrastructure/k8s/identity-deployment.yaml) | K8s deployment + HPA |
| **Terraform (Azure)** | [infrastructure/terraform/main.tf](infrastructure/terraform/main.tf) | AKS, PostgreSQL, Redis, ACR |

---

## ARCHITECTURE OVERVIEW

```
┌─────────────────────────────────────────────────────────────┐
│                        MOBILE CLIENT                        │
│              Unity 6 HDRP | C# | Input System              │
└──────────────────────────┬──────────────────────────────────┘
                           │ HTTPS / WebSocket
┌──────────────────────────▼──────────────────────────────────┐
│                       API GATEWAY                           │
│           YARP | JWT Auth | Rate Limiting | OTEL            │
└────┬─────────┬──────────┬──────────┬──────────┬────────────┘
     │         │          │          │          │
  Identity  Progression  Social  Analytics  GameSession
     │         │          │          │          │
┌────▼─────────▼──────────▼──────────▼──────────▼────────────┐
│                    AZURE INFRASTRUCTURE                     │
│  AKS (K8s) | PostgreSQL Flex | Redis | Service Bus | CDN   │
└─────────────────────────────────────────────────────────────┘
```

---

## GAMEPLAY SYSTEM DIAGRAM

```
PlayerController
  ├── ShapeshiftingSystem ──→ 10 Forms (6 animal + 4 mythical)
  │         └── FormDefinition (ScriptableObject per form)
  ├── CombatController ──→ Combo, Parry, Dodge, Finisher
  ├── StealthSystem ──→ Detection, Noise, Disguise
  └── PlayerStats ──→ HP, Stamina, XP, Level

GameManager (State Machine)
  ├── QuestSystem ──→ Quests, Dharma, Flags
  ├── SaveSystem ──→ JSON save/load
  ├── AudioManager ──→ Adaptive music (Thavil/Nadaswaram/Veena)
  ├── UIManager ──→ Situational HUD, Tamil UI
  └── AnalyticsService ──→ Events, Session tracking

EnemyAIController
  ├── Behavior Tree (Tactical — 60Hz)
  ├── Blackboard (Shared memory per enemy)
  └── GOAP (Strategic — 10Hz group coordination)

SpawnSystem ──→ Group spawning, Reinforcements
```

---

## TECHNOLOGY STACK

| Layer | Technology |
|-------|-----------|
| Game Engine | Unity 6 LTS (HDRP) |
| Game Language | C# 12 |
| Input System | Unity New Input System |
| UI Framework | Unity UI Toolkit |
| Backend Runtime | .NET 10 (ASP.NET Core) |
| API Routing | YARP Reverse Proxy |
| ORM | Entity Framework Core |
| CQRS | MediatR |
| Validation | FluentValidation |
| Database | Azure PostgreSQL Flexible Server (v16) |
| Cache | Azure Redis Cache |
| Messaging | Azure Service Bus |
| Container Orchestration | Azure Kubernetes Service |
| Container Registry | Azure Container Registry |
| Monitoring | Application Insights + OpenTelemetry |
| CI/CD | GitHub Actions |
| IaC | Terraform |

---

## STORY SUMMARY

Arul Varman, 24, discovers he's the last Maruvargal — shapeshifters who guarded an ancient Tamil power called the Soul Flame. When his grandfather is assassinated by the Iron Crown syndicate, Arul must transform into animals and mythical creatures, journey across Tamil Nadu, and stop Iron Crown from weaponizing the Soul Flame to create shapeshifting armies.

**22 chapters. 3 endings. 7 regions. 10 playable forms. 40+ hours.**

---

## CULTURAL COMMITMENTS

- **Tamil language:** Primary audio, all UI has Tamil text
- **Tamil mythology:** Authentically researched Siddhar traditions, Chola history, regional folklore
- **Music:** Nadaswaram, Thavil, Veena, Udukkai mixed with modern orchestration
- **Architecture:** All temple designs based on real Tamil Nadu architecture
- **No stereotypes:** Tamil culture presented with pride and nuance
- **Consultation:** Tamil historians, musicians, and cultural advisors on staff

---

## PRODUCTION CONTACT

- **Repository:** Private — Development Team Only
- **Engine License:** Unity 6 Enterprise
- **Backend Infrastructure:** Azure (Production + Staging)
- **Analytics:** Custom + Firebase Crashlytics
