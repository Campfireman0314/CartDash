# Cart Dash — Sound & Voice Bible

**Pre-production direction · Godot 4.6 + C# · FMOD Studio / runtime 2.03.x target.** For scene blocking, recording, interactive mixing and the first playable. No recordings, banks, runtime behavior or benchmark results are claimed here.

- **CANON** — Inherit [Art and Audio Direction §§8–12](art-audio-direction-bible.md), the [accessibility, replay and input policy](accessibility-replay-and-input-policy.md) and the explicit story and presentation constraints of the `grounded-grit-v2` screenplays. Preserve each script's own source boundaries and conditional outcomes.
- **PROPOSAL** — Performance readings from the [character voice sheet](../story/character-voice-sheet.md) (`working-v2`), sound treatments, caption examples, production budgets and implementation mappings. Scene IDs locate beats, not new locks on draft lines, props, prices or branch outcomes.
- **OPEN** — Final takes, variants, recording counts, instrumentation, mix values and measured runtime limits. Nothing here settles unresolved story facts.

## 1. Sonic North Star — Information Before Atmosphere

**CANON.** Let the player hear what changed, where it happened and what can still be done. A wheel rub tells you something about tomorrow's repair bill. Hearing three receipts from the next stall while your own oil sits hot tells you something about the pitch. When the shutters start going down, the player still needs to hear whether their own burner is on.

Leave gaps. No wall-to-wall comedy track, slapstick impacts, cozy cooking fanfares, heroic pursuit, disaster spectacle or literal 8-bit nostalgia. Keep deep office-interior HVAC out of the exterior. Subtle lo-fi roughness or band-limiting is optional **only** if semantic and spatial information stays fully intelligible. If processing costs a consonant, a direction or the difference between two phones, remove it. Preserve uncertainty written into the scene; don't manufacture it with a bad mix.

**CANON · hard accessibility coupling.** Every critical sound needs a simultaneous, meaning-equivalent visual, animation, world-state or semantic caption cue. Caption important non-speech sounds, with direction where knowable and useful. Subtitle every meaningful voice. Voice is never the sole carrier of critical information. A flashing icon saying “something happened” is insufficient. Never rely on color alone.

**PROPOSAL · listening contract.** Pair the same underlying fact with both presentations, including when muted. Caption a continuing condition on onset or meaningful change, not every revolution or raindrop.

| What the player needs to know | World evidence | Example semantic caption or labeled subtitle |
| --- | --- | --- |
| Which wheel is rubbing? | Back wheel pulls the bars right; worn patch rolls past | `[后轮每转一圈蹭一下]` |
| Who got paid? | Receipt on the correct phone, separate from the order thread | `本摊收款提示：收款到账。` / `[隔壁摊手机报收款]` plus the spoken line if intelligible |
| Is the burner safe to move? | Flame and knob position; latch visibly seats separately | `[炉火还开着]` → `[气阀关上，火灭了]` only on shutoff |
| Is the battery weakening? | Dropping gauge needle and unsteady work light | `[摊灯嗡响，电压在降]` |
| Where is the approaching vehicle? | Moving crowd gap, then visible markings at the turn | `[右侧街口有车驶近]` then `[右侧传来对讲机杂音]` if heard there |
| Has the rain actually started? | Drops on the screen, wet tile, grip slips | `[雨点打在手机上]` → `[雨骤密，地砖湿滑]` |
| Which phone was alerted? | Correct device wakes; actual sender/thread visible on inspection | `[车把上的手机振动，群里有新消息]` when the group is identifiable |

## 2. Diegetic sound taxonomy & gameplay signal design

### A. Hero cart & mechanical diagnostics

**CANON.** The old narrow electric tricycle carries its history. Read the actual wheel, frame, battery, cargo, cooker and repair state. Preserve unresolved damage across days. No universal durability tone, upgrade jingle or overnight reset. In [Ch2](../story/scripts/chapter-02-street-speaks.md) S05–08, walking away with the delivery box costs the familiar close stove, wheel and pan layer. Shoulder webbing, steps, sliding containers and an oil stain take its place.

**PROPOSAL · record change in the same object.**

| Source / trigger | Audible diagnosis and action | Cross-check in play |
| --- | --- | --- |
| Worn rear tire while rolling, powered or pushed | One short scuff per revolution. Faster travel shortens the interval; more weight bears down harder on the rub. Stop with the wheel. Keep motor pitch separate. | In C01-S03 the Repair Shop Boss hears it **before** looking out under the shutter. In C02-S08 let him listen through the roll back. Temporary alignment can ease the pull while wear remains; a correctly replaced tire no longer scuffs. |
| Tray, bottles, lids and welded frame | Light load: long loose travel, empty tray clattering on metal. Packed: dense little bottle knocks, a creak from the frame and a muffled collective thud. Braking sends contents forward. | Hear the difference pushing out and coming home. Heavier need not mean louder. A wider cart or bigger battery also costs effort getting moving. |
| Curb, threshold, tight corner | Local scrape first, container shift on the jolt. Add a short shell crack only if an egg actually breaks. Keep deliberate cooking cracks dry and close to the pan. | Scuffed paint alone is not food loss. C01-S02 needs repeated hard pushing at the corner before a break is possible; show the leak in the tray. |
| Drive under strain / low voltage | Separate motor effort from the thin electrical whine. Let the lamp's buzz falter with its flicker, then cut with pack-up. No ticking low-health loop. | Watch the meter sag under load. No drive whine with the power off; no lamp sound without a lit lamp. |
| Cooker and securing hardware | Gas valve click, flame catch, oil hiss, wet griddle sizzle, scraper on iron, paper fold. Cut fuel sound on shutoff; residual hot metal is not a live burner. Lid catch, strap drawn tight, buckle seated are distinct contacts. | A loose lid still knocks on a turn. In C05-S09 → C06-S08 a secured pot gives a dull knock instead of dragging on the strap. Match hands, lid and visible tension. |

### B. Street work & social / territorial acoustics

**CANON.** Receipts belong to transactions, not order inquiries. Use the actual distance and time spent trading within earshot. No jealousy meter, moral sting or synchronized payment chorus. Keep the lead's `鸡蛋饼` and Uncle's `灌蛋饼` distinct. A message is evidence from a sender, not the voice of the game.

**PROPOSAL · audition the street from each side of the queue.**

- **QR receipt / Egg-Pancake Uncle.** A short phone chime and plain `收款到账。` from the paid stall. In [Ch1](../story/scripts/chapter-01-dawn-five.md) S06, a few reach Uncle; his scraper taps the rim and the price board moves. In C02-S02 the cloth stops when nearby; moving farther reduces audible overlap. In [Ch3](../story/scripts/chapter-03-best-day.md) S04–06 actual receipts may span his entire pancake before the spatula lands. Let the player hear the gap. Don't add sales to force a reaction or let the player's volume slider change what Uncle witnessed.
- **Fried-Rice Wife.** A run of WeChat-style group-order pings, clip snaps and bags marked by hand against the husband's slower wok rhythm. Leave natural gaps as the queue drains. Use original fictional sounds and branding. Distinguish incoming orders, actual payment and the platform's impersonal spoken prompts even on one cheap speaker.
- **Burger Auntie / Hotpot family.** Mold clack, bag passed, a shouted queue call reaching over heads. Across pale tiles a folding-table leg catches a joint, then drags again as someone lifts the other end. Under the canopy, pots boil and tables talk. Don't put that stall in the first breakfast bed.
- **Phone perspective.** Vibration excites the thin wooden table at dawn; damp it in a pocket and let it rattle the handlebar mount. Keep news clips and group voice notes narrow but legible through the phone speaker. Preserve the same actor, breath and oil behind the live call and its delayed compressed replay on a nearby phone (C02-S11). The world continues. Never read out silent text or give patrol posts a priority siren.
- **Evidence has edges.** In [Ch4](../story/scripts/chapter-04-road-is-not-yours.md) S09–12 the silent recording stays silent even at full volume. Don't supply missing dialogue, a reporting call or captions for events outside the recording. In [Ch5](../story/scripts/chapter-05-new-vitality.md) S11, removal from the warning group gets one ordinary vibration and a group-change notice; retaining membership gets neither.

### C. Tech-park exterior ambience & time / weather beds

**CANON.** Keep the park working after dark. Summer air is nearly still; cicadas can grow stronger in heat and quiet gaps. Culture, procedure and safety announcements sound cheerfully bureaucratic, never like a villain monologue. Keep news on its actual public screen when scripted. C05-S01 plays the whole approved-market report; any overlapping receipt is earned. No distortion to underline irony.

**PROPOSAL.** Build distance in three bands: nearby feet, oil and latches on exterior parcel lockers; the barrier motor lifting against short badge-reader beeps at the gate; distant buses, shuttles and turning traffic beyond. Vary the intervals with arrivals and shifts. Let cicadas emerge as queues thin in the heat, receding under warnings. No anonymous office drone or constant wind. At 5 AM in C01-S01–02, two plumbing coughs and a continuing pipe tremor belong inside the rental. A motion-sensor click and stairwell light mark the threshold; the bus brake, broom and distant frying oil take over outside.

### D. Enforcement — Telegraph → Passing → Recovery

**CANON.** No alarm jumpscares. Identity is legible from marked vehicles and uniforms. Route, timing and whether this street will be entered can remain uncertain. Never turn a sound, caption, music change or assistance overlay into foreknowledge. Confirmed arrival means immediate shutdown and retreat, not finishing an order or waiting for a speech.

**PROPOSAL · reuse one acoustic signature, vary its path.** Learn the vehicle's low engine and tire roll, radio squelch, occasional sourced whistle and boots on tile. Keep recognizable attacks across encounters without firing every element every time. Occlude the direct path behind a wall, leave a weaker reflected return, then restore detail at a real opening. A turn away recedes across the opening; entry brings the roll closer, an idle and eventually footsteps. Localize the perceived sound, not a hidden route waypoint.

| Phase | Foreground and player read | Limit |
| --- | --- | --- |
| Telegraph | Start with intact trade. Foot traffic peels aside, a shutter drops, hands reach for valves, a distant vendor calls. Frame an opening with moving bodies and caption the audible direction. | The C01-S07 warning starts only after ordinary night play resumes. C02-S06–07 shows a marked vehicle vanish behind a wall **in a clip**. Only the later source confirms the construction lane. No local arrival, boots or chase. |
| Passing | On actual entry, valves, catches, rolling carts and route calls replace cooking and sales. Track the engine past the listener; let a radio leak through and boots separate from it. Blocked exits need visible obstruction and a timely equivalent such as `[身后卷帘门正在落下]`. | C01-S08 is a walk-past, not pursuit. The canopy exchange is direct contact at the obstructed passage; ask about an exposed cart only on that branch. Never spawn a general warning speech. |
| Recovery | Follow receding tires and radio. C01-S09 holds two or three seconds of distant traffic, frame tick and a loose cap before a far spatula, rising shutter and backlogged order. A turn-away may resolve straight from Telegraph. | No all-clear jingle or restored inventory. C03 repeats the signature across three different interruptions. In Ch6 the first departing vehicle does **not** reopen trade; recovery becomes absence. |

**PROPOSAL · sustained 8+ minute chase-and-run acoustics (Ring 1 & Ring 2 district loops).** Because chase-and-run is the game's second core mechanism alongside street-food trading, pursuit audio must stay readable and unfatiguing across **at least 8 minutes of continuous multi-street evasion**:
- **Multi-block occlusion & corridor acoustics:** Distinct acoustic reverb/reflection profiles tell the player where they are without looking at a minimap — open slap-back off the campus perimeter arterial (Ring 2A), tight dry alley reflections in the shuttered commercial back-grid (Ring 2B), hollow concrete boom under the elevated viaduct (Ring 2C), and crunching gravel/metal fence rattle in the construction yard (Ring 2D). Enforcement engines and radios filter realistically around corners and concrete piers so the player tracks pursuit vectors by ear + directional captions.
- **Motor-off / lamp-off stealth hide-pockets:** Ducking into a shuttered recess and cutting the cart's power switch immediately drops electric motor whine and work-bulb buzz, leaving only hot metal cooling ticks, protagonist breathing, and outside truck/boot sweeps — creating natural acoustic breathers inside an 8+ minute chase.
- **Physical attrition & jettison cues:** Sustained sprints deepen battery-voltage sag whine, accelerate worn-tire scuffs, and rattle unsecured cookware on curbs/ramps; deliberately dropping a non-core crate/box triggers a heavy physical thud/scatter behind the cart that briefly draws foot-officer attention without cartoon decoy chimes.

**CANON · separate jobs. PROPOSAL · cast and record separate radio, vehicle and delivery palettes.**

| Role | Audible place and speech | Boundary |
| --- | --- | --- |
| Park Guard · 园区保安 | Gate-side handset chirp, barrier relay, traffic and access directions above a short car horn | Clears congestion and calls police in Ch4. Does not confiscate carts. |
| Urban-management enforcement officers · 城管 | Marked vehicle, clipped radio, uniform rustle, boots, camera and loading hardware. Plain work voice; short directions such as `关闭电门` only once blocked, caught, goods controlled or seizure underway. | No negotiation on approach. No role in the Ch4 confrontation. Only these officers handle enforcement seizure and loading. |
| Police · 民警 | Distinct police vehicle and radio timbre; close, steady directions to separate people and establish what happened | Ch4 public-order response, not a cleanup alert. No borrowed seizure lines or loading sounds. |

### E. Ch6 storm & Ch7 post-clearance soundscape

**CANON · [Ch6](../story/scripts/chapter-06-concentrated-cleanup.md) S01, S04–12.** The forecast suggests later rain. The first drop hits the phone early. Reach dense rain in seconds, keep it through the playable escape. No wind-up, lightning, thunder punctuation or alarm. Cut all active burner and receipt layers on confirmed arrival. Rain overtakes the PA, not the player's ability to read the road. If absent, hear only available interrupted calls and original recordings, never a surround reconstruction.

**PROPOSAL · mix by contact.** Move from screen taps to metal ticks, a brief steam hiss off hot pale tiles, paper sagging wet and shoe soles slapping water. Leave holes in the rain for the reversing truck and strap. Caption changes, not continuous noise. Give each loss its own last audible contact:

- Hotpot: wide reverse, table feet and shutter hitting ground. Narrow the outside sound with the gap; rain on the door sounds different on each side.
- Fried rice: wet bags, ledger under the cash box, loading strap taking weight. One last restrained spatula knock as the wheels lift. Remove this street source thereafter.
- Auntie: loaded lid, wet slipping shoes, strained motor, strap snapping taut. No hit accents. Let the shuttle cut sight and wall reflections confuse the lid with broken radio calls. `[墙边传来锅盖回声，方向不清]` cannot certify a fork, capture or fate. If the lead abandons their own cart, keep its sound behind them.

**CANON · aftermath.** In C06-S12 the rain abruptly dwindles to a few drops. Keep dripping eaves, a turning park vehicle, gate reader, distant traffic, work behind the door and the departing loader. The PA resumes normally. No replacement wok, hot mold or nine tables of voices. Carry the actual cart and phone outcomes into [Ch7](../story/scripts/chapter-07-still-setting-up.md).

**PROPOSAL · ordinary morning.** Let a commuter sedan pass without emphasis beneath C07-S01's bin lid, blocked-door call, reversing beep and rising shutter. No alarm clock. Stay in bed and the faint frying oil of another breakfast cart travels past the window and fades. Only a cart actually in the yard can supply nearby wheel and battery sounds. Keep available phone notifications quiet. In S10 the old group is muted; S11's two questions appear without accents or public answers. Leave a few playable seconds after the second. Rumors stay attributed, incomplete recordings. Never score a disappearance as a death.

## 3. Four-layer Chinese-only voice architecture & performance direction

**CANON · definitions. PROPOSAL · spend and playback rules in the last column.** Budget by what would be lost if the voice were cut. A warning never drops to babble to save a take.

| Layer | Definition | Recording and concurrency budget rule |
| --- | --- | --- |
| L1 | Complete Chinese VO for key narrative scenes, including meaningful phone exchanges | Budget every spoken line and reachable variant of a selected scene, both leads and necessary address changes. Protect complete takes and intentional interruptions; defer incidental chatter, never truncate the decision-bearing line. |
| L2 | Intelligible semantic barks: warnings, names, orders, signature calls, payment prompts and contact instructions | Record by speaker, addressee, intent and actual trigger. One utterance per occurrence; suppress duplicate triggers, not distinct transactions. Reserve space for urgent calls over L3/L4. Never randomize a warning into the wrong direction. |
| L3 | Restrained Zelda-like nonlexical syllables for routine **displayed** dialogue | Small character-specific pools shaped by pitch, grain and breath. At most a short onset per turn, not a beep per glyph. Avoid immediate repeats, allow silent turns, duck or stop cleanly for L1/L2. Full meaning stays in displayed text. |
| L4 | Indistinct background crowd murmurs; no semantic subtitles | Share bounded clusters by location and density. Thin or virtualize these first. If words start to matter, pull the line out, cast it as L1/L2 and subtitle it. |

**CANON · protagonist parity.** Male and female leads share age, history, ability, fatigue, gameplay timings, consequences and core dialogue. Match effort for the same load. Include contextual breathing, counting, muttering, heat, spoilage, strain, fatigue and pressure reactions. Subtitle intelligible words and caption meaningful exertion. Neither voice explains the player's feelings.

**PROPOSAL · grounded-grit direction.** Ask what the actor is protecting and give their hands that job. Keep regional color light in address, pauses and replies; no phonetic caricature, theatrical radio-drama projection or pause for a punchline. Record the same person live and through the phone treatment.

- The former rider answers briefly, often after moving something. Record both leads counting change, catching breath on the slope and muttering over a deduction against the same actions. Don't play both sides of a reply/no-reply branch.
- Auntie projects **across a queue**, not at the mic. `宝贝` only to the player and customers; riders get `师傅` or the instruction directly. Never use `宝贝` for another vendor, guard or officer. Hotpot Boss can turn from `师傅` to directing a family member before his hands are free.
- Fried-Rice Wife catches the wrong quantity while clipping a bag; her husband waits half a beat and loosens his grip before conceding. Uncle asks only what he needs early. After his Ch5 outburst, leave the bad wheel and moving objects unanswered. Don't replay that peak in Ch7.
- Repair Shop Boss listens a revolution, then speaks in parts, direction, weight and price. Customers care about time and food; riders about the last digits of an order and where to collect it. Neither becomes a patrol narrator. Direct public workers by their separate tasks in §2D.

**CANON · localization and hearing access.** Chinese is the **only voiced language**. Plan Simplified Chinese, English, Russian and Japanese text, UI, subtitles and captions. Time every meaningful spoken line to its delivery, including names, barks, phone audio, PA and news. Use readable speaker names or roles, not color codes. Keep simultaneous speakers from overwriting each other, allow reading time and expose size, background opacity and speaker-label controls. Do not caption undifferentiated ambience. Directional/state assistance defaults off, reveals only perceptible information and never changes consequences, achievements, unlocks or run validity.

**PROPOSAL · presentation.** Follow the [diegetic subtitle mockup](art-references/production-pack/ui-diegetic-subtitle-mockup.png): a small separate `[语义声效提示]` strip such as `[远处对讲机杂音]` above a native-resolution speaker band such as `肉蛋堡大妈：宝贝，看你锅！火关了！`. The image supplies hierarchy, not final dialogue or key bindings. Store line ID, speaker/source, localized text and timed spans together; reserve distinct rows for overlap. Break translations by sense, not Chinese character count. Keep critical captions visible alongside the phone and prompts showing current key bindings.

## 4. Dynamic music arc — Ch1 → Ch7

**CANON.** Ordinary trade music is barely heard and emerges from the rhythms of labor only once business heats up. Pursuit tension builds progressively. A confirmed officer sighting **must not** jump straight to a musical climax. **After concentrated cleanup, BGM exits completely.** Preserve the thin, credible exterior bed, never artificial dead silence.

**PROPOSAL · spotting map.** Let work start the pulse; never quantize tools, receipts or inputs to a score. For **sustained 8+ minute chase-and-run sequences**, pursuit music must breathe in **multi-stage waves** rather than looping one exhausting climax: (1) *Initial Break* — sparse percussive rhythm emerging from motor/tire/wheel pulse; (2) *Active Multi-Block Pursuit* — tighter syncopated tension scaling with line-of-sight proximity and closing routes; (3) *Hide-Pocket / Broken LoS* — strips back to low muted pulse + raw exterior street/radio acoustics so stealth breathers feel taut and players never suffer ear fatigue over 8+ minutes; (4) *Escape / Resolution* — decays organically into real street bed. Never jump straight to climax on officer sighting or reveal an unseen deployment with a stem change.

| Chapter | Entry, restraint and exit |
| --- | --- |
| 1 | Black opening unscored. Labor carries first sale and patrol. Earliest optional brief nonliteral motif at S06 title, behind wind and plastic, no heroic hit. |
| 2 | Let message vibration, steps and shifting boxes carry the conflicting directions. No pursuit entry for a wall-obscured route report. |
| 3 | Where sustained trade warrants it, ease a faint bed out of overlapping paper, scraper and foot rhythms. Let gaps return. Three interruptions are not three battle tracks; no crisis cue for choosing to wait. |
| 4 | Keep trading audible into the argument. No musical advance warning, fight beat or verdict. |
| 5 | Tighten through actual repeated closures and movement. No revelation sting for Uncle, no judgment cue for removal from the group. |
| 6 | Let staggered exits closing, reversing beeps, straps and overloaded motors carry escalation. No combat score. Clear all music and tails at the S12 aftermath; rain stopping is not a musical cadence. |
| 7 | Stay out, even if trading resumes. At S12 carry one second of actual branch sound before the title: egg and scraper, motor, renovation echo, dispatch and helmet buckle, luggage, bus, quiet room or a real arrival. No egg sound for an empty tray. |

**OPEN · composer.** Instrumentation, tempo, motifs and transitions await playable pacing. Seek retro character in arrangement, texture or processing; no prescribed chip synth.

## 5. FMOD 2.03.x production mapping & first playable — PROPOSAL

### 5.1 Ownership, buses and intelligibility

Follow the [infrastructure blueprint §5.10](development-infrastructure-blueprint.md). Godot 4.6 gameplay owns facts. A typed C# `AudioBridge` translates them to FMOD events, parameters, snapshots and VCAs. Drive captions and visible states from the same facts and authored timing, not detected loudness, bank availability or a mixer callback. Never use mixer output to settle a payment, establish a witness or trigger pursuit. Validate compatible integration, events, `Master.bank` and `Master.strings.bank` before playback tests.

```text
Master
├─ SFX_HeroCart      wheel, drive, cargo, cooker, latch
├─ SFX_World         other stalls, feet, street traffic, gate mechanisms
├─ SFX_Enforcement   vehicles, radio noise, whistle, boots, loading gear
├─ Ambience          distant traffic bed, cicadas, rain and room tone
├─ Voice_L1          complete narrative takes
├─ Voice_L2          intelligible calls and prompts
├─ Voice_L3          displayed-dialogue syllables
├─ Voice_L4          crowd clusters
├─ Music             trading, title and pursuit stems including their returns
└─ UI_Diegetic       notification transients, handset vibration, interface
```

- Expose independent **master, dialogue, effects, ambience, music, interface/phone** controls. Group the three SFX buses under effects and L1–L4 under dialogue. Route speech once by layer; use a phone voice subgroup under the appropriate layer also controlled by the phone VCA. Keep radio words separate from radio noise. World phones stay spatial even when routed to UI.
- Sidechain L1/L2 into adjustable ducking of Music, Ambience, L3 and L4. Ease down under speech and recover across phrase gaps without pumping the rain. Don't duck away tire, valve, directional threat or payment evidence. Keep urgent speech clear of incidental barks. Test mono fold-down and isolated submixes: retain identity by rhythm and timbre, never stereo phase alone. Directional captions still work in mono.
- Bind the listener to the protagonist's perceptible space, not an omniscient camera. Use moving 3D emitters for carts, people, phones and screens; keep recordings at the playback device. Author the opening ambiguity and S06 title perspective explicitly. On skip or safe-state restore, stop obsolete loops, captions and ducks, rebuild current emitters and music eligibility, and never replay a paid receipt. Don't skip a choice or required escape. Keep the same access rules in Cinema Mode.

### 5.2 Parameter contract (RTPCs)

Local means per event instance, global means shared across the current playable world. Publish changes from the named owner; reset on world replacement. Normalized values below are mix inputs, not player-facing ratings.

| Parameter | Scope / input | Owner → response |
| --- | --- | --- |
| `cart_speed` | Local · rolling speed magnitude, m/s | Vehicle motion → drive and rolling texture. Trigger the rub at actual wheel-angle crossings, including reverse; never free-run an idle loop. |
| `cart_load` | Local · 0–1 loaded fraction | Cart cargo → shift from empty clatter to packed thud, deepen contact under load. Use real collision events for jolts. |
| `tire_wear` | Local · 0–1 wear | Wheel condition → roughness of an existing rub. Gate scuffs on actual unresolved fault, not wear alone. |
| `battery_voltage` | Local · current voltage, V | Electrical state → whine and flicker tied to that cart's power and lamp state. |
| `work_intensity` | Global · 0–1 nearby active work | Trading activity → eligible faint labor bed, never synthetic sales. Drop on shutdown. |
| `street_crowd_density` | Global · 0–1 local occupancy | Street population → cluster density and gaps, not named lines or fabricated witnesses. |
| `patrol_phase` | Local · labeled `Telegraph`, `Passing`, `Recovery` | Perceived encounter → shape that instance's layers. No instance at baseline; allow Telegraph → Recovery without entry. Never broadcast hidden patrol state. |
| `chase_intensity` | Global · 0–1 sustained pursuit wave (active LoS / route compression vs. broken-LoS hide-pocket) | Chase director → drives multi-stage pursuit music breathers across ≥ 8 min evasion without flat climax fatigue or revealing unseen deployments. |
| `district_acoustic_zone` | Global · discrete (`Mainline`, `Arterial`, `BackGrid`, `Viaduct`, `Construction`) | Listener zone → switches early-reflection / occlusion & surface roll character across Ring 0–2 chase corridors. |
| `rain_density` | Global · 0–1 precipitation | Weather → surface layers and PA masking. Eaves decay independently after rain stops. |
| `post_clearance_silence` | Global · discrete 0 / 1 | Chapter state → at C06-S12 set 1, stop Music including tails and block new music through Ch7. Never mute Master. Restore from story state before starting events, not from weather or patrol phase. |

### 5.3 Chapter 1 first-playable audio cue sheet — PROPOSAL

Use [C01-S01–S12](../story/scripts/chapter-01-dawn-five.md) for order and branch guards. Each row is a listening test, not a linear playlist. L1/L2 always include timed speaker labels; the final column highlights additional access evidence. Illustrative captions assume the stated source is actually perceptible.

| Scene | Trigger | Sound / voice layer | Spatialization | Paired visual / caption |
| --- | --- | --- | --- | --- |
| C01-S01 | Black opening → chopsticks stop → switch on; load or play messages | Enamel scrape, pipe knocks, wood vibration, platform L1; optional family L1, missing-item L2, loaded frame. No music or completion ping. | About ten seconds dark; clear but directionally ambiguous table voice. Leave a beat before light. Localize phone after reveal. | `[筷子刮着搪瓷盆底]` `[桌上手机振动]`; `平台女声` subtitles from black. Clock, gauge dip, unread message stays unread if skipped. |
| C01-S02 | Enter stairwell, power off, bump or roll down slope | Sensor click, scrape, cargo shift; crack only on actual loss. Rider L2, rider's navigation, first cyclic rub outside. | Stair reflections open into street; rider phone passes, lead's stays quiet. Rear wheel follows axle. | Light, paint or leaking tray as appropriate; `[箱里东西撞向前板]` `[后轮每圈蹭一下]`. |
| C01-S03 | Roll past half-open shop, then choose pitch | Rub precedes Boss L1 diagnosis; extra rim line only after qualifying impacts. Shuttle, gate, three breakfast neighbors. | Wheel below and behind; Boss under shutter. Pan and queue distances change with pitch. | `[后轮摩擦加重]` when loaded; wheel inspection, right pull and `修车铺老板` subtitles. |
| C01-S04 | Borrow or return clip, block queue, actual vehicle approaches | Mold edge clack, Auntie L2 `宝贝` / `师傅`, bell and tail warning only with traffic. | Call across queue; bell travels behind cart. | Clip orientation, rider moves, `[身后有车铃声]`, labeled move instruction. |
| C01-S05 | Accept first order, cook, hand over, settle or lose customer | Customer L1 order, oil, egg, scrape, fold. QR settlement alone triggers own L2 `收款到账。` Wrong topping may still pay; walkout does not. | Pan near hands, waiting voice ahead; distinguish adjacent receipts from handlebar phone. | `第一位顾客` timed request, watch glance, visible ingredients, payment record or departing customer. No score pop-up. |
| C01-S06 | Several real sales, breakfast thins, title ascends and returns | Wife's group pings, Auntie L2, Uncle's sparse tap, receipts; plastic and wind over optional brief motif, then generator, pots and L4. | Separate stalls; rise away from work, descend toward night market. No dawn Hotpot or early patrol. | Marked bags, board shifts; `[炒饭摊连续收到群订单]` → night stalls and lights visible. |
| C01-S07 | After normal night play, egg just down, east opening clears | Telegraph: shutter, packing, distant vendor L2, marked turn, Auntie L2, engine and radio. On confirmation shut down; valve and lock follow actual hands. | Start far at east entrance, move inward; keep own stove close amid falling stools. | Crowd parts, visible vehicle markings, `[东口卷帘门落下一半]`, labeled warning, flame and lid state. |
| C01-S08 | Pass by canopy; exposed or obstructed cart branch | Passing: table scrape, cup flex, Boss and patrol L1; conditional L2 warning. Boots, radio, idle then departure. No chase. | Boots pass edge of cover; voices at table, question behind cart only if reached. | Visible uniforms and exposed cart; speaker labels distinguish patrol voices; `[脚步和对讲机声移远]`. |
| C01-S09 | Street pauses, neighbors restart; player checks and manually reopens | Recovery: frame tick, loose lid if present, far spatula, rising shutter, mold, delayed ping, Boss's voice note L2. | Two or three sparse seconds; distant work returns before own burner. | `[塑料盖又弹开了]` if loose; visible spills, lost stock and actual relight. No false receipt. |
| C01-S10 | Scan, join, name, inspect thread or play note | Group alert, Auntie L2 with oil behind her, shutter warning L2. No retroactive siren for old posts. | Phone in hand; husband's live warning points toward recess. | QR and member name, readable sender history, `肉蛋堡大妈（群语音）` subtitles and visible obstruction. |
| C01-S11 | Count, pack, wait or move | Coins, fatigue breath, thinning receipts. If waiting: last bus and shutters. If moving: nearby L2 clearance calls only when seen. | Drawer close, bus crosses, pickup clatter changes with position. | Ledger and posture; `[路边卷帘门接连落下]`, closing gaps. No guaranteed customer or income sting. |
| C01-S12 | Push away, pass public screen, receive question, optional reply | Near-empty tray if depleted, news L1, group alert and ordinary L2 fried-rice voice order. No automatic spoken reply. | Wheel and bottles travel with load; final original phone speaker overtakes screen and patrol residue. | Actual cargo, `新闻播音` and `群语音` subtitles, addressed question and visible response or pocketed phone. |

### 5.4 First-playable checks — PROPOSAL

1. Repeat S02–05 light/heavy, ordinary scrape/break and paid/walkout. Hear the cause before diagnosis; confirm no phantom loss, payment or reward sound. Repeat with sound muted and both protagonist performances.
2. Compare S07–09 with C02's turn-away, then a Ch6 wall reflection. Check stereo, mono and captions in all four text languages. Can players distinguish approach, confirmed arrival and unresolved direction without assistance? Enable assistance and check it adds no hidden route. Skip and restore eligible scenes without duplicate calls.
3. Profile the crowded Ch6 storm escape with traffic, enforcement, smoke, wet surfaces and lights on the Windows Y7000P-class reference (i7-9700H-class, GTX 1650, 16 GB; provisional 1920×1080, mandatory 60 FPS). Capture frame time, mixer CPU, streaming, active/virtual voices and missed cues. Thin distant clusters first. Check the last spatula remains audible, then reload Ch7: music stays absent, the street does not.

**OPEN.** Set numeric voice caps, codecs, loudness, duck depth and release, attenuation and occlusion curves only after listening and profiling. These checks are acceptance targets, not completed verification.
