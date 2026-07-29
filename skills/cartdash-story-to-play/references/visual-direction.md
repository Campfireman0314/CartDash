# Visual Direction For Experience Slices

## Purpose

Use visual design to make social and systemic state readable without turning the world
into a tactical overlay.

Read `docs/design/art-audio-direction-bible.md` first. That repository document owns
the canonical style, setting, rendering, lighting, weather, character, animation,
camera, UI, accessibility, and performance constraints. This reference only explains
how to specify those constraints inside an experience slice.

## Over-The-Shoulder Staging

- Keep enough peripheral space to read customers, neighboring vendors, exits, and
  approaching authority in one composition.
- Keep the cart in frame when income, mobility, confiscation, or escape is at stake.
- Let threats enter through environmental motion before centering them.
- Avoid camera cuts that disclose information the player character cannot know.
- Use camera compression only when the world is actually reducing available space.

## Environment As State

Show escalation through changes that exist in the street:

- pedestrians changing direction or leaving gaps;
- neighboring stalls packing, shielding, or going quiet;
- shutters closing and parked vehicles moving;
- temporary barriers, painted lines, notices, inspection vehicles, and cleared curb;
- stock, stains, table marks, trash, and missing objects after an encounter.

Preserve residue between scenes. A cleared street should not look like a clean level
reload.

## Character And Crowd Legibility

- Give authority unified, geometric silhouettes and synchronized movement without
  removing individual human behavior.
- Give vendors asymmetric loads, repairs, improvised extensions, and habitual gestures.
- Stage crowds as customers, witnesses, helpers, informants, or self-protecting people;
  do not treat them as a single panic particle system.
- Express relationship changes through distance, eye line, access to shared space, and
  willingness to touch or guard another person's cart.

## Color And Material

- Keep the city broadly low-saturation.
- Reserve warmer, worn, heterogeneous materials for lived-in vendor spaces.
- Use colder and more standardized materials for institutional objects and markings.
- Avoid a simple good/warm versus evil/cold code; allow overlap and contamination as
  the street changes.

## Cue Specification

For each `VIS` cue, record:

- triggering state;
- player-visible object or performance;
- entry and exit behavior;
- persistence after the beat;
- failure case at the widest and narrowest supported view;
- implementation owner or proposed Godot entity.
