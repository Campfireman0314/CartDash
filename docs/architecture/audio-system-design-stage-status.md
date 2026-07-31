# Cart Dash Audio System Design-Stage Status

Status: design-stage runtime core implemented and verified  
Last updated: 2026-07-31  
Scope: current audio architecture capability, evidence, integration boundary, and the
remaining work before production audio content can begin at scale.

## 1. Outcome

The game-facing audio system is complete enough for design-stage gameplay work. Story,
simulation, components, accessibility, and authored profiles can address semantic cue
IDs without depending on FMOD paths or handles. Sources keep stable identities while
the runtime may realize, virtualize, replace, or silence them.

This does not claim that FMOD playback, authored banks, native spatialization, target-
hardware budgets, or shipped content are complete. Those claims remain behind
`CAN-AUD-001`.

## 2. Implemented Capability

| Area | Current implementation | Design-stage disposition |
| --- | --- | --- |
| Semantic IDs | Cue, parameter, bank, mix, source, listener, and opaque handle IDs | Accepted |
| Middleware boundary | `IAudioRuntime` contains lifecycle, spatial attributes, banks, mixes, gains, pause, recovery, and diagnostics | Accepted; adapter open |
| Persistent sources | Registration, semantic activation, virtual and realized states, deactivation, unregister, and generation-checked handles | Accepted |
| Voice policy | Deterministic total/category budgets ordered by priority, audibility, and stable source ID | Accepted provisionally |
| Continuous cap | Displaced voices release before replacements realize | Accepted; fixture observes peak count |
| Parameters | Immediate normalized writes and attack/release/dead-band target interpolation | Accepted |
| Authoring | Godot `AudioProfile`, parameter profiles, cue catalog validation, bank dependency, category, criticality, caption, and visual-equivalent metadata | Accepted |
| Banks | Reference-counted acquire/release with realization gated on bank readiness | Accepted at contract level |
| Mix | Named mix states plus independent master/dialogue/SFX/ambience/music/interface gains | Accepted at contract level |
| Accessibility | Critical cue validation requires caption and visual-equivalent keys; runtime raises semantic accessibility cues independently of audible output | Accepted |
| Dialogue/VO | Explicit caller-selected semantic container profiles, locale fallback, programmer keys, bounded queueing, priority interruption, cooldowns, subtitle segments, speaker following, bank leases, callback records, and cleanup | Accepted at contract level |
| Listener | Allocated ownership ID and exactly one authoritative listener | Accepted |
| Spatial policy | Typed owners for attenuation, Doppler, occlusion, spatializer DSP, and listener count; capability validation prevents unsupported claims | Accepted as investigation guard |
| Godot components | Opt-in service, reusable 3D emitter, listener bridge, motion discontinuity reset, bank lease, and semantic parameters | Accepted |
| Domain translation | Cart facts use meters/second and normalized roughness, condition, and load before profile smoothing | Accepted as first translator pattern |
| Diagnostics | World/runtime snapshots, peak voice count, rejection counters, and bounded ordered trace ring | Accepted |
| Degraded mode | Silent `NullAudioRuntime` exercises the full contract in headless runs | Accepted |
| FMOD adapter | No production adapter selected or implemented | Open: canary decision |

## 3. Runtime Route

```text
authoritative gameplay facts / PresentationCue
                     |
           domain translator or emitter
                     |
            semantic cue + parameters
                     |
                 AudioWorld
       catalog / budget / bank / mix / trace
                     |
               IAudioRuntime
              /             \
   NullAudioRuntime     selected FMOD adapter
     (current)             (canary output)
```

The current `AudioService` is intentionally opt-in rather than a project autoload. The
existing `FmodManager.gd` remains the only owner of FMOD system update until the canary
selects an adapter and defines the migration. Adding the service as an autoload before
that decision could create two lifecycle owners and is prohibited.

## 4. Spatial Boundary

The scaffold sends coherent transform and acoustic velocity only. It does not implement
distance attenuation, Doppler, obstruction, diffraction, directivity, or room geometry.

FMOD's facilities must be separated and measured rather than treated as a single switch:

- event 3D attributes and authored min/max distance;
- built-in attenuation and Doppler behavior;
- spatializer DSP and output-mode constraints;
- listener attributes and any multi-listener semantics;
- geometry API occlusion;
- project-side physics queries and smoothing.

The selected `AudioSpatialPolicy` assigns one owner to each responsibility. A canary run
fails if both FMOD and project code attenuate or obstruct the same cue without an
explicit, measured composition rule.

## 5. Evidence

`tests/scenes/AudioScaffoldingTests.tscn` currently covers 287 assertions:

- source registration, activation, realization, virtualization, stopping, and teardown;
- stale-handle rejection and generation changes after slot reuse;
- one authoritative listener and rejected non-owner operations;
- attached one-shots and semantic accessibility routing;
- catalog validation, duplicate rejection, and critical-cue equivalents;
- bank reference counts, unload behavior, mix states, category gains, and recovery;
- deterministic priority replacement without exceeding the peak voice cap;
- cart fact normalization and parameter interpolation;
- spatial capability-policy rejection;
- emitter/listener Godot component lifecycle;
- ordered bounded trace rollover;
- zero managed allocations across 5,000 warmed-up `AudioWorld.Tick` calls using the
  silent runtime;
- dedicated voice-catalog validation, `zh-CN` performance fallback, explicit
  user-selected 2D/3D containers, missing and non-container rejection, queue
  order, lower-priority and unconditional interruption, busy rejection, and bounded
  callback notification overflow;
- full-queue interrupt rejection preserves the active line before returning failure;
- segmented subtitle timing, source-attached spatial following, natural completion,
  parameter forwarding, stale-notification rejection, invalid-handle reconciliation after
  notification overflow, balanced container/performance bank leases, director shutdown,
  and `AudioService` lifecycle integration.

The allocation observation applies only to the warmed-up tick path tested. It does not
establish FMOD interop cost, source-registration cost, bank loading cost, real device
behavior, or Chapter 6 performance.

## 6. Design Usage Rules

1. Gameplay and story code use semantic IDs or profiles, never FMOD paths or handles.
2. A critical cue must name caption and visual-equivalent keys before catalog validation
   can pass.
3. Gameplay owns the facts. Translators normalize and smooth them; audio callbacks do
   not complete gameplay actions.
4. Persistent sources activate semantically. `AudioWorld` alone chooses whether they
   receive a voice.
5. Scene/day ownership acquires banks. Emitters may auto-acquire only for isolated
   fixtures or truly independent props.
6. Each scene has one listener bridge attached to the authoritative camera rig.
7. A source teleport or recovery correction resets acoustic velocity.
8. Spatial ownership remains attributes-only until `CLM-13` produces evidence.
9. The null runtime is a degraded/test backend, never evidence of audible quality.
10. Container events are never hardcoded or inferred. Every `VoiceLineRequest` selects a
    semantic cue whose `AudioProfile` is explicitly marked as a voice container.
11. Voice-line definitions own performance, subtitle, and concurrency policy. Container
    profiles own event routing, bank, and spatial behavior; callers decide how they combine.
12. Voice completion events are presentation notifications, not gameplay completion
    authority.

## 7. Remaining Production Gates

The design-stage system should stop expanding horizontally. The next work is evidence
against the real boundary:

1. Pin FMOD Studio/runtime, GDExtension, and candidate C# bridge versions.
2. Implement one candidate `FmodRuntimeAdapter` without adding a second FMOD system.
3. Build the core canary events, user-authored 2D and 3D programmer-sound container
   profiles, a test voice bank, and generated catalog mapping.
4. Run editor, supported headless/degraded, debug export, and release export lifecycle.
5. Characterize FMOD-native spatial facilities and select `AudioSpatialPolicy` owners.
   Include comparison of the same line through explicitly selected 2D and 3D containers.
6. Measure command cost, managed allocations, voices, memory, bank lifecycle, device
   recovery, and soak behavior on the target laptop class.
7. Connect the first-patrol cue package, caption renderer, visual direction cue, and
   settings persistence only after the adapter passes.
8. Register every bank, recording, performance, plugin, and test asset under the
   provenance policy before release use.

## 8. Known Environment Findings

- Godot headless execution succeeds when the sandbox is given a writable application-
  data location and the dummy Godot audio driver.
- The pre-existing FMOD autoload still initializes during the fixture and reports that
  live-update port 9264 is occupied. The scaffold does not create that warning.
- The current shell may require the installed local NuGet package path and `--no-restore`
  because network package resolution is unavailable. No dependency was added by this
  implementation.
- Four pre-existing C# warnings remain in the building-collider editor tooling. The
  audio modules compile without warnings.

## 9. References

- [Audio architecture decision record](audio-architecture-decision-record.md)
- [FMOD integration canary specification](../production/audio-integration-canary-spec.md)
- [Development infrastructure blueprint](../design/development-infrastructure-blueprint.md)
- [Art and audio direction bible](../design/art-audio-direction-bible.md)
- [Accessibility, replay, and input policy](../design/accessibility-replay-and-input-policy.md)
- [Provenance and contributor policy](../production/provenance-and-contributor-policy.md)
