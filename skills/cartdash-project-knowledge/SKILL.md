---
name: cartdash-project-knowledge
description: Apply and maintain Cart Dash canonical project knowledge across story, world simulation, art, animation, camera, UI, audio, accessibility, replay, production, provenance, and technical planning. Use when answering project-direction questions, reviewing proposals or assets for fit, reconciling cross-discipline decisions, updating the project bibles, or preparing Cart Dash implementation work that must respect established canon.
---

# Cart Dash Project Knowledge

Treat repository documents as canonical. Use this skill to retrieve, reconcile, and
maintain them; do not duplicate their detailed content into this file.

## Locate The Repository

Work from the Cart Dash repository root. Confirm it contains `project.godot`,
`docs/story/story-foundation.md`, and `docs/design/world-model-and-feedback-notes.md`.
If the repository is unavailable, state the gap and avoid presenting remembered details
as current canon.

## Route The Task

Read every selected file completely before acting.

- Story premise, characters, real-source boundaries, or ending logic:
  `docs/story/story-foundation.md`
- Chapter structure and playable events:
  `docs/story/playable-storyboard-v0.1.md` and the relevant file under
  `docs/story/scripts/`
- Livelihood, exposure, enforcement, social response, consequence, or vehicle logic:
  `docs/design/world-model-and-feedback-notes.md`
- Visual style, environment, lighting, weather, characters, animation, camera, UI,
  voice, ambience, music, or audiovisual performance:
  `docs/design/art-audio-direction-bible.md`
- Input, accessibility, captions, optional hints, saves, replay, randomness, patrol
  learning, or Cinema Mode:
  `docs/design/accessibility-replay-and-input-policy.md`
- Runtime architecture, infrastructure, tools, milestones, testing, or target hardware:
  `docs/design/development-infrastructure-blueprint.md`
- Photographs, recordings, external assets, contributors, privacy, licenses, AI use, or
  credits: `docs/production/provenance-and-contributor-policy.md`

Read `skills/project_context.md` when a task depends on current prototype intent or
asset status. Inspect runtime files and Git state before claiming what is implemented.

## Classify Statements

Label important claims as one of:

- **Canonical**: explicitly established by current repository documents or the user.
- **Current**: verified in code, scenes, assets, configuration, or build output.
- **Proposed**: a new design or engineering recommendation.
- **Open**: intentionally unresolved or lacking evidence.

Do not convert a proposal into canon through confident wording. Do not describe canon
as implemented without repository evidence.

## Resolve Conflicts

Use this precedence:

1. the user's newest explicit decision;
2. repository canonical documents;
3. current implementation as evidence of behavior, not authority over design;
4. older notes, prototypes, and external references.

When a new user decision changes canon, update the repository document that owns the
decision and reconcile direct cross-document conflicts. Preserve unrelated content and
record intentionally open questions instead of guessing.

## Apply Non-Negotiable Checks

Reject or flag work that:

- announces personality, morality, or four-route scores instead of modeling conditions;
- makes authority omniscient or hides identifiable on-duty enforcement;
- permits confirmed officer presence to coexist with routine continued trading;
- turns resistance into uncomplicated power or loss into a consequence-free reset;
- lets audiovisual distortion outrun recognition, legibility, or 60 FPS on the target;
- uses party-game, cozy, neon-cyberpunk, photorealistic, or heroic-rebellion shorthand;
- carries gameplay-critical information only through sound, color, or unseen state;
- penalizes accessibility use through endings, achievements, or unlocks;
- ships an asset without provenance, permission, privacy review, and credit status;
- reproduces a real company, park, person, license plate, badge, insignia, or security
  detail as fictional fact;
- confuses a fixed plot spine with fixed material outcomes or identical escapes.

## Produce Project Work

For questions or reviews, cite the owning repository document and distinguish canon
from recommendations.

For documentation changes:

1. edit the owning canonical file first;
2. update dependent summaries or links only where they conflict;
3. preserve explicit open decisions;
4. run Markdown link and whitespace checks;
5. report any canonical/global-copy drift.

For translating one story beat into gameplay, use `cartdash-story-to-play` in addition
to this skill. Let this skill supply project constraints and let the operational skill
own experience-slice traceability, implementation tasks, and evidence gates.

For implementation planning or code changes, inspect `project.godot`, relevant scenes,
scripts, resources, FMOD integration, tests, and Git state. Do not implement runtime
code unless the user requests implementation.

## Maintain Repository-First Copies

The repository copy is authoritative. A personal or global installed copy is a
discoverability mirror only. Update the repository first, validate it, then synchronize
the mirror without allowing mirror-only edits to become canon.

