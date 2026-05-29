# Emberborn — Project Goals & Progress

> Automatically updated as goals are completed or discovered.
> Format: `[x]` = done, `[ ]` = pending.

---

## Phase 1: Project Foundation

- [x] Install Unity (LTS) and create a new 2D project
- [x] Initialize Git repository with Unity `.gitignore`
- [x] Establish folder structure: Scripts, Scenes, Art, Audio, Prefabs, Animations
- [ ] Configure project settings: resolution, aspect ratio, physics layers, tag definitions
- [ ] Select and import 2D physics/tilemap pipeline (Unity built-in Tilemap)

---

## Phase 2: Core Player System

- [ ] Create Player GameObject with Rigidbody2D and Collider2D
- [ ] Implement basic movement: left, right, float (modified gravity), down
- [ ] Implement Dash with cooldown
- [ ] Set up Animator Controller: idle, move, dash states
- [ ] Create PlayerController script as central input handler

---

## Phase 3: Fire Ability System

- [ ] Design AbilitySystem component to manage unlocked abilities
- [ ] Implement Ignite — interact with tagged Igniteable objects
- [ ] Implement Burn — destroy Burnable obstacles on contact
- [ ] Build interaction layer using Unity collision/trigger events

---

## Phase 4: Character Progression

- [ ] Define progression stages: Emberling → Flamekin → Infernal Guardian → Phoenix
- [ ] Create ProgressionManager to gate forms behind story milestones
- [ ] Set up stat scaling (health, damage, ability range) per form

---

## Phase 5: Level & World Design

- [ ] Build tileset pipeline for each world area (Ashen Forest first)
- [ ] Create a Scene per world area with SceneManager transitions
- [ ] Set up Cinemachine 2D camera with confiner
- [ ] Implement background parallax layers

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

## Discovered Goals

> Goals added during development that were not in the original plan.

- [ ] Write HANDOVER.md protocol and establish multi-AI workflow

---

## World Areas

| Area | Status |
|------|--------|
| Ashen Forest | Not started |
| Frozen Wastes | Not started |
| Sunken Forge | Not started |
| Hollow Volcano | Not started |
| Eternal Citadel | Not started |
