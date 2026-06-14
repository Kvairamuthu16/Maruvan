# MARUVAN: Production Milestones & Studio Roadmap

## Team Structure

### Core Departments

| Department | Head Count | Key Roles |
|------------|-----------|-----------|
| Game Design | 8 | Lead Designer, Level Designer ×3, Systems Designer ×2, Narrative Designer ×2 |
| Programming | 14 | Lead Programmer, Gameplay Engineers ×4, AI Engineer ×2, Network Engineer ×2, Backend Engineers ×3, DevOps ×2 |
| Art | 18 | Art Director, 3D Artists ×6, Environment Artists ×4, UI Artist ×2, Character Artists ×3, VFX Artist ×2 |
| Animation | 6 | Lead Animator, Character Animators ×3, Technical Animator, Mocap Director |
| Audio | 4 | Audio Director, Sound Designer ×2, Composer (Tamil specialist) |
| Production | 4 | Studio Head, Project Manager, QA Lead, Producer |
| Marketing | 4 | Marketing Lead, Community Manager, Localization Manager, PR |
| **Total** | **58** | |

---

## MILESTONE 0: GREENLIGHT (Month 0)
**Duration:** Weeks 1–4  
**Goal:** Full alignment on vision, tech, and budget before hiring begins

### Deliverables
- [x] Game Design Document v1.0 (this document)
- [ ] Technical Architecture Document approved
- [ ] Unity 6 licenses procured
- [ ] Azure subscription configured (AKS, PostgreSQL, Redis, Service Bus)
- [ ] Core team hired (Lead Designer, Lead Programmer, Art Director)
- [ ] Development environment setup (GitHub, CI/CD skeleton, Unity Hub)
- [ ] IP registration and trademark filing
- [ ] Budget finalized: ₹18–22 crore (~$2.2–2.7M USD) target for Alpha

---

## MILESTONE 1: VERTICAL SLICE (Month 4)
**Duration:** Months 1–4  
**Goal:** Playable demonstration of core game feel for investor/publisher review

### Scope
- 1 region: Chennai Neo City (20% of full district)
- Forms playable: Human, Eagle, Tiger
- 1 main mission (Meridian Tower infiltration from Chapter 3)
- 1 boss fight (Cobra Unit 7 + minor encounter with Vrushaba)
- Core systems: Movement, Combat, Stealth, Shapeshifting
- Placeholder art (some final art mixed in)
- 2 side areas to explore

### Technical Gate-checks
- Unity 6 HDRP running stably on target devices
- 30 FPS stable on mid-range mobile (iPhone 13)
- Input latency ≤ 16ms
- Transformation system complete and functional
- Enemy AI behavior trees operational

### Team Adds by Month 4
- 3 Level Designers
- 4 Gameplay Programmers
- 3 Environment Artists
- 2 Character Artists
- Lead Animator + 2 Animators
- Audio Director + Sound Designer

---

## MILESTONE 2: ALPHA (Month 10)
**Duration:** Months 5–10  
**Goal:** Full playable game skeleton — all systems functional, all content in rough state

### Scope
- 3 fully explorable regions: Chennai, Madurai, Thanjavur
- All 6 animal forms playable and functional
- Acts 1 and 2 fully playable (Chapters 1–12)
- All core systems: Quests, Save/Load, Dialogue, Investigation, Crafting
- Basic UI complete (not final)
- Sound design 50% complete
- Multiplayer stub: Profile, friends, basic leaderboard

### Technical Gate-checks
- Backend microservices deployed to staging (AKS)
- Save/load working end-to-end
- CI/CD pipeline green for all services
- Device compatibility testing: 20+ devices

### Content Targets
- 15 main missions playable
- 10 side quests
- 5 boss encounters
- 40 points of interest discoverable
- 3,000 lines of voiced dialogue

---

## MILESTONE 3: BETA (Month 15)
**Duration:** Months 11–15  
**Goal:** Content-complete, polish phase begins

### Scope
- All 7 regions fully explorable
- All 4 acts complete (Chapters 1–22)
- All forms including mythical (Yali, Garuda, Naga Guardian, Shadow Peacock)
- All 40+ side quests
- All 35 creature encounters
- Final audio: Full soundtrack, all VO
- Final art: All environments, characters, VFX
- Live service Phase 1: Social, achievements, leaderboards
- Store system: Season Pass, cosmetics
- Three endings all functional

### QA Focus Areas
- Full regression test suite
- Localization QA (14 languages)
- Device compatibility (100+ devices tested)
- Performance profiling: Achieve targets for all device tiers
- Anti-cheat validation
- Economy balance review

### External Beta
- Closed Beta: 5,000 players (invite-only, NDA)
- India-focused: Tamil Nadu, urban metros priority
- 2 weeks of data collection
- Crash analytics, balance adjustments

---

## MILESTONE 4: GOLD / LAUNCH (Month 18)
**Duration:** Month 16–18 (polish and certification)

### Final Checks
- All critical bugs resolved
- Apple App Store submission and review
- Google Play submission and review
- Server capacity validated: 100k DAU target for launch week
- CDN configured for 14 markets
- Analytics dashboards live
- Community channels active (Discord, Reddit, YouTube, Instagram)
- Press kit ready
- Launch trailer approved

### Launch Day Operations
- 24/7 ops team for launch week
- Rollback plan ready if critical issue detected
- Hotfix process under 2 hours for P0 bugs

---

## POST-LAUNCH MILESTONES

### Month 21: Season 2 Launch
- Co-op Operations (Phase 3 multiplayer)
- 2 new side quest chains
- Pongal Festival event
- Balance patches based on 90-day data

### Month 24: Season 3 Launch
- Roguelite "Siddhar's Trial" mode
- 1 new Siddhar Shrine region expansion (minor area)
- New cosmetic lines: 2 animal skin sets
- PC Beta launch (via Steam Early Access)

### Month 30: Console Development Begins
- PlayStation 5 port scoping
- Xbox Series X/S port scoping
- PC full launch (out of Early Access)

---

## RISK REGISTER

| Risk | Likelihood | Impact | Mitigation |
|------|-----------|--------|------------|
| Unity HDRP mobile performance | Medium | High | Early tech spike Month 1; fallback plan to custom URP |
| Animation mocap delays | Medium | Medium | Start mocap Month 5; procedural animation as fallback |
| App Store rejection | Low | High | Follow guidelines strictly; review checklist from launch -8 weeks |
| Server overload at launch | Medium | High | Auto-scaling configured; load tested to 500k DAU |
| Key talent departure | Low | High | Knowledge sharing enforced; documentation mandated |
| Scope creep | High | Medium | Feature lock at Month 12 (Beta start); change process required |
| Competitor release | Low | Medium | Unique Tamil identity is defensible; accelerate story content |

---

## BUDGET ALLOCATION (Approximate)

| Category | % | Notes |
|----------|---|-------|
| Personnel | 62% | Salaries for 18-month development |
| Art & Asset Production | 15% | Outsourced asset packs, mocap |
| Technology | 8% | Licenses, cloud, tools |
| Marketing & PR | 8% | Trailer production, campaign |
| QA & Testing | 4% | Device lab, external QA firm |
| Legal & Business | 3% | IP, contracts, store fees |

---

## SUCCESS METRICS (Year 1 Targets)

| Metric | Target |
|--------|--------|
| Downloads at Month 1 | 500k |
| Day 1 Retention | ≥ 40% |
| Day 7 Retention | ≥ 25% |
| Day 30 Retention | ≥ 15% |
| ARPU (Monthly) | ₹45 / $0.60 |
| Story Completion Rate | ≥ 35% |
| Form Usage (non-human) | ≥ 60% of sessions |
| Average Session Length | ≥ 28 minutes |
| App Store Rating | ≥ 4.4 stars |
