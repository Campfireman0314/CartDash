# Cart Dash Development Infrastructure Blueprint

Status: planning baseline  
Last updated: 2026-08-04
Scope: infrastructure for gameplay, graphics, animation, audio, UI, persistence,
authoring, testing, and production. This document does not set final balance values
or replace an experience-slice contract.

> **Clean-slate notice:** Section 2 records an earlier prototype repository snapshot from 2026-07-29. All prior demos, greybox scenes, gameplay/audio scaffolding scripts, tests, and placeholder assets have been removed so the project can restart cleanly from `docs/story/`, `docs/design/`, and the bare Godot 4.6 + C# + FMOD shell. Any references below to earlier scenes or scripts are historical planning context, not current dependencies.

## 1. Source Boundary

This blueprint uses four labels so that an early engineering choice does not silently
become story canon.

| Label | Meaning |
| --- | --- |
| Confirmed | Stated in the story foundation, storyboard, world-model notes, or accepted scripts. |
| Current | Behavior or content observed in the repository today. |
| Proposed | An engineering direction to test and revise. |
| Open | A decision that still needs design, technical, or production evidence. |

Confirmed constraints that all infrastructure must preserve:

- The primary view is close over the shoulder. Information must be available from the
  player's position, phone, memory, or believable street cues.
- The cart joins livelihood, inventory, mobility, vulnerability, and public identity.
  It is not merely a vehicle or an equipment menu.
- Confirmed city-management presence ends trading and begins evacuation. Officers and
  official vehicles must be visually identifiable; a disguised inspection loop is not
  part of the fiction.
- Choices leave material or social residue. Loss changes later life instead of simply
  resetting the encounter.
- The game models circumstances and survival strategies, not personality, morality,
  or four hidden ending scores.
- Vehicle upgrades exchange constraints. A larger cart may increase capacity while
  worsening turning, concealment, stopping distance, or evacuation time.
- Visual and audio feedback must read from the same authoritative gameplay state.

## 2. Current Repository Reality

| Area | Current evidence | Consequence for planning |
| --- | --- | --- |
| Engine | Godot 4.6.1 Mono, C#, .NET 8, Jolt Physics, Forward Plus/D3D12 | Keep runtime architecture native to Godot scenes, Resources, signals, and C#. |
| Project identity | `project.godot` currently names the application `CardDash` while the repository and assembly use `CartDash` | Normalize product, assembly, export, and save identifiers in Phase 0 before public builds create compatibility baggage. |
| Entry point | `scene/EscapeDemoCopy_01.tscn` | Treat the current main scene as a prototype, not the campaign shell. |
| Player | Humanoid movement, dash, and an E-key knockdown pulse | Character locomotion can provide test data; the attack-like verb conflicts with the intended vendor fantasy. |
| Enforcement | Officers always chase; a spawner creates repeating waves | Useful only as pursuit stress-test material. It is not the final patrol model. |
| Pressure | `HeatSystem` exposes an abstract integer | Replace with legible world conditions and incident records; do not promote it into a morality or wanted meter. |
| Crowd | Random navigation agents | Navigation basics may be characterized, but production crowds need schedules, roles, destinations, and readable reactions. |
| Camera | `CameraDirector` includes reusable camera direction work | Characterize and retain behind an explicit camera-profile contract. |
| Street traversal | `SqueezeZone` supports constrained passage | Characterize and retain as a candidate for cart-width and crowd-pressure interactions. |
| UI | Debug power/cooldown HUD | Keep debug-only; no production UI contract exists yet. |
| Content | Large Kenney vehicle, character, city, and food GLB set | Suitable for blockout. Asset provenance and a custom-art replacement policy are still required. |
| Audio | Godot FMOD extension is enabled and autoloaded | Integration exists, but no authored project/banks are present and editor loading is currently unhealthy. |
| Tests | No automated test harness or checked-in runtime evidence | Phase 0 must establish smoke tests, deterministic fixtures, and capture conventions. |
| Project files | `CartDash.csproj` and `CartDash.sln` are currently untracked | Decide and document whether generated C# project files are source-controlled. |

The current build compiles with zero errors. Existing warnings include nullable-context
and deprecated editor API usage. A headless editor check also exposed a stray temporary
FMOD DLL and a missing `Master.strings.bank`; FMOD integrity is therefore a Phase 0
blocker, not a later content-polish task.

## 3. Architecture Principles

1. **One authoritative owner per state.** Other systems observe or request changes;
   they do not keep shadow copies of money, inventory, exposure, time, or relationships.
2. **Definitions are data; runtime state is explicit.** Tunable item, recipe, cart,
   customer, district, camera, animation, and audio definitions live in typed Godot
   `Resource` assets. Mutable campaign state is stored separately and versioned.
3. **Scenes compose behavior.** A street scene places geometry, anchors, schedules, and
   encounters. It does not own the only copy of campaign truth.
4. **Consequences are observable before they are summarized.** Use queues, stains,
   missing stock, damaged wheels, changed greetings, empty pitches, phone messages, and
   patrol behavior before adding HUD meters.
5. **Prototypes remain disposable.** Production scenes and namespaces must not depend
   on `EscapeDemoCopy_01.tscn`, wave spawning, the knockdown pulse, or debug HUD.
6. **Cross-discipline cues share state.** Graphics, animation, FMOD, haptics, and UI
   subscribe to named transitions from the same owner.
7. **Failures persist by design.** Confiscation, spoilage, debt, damage, and social
   consequences change the continuing campaign. Normal mode still permits deliberate
   rollback to an earlier authored safe state; persistence describes simulation after
   the player accepts and continues from an outcome, not a ban on reloading.
8. **Build vertical evidence early.** Each milestone ends with a playable capture,
   state inspection, performance result, and automated check where practical.

## 4. Proposed Runtime Shape

```text
Boot
  -> AppRoot
       -> SceneFlowService
       -> SaveService
       -> InputService
       -> AudioBridge
       -> DebugService (development builds only)
       -> CampaignSession
            -> persistent CampaignState
            -> current DayState
            -> loaded StreetScene
                 -> PlayerVendor
                 -> VendorCart
                 -> StreetDirector
                 -> CrowdDirector
                 -> EnforcementDirector
                 -> PresentationDirector
```

Only true cross-scene services should be autoloads. `CampaignSession` owns the current
run and is injected or explicitly resolved from `AppRoot`; individual pedestrians,
stalls, and minigames must not become global singletons.

### State ownership

| State | Authoritative owner | Lifetime | Saved | Typical observers |
| --- | --- | --- | --- | --- |
| `CampaignState` | `CampaignSession` | Whole playthrough | Yes | scene flow, chapter logic, save UI |
| `DayState` | `CampaignSession` | One playable day | Yes at checkpoints | clock, schedule, weather, chapter beats |
| `CartState` | `VendorCart` while loaded; campaign snapshot while unloaded | Persistent | Yes | physics, animation, inventory, audio, repair shop |
| `EconomyState` | `EconomyService` within session | Persistent | Yes | orders, purchasing, phone, end-of-day ledger |
| `InventoryState` | Inventory domain attached to cart/storage | Persistent | Yes | cooking, spoilage, loadout, residue visuals |
| `RelationshipLedger` | Social domain within session | Persistent | Yes | dialogue, help/refusal, customer behavior |
| `KnowledgeEvidenceState` | Campaign knowledge domain | Persistent | Yes | phone, available choices, remembered warnings |
| `WorldResidueState` | Campaign world-state domain | Persistent | Yes | street dressing, missing vendors, damage, notices |
| Exposure observations | `EnforcementDirector` for the loaded street | Encounter/day | Selected incidents | patrol AI, vendor reactions, cue presentation |
| Interaction state | Interacting actor or station | Seconds | No | animation, camera, input prompts, audio |

These state objects may contain several real-world variables, but they must not be
collapsed into a single goodness, recklessness, personality, route, or ending score.

### Commands, events, and time

- Player intent enters domains as commands such as `BeginSetup`, `AddIngredient`,
  `AcceptOrder`, `PackCart`, or `PushCart`; presentation code never edits state directly.
- State owners publish past-tense events such as `OrderAccepted`, `IngredientSpoiled`,
  `OfficialPresenceConfirmed`, or `WheelDamaged` with stable payloads.
- A single `GameClock` defines authored time. Real-time timers are reserved for tactile
  actions; schedules and freshness use game time so pause, save, and fast-forward remain
  coherent.
- Event history is selective. Save consequences and incident records, not every frame or
  every transient animation event.

## 5. Infrastructure Domains

### 5.1 Boot, scene flow, and configuration

- Add a minimal boot scene that validates content, initializes services, loads or starts
  a campaign, and transitions through a loading boundary into a street.
- Define explicit modes: boot, front end, loading, in-day play, phone/pause, day result,
  and chapter transition.
- Use typed configuration Resources for platform, debug, graphics, input, and content
  catalogs. Development overrides must be visibly marked and excluded from release.
- Provide a graceful error screen for missing banks, corrupt saves, or invalid content
  rather than allowing null-reference cascades.

### 5.2 Save, campaign, and migration

- Save a small versioned DTO graph rather than serializing scene nodes.
- Use stable string IDs for definitions and actors. Resolve IDs through validated
  catalogs on load.
- Write atomically to a temporary file, validate, then replace the previous save. Keep
  one recoverable backup and a human-readable development dump.
- Maintain a chapter-start checkpoint, several rotating safe-state autosaves during a
  playable day, and suspend/resume outside atomic sequences.
- Disable new saves during dialogue, incidents, and pursuits. Allow the player to load
  an earlier safe state deliberately and undo a consequence; never autosave immediately
  after a loss in a way that traps the player there.
- Add an unlocked Cinema Mode campaign policy that compresses routine play to an
  approximately two-hour continuous run with no saving, suspension, or rewinding. Keep
  its save namespace and menu explanation distinct from normal campaign play.
- Add migrations from the first public playtest build onward, plus fixtures for old and
  malformed saves.

### 5.3 Cart, locomotion, and physical upgrades

- Make `VendorCart` a production entity with a physical controller, cargo attachment
  points, interaction anchors, damage components, presentation hooks, and `CartState`.
- Separate player locomotion from push/ride/work modes through a movement state machine.
- Define upgrade Resources by trade-offs: capacity, mass, width, turning radius,
  acceleration, braking, range, setup time, noise, and repairability.
- Keep physics values readable in world units and validate cart clearance against street
  traversal fixtures. Camera collision and animation contacts must be tested together.
- Persist damage and dirt as both functional state and visual/audio residue.

### 5.4 Cooking, inventory, orders, and economy

- Define ingredients, freshness rules, recipes, tools, cooking steps, products, prices,
  and substitutions as Resources with stable IDs.
- Build cooking as composable stations and timed state transitions, not a single opaque
  minigame. The first recipe should support preparation, heat, assembly, serving, and
  cleanup with recoverable mistakes.
- Inventory tracks quantity, container/location, acquisition time, freshness state, and
  reservations for accepted orders. Avoid per-item simulation where batches suffice.
- Orders have customer, requested product, patience, price agreement, preparation state,
  and outcome. Queue behavior and vehicle obstruction must be world-readable.
- Economy records cash movement by reason. The end-of-day view explains what happened
  without grading the player's character.

### 5.5 Exposure, enforcement, and incidents

- Replace abstract heat with observations grounded in time, place, obstruction,
  complaints, confirmed official presence, escape readiness, and recorded incidents.
- `EnforcementDirector` owns patrol schedules and confirmed-presence transitions for the
  loaded district. It must not infer omniscient knowledge from off-camera actors.
- An official sighting has a single transition contract: trading closes, active orders
  are interrupted, vendors react, pack-up becomes available, and presentation systems
  receive the same event.
- Incident records persist specific consequences such as warning, damage, lost stock,
  confiscation, confrontation, or escaped-with-cost. They are not points on a wanted bar.
- Authoring tools must visualize patrol paths, sight lines, recognition latency, cart
  escape routes, and evidence available from the player's camera.

### 5.6 Street society, roles, and knowledge

- Give authored actors stable identities and schedule/role definitions. Background crowds
  can use pooled archetypes, but named vendors and story-critical customers cannot.
- Relationships record concrete history: transactions, kept promises, obstruction,
  shared warnings, assistance, conflict, and witnessed incidents.
- Knowledge is distinct from relationship. Knowing a patrol pattern or repair-shop offer
  does not imply affection, and affection does not grant unseen information.
- NPC responses should consume public world state and their own believable observations.
  Bystanders do not volunteer warnings merely to serve the player.
- Crowd density, queue shape, luxury-car impatience, vendor pack-up, and flight behavior
  are coordinated by street roles rather than independent random wandering.

### 5.7 Camera and presentation

- Preserve close over-the-shoulder framing through data-driven camera profiles for walk,
  push, ride, cook, converse, phone, pack-up, chase, and authored transitions.
- Retain player look control unless a short authored shot has an explicit dramatic need.
  Blends must communicate changes without hiding immediate danger or interaction targets.
- Provide collision, cart-width framing, shoulder swap, motion reduction, field-of-view,
  and sensitivity settings from the start of production.
- Parameterize camera shake, chase compression, vertex jitter, texture warping,
  dithering, and low-resolution presentation independently even while final
  motion-comfort options remain open.
- Treat the Chapter 1 wind-borne title transition as an authored sequence using the same
  camera and time-of-day systems, not a one-off replacement scene.

### 5.8 Graphics, environment, and performance

- Treat `art-audio-direction-bible.md` as the canonical presentation target: ordinary
  fictionalized Hangzhou technology-park morphology, strongly faceted low-poly assets,
  reduced photographic surfaces, controlled PSX-like artifacts, crisp UI, poor public
  night lighting, and cart-bulb working islands without neon.
- Establish a blockout kit, collision conventions, scale reference, material library,
  lighting profiles, decal/residue system, and level-of-detail policy before bespoke art.
- Separate static district geometry, dynamic props, interactables, crowd spawn/schedule
  anchors, navigation, lighting, and cinematic anchors into predictable scene layers.
- Build visual state binders for stock on the cart, cooking progress, dirt, damage,
  official identity, shop closure, notices, weather, and time of day.
- Use GPU instancing or multimesh for repeated street dressing and pooled actors for
  background crowds. Profile shadows, transparency, skinning, navigation, and draw calls
  on the target low-spec machine.
- Create an asset manifest containing source, license, modification status, scale,
  collision, LOD, and replacement intent under
  `../production/provenance-and-contributor-policy.md`. Kenney assets remain blockout
  material until the project deliberately adopts or replaces them.
- Measure budgets against a 2019-era Legion Y7000P-class laptop with an
  i7-9700H-class CPU, GTX 1650, and 16 GB RAM. The provisional output target is
  1920x1080 at a mandatory 60 FPS; the crowded Chapter 6 storm escape is the worst-case
  benchmark. Derive memory, loading, crowd, shadow, transparency, and animation budgets
  from profiling rather than guesswork.

### 5.9 Animation and interaction contacts

- Standardize a humanoid skeleton/import profile and animation naming before producing a
  large library.
- Use an `AnimationTree` locomotion graph plus explicit action states for push, ride,
  cook, serve, receive payment, use phone, pack, brace, stumble, and recover.
- Interactions use authored anchors for hands, feet, tools, food, cart handles, seats, and
  customer exchange points. Root motion policy must be explicit per action.
- Cart and cooking contacts use IK or constrained targets only where they improve contact;
  animation events request sound/VFX but never own gameplay completion.
- Add debug views for skeleton compatibility, root motion, foot sliding, hand offsets,
  state transitions, and interrupted interactions.

### 5.10 Audio and FMOD

- Repair and pin the Godot-FMOD integration first. Remove the temporary-DLL failure mode,
  document compatible versions, and make bank validation part of startup and CI.
- Keep the FMOD Studio project in a defined source location or document its external
  ownership. Generated banks go to a stable import path with `Master.bank` and
  `Master.strings.bank` validated together.
- Use a typed `AudioBridge` that maps authoritative events and state to FMOD events,
  parameters, snapshots, buses, and VCAs. Gameplay code does not scatter string paths.
- Establish naming for cart mechanics, cooking, crowds, traffic, weather, phone, music,
  and enforcement. Required parameters include only states with defined owners and
  transition semantics.
- Prioritize diegetic telegraphy: identifiable official vehicles, cart rattles, burner
  state, nearby vendors packing, crowd thinning, and interruption. Silence or reduced
  layers may be authored as feedback, not generic mood decoration.
- Provide profiler captures, missing-event validation, voice limits, platform codecs,
  loudness targets, accessibility mixes, and a temporary-audio replacement register.
- Support the canonical four voice layers: complete Chinese narrative performance,
  intelligible semantic barks, restrained syllabic routine voices, and indistinct crowd
  speech. Text localization remains separate from the single Chinese voice language.

### 5.11 Phone, UI, input, accessibility, and localization

- UI reads domain view-models and sends commands; it does not become an alternative owner
  of money, stock, time, or order state.
- Use the phone for believable messages, group orders, map knowledge, family contact, and
  repair-shop access. Notifications obey game time and known information.
- Keep the HUD quiet: contextual interaction, held item/order state, and urgent physical
  constraints only. Put accounting details in the phone or end-of-day ledger.
- Define action-based keyboard and mouse input with complete gameplay and menu
  rebinding, conflict detection, hold/toggle alternatives, sensitivity, inversion, and
  synchronized prompt glyphs. Controller support is not part of the initial platform
  commitment.
- Preserve one fixed tuned experience. Accessibility assists do not change endings,
  achievements, completion, or unlocks and must never be described as difficulty modes.
- Subtitle every meaningful spoken line, identify speakers without color-only coding,
  caption important non-speech cues with direction where relevant, and provide a visual
  equivalent for every gameplay-critical audio cue.
- Keep directional and state-assistance UI disabled by default and available through an
  accessibility toggle. It may expose only information the protagonist could currently
  perceive, never hidden patrol logic.
- Provide separate master, dialogue, effects, ambience, music, and interface/phone mix
  controls plus adjustable speech ducking.
- Present a spoiler-light content notice before first play and keep it accessible from
  the main menu, covering financial distress, threatened livelihood, enforcement, and
  physical confrontation without listing character outcomes.
- Store all player-facing text behind stable localization keys. Chinese is the source
  and only voiced language. Simplified Chinese, English, Russian, and Japanese are the
  planned text, UI, and subtitle targets. Translation must preserve role, region, and
  register rather than flattening every speaker into standard formal speech.

### 5.12 Authoring, diagnostics, and content validation

- Provide editor inspectors and gizmos for cart clearances, interaction anchors, queues,
  customer destinations, vendor pitches, patrol routes, sight lines, schedules, cameras,
  occlusion, and audio zones.
- Add validators for duplicate/missing IDs, broken Resource references, invalid recipes,
  impossible schedules, unlocalized text, missing animation states, missing FMOD events,
  and save-incompatible definition changes.
- Development overlays should expose state ownership and reasons: current cart mode,
  reservations, freshness, schedule phase, observation source, patrol state, NPC role,
  camera profile, FMOD parameters, and frame-time categories.
- A deterministic developer menu may jump to a day, beat, cart loadout, time, weather,
  and incident fixture. It must be disabled in release exports.

### 5.13 Tests, CI, and evidence

- Unit-test pure rules: freshness, recipes, pricing, capacity, upgrade trade-offs,
  relationship entries, incident transitions, save migration, and schedule evaluation.
- Add headless scene smoke tests for boot, campaign start, street load, one sale, save/load,
  official sighting, evacuation, and chapter transition.
- Maintain deterministic fixtures for a basic cart, one pancake recipe, one customer,
  one vendor pitch, and one patrol route.
- CI gates: C# build, content validation, tests, headless import/startup, export smoke test,
  and Markdown/link checks. A broken FMOD extension or missing bank must fail clearly.
- Capture evidence at distinct desktop aspect ratios and the target low-spec profile.
  Record input trace, save before/after, state overlay, frame-time capture, and FMOD
  profiler evidence for milestone builds.

## 6. Proposed Repository Layout

Names below are proposals; migrate incrementally rather than moving the whole prototype
at once.

```text
CartDash/
  assets/
    art/{blockout,characters,carts,city,food,vfx}/
    audio/{banks,source-register}/
    animation/{clips,graphs,profiles}/
    ui/{fonts,icons,themes}/
  data/
    catalogs/
    carts/
    characters/
    districts/
    economy/
    items/
    recipes/
    schedules/
    presentation/{camera,audio,lighting}/
  scene/
    app/{Boot,AppRoot}/
    campaign/
    characters/
    carts/
    interactions/
    streets/
    ui/
    prototypes/escape_demo/
    tests/fixtures/
  scripts/
    app/
    campaign/
    domains/{cart,cooking,economy,enforcement,inventory,social,time}/
    gameplay/{actors,interactions,presentation}/
    infrastructure/{audio,input,persistence}/
    ui/
    tools/{editor,validation,debug}/
  tests/{unit,integration,fixtures}/
  docs/
    architecture/
    design/
    experience/
    production/
    story/
```

Dependencies point inward: scenes and adapters depend on domain contracts; domains do
not depend on concrete UI, FMOD event paths, imported meshes, or chapter scenes.

## 7. Prototype Disposition

| Existing element | Disposition | Required evidence before reuse |
| --- | --- | --- |
| `CameraDirector.cs` | Retain and characterize | Camera collision, blends, shoulder framing, cart modes, interruption behavior, and aspect-ratio captures |
| `SqueezeZone.cs` | Retain and characterize | Player/cart width behavior, crowd interaction, physics stability, and authored debug visualization |
| `CrowdAgent3D.cs` | Reuse navigation ideas only | Deterministic destinations, pooling cost, role/schedule integration, and reaction ownership |
| `Player3D.cs` | Mine locomotion values; replace as production actor | State-machine separation, cart contacts, keyboard/mouse rebinding, animation and camera contracts |
| `EscapeDemoCopy_01.tscn` | Isolate under prototypes | Production boot and campaign scenes have no dependency on it |
| `AttackArea3D.cs` | Prototype-only | No dependency from production input or player actor |
| `Officer3D.cs` | Prototype-only pursuit reference | Production enforcement uses patrol/observation/confirmation states and identifiable uniforms |
| `OfficerSpawner.cs` | Prototype-only stress tool | Production scenes use authored schedules and explicit test fixtures |
| `HeatSystem.cs` | Do not promote | Replacement demonstrates concrete exposure observations and incident residue |
| `TestPlayerHUD.cs` | Debug-only | Production UI reads view-models and contains no power/cooldown assumptions |

## 8. Milestones and Exit Gates

### Phase 0: Repository and toolchain health

Deliver build instructions, normalized project/export identity, project-file policy,
dependency/version manifest, asset license manifest, fixed FMOD editor loading and bank
workflow, content-validator shell, test runner, CI baseline, and a clean headless startup.

Exit gate: a fresh checkout can build, import, run the smoke scene, load validated silent
or test banks, execute tests, and produce an export without relying on an unexplained
local file. Current warnings are fixed or explicitly accepted with owners.

### Phase 1: A cart in an empty street

Deliver production boot/session flow, one vendor actor, one cart, walk/push/park modes,
camera profiles, collisions, basic damage/dirt residue, input rebinding foundation, and
save/load of cart position and condition.

Exit gate: the player can leave a start point, push and park the cart through measured
street clearances, recover from collision, save/load, and hear/see consistent cart state
at target frame time.

### Phase 2: Make and sell one egg pancake

Deliver the first ingredient catalog, freshness, inventory, cooking stations, one recipe,
one customer/order/queue, payment, cleanup, end-of-day ledger, interaction animations,
and matching FMOD/VFX state cues.

Exit gate: a deterministic test and a human playthrough can buy/load ingredients, cook,
make a recoverable mistake, serve, receive money, spoil stock, close, and reload with no
state disagreement.

### Phase 3: Street society and phone

Deliver named actor identity, roles, schedules, vendor pitches, concrete relationship and
knowledge records, customer archetypes, group-order messaging, repair-shop equipment
offers, crowd pooling, and phone UI.

Exit gate: the same transaction or obstruction produces different believable later
responses based on witnessed history, while knowledge and relationship remain distinct.

### Phase 4: First patrol vertical slice

Implement the existing `first-patrol` experience package on production systems: authored
patrol, perceivable confirmation, synchronized pack-up transition, interrupted orders,
vendor reactions, evacuation, incident residue, camera, identifiable visuals, and FMOD.

Exit gate: all slice traceability and gate documents pass; visual and audio cues agree
with authoritative enforcement state; the sequence works at multiple aspect ratios and
persists its outcome after reload.

### Phase 5: Complete Chapter 1 day

Deliver dawn setup, morning trade, black-screen/time transition, title shot, night street,
all required actors, first official appearance, day close, and chapter consequence data.

Exit gate: the chapter can be played from new campaign to next-day checkpoint without
developer intervention, missing canonical actors, dead-end states, or content-only hacks.

### Phase 6: Chapter production pipeline

Scale the validated systems to Chapters 2-7 with reusable beat/schedule tooling, content
validation, localization workflow, animation/audio batching, save migrations, regression
fixtures, and review captures.

Exit gate: a new bounded story beat can move through experience slice, data authoring,
implementation, automated validation, and review build without creating a new framework.

### Phase 7: Release readiness

Complete performance tiers, accessibility pass, platform input, export/signing workflow,
crash and save recovery, legal/credits/license review, audio mix, localization QA, and
release regression suite.

Exit gate: target hardware builds meet measured budgets, all saves migrate, accessibility
options function throughout the game, required licenses are documented, and release
exports pass clean-machine smoke tests.

## 9. Cross-Discipline Evidence Matrix

| Contract | Gameplay evidence | Visual/animation evidence | Audio evidence | Persistence/tool evidence |
| --- | --- | --- | --- | --- |
| Cart condition | Handling and capacity fixture | Damage/dirt state and hand contact capture | Rattle/motor parameter capture | Save diff and inspector owner |
| Freshness/cooking | Deterministic recipe test | Ingredient and cooking-state capture | Burner/sizzle transition capture | Catalog validation and save round-trip |
| Customer order | Order/queue state trace | Queue spacing and exchange animation | Order/transaction events | Economy ledger reason and replay fixture |
| Official confirmation | Patrol state trace and interrupted command | Identifiable uniform/vehicle and vendor reaction | Shared confirmation transition and profiler trace | Incident record and reload result |
| Relationship residue | Later behavior fixture | Greeting, spacing, help/refusal staging | Actor response variation | Ledger entry with witnessed source |
| Chapter transition | End-to-end day smoke test | Camera/time/title capture | ambience/music transition | checkpoint and migration fixture |

An item is not complete because only one column looks convincing. Each milestone selects
the rows it touches and supplies evidence across all applicable columns.

## 10. Decisions to Resolve Without Blocking the Blueprint

- Exact memory, loading, crowd, LOD, shadow, transparency, and animation budgets after
  Phase 0 measurement on the confirmed target class.
- Whether the C# solution/project files are generated locally or committed as canonical
  build inputs.
- Whether the FMOD Studio source project is stored in this repository, Git LFS, or a
  separately versioned audio repository.
- Final skeleton/animation source, motion-capture strategy, and root-motion policy.
- Exact strength and exposed settings for motion reduction, vertex jitter, texture
  warping, dithering, and camera compression.
- District streaming needs after the first complete day proves actual scene size.
- Final tuning for freshness, patience, patrol timing, cart physics, economy, and crowds.
  These require playtest hypotheses and must not be locked by infrastructure defaults.

## 11. Recommended First Implementation Slice

Start with **Phase 0 plus the narrowest part of Phase 1: boot one empty street and push
one persistent cart**. This is the smallest slice that tests the architectural center of
the game without prematurely building the cooking or enforcement content.

Dependency order:

1. Stabilize the checked-in build, Godot headless startup, FMOD plugin/bank validation,
   test runner, and project-file policy.
2. Add `Boot`, `AppRoot`, `CampaignSession`, versioned save envelope, and one empty-street
   test fixture.
3. Add `VendorCart`, `CartState`, walk/push/park modes, interaction anchors, and camera
   profiles; characterize reusable behavior from `CameraDirector` and `SqueezeZone`.
4. Bind one visual condition and one FMOD parameter to authoritative cart state, then
   prove save/load restores gameplay, appearance, and sound consistently.
5. Record a desktop capture, low-spec performance trace, state-overlay trace, automated
   smoke result, and save before/after as the exit evidence.

Do not begin with a full chapter scene, a generic ability framework, an all-purpose NPC
AI, or a complete cooking catalog. The persistent cart slice establishes the state,
   interaction, camera, animation-contact, audio, graphics, save, and verification interfaces
   that every later chapter depends on.
