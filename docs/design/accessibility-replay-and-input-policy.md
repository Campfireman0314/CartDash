# Cart Dash Accessibility, Replay, And Input Policy

Status: canonical pre-production policy  
Last updated: 2026-07-29  
Scope: difficulty, keyboard and mouse input, hearing access, optional assistance UI,
save recovery, replay behavior, controlled randomness, patrol adaptation, and Cinema
Mode.

## 1. One Tuned Experience

Cart Dash has one deliberately tuned mechanical experience. It does not currently use
story, normal, and hard difficulty presets, and it does not expose separate cooking,
economy, or pursuit difficulty levels.

Accessibility options remove access barriers rather than grade the player. Enabling
them must not change:

- story events or available endings;
- relationship and material consequences;
- achievements or completion records;
- chapter, Cinema Mode, or replay unlocks;
- whether a run is described as legitimate or complete.

Do not label accessibility settings as cheats or easy mode.

## 2. Keyboard And Mouse

The initial release target is Windows PC with keyboard and mouse. Controller support is
not part of the current production commitment.

- Make every gameplay action rebindable.
- Make menu, phone, pause, confirmation, cancellation, camera, and accessibility actions
  rebindable as well.
- Detect duplicate and unreachable bindings before accepting a layout.
- Provide restore-by-section and restore-all defaults.
- Provide hold/toggle alternatives for sustained actions where either interaction can
  reasonably work.
- Keep mouse sensitivity and axis inversion independently configurable for ordinary and
  aimed or constrained camera states.
- Never require a rapid repeated input rate for a story-critical action without an
  alternative.
- Keep prompt glyphs synchronized with the active binding, including during authored
  dialogue and pursuit sequences.

## 3. Deaf And Hard-Of-Hearing Access

### 3.1 Subtitles And Captions

- Subtitle every meaningful spoken line, including full dialogue, semantic barks,
  warnings, names, orders, signature phrases, phone audio, and corporate announcements.
- Identify speakers by readable name or role. Do not rely on text color alone.
- Caption mechanically or narratively important non-speech sounds, including direction
  when it matters: `[whistle in the distance]`, `[vehicle approaching from the right]`,
  `[rear wheel leaking]`, or `[shutter closing behind you]`.
- Do not caption undifferentiated ambience merely to fill the screen.
- Give captions enough duration to read and prevent simultaneous speakers from
  overwriting one another.
- Support subtitle and caption size, background opacity, and speaker-label controls.

### 3.2 Redundant Cues

No gameplay-critical information may exist only in audio. Officer arrival, a failing
wheel, a weakening battery, an unsafe burner, an approaching vehicle, an NPC warning,
and a route closure each require an appropriately timed visual, animation, world-state,
caption, or optional UI equivalent.

The equivalent cue must preserve meaning rather than merely indicate that some sound
occurred.

### 3.3 Mix Controls

- Provide separate controls for master, dialogue, sound effects, ambience, music, and
  interface or phone audio.
- Provide adjustable background ducking while intelligible speech plays.
- Ensure retro processing never removes semantic clarity from warnings and dialogue.

## 4. Optional Assistance UI

Directional and state-assistance overlays are disabled by default. A clearly named
accessibility option enables them.

When enabled, assistance UI may communicate:

- direction of important off-screen warnings or approaching hazards;
- the source of a critical sound caption;
- an interaction target obscured by crowding;
- a binding or timing window that cannot otherwise be perceived reliably;
- a critical cart, burner, or order state already owned by gameplay simulation.

Assistance UI must remain restrained, readable at native resolution, and visually
separate from fictional signage. It may reveal only information the protagonist could
hear, see, feel, or infer at that moment. It must not expose hidden patrol logic,
omniscient routes, NPC intentions, or future incidents.

## 5. Motion And Rendering Comfort

The final user-facing motion options remain open. Production infrastructure must still
parameterize these effects independently from the start:

- camera shake;
- chase camera compression and acceleration response;
- field of view;
- vertex jitter;
- texture warping;
- dithering and low-resolution presentation strength;
- weather and smoke density where reduction does not hide gameplay state.

Do not bake these effects irreversibly into assets or one monolithic shader. Later
comfort testing must be able to reduce an effect without disabling unrelated art
direction.

## 6. Campaign Structure And Variation

Every campaign follows the same seven-chapter plot spine. Player history changes
material conditions, relationships, available actions, escape behavior, knowledge,
and endings rather than replacing the central events with unrelated plot branches.

Approximately 30-40 minutes per chapter is an early planning reference, not a minimum,
cap, or content mandate. Each chapter's script and pacing tests own its current estimate;
a chapter may run shorter or longer when its playable dramatic structure needs the
time. Do not cut necessary story or pad routine play to normalize chapter length. The
standard campaign's total duration remains open until representative chapter builds
have been paced. Connected surrounding chase-and-run district routes are designed to
support at least 8 minutes of continuous pursuit, evasion, and cat-and-mouse gameplay
(with individual chapter encounters pacing shorter or longer as their dramatic structure
requires).

### 6.1 Controlled Randomness

Use controlled randomness inside authored chapter envelopes:

- customer arrival and patience variations;
- traffic timing and turning conflicts;
- patrol timing within authored windows;
- minor street incidents and crowd reactions;
- non-critical prop, weather-residue, and route occupancy variations.

Keep dramatic events, causal prerequisites, chapter order, and required character
outcomes authored. Random variation may alter the problem presented; it may not erase
the dramatic contract or manufacture an unearned consequence.

Store sufficient random state or seeds for deterministic reproduction of bugs and test
fixtures. A future public fixed-seed speed-run option remains possible but is not yet a
release commitment.

### 6.2 Patrol Adaptation

During one campaign, patrol behavior gradually learns observable escape habits in
preparation for Chapter 6. Candidate observations include repeated exits, habitual
departure times, repeatedly abandoned objects, commonly used hiding places, and routes
captured by believable witnesses or cameras.

Guardrails:

- Learn only from events the enforcement system could credibly observe, receive, or
  infer.
- Reset learned behavior for a new campaign.
- Telegraph adaptation before it removes an option through changed vehicle placement,
  visible observation, blocked exits, documents, NPC warnings, or repeated route checks.
- Never grant perfect knowledge of the player's current position or unobserved plan.
- Keep counterplay available through timing, preparation, relationships, vehicle choice,
  misdirection, or accepting a different material loss.
- Record the evidence source and reason for each adaptive change in development tools.

The goal is recognition: skilled players should realize that the city has learned the
way they escaped, not conclude that the game spawned a pursuer in the only available
exit.

## 7. Save And Recovery Model

Normal campaign play is recoverable.

- Maintain a chapter-start checkpoint.
- Maintain several rotating autosaves at authored safe states during a playable day.
- Provide suspend and resume outside atomic dialogue, incident, or pursuit sequences.
- Disable new saves during dialogue, incidents, and pursuits where partial restoration
  would create incoherent state.
- Allow players to load an earlier safe state deliberately and undo a consequence.
- Persist the consequence normally once the player continues past it; recovery is a
  player-facing rollback, not an in-fiction reversal.
- Store saves atomically, retain a recovery backup, and version campaign data.
- Explain which point will be restored before confirming a load.

Do not use autosaves to trap a player immediately after an unwanted consequence. Do not
require a full-campaign restart to explore another response.

## 8. Replay And Skipping

- After a scene has been completed once on the profile, allow its dialogue and cinematic
  presentation to be skipped cleanly.
- Keep skip input available during all previously seen non-interactive material.
- Restore the correct resulting world state rather than fast-forwarding animations while
  simulation continues unpredictably.
- Never skip a player decision, material payment, relationship choice, or required
  escape action merely because its surrounding dialogue was seen.
- Keep cooking, preparation, dialogue, and escape loops responsive enough that repeat
  mastery shortens play without requiring glitches.

## 9. Cinema Mode

Cinema Mode is an unlocked alternate playable edit, not a cutscene gallery and not a
difficulty preset.

- Target approximately two hours for all seven chapters.
- Compress repetitive preparation, routine cooking, repeated trading, and ordinary
  patrol cycles into shorter authored versions.
- Preserve defining choices, relationship consequences, important dialogue, major
  transitions, and essential escape play, including the protagonist's Chapter 6 escape.
- Preserve the fixed plot spine and the player's responsibility for the run.
- Do not provide saving, suspend/resume, or rewinding inside the run.
- Explain expected duration, reduced routine play, retained interactive pressure, and
  loss of progress on quitting in the main menu before confirmation.
- Keep accessibility settings available and consequence-neutral.

Cinema Mode requires an uninterrupted session by design. This exception must not leak
into normal campaign save behavior.

## 10. Content Notice

Before starting a new campaign or Cinema Mode, provide a concise, spoiler-light notice
covering financial distress, threatened livelihood, institutional enforcement, and
physical confrontation. Keep the notice factual and easy to revisit from the main
menu. Do not enumerate character outcomes or frame ordinary hardship as sensational
content.

## 11. Required Verification

Before release, verify:

- every action can be rebound and every prompt updates;
- all meaningful voice content has timed subtitles and speaker identification;
- every critical sound-only cue has a valid visual, caption, or optional UI equivalent;
- assistance UI defaults off and never reveals unseen information;
- accessibility options do not change narrative state or unlock logic;
- saves restore world, cart, inventory, patrol learning, relationships, and randomness
  coherently;
- previously seen scenes skip to deterministic resulting state;
- Cinema Mode communicates its rules before launch and cannot silently create a normal
  campaign save;
- the content notice is visible before first play and remains accessible from the main
  menu without revealing chapter outcomes;
- the Chapter 6 adaptive pursuit remains causal and readable across multiple player
  habit profiles.
