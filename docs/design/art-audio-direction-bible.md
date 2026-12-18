# Cart Dash Art and Audio Direction Bible

Status: canonical pre-production direction  
Last updated: 2026-07-29  
Scope: visual identity, environment, characters, animation, camera, UI, sound,
voice, music, weather, and performance-facing presentation constraints.

## 1. Creative North Star

> Recognition before distortion.

Cart Dash must first resemble an ordinary Chinese technology-park street closely
enough that players recognize its labor, materials, traffic, and institutional
routine. Distortion enters gradually through framing, repetition, pressure, residue,
sound, and the increasingly regular behavior of the city. The opening must not feel
like a stand-up routine, a caricature, or an announced dystopia.

The visual language is coarse and deliberately uncanny. It is not nostalgic pixel art
and not an attempt to reproduce hardware limitations literally. The world remains
readable, materially credible, and close to everyday experience while its low-poly
construction, reduced surfaces, and controlled rendering artifacts keep it slightly
unsettled.

## 2. Fictionalized Place

The real-world morphological anchor is the technology-park area around 599 Wangshang
Road, Binjiang District, Hangzhou. Cart Dash does not reproduce that address or name a
real company, park, street, city, department, or individual.

Preserve these recognizable spatial facts:

- a large corporate campus side or rear gate rather than a residential neighborhood;
- asphalt road, pale tiled pedestrian paving, pale concrete buildings, plastic signs,
  ordinary curbs, gate barriers, badge readers, guard booth, exterior delivery
  storage, and corporate information screens;
- worker, contractor, cleaner, rider, visitor, shuttle, ride-hailing, and park-vehicle
  traffic rather than sustained household life;
- vending carts collecting around crossings and turning areas;
- queues that can obstruct a vehicle's genuine turning radius;
- gate guards leaving the booth to clear congestion;
- more carts, smoke, grease, and discarded packaging at night.

Fictionalize topology, facade arrangement, names, brands, signs, license plates,
screens, uniforms, insignia, and security details. Reference photography is subject to
the production provenance and privacy policy.

## 3. Environment And Materials

### 3.1 Geometry

- Use low-poly construction for buildings, carts, characters, and major props so the
  world shares one geometric language.
- Keep strongly visible flat facets. Do not smooth away the coarse construction in an
  attempt to make individual assets more realistic.
- Build architecture from ordinary, repeated modules. The technology park should feel
  familiar partly because many such parks look interchangeable.
- Use dynamic LOD where evidence shows it is needed, with controlled transitions.
  Short fog distance and abrupt LOD popping are not part of the desired style.
- Build **one hero evolving mainline story street** embedded inside a connected
  surrounding urban chase-and-run district large enough to support **at least 8 minutes
  of continuous pursuit, evasion, and cat-and-mouse gameplay** (the game's second core
  mechanism alongside street-food trading). Beyond the bounded chase district, do not
  turn distant horizon scenery into an open-world city promise.

### 3.2 Surfaces

- Derive many surfaces from photographed real materials, then crop, de-identify,
  simplify, reduce resolution, posterize, and dither them.
- Prefer broad color patches for sweat, grease, dirt, fading, and wear. Avoid precise
  pore, stain, or micro-scratch realism.
- Use restrained variation across asphalt, pale tile, concrete, painted metal,
  tarpaulin, laminated menus, plastic stools, packing tape, and cheap printed signs.
- Preserve readable material differences even after reduction. A hot metal pan, wet
  cardboard, plastic awning, and concrete curb must not collapse into the same surface.

### 3.3 Rendering

The target language takes cues from *Obsessed: Trace* and selected PSX-era artifacts:

- low internal rendering resolution with crisp native-resolution UI;
- nearest-neighbor texture filtering where it preserves readability;
- controlled texture warping and vertex jitter;
- reduced color precision and deliberate dithering;
- flat-faceted lighting and intentionally limited surface detail.

These effects are authored tools, not a single full-screen novelty filter. Their
strength must be independently parameterized so art direction, performance, and later
motion-accessibility decisions can be tuned without rebuilding materials.

## 4. Color, Light, Smoke, And Weather

### 4.1 Color

- Keep public architecture and road surfaces pale, low-saturation, and ordinary.
- Let vendor carts introduce heterogeneous paint, food color, patched fabric, packaging,
  and personal objects without turning the street into a festival palette.
- Institutional objects may be more standardized and cooler, but do not encode vendors
  as morally warm and enforcement as morally cold.
- Do not use neon cyberpunk lighting.

### 4.2 Day And Night

- Daylight is hard, hot, and slightly polluted.
- Night streets are poorly lit by public infrastructure.
- Cart bulbs create vivid local working islands. Their warmth is a practical condition,
  not a moral aura.
- Cart lights switch on automatically while trading, consume the cart battery, weaken
  or flicker when voltage falls, and switch off during pack-up.
- Deep night still contains corporate labor. Gates, badge readers, announcements,
  deliveries, and late workers remain active; the park does not become abandoned at a
  conventional closing hour.

### 4.3 Smoke And Heat

- Routine smoke follows believable airflow and cooking sources.
- Use slight heat distortion only near stoves.
- During authored narrative or pursuit moments, smoke may be shaped more expressively,
  but it must still communicate a readable source, route, or obstruction.
- Ordinary hot-summer conditions have almost no wind.
- The Chapter 1 wind-borne title object is a small, explicit artistic exception.

### 4.4 Chapter 6 Storm

- Forecast rain before the concentrated cleanup, with enough uncertainty that vendors
  reasonably wager it will arrive later.
- Bring the rain suddenly just before or as the operation escalates.
- Increase density with the narrative rhythm and keep it active through the playable
  escape.
- Avoid theatrical lightning and thunder punctuation.
- Allow selective flooding, soaked stock, collapsed awnings, smeared notices,
  electrical damage, abandoned cookware, and ruined packaging across the street.
- Clear the rain shortly after the clearing operation. The timing supplies the irony;
  no dialogue needs to explain it.

## 5. Characters, Clothing, And Animation

### 5.1 Protagonist

- Support male and female protagonists with the same age, history, ability, economic
  responsibility, and fundamental characterization.
- Preserve former delivery-rider traces through a fictional jacket, helmet, reflective
  material, rain cover, or repurposed insulated box.
- Allow shoulder swapping while preserving the close over-the-shoulder baseline.

### 5.2 Named And Background Characters

- Build named vendors and narrative workers as bespoke characters.
- Build background workers from controlled modular combinations rather than unrestricted
  random generation.
- Preserve readable facial performance without muscle-level facial simulation.
- Differentiate background protagonist reactions and work roles through posture,
  carrying, clothing layers, tools, and timing rather than exaggerated silhouettes.

### 5.3 Institutional Identity

- Park guards wear fictional fluorescent-yellow and navy traffic-style jackets.
- Urban-management enforcement officers wear clearly identifiable fictionalized
  uniforms based on official navy and sky-blue standards.
- Use `城市管理执法人员` in formal Chinese documents, `城管` in ordinary dialogue, and
  `urban-management enforcement officers` in English production documentation.
- Never disguise an on-duty enforcement encounter as an unidentified civilian visit.

### 5.4 Motion

- Use interpolated animation with controlled stiffness. Do not imitate a low frame-rate
  stop-motion pipeline that burdens animation production or delays input response.
- Keep ordinary performance grounded and observational.
- Let physics govern routine prop motion. Use authored constraints and animation for
  narrative beats and pursuit moments where uncontrolled physics would obscure intent.
- Ordinary dialogue constrains movement and view without necessarily cutting control.
  Important scenes may use conventional cinematic cuts and bespoke staging.
- Preserve responsive cooking, walking, pushing, and riding even when character motion
  is intentionally a little stiff.

## 6. Carts, Props, And Residue

The cart must visibly carry business history. Its condition cannot live only in menus.

- Use movable props to show prosperity, depleted stock, rushed packing, repairs,
  makeshift extensions, damage, and loss.
- Separate props into working or pickable items, state-display props, reactive physical
  props, and static dressing.
- Permit meaningful ingredient and tool pickup, but do not turn cooking into VR-style
  hand manipulation.
- Let tires, battery, frame, load, cookware, straps, lights, and dirt provide both
  mechanical and presentation evidence.
- Preserve residue across scenes: stains, wheel marks, missing tables, torn notices,
  discarded bags, repaired welds, damaged awnings, and empty pitches.

## 7. Camera And Interface

### 7.1 Camera

- Use a close over-the-shoulder camera with enough peripheral field to read customers,
  neighboring stalls, traffic, exits, and approaching officers.
- Keep the cart visible when livelihood, inventory, confiscation, or escape is at stake.
- Retain the established over-the-shoulder distance during ordinary play.
- Use authored camera profiles for important dialogue and narrative sequences.
- Avoid revealing information unavailable to the protagonist.
- Avoid short fog, arbitrary zoom shocks, and abrupt LOD changes as pressure devices.

### 7.2 UI

- Use flyer, sticker, tape, cheap-print, and pasted-notice language for the interface
  shell.
- Render Chinese and localized text cleanly at native resolution.
- Keep messages fully readable; distressed styling may affect framing and surfaces, not
  character recognition.
- Use conventional PC interaction patterns where a diegetic solution would obscure
  meaning.
- Combine readable world prompts with small crisp overlays when necessary.
- Keep gameplay-assistance hints separate from the core visual language and governed by
  the accessibility policy.

## 8. Sound World

### 8.1 General Rule

Sound should reveal work, distance, social knowledge, and institutional pressure. It
must not turn the street into an exaggerated comedy track or fill every quiet space.
Retro processing may roughen the sound, but semantic and spatial information must
remain intelligible. Do not use literal 8-bit sound as the general aesthetic.

### 8.2 Exterior Anchors

Prioritize:

- cart motors, wheels, loose cookware, burners, oil, chopping, packaging, and payment
  notifications;
- gate barriers, badge readers, cicadas, corporate announcements, traffic, shutters,
  footsteps, and exterior delivery activity;
- crowd conversation, order calls, gossip, warnings, phone audio, and changing queue
  density;
- identifiable enforcement vehicles, radios, whistles, boots, barriers, formal barks,
  and confiscation hardware.

Do not add deep-building HVAC or office-interior layers to exterior scenes. Cicadas may
grow stronger during the hottest and quietest periods. Corporate announcements mix
cheerful culture language, procedures, and safety notices without sounding written as
villain dialogue.

### 8.3 Voice Layers

Use four distinct voice layers:

1. Important narrative scenes receive complete Chinese voice acting.
2. Semantic barks use understandable warnings, names, orders, and signature phrases.
3. Routine displayed dialogue may use restrained Zelda-like vocal syllables.
4. Background crowds use indistinct conversation without semantic subtitles unless a
   line becomes narratively or mechanically meaningful.

Regional identity should be audible but softened enough for broad intelligibility.
The protagonist receives contextual breathing, counting, muttering, and reactions to
heat, spoilage, cart strain, fatigue, and pressure. Male and female performances follow
the same characterization and gameplay contract.

Chinese is the only voiced language. Simplified Chinese, English, Russian, and Japanese
are planned for text, UI, and subtitles.

### 8.4 Music

- Keep ordinary trading music barely heard and allow it to emerge from labor rhythms
  only when business becomes sufficiently active.
- Keep instrumentation open for musicians; retro character comes from arrangement,
  texture, and processing rather than a mandatory chip-sound palette.
- Build pursuit music progressively. Confirmed officer arrival must not jump directly
  to the musical climax.
- Remove BGM after the concentrated cleanup while retaining a thin, credible exterior
  sound bed. Total silence would be too visibly authored.

## 9. Accessibility Coupling

- Every critical audio cue requires a visual or caption equivalent.
- Every critical visual state requires adequate contrast, motion, spatial staging, or
  another redundant cue; color alone is insufficient.
- Speaker labels, semantic captions, audio ducking, remapping, and optional assistance
  UI follow `accessibility-replay-and-input-policy.md`.
- Accessibility assists never change story outcomes, achievements, unlocks, or the
  validity of a run.

## 10. Performance Target

- Initial platform: Windows PC, keyboard and mouse.
- Baseline reference machine: 2019-era Legion Y7000P-class laptop, Intel i7-9700H-class
  CPU, GTX 1650, and 16 GB RAM.
- Provisional output target: 1920x1080 at a mandatory 60 FPS.
- Worst-case benchmark: crowded Chapter 6 storm escape with expressive smoke, wet
  surfaces, lights, traffic, vendors, and enforcement present.
- Use controlled dynamic LOD, instancing, pooling, bounded transparency, and measured
  shadow and skinning budgets. Visual identity does not excuse missed frame targets.

## 11. Anti-References

Do not drift toward:

- party-game chaos or slapstick physics;
- cheerful mobile-game low-poly styling;
- cozy cooking fantasy;
- neon cyberpunk street spectacle;
- AAA photorealism;
- heroic rebellion fantasy;
- misery pornography;
- apocalyptic cleanup spectacle;
- 8-bit nostalgia as the primary audiovisual identity.

## 12. Intentionally Open Decisions

- Exact strength and user-facing availability of motion-reduction controls.
- Measured LOD distances, crowd counts, transparency, shadow, and animation budgets.
- Final music instrumentation and composer-specific vocabulary.
- Exact facial rig and shared animation-retargeting solution.
- Final calibration of warmth, saturation, jitter, texture warping, and dithering after
  representative street, face, cart, and Chapter 6 performance tests.
