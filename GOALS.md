# Emberborn — Project Goals & Progress

> Automatically updated as goals are completed or discovered.
> Format: `[x]` = done, `[ ]` = pending.

---

## Phase 1: Project Foundation

- [x] Create HANDOVER.md and establish multi-AI workflow protocol
- [x] Initialize Git repository with Unity `.gitignore`
- [x] Establish folder structure: Scripts, Scenes, Art, Audio, Prefabs, Animations
- [x] Install Unity (LTS) and create a new 2D project
- [x] Configure project settings: resolution, aspect ratio, physics layers, tag definitions
- [x] Select and import 2D physics/tilemap pipeline (Unity built-in Tilemap)

---

## Phase 2: Core Player System

- [x] Create Player GameObject with Rigidbody2D and Collider2D
- [x] Implement basic movement: left, right, float (modified gravity), down
- [x] Implement Dash with cooldown
- [x] Set up Animator Controller: idle, move, dash states
- [x] Create PlayerController script as central input handler
- [x] Implement Jump — grounded upward impulse, distinct from float

---

## Phase 3: Fire Ability System

- [x] Design AbilitySystem component to manage unlocked abilities
- [x] Implement Ignite — interact with tagged Igniteable objects
- [x] Implement Burn — destroy Burnable obstacles on contact
- [x] Build interaction layer using Unity collision/trigger events

---

## Phase 4: Character Progression

- [x] Define progression stages: Emberling → Flamekin → Infernal Guardian → The Undying / Ashwalker
- [x] Create ProgressionManager to gate forms behind story milestones
- [x] Set up stat scaling (health, damage, ability range) per form

---

## Phase 5: Level & World Design

> Tile standard: 32×32px sprites at 32 PPU — 1 Unity unit per tile.
> World architecture: additive scene loading over a persistent GameCore scene.
> Implementation files for 5A/5B have been added; Unity Editor import/play-mode verification is pending because batchmode was blocked by an open Editor instance.

### 5A — Infrastructure
- [ ] Create SaveManager — JSON save/load (checkpoint position, milestone, fragments, burned barriers, moral score)
- [ ] Create GameCore.unity — persistent scene (Player, Managers, Camera, UI)
- [ ] Create SceneLoader — additive load/unload with fade transition
- [ ] Create SceneTransitionTrigger, SpawnPoint, CheckpointTrigger, FlameFragmentPickup
- [ ] Set up Cinemachine 2D camera with per-room CameraConfiner
- [ ] Implement background parallax layers (3 layers: far, mid, near)

### 5B — Ashen Forest Pipeline (3 rooms)
- [ ] Room 1: player spawn, parallax background, transition to Room 2
- [ ] Room 2: Burn-gated barrier (persistent burn state), transitions both directions
- [ ] Room 3: Flame Fragment collectible, Checkpoint, dead end — validates full pipeline end-to-end

---

## Phase 6: Enemy & Combat System

- [ ] Create base Enemy class with patrol, detect, and attack FSM
- [ ] Implement HealthComponent shared by player and enemies
- [ ] Build hitbox/hurtbox system using Physics2D layers
- [ ] Design first enemy type for Ashen Forest

---

## Phase 7: Puzzle & Interaction Elements

- [ ] Implement Torch — lights when Ignited, unlocks paths
- [ ] Implement IceBarrier — melts on fire contact (Frozen Wastes)
- [ ] Implement Machinery trigger/power nodes (Sunken Forge)
- [ ] Build NPCEscort component for escort missions

---

## Phase 8: UI & HUD

- [ ] Design HUD: health bar, ability cooldowns, current form display
- [ ] Create pause menu and settings panel
- [ ] Build dialogue system for NPC conversations

---

## Phase 9: Audio

- [ ] Set up Unity Audio Mixer: Music, SFX, Ambient channels
- [ ] Source/create fire-themed SFX and ambient tracks per area
- [ ] Integrate audio triggers on abilities, hits, and environmental events

---

## Phase 10: Boss Encounters

- [ ] Design BossController base class with phase transitions
- [ ] Build one boss per major world area
- [ ] Implement Flame Fragment inventory and progress tracker

---

## Phase 11: Story & Endings

- [ ] Build StoryManager to track flags (discoveries, NPCs, fragments)
- [ ] Implement the three-ending final choice scene
- [ ] Add cutscene support (Timeline or scripted coroutines)

---

## Phase 12: Polish & Release

- [ ] Profile and optimise (object pooling for particles and enemies)
- [ ] Build settings: resolution, fullscreen, audio levels
- [ ] Playtest each area end-to-end
- [ ] Export build for target platform(s)

---

## World Areas

| Area | Status |
|------|--------|
| Ashen Forest | Pipeline scenes added — verification pending |
| Frozen Wastes | Not started |
| Sunken Forge | Not started |
| Hollow Volcano | Not started |
| Eternal Citadel | Not started |
