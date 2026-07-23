# Experience Slice Artifact Contract

## Package

Each slice lives at `docs/experience/<slice-id>/` and contains:

| File | Responsibility |
| --- | --- |
| `experience-brief.md` | Source boundary and dramatic contract |
| `traceability-matrix.md` | Cross-discipline links and stable IDs |
| `mechanic-contract.md` | Player loop, states, choices, and persistence |
| `visual-audio-cue-sheet.md` | State-driven visual and sound direction |
| `implementation-slice.md` | Godot/FMOD mapping, tasks, and evidence plan |
| `gate-report.md` | Readiness decision and unresolved risks |

Use the same `slice_id`, title, storyboard reference, and status in every file.

## Stable IDs

- `BEAT-##`: one change in playable situation.
- `MECH-##`: one player verb, rule, state transition, or persistent consequence.
- `VIS-##`: one visual cue or staging rule.
- `AUD-##`: one sound cue, layer, transition, or parameter behavior.
- `IMPL-##`: one independently verifiable implementation task.
- `EVID-##`: one test, capture, log, or review artifact.

Do not renumber IDs after another artifact references them. Deprecate an ID and explain
its replacement when a beat is removed.

## Traceability Rules

Each required `BEAT` row must identify:

1. a source statement or storyboard reference;
2. what changes in the player's understanding or situation;
3. at least one player perception or verb;
4. at least one `MECH` state or rule;
5. player-readable `VIS` or `AUD` feedback;
6. any persistent social or material residue;
7. at least one `IMPL` task;
8. at least one `EVID` item.

Reject orphan `MECH`, `VIS`, `AUD`, or `IMPL` IDs.

Strict readiness additionally requires:

- every ID referenced by the matrix to be defined in its owning artifact;
- every visual cue to state narrow/wide viewport failure cases and evidence;
- every audio cue to state masking priority and evidence;
- every implementation task to name concrete existing or proposed repository paths;
- every evidence item to name a reproducible command or artifact path;
- every named test scene or test target to be executed by a listed command or runner;
- implementation tasks to appear after all tasks named in their dependency field;
- visual composition evidence to exercise genuinely different aspect ratios;
- every visual/audio parameter to have an authoritative state owner and transition;
- the active integration scene to explicitly disable, replace, or isolate conflicting
  prototype behavior;
- every canonical prop or actor required by the dramatic contract to have a runtime entity or a named
  prerequisite task.

## Readiness Levels

- `draft`: the dramatic contract or alternatives remain open.
- `review`: all six artifacts exist and traceability is structurally complete.
- `ready`: gates pass, engineering mapping uses inspected repository entities, and
  verification evidence is specified.
- `implemented`: runtime work exists but has not necessarily passed verification.
- `verified`: required evidence exists and the slice matches its contract.

Only use `ready` after strict validation passes. The validator checks structure, not
creative quality.

## Gate Decision

Use one result in `gate-report.md`:

- `PASS`: safe to enter implementation.
- `REVISE`: bounded design issues must be corrected first.
- `BLOCKED`: a missing canon or product decision prevents honest planning.
