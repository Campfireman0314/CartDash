# Cart Dash Audio Architecture Decision Record

Status: accepted for the design-stage core; production FMOD adapter pending canary  
Decision ID: ADR-AUD-001  
Last updated: 2026-07-31  
Scope: runtime audio ownership, object identity, FMOD boundary, authoring data,
spatial presentation, diagnostics, accessibility, and lifecycle. This record does
not select an FMOD-to-C# binding until the integration canary is complete.

## 1. Source Boundary

This record uses the same labels as the development infrastructure blueprint.

| Label | Meaning |
| --- | --- |
| Confirmed | A project constraint already accepted in canonical design material. |
| Current | Behavior or content observed in the repository on 2026-07-30. |
| Proposed | The architecture to validate before production implementation. |
| Open | A choice that still requires authored content, profiling, or production evidence. |

## 2. Decision

**Proposed:** Cart Dash will use a project-owned, middleware-independent audio domain
layer. Gameplay publishes meaningful intents and physical facts; domain translators
turn those inputs into perceptual source state; an `AudioWorld` owns source identity,
priority, update policy, and lifecycle; an `IAudioRuntime` adapter alone talks to FMOD.

```text
PresentationCue / authoritative gameplay state
                       |
                  AudioIntent
                       |
                domain translators
        cart / cooking / crowd / traffic /
             weather / patrol / interface
                       |
                   AudioWorld
                       |
                  IAudioRuntime
                       |
               FmodRuntimeAdapter
                       |
                      FMOD
```

The decision intentionally separates two identities:

- `AudioSourceId` is the stable identity of something audible in the world.
- `AudioHandle` is an ephemeral, generation-checked runtime rendering instance.

One source may produce several FMOD instances, become virtual, or produce no instance
at all. Gameplay never stores an FMOD handle, path, GUID, parameter index, or callback.

The current implementation and remaining boundary are tracked in the
[audio system design-stage status](audio-system-design-stage-status.md).

## 3. Context

### Confirmed project constraints

- Audio reveals labor, distance, crowd knowledge, material wear, and institutional
  pressure. It is not merely decorative feedback.
- Recognition comes before distortion. Ordinary street sound must remain credible long
  enough for later narrative pressure and expressive smoke, rain, and mix changes to
  have meaning.
- The street is poorly lit and becomes vivid around cart bulbs, cooking activity,
  people, traffic, gate barriers, badge readers, cicadas, announcements, and generators.
- Music is restrained. Busy trading may carry barely audible music; escalating patrol
  and Chapter 6 need progressive structure rather than an immediate climax.
- Critical information cannot exist only in audio or color. Patrol recognition,
  danger, objectives, and dialogue require captions, visual equivalents, or both.
- The shipped language plan uses Chinese performance with localized text. Dialogue,
  SFX, ambience, music, interface, and master levels must be independently adjustable.
- The target is 1080p at a mandatory 60 FPS on an i7-9700H, GTX 1650, 16 GB class PC.
- Chapter 6's storm and playable escape are the worst-case content and performance
  benchmark, not the first implementation target.
- Recordings, performances, samples, music, and plugins require provenance, consent,
  license evidence, credit decisions, and replacement status.

### Current repository facts

- The project uses Godot 4.6.1 Mono, C#, and .NET 8.
- Utopia Rise FMOD GDExtension 6.1.0 is enabled and describes compatibility with Godot
  4.5. Its behavior on this project's Godot version is not yet established.
- `addons/fmod/FmodManager.gd` calls `FmodServer.update()` every frame.
- The repository has no production FMOD banks or authored event catalog.
- `scripts/audio/` now contains the project-owned semantic/runtime boundary, persistent
  source registry, generation-checked handle contract, single-listener ownership,
  diagnostics, Godot lifecycle service, and silent degraded backend. It is scaffolding,
  not evidence of a working FMOD adapter.
- Startup checks have reported a missing `Master.strings.bank` and temporary FMOD DLL
  residue. These are integration blockers, not content defects.
- The extension exposes native GDExtension types primarily through GDScript. Generated
  C# bindings are not present in the repository.
- `tests/scenes/AudioScaffoldingTests.tscn` exercises the middleware-independent
  lifecycle contract. The service is intentionally not an autoload while the existing
  FMOD manager owns middleware update and the production adapter remains undecided.

### Question this decision resolves

The architecture must survive a change of FMOD binding without requiring gameplay,
animation, story scenes, or save data to change. The canary determines which binding
implements the boundary; API convenience alone does not decide it.

## 4. Lessons Retained From The Reference Project

The older object-based audio experiment in `D:\GitRepo\fmod-203-base-dev` is a design
reference only. No source code is copied.

Retain these concepts:

1. World sounds have persistent identities and explicit lifetimes.
2. Physics and gameplay facts are translated into perceptual audio state before they
   reach middleware.
3. Authoring profiles mediate between simulation ranges and musical or sonic ranges.
4. Continuous parameters and discrete events are different message classes.
5. Audible voices are budgeted by priority; registered sources need not all be voices.
6. Debug views and trace capture are part of the system contract.
7. Motion used for acoustics may need filtering so collision correction, teleporting,
   or navigation recovery cannot generate impossible Doppler or parameter spikes.
8. Any state read from an audio-thread callback must use a bounded, preallocated,
   thread-safe snapshot rather than reaching into gameplay objects.

Do not retain these implementation patterns:

- a global manager split across broad partial classes;
- FMOD paths and raw handles in gameplay code;
- one type that represents both a world source and a playing event instance;
- mandatory high-frequency updates for every registered source;
- broad locks around main-thread state;
- `GCHandle` metadata and callbacks for ordinary event completion;
- pooling, runtime-wide instance searches, or custom DSP work without measured need;
- audio or animation callbacks that complete authoritative gameplay actions.

## 5. Ownership And Public Model

### Gameplay owns meaning

Authoritative systems own facts such as cart velocity, wheel damage, stove state,
order completion, crowd reaction, patrol stage, weather, and current narrative beat.
They may publish an `AudioIntent` or expose a sampled `AudioFactSample`. They do not
decide FMOD events, mix values, virtualization, or acoustic filtering.

### Audio owns presentation

`AudioWorld` owns registered acoustic sources, perceptual state, voice eligibility,
parameter smoothing, and runtime handles. It cannot alter money, inventory, patrol
state, relationships, animation completion, or story progression.

### Proposed public types

| Type | Responsibility |
| --- | --- |
| `AudioCueId` | Stable project ID for a semantic cue; safe in gameplay and authored data. |
| `AudioSourceId` | Stable session identity for a world emitter; never an FMOD instance. |
| `AudioIntent` | Discrete semantic request such as `CartWheelImpact` or `PatrolRecognized`. |
| `AudioFactSample` | Time-stamped physical or gameplay facts supplied to a translator. |
| `AudioSourceState` | Filtered perceptual state: activity, motion, condition, obstruction, priority. |
| `AudioProfile` | Authored mapping, ranges, curves, hysteresis, routing, and cue references. |
| `AudioHandle` | Opaque adapter handle with slot and generation; invalid after release. |
| `AudioWorld` | Registry, update scheduler, voice policy, lifecycle, and command producer. |
| `IAudioRuntime` | Narrow middleware sink used by `AudioWorld`. |
| `FmodRuntimeAdapter` | The only production component allowed to call FMOD APIs. |
| `AudioDiagnostics` | Counters, source inspection, trace capture, and validation reporting. |

IDs are namespaced and stable, for example `cart.wheel_roll` or
`enforcement.distant_patrol`. These are project catalog IDs, not FMOD paths. A build-
validated catalog maps IDs to FMOD GUIDs or generated references at the adapter edge.

## 6. Message Classes

### Discrete intents

Use for occurrences with a meaningful edge: ignition, utensil drop, order handoff,
wheel impact, barrier beep, patrol recognition, thunderless rain onset, or UI confirm.
An intent contains the cue ID, source ID if spatial, transform snapshot, importance,
game time, and a small typed payload. Delivery is best-effort unless the cue is marked
critical; critical means diagnose loss and provide a non-audio equivalent, not block
gameplay on audio completion.

### Continuous facts

Use for state that persists: speed, acceleration, road roughness, wheel condition,
stove load, queue density, rain intensity, obstruction, and institutional pressure.
Translators sample facts at per-profile rates, apply smoothing and hysteresis, and only
publish meaningful changes. A stationary distant cart should not pay the same update
cost as the player's moving, damaged cart.

### Presentation cues

Authored story beats may request mix, music, or focus transitions through named
`PresentationCue` values. Those cues select audio behavior but never become an
alternate owner of the narrative state that caused them.

## 7. Source And Voice Lifecycle

```text
Unregistered
    | register
    v
Registered ---- destroy ----> Unregistered
    | eligible                    ^
    v                             |
Virtual <---- budget ----> Realized
    ^                         |
    | fade/release            | one-shot complete / stop
    +--------- Stopping <-----+
```

- Registration is cheap and does not guarantee a playing voice.
- Eligibility depends on activity, distance, audibility estimate, narrative priority,
  listener relevance, and category budget.
- Realization creates or resumes adapter instances. Virtualization retains source and
  logical playback state where useful, but releases expensive rendering resources.
- Stop is idempotent. Fade mode is profile-authored; forced teardown remains available
  for scene unloading and device recovery.
- Destroying a source invalidates every generation-checked handle associated with it.
- Completion notifications are presentation facts only. The main thread consumes them;
  callbacks cannot access nodes, scenes, resources, or campaign state.
- Scene unload, bank unload, listener replacement, pause, and device loss each have an
  explicit teardown path and leave no stale source-to-instance mapping.

## 8. Domain Translators

Translators are small, testable components that turn authoritative facts into a common
audio vocabulary.

| Domain | Example inputs | Example perceptual outputs |
| --- | --- | --- |
| Cart | wheel velocity, slip, load, damage, surface | speed, roughness, rattle, strain, condition |
| Cooking | stove state, oil temperature band, utensil actions | heat, intensity, rhythm, impact cues |
| Crowd | density, destinations, queue patience, reactions | activity, tension, scatter, voice density |
| Traffic | path, speed, turn blockage, horn event | approach, pass, idle, impatience cue |
| Weather | rain intensity, shelter, wetness | exterior rain, canopy impacts, runoff, muffling |
| Patrol | stage, distance, line of sight, recognition | telegraph, proximity, urgency, post-pass gap |

Raw physics values are not copied directly to FMOD. Each `AudioProfile` defines units,
expected input range, clamping, response curve, attack/release, dead band, update rate,
and fallback. This prevents tuning from migrating into scene scripts.

## 9. Spatial Presentation

### Listener

There is exactly one authoritative gameplay listener. It follows the active over-the-
shoulder camera through a listener profile that can constrain position, orientation,
velocity, and transition time. Special dialogue staging may blend profiles; it must not
create a second active listener. Photo mode, menus, and cutscenes explicitly transfer
ownership.

### Emitter motion

Emitter transforms are sampled from the world and filtered for acoustics. Teleports,
large correction impulses, scene streaming, and recovery warps reset acoustic velocity
instead of creating Doppler spikes. Narrative chase animation may use authored motion,
but the adapter always receives one coherent transform stream.

### Occlusion and obstruction

**Open:** FMOD already provides a native 3D/spatial stack whose usable scope must be
characterized before Cart Dash chooses an obstruction implementation. The investigation
must separate event 3D attributes, distance attenuation, Doppler, the built-in spatializer
DSP, listener behavior, geometry-based occlusion, and any platform or speaker-mode
constraints. These are related facilities, not one assumed "spatial audio" feature.

The first scaffold passes only coherent transforms and velocities and reports adapter
spatial capabilities. The canary compares FMOD-native behavior with bounded, scheduled
Godot physics queries and profile-driven smoothing. Prioritize the player cart, patrol
telegraphs, nearby customers, vehicles, and major ambience portals. Do not raycast every
source every frame, duplicate attenuation in both layers, or add custom diffraction or
material acoustics until a listening comparison and profiler capture justify it.

### Ambience

The evolving street uses zones and portals for broad beds, plus selected object sources
for readable gate barriers, badge readers, cicadas, announcements, carts, generators,
and traffic. Do not model irrelevant deep-building detail. Activity layers follow the
real schedule; there is no generic "night means everyone is off duty" mix.

## 10. Mix, Music, And Dialogue

- Required buses/VCAs: master, dialogue, SFX, ambience, music, and interface.
- Snapshots express acoustic perspective and authored pressure, not hidden morality.
- Dialogue focus reduces competition without erasing the street. Important scenes may
  use authored camera and mix staging; routine trade remains observational.
- Music begins restrained, may become barely heard under busy trade, and develops
  progressively. Removing music before the purge is valid; total world silence is not.
- Chapter 6 rain escalates with the story, covers every group, and clears shortly after
  the operation. Lightning and theatrical thunder are outside the accepted direction.
- Simple non-lexical vocal syllables may accompany text. Every meaningful utterance and
  critical environmental cue follows the caption policy.

### Programmer-sound voice events

Spoken lines use a separate `VoiceCatalog`. A semantic `VoiceLineId` resolves the
requested performance locale, with an authored fallback, to a programmer-sound key and
performance bank. Subtitle localization keys remain independent from recorded-language
selection. Gameplay never passes a raw FMOD sound key or event path.

Container events remain user-authored and user-decidable. Every `VoiceLineRequest`
explicitly selects a semantic `AudioCueId`; the shared `AudioCatalog` must resolve it to
an `AudioProfile` marked as a voice container. That profile owns bank and spatial mode.
The line catalog stores no default container, the runtime never guesses 2D or 3D
behavior from source position, and no layer contains fixed `vo_2d` or `vo_3d` paths.

`VoiceDirector` owns queueing, bounded concurrency, priority interruption, cooldowns,
speaker attachment, subtitle segments, bank leases, and completion cleanup.
`IVoiceRuntime` owns programmer-sound instance and callback mechanics. Runtime callbacks
publish bounded records which the director consumes on the main thread. Line-start,
subtitle, and line-end events are presentation evidence only; none can complete an
authoritative gameplay or narrative action.

## 11. FMOD Boundary

`IAudioRuntime` should expose only the operations needed by the audio domain:

- initialize, update, suspend, resume, recover device, and shut down;
- load, validate, and unload named bank groups;
- create, start, stop, release, and query opaque handles;
- create programmer-sound voice instances from a resolved media key and an explicitly
  selected semantic container cue;
- set 3D attributes, normalized parameters, volume, pause, and listener state;
- enter or leave named mix states;
- return bounded diagnostics and presentation completion records.

It must not expose FMOD system objects, event descriptions, event instances, buses,
GUIDs, paths, callbacks, or result codes outside the adapter. Middleware errors are
translated into project error categories while preserving native details in diagnostics.

There is one owner of `FMOD::Studio::System::update`. The current GDScript autoload or
its replacement may hold that responsibility, never both. A C# wrapper over the native
GDExtension is acceptable only if the canary establishes correct lifetime, call cost,
allocation behavior, export behavior, and version compatibility. A second FMOD system
must not run alongside the extension.

## 12. Threading And Allocation Policy

- Godot nodes, physics, and gameplay state are read on the main thread.
- Normal FMOD commands are queued or issued through the adapter on the main thread.
- Audio-thread callbacks are exceptional. They read only immutable or double-buffered
  preallocated snapshots and write only bounded lock-free records.
- No callback allocates managed objects, takes broad locks, calls Godot, or controls
  gameplay progression.
- FMOD programmer-sound create/destroy callbacks remain inside the selected adapter.
  They receive prevalidated immutable request data and publish only bounded completion
  records; voice catalog lookup, bank choice, captions, and concurrency stay on the
  main-thread project side.
- Steady representative play must produce zero managed allocations in the audio command
  layer after warm-up. This is a canary claim, not an assumption.

## 13. Authoring And Validation

Proposed authored data:

- a typed cue catalog mapping `AudioCueId` to middleware references and required banks;
- `AudioProfile` resources for translators, smoothing, priority, routing, and fallback;
- bank groups by lifecycle rather than arbitrary file organization;
- metadata for spatial status, looping, steal behavior, caption key, and criticality;
- a voice-line catalog mapping semantic line plus performance locale to programmer key,
  performance bank, speaker, subtitle, visual-equivalent, and concurrency metadata;
- voice-container `AudioProfile` resources mapping user-authored semantic cue IDs to
  bank and spatial behavior; every request chooses one explicitly;
- validation output for missing IDs, duplicate IDs, invalid parameters, absent banks,
  uncaptioned critical cues, and release-blocked provenance.

FMOD paths may appear in generated adapter data and audio-authoring tools. They may not
be scattered through gameplay code or scene scripts. Save data stores semantic state,
never a playing handle or middleware playback position unless a later design explicitly
proves that continuity requirement.

## 14. Diagnostics And Evidence

Development builds need:

- registered, eligible, realized, virtual, stopping, and dropped-source counts;
- per-domain command count, update cost, allocation count, and queue high-water mark;
- listener count and ownership;
- bank state, event-instance count, voice count, and error ledger;
- selected-source inspection showing facts, filtered state, profile, cue, parameters,
  obstruction, priority, and runtime handle generation;
- deterministic trace capture that can be replayed without running full gameplay;
- Godot profiler captures, FMOD profiler sessions, logs, video, and accessibility review.

Diagnostics must use source and cue IDs, not require designers to interpret raw FMOD
handles. Release builds retain bounded error reporting but omit expensive overlays and
trace recording.

## 15. Alternatives

| Alternative | Decision | Reason |
| --- | --- | --- |
| Call FMOD directly from gameplay nodes | Rejected | Couples story and simulation to paths, handles, callbacks, and plugin churn. |
| Port the old reference architecture | Rejected | Its ideas are useful; its manager, locking, lifetime, and metadata debt are not. |
| Use only built-in Godot audio | Not selected | Does not match the current middleware direction; remains a degraded fallback for tests. |
| Select a community C# wrapper immediately | Deferred | Wrapper maturity and Godot 4.6.1 behavior require measured evidence. |
| Build a direct C# FMOD integration immediately | Deferred fallback | Highest ownership and maintenance cost; consider only after adapter candidates fail. |
| Update every source every frame | Rejected | Cost scales with registration rather than perceptual importance. |

## 16. Consequences

Benefits:

- story and gameplay remain stable if the FMOD bridge changes;
- carts and other objects keep meaningful acoustic identity across virtualization;
- tuning lives in profiles and authored content instead of simulation scripts;
- performance policy, diagnostics, accessibility, and provenance are designed in;
- the same fact stream can drive sound, captions, VFX, and automated verification.

Costs:

- the project must build IDs, profiles, validation, and a narrow adapter before scaling
  content;
- translators need discipline about units, update rates, and ownership;
- source virtualization and generation-checked handles add explicit lifecycle work;
- the audio team must maintain catalog metadata alongside FMOD authoring.

## 17. Open Decisions

- Which integration candidate becomes the production `FmodRuntimeAdapter`.
- Exact FMOD Studio and runtime versions, upgrade policy, and binary distribution rules.
- Whether FMOD source lives in this repository, Git LFS, or a controlled external depot.
- Initial per-category source and voice budgets after target-hardware profiling.
- Whether simple obstruction is sufficient or selected scenes justify FMOD geometry.
- Which parts of FMOD's built-in spatial system become adapter responsibilities, which
  remain authored inside FMOD events, and which require project-side world queries.
- Final dialogue syllable pipeline, loudness specification, and localization workflow.
- Whether any persistent music or ambience state needs sample-accurate save restoration.

These decisions must not be inferred from prototype convenience. The integration choice
is resolved by [the audio integration canary](../production/audio-integration-canary-spec.md).

## 18. References

- [Development infrastructure blueprint](../design/development-infrastructure-blueprint.md)
- [Art and audio direction bible](../design/art-audio-direction-bible.md)
- [Accessibility, replay, and input policy](../design/accessibility-replay-and-input-policy.md)
- [World model and feedback notes](../design/world-model-and-feedback-notes.md)
- [First patrol experience brief](../experience/first-patrol/experience-brief.md)
- [First patrol visual/audio cue sheet](../experience/first-patrol/visual-audio-cue-sheet.md)
- [Provenance and contributor policy](../production/provenance-and-contributor-policy.md)
