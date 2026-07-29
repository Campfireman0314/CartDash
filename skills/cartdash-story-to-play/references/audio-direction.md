# Audio Direction For Experience Slices

## Purpose

Use sound to reveal labor, commerce, social relationships, spatial pressure, and
institutional escalation before relying on music or HUD warnings.

Read `docs/design/art-audio-direction-bible.md` and
`docs/design/accessibility-replay-and-input-policy.md` first. Those repository
documents own the canonical sound world, voice layers, music restraint, captioning,
mix, and redundant-cue requirements. This reference only explains how to specify them
inside an experience slice.

## Diegetic Layers

Design from these layers as relevant:

1. **Labor**: chopping, burners, oil, ladles, packaging, stools, water, and breath.
2. **Commerce**: payment notifications, order calls, queue speech, bargaining, and
   neighboring sales rhythms.
3. **Cart body**: wheel chatter, loose cookware, motor strain, suspension, stock load,
   damage, and surface changes.
4. **Street chorus**: WeChat voice messages, warnings, gossip, shutters, traffic, and
   footsteps changing direction.
5. **Enforcement**: distant radios, whistles, vehicle idle, synchronized boots,
   barriers, clipped formal language, and confiscation hardware.
6. **Residue**: missing sound sources, interrupted loops, empty reverberation, and
   deliberate silence after clearance.

## Telegraphy

- Introduce enforcement through spatially credible sound before direct visibility when
  geometry permits.
- Let experienced vendors react to subtle cues before the new player understands them.
- Avoid universal alarm stingers that flatten low-level patrol and full crackdown into
  the same event.
- Preserve ambiguity when the source is distant or socially relayed.

## Music

Use music sparingly. Prefer rhythms emerging from work and the street. When score is
used, map it to dramatic transition rather than raw danger level. Build pursuit music
gradually instead of jumping to a climax at first confirmation. After confiscation or
clearance, remove BGM while retaining a thin credible environmental bed rather than
designing theatrical total silence.

## Provisional FMOD State Vocabulary

Treat these as proposals until the project audio model is agreed:

| Parameter | Meaning | Candidate range |
| --- | --- | --- |
| `enforcement_stage` | ambient presence through coordinated clearance | discrete 0-5 |
| `exposure` | how visible and administratively vulnerable the stall is | continuous 0-1 |
| `crowd_tension` | local social reaction, not global danger | continuous 0-1 |
| `cart_load` | audible physical load and cookware movement | continuous 0-1 |
| `cart_damage` | persistent mechanical degradation | continuous 0-1 |

Do not create parameters without a gameplay owner and an audible test plan.

## Cue Specification

For each `AUD` cue, record:

- triggering state and source position;
- event or layer behavior;
- parameter inputs and ownership;
- transition and stop conditions;
- masking priority;
- persistence or changed absence afterward;
- verification capture or listening test.
