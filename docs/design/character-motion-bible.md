# Cart Dash — Character Motion Bible

**Pre-production direction · Pass 2 · Godot 4.6 target.** For posing, blocking and the first playable motion test. No clips, rigs or performance results are claimed here.

- **CANON** — Inherit the [art and audio direction](art-audio-direction-bible.md) §§5.1–5.4, 7.1 and 9, [story foundation](../story/story-foundation.md), explicit chapter constraints and the role boundaries below. See [art spec](art-spec.md) §§1, 3 and 6 for the surface baseline, cast and ten contact studies.
- **PROPOSAL** — The physical readings, scene blocking, contact names and tests below translate the [character voice sheet](../story/character-voice-sheet.md) (working-v2) into motion. A scene ID locates a draft beat; neither the beat nor a generated pose establishes a new story fact.
- **OPEN** — Final measurements, prices, timings, joint limits, retargeting and implementation budgets. Read actual chapter history for injuries, cargo, repairs, assistance and recovered objects. Never animate a choice into existence.

## 1. Core movement philosophy — Rough Surface, Rich Weight

**Pass 2 working lock** — Keep the flat facets and quiet **64–128 px** material tiles. At shoulder distance a sleeve is a block of color. If that block stops while the cart rolls another handspan, we see the load pull the worker forward. A finer sweat texture would tell us less. Spend the detail on the spine line, the foot that takes the weight, the half-beat a wrist stays behind and the instant a prop changes hands.

**CANON · hard motion rules**

- Interpolate grounded motion with restrained stiffness. Limit the size of a gesture, not the frame rate. No low-FPS stop-motion stepping, cartoon squash-and-stretch or input-delaying windups. Walking, cooking, pushing and riding must respond even mid-settle.
- Let ordinary loose props react physically. Author constraints where uncontrolled motion could obscure a story contact. Keep the close, shoulder-swappable view; when livelihood is at stake, retain the cart, working hands and a peripheral read of the customer, traffic and exit. No shock zoom or look beyond what the protagonist can know.
- [Ch04](../story/scripts/chapter-04-road-is-not-yours.md) and [Ch06](../story/scripts/chapter-06-concentrated-cleanup.md): brief, heavy, contextual interference. Show the obstruction, occupied hands and loss of footing. Never stage combat, human targets, hit accents, combos, health or win states. A hand on the brake is unavailable to separate people.

**PROPOSAL · blocking test** — Mute the line and hide facial detail. From either shoulder, can we tell what the speaker is protecting, which hand must let go, and who takes the weight next? A “half-beat” below means relative to that person's current work cycle, never a fixed input lock. Keep breath, cloth and balance moving through a pause.

## 2. Motion sheet reference index & production guardrails

Read left to right, numbering each row separately. **PROPOSAL:** lock the indicated lines of action for pose studies only. **CANON overrides the image**, including its equipment, casting and lettering. A still does not prescribe contact order.

| Inspected motion sheet | Pose lock for production studies | Guardrail / correction before engine use |
| --- | --- | --- |
| [Protagonist arc](art-references/motion-sheets/motion-protagonist-arc.png) | 1 hanging arms at 5 AM; 2 long diagonal into the bars; 3 head turned away from the steaming griddle, scraper still low; 4 both hands over the wet lid; 5 heels down beside the egg tray. | **CANON:** the sheet shows the male lead only. The female lead has identical capabilities, fatigue curve, weight shifts and interaction timings. Retarget the contacts, not the difficulty. **PROPOSAL:** add the thigh wipe and strap travel between poses; neither is demonstrated by the stills. |
| [Auntie / Hotpot arc](art-references/motion-sheets/motion-auntie-hotpot-arc.png) | Top: hand on mold and open directional reach, tongs at the bag, low pull on a red strap, backward brace at wet handles. Bottom: opposing arm cues, loose cup-and-stool sit, folded table under shutter, masked wall scrape. | **CANON:** Auntie resists only after the cart is blocked and controlled. Her route and fate remain unknown. The family's move costs capacity and working time. **PROPOSAL:** use the actual powered cart and hot-lid rig, not the little rolling bin; test both strap passes, not just the visible band. |
| [Fried-Rice couple / Uncle arc](art-references/motion-sheets/motion-friedrice-uncle-arc.png) | Top: wok beside phone and clips, open palms behind the wife with records, shared wet box. Bottom: cloth stopped on counter, fingertips on sign, off-axis kick, wrench low beside wheel. | **CANON:** bottom pose 2's traditional `蛋餅 35 / 加蛋 10` and extra `起司 10` are placeholders. Replace with Simplified Chinese `灌蛋饼`, distinct from the lead's `鸡蛋饼`. Prices and extras **OPEN**; import none of those numbers. Top 2–3 are studies, not a guarantee of saved records or a mandatory handoff. |
| [Institutional contrast / Repair Shop](art-references/motion-sheets/motion-institutional-contrast.png) | Top: listening squat by wheel, palms on coveralls, wide battery lift. Bottom: 1 open traffic palm, 2 walking with radio, 3 planted phone photo, 4 shared lift at truck bed. | **CANON · FORBIDDEN as drawn:** bottom pose 4 shows a fluorescent-yellow park guard helping a sky-blue officer load a cart. Keep only the opposing grips and bent knees. **Only urban-management enforcement officers confiscate or load carts.** Recast the guard's end accordingly. Neither park security nor police assists. Police are not pictured. Staffing and loading tools **OPEN**. |

## 3. Emotional movement tone matrix

**PROPOSAL · comparison at working distance.** The last column tracks changes when present, not a requirement to appear in every chapter. Start each performance with its ordinary job.

| Role | Center of gravity | Spine / shoulders | Gait / weight transfer | Tempo / pause rhythm | Gaze / head-lead | Signature micro-habit | Ch1 → Ch7 arc |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Lead M/F 主角 | Forward; hips sink under load | Rider cant, elbows close | Short drive off rear foot | Compact strokes, late wrist | Pan → junction → pan | Wipes palm on thigh | Dawn sag → loaded correction → quiet sorting |
| Auntie 肉蛋堡大妈 | Wide base, drops low | Chest open, then braced | Foot goes ahead of hands | Calls overlap handoffs | Next person, then rear wheel | Keeps pressure on mold while pointing | Queue → strap → blocked brace → absent |
| Hotpot Boss 火锅老板 | Mobile over one foot | Loose twist, later folded | Swivels, then shuffles | Answers before turning back | Guest → family behind | Empty cup rests by knee | Street host → shutter → scraper |
| Hotpot Wife 妻子 | Square over both feet | Level, forearms in | Steps to the item | One check per item | Sheet → equipment | Pins page with thumb | Folding chairs → cuts table count → checks used kit |
| Hotpot Mother 母亲 | Low between feet | Rounded over work | Moves a stool at a time | Wipe, assess, repeat | Measures gaps by eye | Turns cloth to clean side | Seats → floor measure → fresh dust |
| Hotpot Brother 弟弟 | Forward, shifts aft | Shoulder opens to rear | Back-step and replant | Corrects in short bursts | Mirror → sill | Holds tape at threshold | Moves big cart → reverses → measures clearance |
| Fried-Rice Husband 炒饭丈夫 | Soft knees, centered | Loose elbows | Yields in a shallow arc | Fast wok, late reply | Wife's hand before wheel | Fingers open first | Wok → lets go → steadies borrowed table |
| Fried-Rice Wife 炒饭妻子 | Tall, close to table | Taut upright line | Short lateral steps | Clipped transfers | Next mark, then bag | Thumb snaps clip shut | Orders → wet box → missing entries |
| Uncle 灌蛋饼大叔 | Narrow, then outside base | Elbows tucked, later hollow | Inches sideways, stumbles | Repeat, arrest, break | Ear turns before eyes | Nudges sign with fingertips | Wipe → boundary → kick → unbolt |
| Repair Shop Owner 修车铺老板 | Deep over heels | Quiet trunk, tilted head | Plants before lifting | Waits one revolution | Ear to tire, then customer | Grease down trouser seams | Listens → weighs → prices work |
| Park Guard 园区保安 | Upright at gate | Level, one arm free | Side-step clear of traffic | Hold until lane clears | Turning arc | Palm stays out | Gate → calls police → gate |
| Urban-management enforcement officers 城市管理执法人员 | Even until lifting | Level, then hinge | Ordinary walk, paired plant | Radio gaps, still photo | Exit → rail → frame | Frees hand before grip | Patrol → posting → Ch6 loading / record |
| Police 民警 | Balanced between speakers | Open, slight listening tilt | Steps aside for sightline | Listen, then write | Injury → speaker → page | Pen waits off paper | Ch4 public-order response only here |

### Protagonist M/F — Suppressed Endurance & Working-Body Economy

**PROPOSAL** — At [C01-S01–05](../story/scripts/chapter-01-dawn-five.md), let the shoulders keep the old delivery-box angle even with the jacket off. Close the lid or finish wiping the pan; the wrist stays down half a beat while the eyes find the next job. Brush the empty palm once down the trouser thigh. The short answer comes after the work starts. At the bars drop the hips, plant, drive; let the shoulder follow the box's pull at the curb.

In [Ch2](../story/scripts/chapter-02-street-speaks.md) steal a junction glance between tight scraper arcs without lifting the blade toward a customer. In [Ch3](../story/scripts/chapter-03-best-day.md) the loaded tail needs another correcting step. Ch4–5 interrupt that same work with a brake grip or latch check. Ch6 a wet regrip costs a free hand. At [C07-S02](../story/scripts/chapter-07-still-setting-up.md) keep the same economical wrist turn, now inspecting one egg at a time, only if brought back. Don't turn the crouch into a verdict on the ending.

### Meat-Egg-Burger Auntie — Momentum-First Care & Fierce Urgency

**PROPOSAL** — Plant wide. Step out mid-call while the working hand stays on the mold or tongs. Direct a forearm away from heat with the free palm. Reach the bag warmly toward its owner; turn to the next customer before the first takes it, release only on receipt. Reserve “宝贝” for the player or customers.

At [C05-S09](../story/scripts/chapter-05-new-vitality.md) the outward reach becomes a downward clamp. Flame off, one hand on the insulated grip, hips below the rim; the other hand or helper threads the double pass and cinches. Carry actual tension into C06-S08–09. Wheel blocked, bars and rail caught **before** resistance: briefly lock the bracing knee against the pull, let the wet foot give, replant to steer. She leaves. No Ch7 reaction shot or implied death.

### Hotpot Boss & family — Elastic Street Pivot → Cramped Indoor Weight

**PROPOSAL** — At night slouch on the stool like a diner, empty cup loose, eyes working the tables. Spring from the planted foot into a torso swivel: the customer still has his open palm when his head turns to assign the far end of a table. Under the half-open shutter shorten the step, duck one shoulder and shuffle the board through. At C07-S04 he has to stoop to answer outside. Back in the dust mask, lean weight into each short wall scrape; the six stacked tables are still out of service.

Give the family the next move. His wife takes the cost sheet out of his hand and checks used equipment piece by piece. His mother has just wiped the top table when dust lands; stop the cloth to look up. His brother corrects the wet reverse off the mirror scrape, then measures the outside gap himself. They needn't wait for a cue from him.

### Fried-Rice Husband & Wife — Paired Counter-Rhythm: Yielding Arc vs. Clipped Precision

**PROPOSAL** — His elbows stay soft through quick wok turns. He delays shifting his weight half a beat to let her finish, not to slow the cooking. Her spine stays tall as the wrist moves from clip to bag to phone. Each correction closes a clip or finds a specific line. In Ch4 she writes losses on the cleanest bag she can find.

C06-S06–07: she braces the soggy box under her chin with both forearms supporting the base. Set it down or transfer it before reaching into the cart. If her hand catches, make that visible. His physical “算了” starts with fingers **opening on the handlebar**. Free the trapped hand, lifting the cash box if still there, then step back in an arc shielding her shoulder from the wheel. **CANON:** the cart goes; what they save varies. At C07-S05 his foot pins the wobbling borrowed table while she checks the omissions.

### Egg-Pancake Uncle — Coiled Compression → Ugly Off-Balance Break → Hollow Slump

**PROPOSAL** — Ch1–3 tuck both elbows, wipe the already clean strip again. A neighbor's payment chime stops the cloth mid-stroke. Let the head turn just enough to listen. Ask about price with fingertips nudging the sign outward. No conspiratorial look. C04-S08 crosses the line at a cart, sign or pickup table before bodies collide. C05-S10: stamp at the jammed kickstand, miss a solid plant, take the rebounding bars at the hip and kick the frame by the stand. The sentence changes direction while he struggles to catch the cart. No clean fighting silhouette. Absent Ch6. At C07-S07 sink over the wrench outside the repair shop, catching the dropping frame on a knee. End on the loose nut, not a confession.

### Repair Shop Owner — Grounded Gravity & Ear-Before-Eye Mechanics

**PROPOSAL** — Deep flat-footed squat, both heels down. Cock the head toward the wheel, let one full rub come around, stop the tire with a shoe toe, then look up to quote the work. Wipe black palms down the coveralls. To demonstrate a battery's cost in weight, get both hands underneath, draw it close, stand through the legs and control the descent. Let the customer try the heft before discussing time in the shop. A Ch6 shoulder at the tail requires actual help, not proximity to the door.

### Institutional counter-tone — Unburdened Procedural Cadence vs. Loaded Vendor Strain

**CANON** — Park security handles gate traffic; police handle public order. No urban-management officers at the Ch4 dispute. Sky-blue/navy urban-management officers alone handle cart seizure. When vendors confirm their arrival, they immediately shut down and move. Short direct exchanges begin only when officers catch up, block a person or cart, take hold of property or begin seizure. No interviews at trading stalls.

**PROPOSAL · Ch4** — The fluorescent-yellow/navy guard keeps one arm toward traffic while calling police. The responding police check injuries and take statements.

**PROPOSAL** — Compare an ordinary level-shouldered walk with someone wrestling **80 kg** of hot cookware around a turn (acting prompt only; actual mass **OPEN**). The guard can keep a palm up. An officer can use a radio, stop to frame a phone photo or put it away to take a strap. Police wait for a reply before writing. Vary strides and breath; no synchronized march, monster poses or robotic stare. When officers do lift, give them the same ground reaction and wet grip as everyone else.

**Voice-sheet edge cues · PROPOSAL** — A customer checks the time while reaching for the right bag. A rider breaks eye contact to check the order suffix and the route. Neither body turns into an automatic warning or witness cue. The driver leans from the window toward the blocked arc; a raised phone doesn't confirm a complaint.

## 4. Emotional state modifiers — cross-chapter physical deformation

**PROPOSAL** — Start from the role's normal work cycle. Add only the changes supported by current conditions. Preserve planted feet, occupied hands and hot-surface clearance over any expressive offset. When layers compete, shorten the reach or change stance instead of stacking spine bends.

| Driver | Add to the pose and timing | Limit / release condition |
| --- | --- | --- |
| Fatigue | Shoulders droop after effort; wrist hangs, chest takes longer to settle on the exhale. | Spend the extra time in recovery only. New input interrupts the settle immediately; never slow all clips or add input lag. |
| Cart load | Drop hips, shorten strides and correct the turn with an extra plant. Compress rear suspension, pitch the bed and tighten straps from the same load. | Drive from actual stock, battery and chassis. Unloading raises the tail and opens the step; a heavier pack doesn't widen the cart. |
| Ch6 rain | Tuck chin, lift the trapezius around the neck even over tired shoulders. Test wet tile with a shorter, flatter plant. On slip let the shoe travel briefly, then catch on the other foot; regrip wet rubber. | Only at wet contacts. Distinguish wheelspin from chassis travel. Don't loop slips, force injury or carry the storm into clear Ch7. |
| Conditional Ch4 / Ch6 injury | Guard the affected reach, bring work closer, step around a restricted bend, brace to rise. Show the changed grip before a difficult lift. | Use recorded side and limitation where known. Carry unresolved restrictions into later work; no automatic bandage, invented diagnosis or hidden stat debuff. |

## 5. Godot 4.6 layered animation blueprint & first motion prototype slice — PROPOSAL

### Pose evaluation and contact ownership

Use `AnimationPlayer` as the clip source, `AnimationTree` for the blend graph and `Skeleton3D` for the evaluated pose and ordered modifiers. Gameplay owns displacement, inventory and task state. Feed actual travel back to stride timing; never apply a second cart displacement from a clip.

| Order | Layer | Inputs and limits |
| --- | --- | --- |
| Before pose | Paired sync | Reserve distinct sockets for both actors. Align approach, shared support and release to one prop clock. |
| 1 | Base locomotion | `AnimationNodeStateMachine` for idle, walk, push, ride and crouch. Match planted foot on transitions. Accept direction changes during recovery. |
| 2 | Load-weighted push / steer | In push, drive `AnimationNodeBlendSpace2D` by signed travel speed and steering angle. Blend matching light / loaded samples by carried load, not a third spatial axis. Keep fork and bars together; wheels can spin independently. |
| 3 | Masked upper-body tasks | Filter `AnimationNodeBlend2` tracks for spine, clavicles, arms and hands in cook, handoff and pack. Preserve the pelvis and planted legs; use a braced base for the low clamp. Release the previous tool before assigning its hand. |
| 4 | Additive state | Reference-pose deltas via `AnimationNodeAdd2` for fatigue, rain and conditional injury. Limit combined offsets before contact solving; use a different stance for unreachable targets. |
| 5 | Head / eye look-at and contact IK | On `Skeleton3D`, constrain neck and eye aim with `LookAtModifier3D` where rigged. A junction glance yields immediately to the work target. Solve planted feet and hand IK against moving sockets after pose blending; no limb stretch or camera steering. |
| After contact | Paired release | Commit ownership once at supported transfer; on interruption keep the last supported owner or set down. Restore loose physics only when clear. |

**Two-actor anchor tests** — Use [art spec §6](art-spec.md) interaction numbers. Never solve a missing helper by spawning hands.

| Pair | Contact proof |
| --- | --- |
| #4 Table drag | A takes `edge.near.L/R`, B `edge.far.L/R`. Solo: far legs scrape. Together: both plant before lifting, keep fingers off `leg.hinge`, release at `stack.rest`. |
| #9 Wet rescue transfer | A braces `box.base.L/R` at `chest.brace`; B supports a free corner at `receiver.palm` before A lets go. Only then reach for `drawer.pull`. A filming hand cannot also receive. |
| #6 Blocked-cart recoil | A owns `bar.L/R` and brake; B takes a separate `front.rail` or `side.rail` grip. Anchor to actual wheel obstruction. Distinguish Ch4 small-cart displacement from wide-bar recoil; Ch6 stage the blocked wheel before contested contact. Release to a recovery step, not a hit reaction. |

### First playable motion test slice — five clips only

Test the same five studies on **both leads, from both shoulders**, at ordinary play distance. Reuse task phases and procedural offsets for variants. The paired tests above are later integration checks, not extra clips in this slice.

| Clip | Playable probe | Pass when visible without dialogue |
| --- | --- | --- |
| 1 · 5 AM fatigue idle + trouser hand-wipe | Start walking halfway through the empty-hand wipe. | Rider cant and heavy wrist read before the step; the foot responds without waiting for the wipe. |
| 2 · Loaded narrow-cart push / turn + curb stop (#1) | Turn under load, brake at the curb, compare unloaded. | Short steps and low hips track rear sag; palms follow `bar.L/R`, shoulder catches the stop, feet don't skate. |
| 3 · Griddle cook loop + interruptible junction glance (#2) | Turn eyes toward the junction mid-stroke, then resume the work target. | `scraper.grip` stays seated, wrist clears `pan.rim`; neither cooking nor camera waits on the glance. |
| 4 · Ch6 emergency lid-clamp + strap cinch (#3) | On a present cart with this rig, close `valve`, clamp `lid.safe`, thread `strap.loop.A/B`, tension `buckle`. Interrupt before fastening. | One hand holds the insulated grip until supported. A finished buckle takes tension; an interrupted pass never looks secured. |
| 5 · Ch7 quiet flat-footed egg-sorting crouch | With retained eggs, turn one under the thumb, set a cracked one aside and reach for the next. | Heels stay planted, knees clear the apron, each egg changes support once per pickup or placement. With no eggs, skip the task. |

**Review gate · PROPOSAL** — Compare muted takes with vertex jitter off, then on. Reject sliding grips, hidden exits, duplicated props or timing differences between leads. Restore sound and check critical cues have visual or caption equivalents. **OPEN:** tune blends, IK limits and animation cost on the actual rig; the 60 FPS target still needs a crowded Ch6 storm benchmark. A five-clip pose test cannot verify it.
