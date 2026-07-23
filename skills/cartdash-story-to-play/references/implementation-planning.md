# Implementation Planning

## Inspect Before Proposing

Read the current Godot project and distinguish:

- existing reusable behavior;
- existing behavior that conflicts with the slice;
- proposed new behavior;
- editor-only or generated artifacts;
- current FMOD integration versus authored game audio.

Never name a node, resource, script, event, or parameter as existing without verifying
it in the repository or FMOD evidence.

## Map State Ownership

For each mechanic or cue, identify one authoritative owner:

- player/cart state;
- encounter or enforcement director;
- crowd agent or local social state;
- persistent day/story state;
- camera director;
- audio state bridge;
- UI or diegetic display.

Avoid duplicating heat, exposure, or relationship state across scene scripts.

## Task Shape

Write tasks in dependency order:

1. data and state contracts;
2. characterization or regression tests where behavior exists;
3. player/world rules;
4. visual and audio bindings;
5. persistence and aftermath;
6. authored scene placement;
7. integration and evidence capture.

Each `IMPL` task must state affected paths, observable completion, and linked `EVID`.
Use repository conventions before introducing an abstraction.

Use concrete paths even for proposed files, for example
`scripts/gameplay/directors/PatrolEncounter3D.cs`. Do not use placeholders such as
"proposed director" in the affected-paths field.

Name the integration scene and audit behavior already active there. Explicitly state
how incompatible prototype systems, inputs, AI modes, autoloads, or debug UI are
disabled, replaced, or gated. Map every story-critical prop visible in the cue sheet to
an existing entity or a prerequisite implementation task.

List tasks in actual dependency order even when stable IDs are non-sequential. Ensure
the evidence runner or commands execute every test scene named by those tasks. For
camera/composition evidence, select viewports with meaningfully different aspect ratios,
not merely different resolutions at the same ratio.

## Verification

Select evidence according to risk:

- build and static validation;
- focused unit or scene tests;
- headless runtime logs;
- controlled gameplay capture;
- camera framing screenshots at supported viewports;
- FMOD event and parameter traces;
- listening tests for transition, masking, and silence;
- narrative review against the dramatic contract.

Do not claim a story effect is verified solely because code compiles.

## Implementation Boundary

An implementation plan authorizes documentation and planning artifacts only. Modify
runtime code, scenes, FMOD projects, or assets only when the user explicitly requests
implementation.
