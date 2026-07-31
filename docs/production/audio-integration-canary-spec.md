# Cart Dash FMOD Integration Canary Specification

Status: design-stage contract implemented; FMOD integration canary not implemented  
Canary ID: CAN-AUD-001  
Last updated: 2026-07-31  
Scope: evidence required to select and stabilize the Godot 4.6.1 Mono to FMOD boundary.
All scene names, test assets, paths, and launch procedures in this document are proposed
until an implementation task creates them.

## 1. Purpose

This canary answers one question: **which single integration can implement
`IAudioRuntime` reliably on Cart Dash's target hardware and export targets without
leaking middleware details into gameplay?**

It is not an audio-quality demo, a final voice budget, a production bank layout, or a
license to build the full object-audio system. It tests the smallest vertical path that
can expose version incompatibility, lifecycle errors, avoidable interop overhead,
allocation churn, spatial mistakes, and inaccessible cue design.

The governing boundary is [ADR-AUD-001](../architecture/audio-architecture-decision-record.md).

## 2. Current Baseline

| Item | Current evidence |
| --- | --- |
| Engine | Godot 4.6.1 Mono, C#, .NET 8, Windows, Forward Plus |
| Target PC | i7-9700H, GTX 1650, 16 GB, 1080p, mandatory 60 FPS |
| Plugin | Utopia Rise FMOD GDExtension 6.1.0, described for Godot 4.5 |
| Update owner | `addons/fmod/FmodManager.gd` currently calls `FmodServer.update()` |
| Banks | No production bank set or authored Cart Dash event catalog |
| Known failures | Missing `Master.strings.bank`; temporary DLL residue observed in startup checks |
| C# surface | No generated FMOD GDExtension C# binding checked into this repository |
| Project boundary | `scripts/audio/` provides `AudioWorld`, `IAudioRuntime`, typed IDs, profiles, diagnostics, a lifecycle service, and a silent `NullAudioRuntime`; no production FMOD adapter exists |
| Contract fixture | `tests/scenes/AudioScaffoldingTests.tscn` verifies 297 middleware-independent assertions spanning source/handle lifecycle, continuous voice caps, banks, mixes, accessibility, smoothing, spatial policy, voice authoring and routing, explicit container selection, concurrency, subtitle timing, callback records and overflow reconciliation, components, allocations, and shutdown |

The test begins from a fixed commit recorded in the run manifest. Existing Asset Zero
files are unrelated and must not be modified by the canary.

## 3. Candidate Matrix

Each candidate implements the same project-owned fixture interface. Only one candidate
may initialize an FMOD system in a run.

| Candidate | Shape | Entry condition | Exit condition |
| --- | --- | --- | --- |
| A | Existing Utopia Rise GDExtension plus the recent community FMOD Sharp C# wrapper | Wrapper version supports the pinned extension and can be vendored with provenance | Pass all critical claims without wrapper-specific gameplay calls |
| B | Existing GDExtension plus a minimal project-owned GDScript/native adapter invoked behind the C# `IAudioRuntime` boundary | Candidate A is unavailable, unstable, or measurably wasteful | Pass all critical claims; isolate bridge calls and update ownership |
| C | Direct C# Godot/FMOD integration with one FMOD system | A and B fail for documented technical reasons | Pass all claims and accept the larger maintenance/licensing burden |

Candidate order is a test order, not a predetermined winner. Candidate C is not started
merely because its API feels more familiar. Running the extension and a direct FMOD
system together invalidates the run.

Before testing, pin the Godot build, FMOD Studio/runtime version, extension or wrapper
commit, .NET SDK, export template, and bank build. Record licenses and redistribution
terms under the provenance policy.

## 4. Fixture

The proposed fixture is one deterministic blockout street with no production story
dependency. It contains:

- one authoritative over-the-shoulder listener and a visible listener-owner indicator;
- one player-pushed cart following a recorded motion trace over smooth and rough zones;
- one persistent cart loop with speed, roughness, condition, and obstruction parameters;
- one cart-attached one-shot triggered at fixed trace timestamps;
- one wall and one open bypass for repeatable obstruction comparison;
- one ambience zone and one named mix/snapshot transition;
- one bank group that can load, unload, and reload while the fixture remains alive;
- source spawn/despawn controls, pause/resume, and a device-recovery exercise;
- a stress grid of registered sources with a bounded audible-voice target;
- a caption and visible direction indicator for the critical spatial one-shot;
- an audio-disabled mode that preserves enough information to complete the fixture.

The fixture must not use chapter scripts, current prototype chase behavior, production
recordings, or final FMOD paths. Test tones/noise and clearly marked temporary recordings
are acceptable after provenance registration.

## 5. Authored Test Content

The canary bank should contain only the minimum content needed to exercise the boundary:

| Catalog ID | Proposed behavior | Required controls |
| --- | --- | --- |
| `canary.cart_motion` | Spatial looping cart bed with perceptible layers | speed, roughness, condition, obstruction |
| `canary.cart_impact` | Spatial attached one-shot with short tail | impact strength |
| `canary.street_bed` | Looping ambience for zone and pause behavior | activity |
| `canary.critical_ping` | Spatial cue with caption/visual equivalent | direction or distance metadata |
| `canary.mix_focus` | Snapshot or equivalent mix transition | enter/leave intensity |
| `canary.voice_container_2d` | Non-spatial programmer-sound container | explicit line key, dialogue routing |
| `canary.voice_container_3d` | Spatial programmer-sound container | explicit line key, 3D attributes, dialogue routing |
| `canary.voice_line` | Temporary programmer-sound media in a separate voice bank | localized lookup key, caption and speaker metadata |

Parameter ranges and units live in a fixture manifest. Test code addresses catalog IDs,
not these events' eventual FMOD paths. Every event reports its required bank and expected
lifecycle so validation can distinguish missing content from bridge failure.

## 6. Deterministic Inputs

Use fixed, versioned traces so candidates receive the same work:

- transform, velocity, teleport/reset, and surface samples for the moving cart;
- one-shot timestamps and strengths;
- obstruction open/closed schedule;
- pause, resume, bank unload/reload, source destruction, and scene reload timestamps;
- stress-source positions, priorities, active windows, and random seed;
- snapshot enter/leave schedule;
- audio-enabled and audio-disabled accessibility runs;
- request/start/stop timestamps, explicitly selected semantic containers,
  concurrency group, programmer-sound completion, subtitle segments, and performance-
  locale request schedule.

The run manifest records trace hash, bank hash, build identity, candidate identity,
machine specification, power mode, graphics settings, sample rate, buffer settings, and
warm-up duration. A run with an unrecorded input or changed bank is not comparable.

## 7. Scenarios

| ID | Scenario | Required observation |
| --- | --- | --- |
| SCN-01 | Editor cold start with banks present | One FMOD system, one listener, clear initialization state, no missing-bank warning |
| SCN-02 | Editor start with banks absent | Controlled degraded state and actionable error; editor remains usable |
| SCN-03 | Headless startup | Explicit supported or audio-disabled result; no crash or indefinite wait |
| SCN-04 | Debug and release exports | Clean startup, bank discovery, playback, pause, shutdown |
| SCN-05 | Moving cart loop | Stable transform, parameters, Doppler, and frame-to-frame continuity |
| SCN-06 | Teleport/recovery correction | Acoustic velocity resets; no impossible pitch or parameter spike |
| SCN-07 | Attached one-shot then source destruction | Tail follows declared policy; no stale handle or leaked instance |
| SCN-08 | Obstruction path | Repeatable smoothed difference without zippering or excessive query cost |
| SCN-09 | Snapshot transition | Enter, interruption, and leave converge to the expected mix state |
| SCN-10 | Bank unload/reload | Handles invalidate safely; catalog recovers without duplicate instances |
| SCN-11 | Pause/resume and focus loss | Timeline and mix behavior match declared pause policy |
| SCN-12 | Device loss/recovery | Recovery or explicit restart path leaves one system and one listener |
| SCN-13 | Scene reload and application exit | Deterministic teardown with no callbacks into freed Godot objects |
| SCN-14 | Registered-source stress | Voice budget, virtualization, priority, and update scheduling remain bounded |
| SCN-15 | Critical cue with audio disabled | Player can locate/understand the cue through captions and visuals |
| SCN-16 | Repeated soak cycle | No increasing handles, memory, voices, queue depth, or error count |
| SCN-17 | FMOD native spatial feature comparison | Isolate attenuation, Doppler, spatializer, listener, and geometry behavior before selecting project-side obstruction |
| SCN-18 | Programmer-sound voice lifecycle | Request, create, start, parameterize, complete, destroy, and release voice/container banks without callback leaks |
| SCN-19 | User-selected voice containers | Route the same line through explicit 2D and 3D semantic containers; runtime selection, spatial behavior, routing, and captions match each resolved profile |

Device recovery may require a documented manual step if the test machine cannot expose a
repeatable automated device switch. That limitation must be recorded rather than skipped.

## 8. Instrumentation

Capture both sides of the boundary.

Godot/project instrumentation:

- audio command-layer update duration and p50/p95/p99 distribution;
- managed allocations after warm-up;
- command counts by kind and domain;
- queue depth, high-water mark, dropped or coalesced commands;
- registered, eligible, realized, virtual, stopping, and invalid-handle counts;
- listener owner and listener count;
- bank state transitions and project error ledger;
- frame time and physics-query cost during obstruction and stress runs.

FMOD instrumentation:

- Studio/Core update, DSP, stream, and geometry CPU where applicable;
- event instances, real voices, virtual voices, channels, and memory;
- bank load/unload timing and errors;
- profiler timeline for parameter, 3D attribute, snapshot, pause, and release behavior;
- leak or steadily rising resource evidence during the soak.

Human review:

- screen capture synchronized with trace time;
- audible continuity and lack of zippering or impossible Doppler;
- listener perspective and obstruction plausibility;
- caption timing, direction clarity, and audio-disabled task completion.

## 9. Claims And Acceptance Contracts

The values below are provisional Phase 0 gates. They can be revised only before a
candidate run, with a recorded reason; they cannot be relaxed after seeing a failure.

| Claim | Baseline | Observation | Acceptance band | Window / stopping rule | Escalation |
| --- | --- | --- | --- | --- | --- |
| CLM-01 Compatibility | Current plugin targets Godot 4.5; project uses 4.6.1 | Editor, headless, debug export, release export lifecycle | No crash; controlled absent-bank behavior; clean supported-mode startup and shutdown | 10 cold starts per supported mode; stop on crash or duplicate system | Patch/pin candidate or reject it |
| CLM-02 Single ownership | Current autoload owns `FmodServer.update()` | System and listener counters, init/update logs | Exactly one FMOD system, one update owner, one active listener | Entire run; stop on duplicate | Reject run and fix ownership before retest |
| CLM-03 Call cost | No measured project baseline | Project audio command-layer CPU | Under 0.25 ms p95 and 0.50 ms p99 on target PC in representative stress | 5 min after 60 s warm-up; 3 runs | Profile bridge; coalesce/schedule; compare next candidate |
| CLM-04 Allocations | No measured project baseline | Managed allocations attributed to command layer | Zero steady-state allocations after warm-up | 5 min stress; stop after any repeated allocation source is identified | Fix ownership/data shape or reject candidate |
| CLM-05 Lifetime | Current production lifecycle is absent | Handle generations, instances, voices, bank state | No stale-handle action, leaked instance, callback into freed object, or incoherent fade/release | 1,000 spawn/stop/destroy cycles and 100 scene reloads | Treat as critical failure |
| CLM-06 Parameter fidelity | No authored baseline | Logged inputs/outputs and FMOD profiler curves | Finite, clamped, monotonic where declared; no teleport spike; smoothing settles within profile tolerance | Full fixed motion trace repeated 10 times | Fix translator/adapter boundary before content work |
| CLM-07 Spatial coherence | Asset Zero is not FMOD evidence | Listener trace, 3D attributes, review capture | No listener jump, duplicate perspective, impossible Doppler, or audible zippering | 10 trace passes with camera transition and teleport | Reject listener/motion implementation |
| CLM-08 Obstruction budget | No measured baseline | Physics and audio cost plus AB review | Repeatable audible/parameter separation; no per-source-per-frame unbounded queries; total stays within CLM-03 | Open/closed cycles in normal and stress scenes for 5 min | Simplify scheduler; do not add geometry yet |
| CLM-09 Voice policy | No project voice budget | Real/virtual voice and priority trace | Audible voices never exceed declared fixture cap; critical cue is never stolen by lower priority sources | 10 min seeded stress, 3 seeds | Fix policy or reject runtime query approach |
| CLM-10 Recovery | Startup currently fragile | Pause, bank, device, and focus transition logs | Return to one coherent system/listener; no orphaned voices or permanently muted bus | 20 cycles per transition; device test at least 5 cycles | Critical failure unless platform limitation is documented |
| CLM-11 Accessibility | Policy requires non-audio equivalents | Audio-disabled completion and review | Critical cue is understandable and fixture can be completed without audio | 3 unfamiliar-player reviews when available plus deterministic functional check | Redesign cue; audio cannot carry sole meaning |
| CLM-12 Soak stability | No measured baseline | Memory, handles, voices, queue, errors over time | No positive resource trend after warm-up and no unexplained error | 30 min repeated scenario loop; extend to 2 h for selected candidate | Investigate trend; selected candidate cannot pass with a leak |
| CLM-13 Spatial ownership | FMOD facilities and project-side queries are not yet characterized | Isolated AB captures, parameter/attribute traces, FMOD profiler, Godot query cost | One owner for attenuation and obstruction at each stage; no double attenuation; chosen path preserves critical-cue direction and fits CLM-03 | Repeat fixed open/blocked/moving trace for each candidate spatial path, 10 passes each | Keep capability open, simplify to attributes-only, or schedule a focused spatial R&D task |
| CLM-14 Programmer-sound voice | Project dialogue contracts pass against the silent runtime; production callback adapter is absent | Voice request trace, FMOD callback diagnostics, bank/instance counts, subtitles, forced completion and locale-request cycles | Explicitly selected semantic container and programmer key are exact; callbacks allocate no managed objects or call Godot; sound, instance, user data, and bank leases release once; subtitles do not depend on audible success | 1,000 create/start/complete cycles split across selected 2D/3D routes, 100 locale-request cycles, then include in soak | Reject callback design on leak, stale metadata, wrong container, double release, or main-thread violation |

`Representative stress` means the fixed source count, voice cap, update schedule, and
trace stored in the run manifest. It must be demanding enough to exercise
virtualization, but it is not presented as the final Chapter 6 budget.

## 10. Evidence Layout

These paths are proposed and should be created only by the implementation task:

```text
docs/production/evidence/audio-canary/
  README.md
  manifests/
    candidate-a-run-001.json
  logs/
  godot-profiler/
  fmod-profiler/
  captures/
  accessibility/
  reports/
    candidate-a.md
    comparison.md
```

Each candidate report includes:

- exact dependency versions and provenance records;
- commit, working-tree exceptions, build type, and machine details;
- scenario results and claim disposition: pass, fail, invalid, or not run;
- profiler summaries linked to raw captures;
- warnings and native error details;
- known limitations and any manual intervention;
- a recommendation to pass, adapt, or reject.

Large profiler sessions may live in an approved external artifact store, but the repo
report must keep hashes, retention location, capture settings, and a readable summary.

## 11. Execution Order

1. Freeze versions, register dependencies/test content, and record the run manifest.
2. Establish clean editor/headless/export startup with banks present and absent.
3. Prove one system, one update owner, one listener, and deterministic teardown.
4. Run the moving loop, one-shot, parameter, and teleport scenarios, then isolate FMOD's
   native spatial facilities before comparing obstruction approaches.
5. Run snapshot, pause/focus, bank reload, device recovery, and scene reload scenarios.
6. Run source stress and confirm voice priority/virtualization.
7. Run audio-disabled accessibility review.
8. Run the 30-minute soak, then the extended soak for the leading candidate.
9. Repeat identical traces for the next candidate only when required by the decision
   rules; publish the comparison before selecting the production adapter.

The implementation task must define actual build and launch commands from the checked-in
test harness. This planning document does not claim that those commands, scenes, banks,
or capture directories exist today.

## 12. Decision Rules

**Pass:** A candidate satisfies every critical claim and all other claims, produces the
required evidence, keeps middleware details behind `IAudioRuntime`, and introduces no
second FMOD system. Select the earliest passing candidate unless a later candidate has
a measured, material advantage worth its maintenance cost.

**Adapt:** A candidate has no crash, leak, ownership, stale-handle, export, or
accessibility failure, but misses a noncritical performance or authoring target that can
be corrected within the adapter. Record the change, rebuild the bank if necessary, and
rerun every affected claim plus the soak.

**Reject:** Reject a candidate for repeatable crashes, duplicate systems/listeners,
callbacks into freed objects, lifecycle leaks, unsupported release export, inaccessible
critical cues, or a boundary that requires FMOD paths/handles in gameplay. Three failed
patch-and-retest cycles on the same critical cause require moving to the next candidate
or explicitly revising the architecture decision.

No candidate passes on sound output alone. Likewise, a thin wrapper is not rejected for
theoretical "double conversion" overhead: it is rejected only when measured call cost,
allocation, lifecycle, or maintenance evidence fails these contracts.

## 13. Exit Artifacts

The canary is complete when the repository has:

- one selected and pinned integration approach;
- an updated ADR disposition (`accepted`, `adapted`, or `rejected`);
- a minimal `IAudioRuntime` contract and selected adapter implementation;
- a deterministic canary fixture and authored test bank;
- startup and bank validation for editor, supported headless behavior, and exports;
- profiler evidence and a candidate comparison report;
- a recorded initial source/voice/update budget for the next vertical slice;
- explicit follow-up tasks for production catalog, profiles, captions, and the first
  patrol audio slice.

The canary must not grow into a general audio framework before these exit artifacts are
reviewed.

## 14. References

- [Audio architecture decision record](../architecture/audio-architecture-decision-record.md)
- [Development infrastructure blueprint](../design/development-infrastructure-blueprint.md)
- [Art and audio direction bible](../design/art-audio-direction-bible.md)
- [Accessibility, replay, and input policy](../design/accessibility-replay-and-input-policy.md)
- [First patrol implementation slice](../experience/first-patrol/implementation-slice.md)
- [First patrol visual/audio cue sheet](../experience/first-patrol/visual-audio-cue-sheet.md)
- [Provenance and contributor policy](provenance-and-contributor-policy.md)
