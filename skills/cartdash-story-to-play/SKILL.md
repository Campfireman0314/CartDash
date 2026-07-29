---
name: cartdash-story-to-play
description: Translate Cart Dash literary material, character records, storyboards, scenes, or narrative beats into traceable playable experience slices that connect dramatic intent, player verbs, systemic state, persistent consequences, visual direction, sound and FMOD cues, Godot implementation planning, and verification evidence. Use when planning or auditing how Cart Dash story material becomes gameplay, feedback, camera staging, art direction, audio direction, technical design, implementation slices, or cross-discipline handoff artifacts.
---

# Cart Dash Story To Play

Turn one bounded story beat into an experience slice whose narrative, mechanics,
visuals, sound, engineering tasks, and evidence remain traceable to one another.

## Load Project Context

Read these files completely before translating a slice:

1. `skills/project_context.md`
2. `docs/story/story-foundation.md`
3. `docs/story/playable-storyboard-v0.1.md`
4. `docs/design/world-model-and-feedback-notes.md`
5. `docs/design/art-audio-direction-bible.md`
6. `docs/design/accessibility-replay-and-input-policy.md`

If a source is missing, record the gap instead of inventing replacement canon. For an
implementation plan, also inspect `project.godot`, the relevant scenes, prefabs, scripts,
and current Git state. Read
`docs/production/provenance-and-contributor-policy.md` when a slice introduces or
changes photographs, recordings, external assets, contributors, credits, or generated
material.

## Choose The Operation

- **Create**: Generate a new slice package from a story beat or storyboard entry.
- **Revise**: Update an existing slice after story, design, or code changes.
- **Audit**: Check an existing slice for broken traceability or cross-discipline drift.
- **Plan implementation**: Complete the engineering and evidence sections without
  modifying runtime code unless the user separately requests implementation.

Keep the slice bounded to one playable change in situation. Split it when it contains
multiple independent dramatic turns, locations, or player goals.

## Create A Slice Package

Run:

```powershell
python skills/cartdash-story-to-play/scripts/new_slice.py `
  <slice-id> `
  --title "<title>" `
  --storyboard-ref "<source heading or beat ID>" `
  --repo .
```

This creates `docs/experience/<slice-id>/` from the templates in
`assets/experience-slice-template/`. Use lowercase hyphenated slice IDs.

## Translation Workflow

### 1. Establish The Source Boundary

Separate:

- documented source material;
- existing Cart Dash canon;
- a design inference grounded in that material;
- a new fictional proposal;
- an unresolved decision.

Never silently convert a real-world allegation into fictional fact. Read
`references/narrative-to-mechanics.md` before interpreting source characters, choices,
or consequences.

### 2. Write The Dramatic Contract

Define the situation before and after the slice, the pressure applied, what the player
may choose to protect, and the intended change in understanding. Do not describe an
emotion as the target unless the world provides perceivable reasons for it.

Complete `experience-brief.md` first. Stop and mark unresolved questions when the
dramatic contract depends on missing story decisions.

### 3. Build The Playable Loop

For every beat, specify:

```text
perception -> player verb -> world response -> readable feedback -> persistent residue
```

Complete `mechanic-contract.md`. Give every important state a player-facing cue. Avoid
personality meters; model the conditions that make a survival strategy useful.

Read `references/narrative-to-mechanics.md` for the Cart Dash translation rules.

### 4. Align Visual And Sound Feedback

Complete `visual-audio-cue-sheet.md` only after the mechanic states exist.

- Read `references/visual-direction.md` for over-the-shoulder staging, environmental
  legibility, cart framing, crowds, materials, and institutional imagery.
- Read `references/audio-direction.md` for diegetic layers, silence, cart sounds,
  enforcement telegraphy, and provisional FMOD parameter mappings.

Do not add a visual or sound cue merely to decorate a mood. Link it to a beat, state,
or persistent consequence.

### 5. Preserve Traceability

Complete `traceability-matrix.md` with stable IDs:

- `BEAT-##` for narrative/playable beats
- `MECH-##` for mechanics and state transitions
- `VIS-##` for visual cues
- `AUD-##` for audio cues
- `IMPL-##` for implementation tasks
- `EVID-##` for verification evidence

Every required beat must reach at least one implementation task and one evidence item.
Every implementation task must trace back to a beat; reject orphan features.

Read `references/artifact-contract.md` for schemas and gate criteria.

### 6. Produce The Implementation Slice

Complete `implementation-slice.md` after inspecting the repository. Name actual Godot
scenes, nodes, resources, scripts, signals, saved state, and FMOD events or parameters
when known. Mark proposed entities as proposed.

Keep tasks ordered by dependency and small enough to verify independently. Describe
tests and runtime evidence in proportion to risk. Read
`references/implementation-planning.md` before producing the handoff.

### 7. Run Gates

Complete `gate-report.md`, then run:

```powershell
python skills/cartdash-story-to-play/scripts/validate_slice.py `
  docs/experience/<slice-id>
```

Use `--strict` only when the package is claimed implementation-ready. Fix structural
errors before handoff. A strict pass does not replace design judgment or runtime tests.

## Non-Negotiable Gates

Reject or revise the slice when any statement is true:

1. A mechanic has no dramatic purpose.
2. A consequential hidden state has no perceivable feedback.
3. Visual and audio cues imply different world states.
4. A major choice changes only dialogue and leaves no social or material residue.
5. An implementation task cannot be traced to a storyboard or beat.
6. Real hardship has been reduced to a score bonus, collectible, or morality label.
7. A number has no stated real-world meaning or tuning hypothesis.
8. The slice requires unseen information that violates the close over-the-shoulder
   viewpoint.
9. A visual/audio parameter has no authoritative state owner and transition contract.
10. A canonical actor or prop named by the dramatic contract has no runtime mapping.
11. Evidence names a test that no listed command or runner executes.
12. Viewport evidence claims composition coverage without exercising distinct aspect
    ratios.

## Output Discipline

- Preserve unresolved decisions as explicit questions.
- Distinguish current repository behavior from proposals.
- Prefer diegetic feedback before HUD text.
- Make short-term benefits and long-term costs visible for every survival strategy.
- Do not implement code unless the user explicitly requests implementation.
- Update source story documents only when the user changes canon.
