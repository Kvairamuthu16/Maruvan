# MARUVAN: Performance Optimization Strategy

## Target Specifications

| Device Tier | Target FPS | Resolution | Quality |
|------------|-----------|------------|---------|
| Ultra (iPhone 16 Pro, Snapdragon 8 Gen 4) | 60 FPS | Native/TAAU | Ultra |
| High (iPhone 14 Pro, S23) | 60 FPS | TAAU 85% | High |
| Mid (iPhone 13, A54) | 30-60 FPS | TAAU 75% | Medium |
| Low (iPhone 11, A34) | 30 FPS | TAAU 65% | Low |

---

## RENDERING OPTIMIZATION

### Unity 6 HDRP Mobile Settings

**GPU-Driven Rendering:**
- Batch Renderer Groups (BRG) for all dynamic objects
- GPU Resident Drawer enabled for static geometry
- Indirect draw calls to minimize CPU-GPU synchronization

**Dynamic Resolution:**
- Temporal Anti-Aliasing Upscaler (TAAU)
- DRS budget: 33ms frame budget managed dynamically
- Per-frame upscale target adjusted based on GPU utilization
- Min resolution: 55% for emergency situations

**Level of Detail (LOD):**
```
LOD 0: 0–15m  (Full quality, all details)
LOD 1: 15–30m (80% polygon count, reduced texture mips)
LOD 2: 30–60m (40% polygon count, HLOD groups)
LOD 3: 60m+   (Impostor billboards only)
CULL:  100m+  (Not rendered)
```

**Occlusion Culling:**
- Baked occlusion for indoor spaces (temples, buildings)
- Dynamic occlusion queries for large open areas
- Portal-based occlusion for multi-story buildings
- Frustum culling with temporal stability (no pop-in)

**Shadow System:**
- Cascaded Shadow Maps: 4 cascades (outdoor), 2 cascades (indoor)
- Shadow distance: 80m max, 40m for Mid tier
- Screen Space Shadows for close-range detail
- Shadow atlas: 4096×4096 Ultra, 2048×2048 Mid

**Lighting:**
- Probe Volume (APV) for dynamic objects in baked areas
- Screen Space Global Illumination (SSGI) on Ultra only
- Baked GI for all static geometry (Adaptive Probe Volumes)
- Volumetric Lighting: Enabled all tiers, step count varies

---

## MEMORY OPTIMIZATION

### Texture Memory Budget
| Tier | VRAM Budget | Max Texture Size |
|------|------------|-----------------|
| Ultra | 2.5 GB | 4K |
| High | 1.5 GB | 2K |
| Mid | 768 MB | 1K |
| Low | 384 MB | 512 |

**Texture Streaming:**
- Mip-bias per device tier: Ultra=0, High=-0.5, Mid=-1.5, Low=-2.5
- Async texture loading for all non-critical assets
- Texture arrays for repeated materials (grass, stone types)

**Asset Streaming:**
- Addressables for region-specific content
- Pre-load next region when player enters transition zone
- Asset pooling: Enemies, VFX, UI panels
- Memory budget: 800 MB RAM cap for game content (leaves OS headroom)

### Mesh Optimization
- Nanite equivalent via Unity 6 Mesh LOD with virtualized geometry for key props
- Triangle count per scene: Max 1M on screen Ultra, 500K Mid
- Cloth simulation: CPU-driven with LOD cutoff at 20m
- Animated characters: GPU instancing where 3+ same model on screen

---

## CPU OPTIMIZATION

### Threading Model
```
Main Thread:      Unity update loop, input, UI
Render Thread:    Command buffer submission
Job Threads:      Physics, AI behavior tree updates, LOD calculations
Background Pool:  Asset streaming, save operations, network
```

**AI Performance:**
- Behavior Tree updates throttled by distance:
  - 0–30m: 60Hz update (full)
  - 30–60m: 20Hz update (reduced)
  - 60m+: 5Hz update (minimal)
- Enemy pooling: 32 max active AI agents on screen
- NavMesh surface streaming per region chunk

**Physics:**
- Physics simulation: 30Hz fixed timestep
- Character controllers: Custom, not Rigidbody
- Ragdoll: Pooled, max 8 simultaneous
- Cloth: Disabled on Low tier

---

## FORM-SPECIFIC OPTIMIZATIONS

**Eagle Form:**
- Aerial camera requires larger view distance
- Stagger LOD transitions differently (altitude-based)
- Background fog increased to hide distant pop-in
- Ground NPCs use LOD 2/3 only when player is > 50m altitude

**Elephant Form:**
- Activates environmental destruction system
- Pre-bake destructible geometry physics
- Disable cloth simulation on all nearby NPCs

**Snake Form:**
- Tight spaces: Reduce shadow cascades to 1
- Water surface rendering simplified
- Vent/pipe geometry uses separate collision-only mesh

---

## NETWORK OPTIMIZATION

**Backend:**
- API responses compressed (Brotli)
- Progression data cached in Redis (5 minute TTL)
- Analytics batched and sent every 60 seconds
- Photon/custom relay for co-op: UDP with RUDP reliability layer

**Client:**
- Delta compression for world state syncing
- Client-side prediction for local player movement
- Interest management: Only sync entities within 100m

---

## BUILD PIPELINE

### Android
- IL2CPP always (for performance and obfuscation)
- ARM64 target
- Strip engine code: Aggressive
- Texture compression: ETC2 + ASTC fallback
- APK splitting by ABI
- Target API: Android 14+ (API 34)
- Min supported: Android 10 (API 29)

### iOS
- IL2CPP always
- Metal API
- Bitcode: Disabled
- Strip debug symbols: Release builds only
- Target OS: iOS 16.0+

---

## PROFILING CHECKPOINTS

### CI Integration
- Performance tests run on every main branch merge
- Benchmarks:
  - Chennai Marina scene: 60 FPS on iPhone 15 target
  - Combat scene (10 enemies): 30 FPS on iPhone 13 target
  - Transformation VFX: < 5ms spike
  - Save game: < 200ms (non-blocking)

### Weekly Lab Testing
- Physical device farm: 15 devices (5 tiers × 3 variants)
- Automated play session: 30 minutes each device
- Thermal monitoring: Max 44°C skin temperature target
- Battery drain: Max 15% per hour gameplay

---

## CRASH PREVENTION

- Exception handling: Try-catch on all external data parsing
- Memory pressure: OnLowMemory callback → immediate LOD downgrade + texture mip flush
- Thermal throttling detection: Reduce frame rate target proactively
- Watchdog timer: Detect ANR-like scenarios, save state before crash
- Crash reporting: Firebase Crashlytics + custom backend ingestion
