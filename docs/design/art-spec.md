# Cart Dash — Stage 1B Visual & Art Production Specification

**Review draft (Visual Pass 2 — rougher / lower surface detail) · `main @ 06d1f9d` · Stage 2 awaits owner sign-off.** This is a target for sheets, modeling and pose tests, not a report of implemented assets or measured performance.

## 1. Source boundary & Stage 1 style-lock reference index

**Recognition before distortion · Surface restraint for motion and plot.** Read the side gate, the work, the body posture and the traffic problem before noticing surface detail. Strip background micro-detail and lower surface frequency so **human motion, spatial tension and story-bearing props** dominate the frame. Let repetition, changed sightlines and things left behind make the same street strange. No neon cyberpunk, cute mobile low-poly, cozy cooking diorama, heroic action tableau or apocalyptic decay.

- **CANON** — [Art and Audio Direction Bible](art-audio-direction-bible.md) §§1–7, 9–12, [story foundation](../story/story-foundation.md) character and vehicle contracts, and explicit `CANON` rules in the chapter scripts below. Use Hangzhou Binjiang technology-park morphology, not a real map. Fictionalize addresses, people, organizations, platforms, marks, plates, uniforms, security details and documents. Source anecdotes are not verified accusations.
- **PROPOSAL** — the production choices in this spec, including all swatches, measurements, socket names and staging derived from draft scenes unless explicitly marked `CANON`. Scene IDs locate the draft, not a promotion of `SOURCE`, `INFERENCE` or `PROPOSAL` to canon. Conditional damage, purchases, injuries and recovered belongings appear **only if they happened**.
- **OPEN** — decisions still requiring design, localization, legal, pose or performance checks. Generated images are visual targets, not authority for layout, wardrobe, ages, dimensions, mesh budgets, upgrades or printed text.

Scene key: [C01 凌晨五点](../story/scripts/chapter-01-dawn-five.md) · [C02 这条街会说话](../story/scripts/chapter-02-street-speaks.md) · [C03 生意最好的一天](../story/scripts/chapter-03-best-day.md) · [C04 路又不是你家修的](../story/scripts/chapter-04-road-is-not-yours.md) · [C05 新活力](../story/scripts/chapter-05-new-vitality.md) · [C06 集中整改](../story/scripts/chapter-06-concentrated-cleanup.md) · [C07 今天还出摊吗](../story/scripts/chapter-07-still-setting-up.md).

| Stage 1 image (Pass 2 active · Pass 1 archived) | Keep from Pass 2 (`style-lock-v2`) | Remaining Stage 2 calibration notes — PROPOSAL |
| --- | --- | --- |
| [Morning street v2](art-references/style-lock-v2/street-morning-key-v2.png) *(vs [v1](art-references/style-lock/street-morning-key.png))* | Coarser low-poly facets, stripped tile/wall noise, chunky foliage & shadow blocks, fluorescent-yellow/navy booth guard, and ex-rider protagonist leaning into the narrow blue-grey cart so pushing motion leads the frame. | Match foreground cart wheel/frame topology to `hero-cart-key-v2` (3-wheel electric tricycle, not tiny handcart); give Auntie a mold rather than a flat pancake; lock one master street plan shared with Night v2. |
| [Night street v2](art-references/style-lock-v2/street-night-key-v2.png) *(vs [v1](art-references/style-lock/street-night-key.png))* | Matte dry dark road, blocky stylized steam puffs under warm bare bulbs, reduced surface clutter, overtime office windows and ex-rider shoulder framing. | Replace placeholder slogan text on the LED screen with chapter-specific canon civic/corporate copy (Ch1/Ch5 `新活力`, Ch6 `便民高效`, Ch7 service info); unify fence/gate/stall positions with Morning v2. |
| [Hero cart v2](art-references/style-lock-v2/hero-cart-key-v2.png) *(vs [v1](art-references/style-lock/hero-cart-key.png))* | Faded municipal blue-grey paint with broad low-res wear chips (post-apocalyptic orange rust removed), chunky 64–128 px texels, clean day-1 griddle, clean modular prop strip and uncluttered sheet layout. | Add explicit state panels in Stage 2 for real mechanical swaps (new tire with whiskers, heavier/dual battery study, wide used tricycle) and Ch1–Ch6 load/damage states; drop the `(UPGRADE)` label on the base griddle. |
| [Cast silhouettes & uniforms v2](art-references/style-lock-v2/cast-silhouette-uniforms-key-v2.png) *(vs [v1](art-references/style-lock/cast-silhouette-uniforms-key.png))* | Raw planar faceted heads with minimal blocky eyes/brows, ordinary short protagonist hair (anime spikiness gone), chunky dithered cloth/apron wear, crisp uniform separation and articulated hands/limbs ready for richer animation. | Add the female lead, Police, Fried-Rice couple, Egg-Pancake Uncle, Hotpot family and Repair Shop Owner in Stage 2 at the same 64–128 px facet/texel roughness. |

## 2. Color, materials & lighting

**CANON** — Low-saturation public surfaces, heterogeneous worn carts and local food color. Warmth describes the range of a bulb, not the goodness of the person beneath it. Institutional identity must survive poor light without relying on hue alone.

### Working palette — PROPOSAL

sRGB starting chips for unlit paint/material comparisons; light and reflection entries are appearance targets, not baked illumination. Compare adjacent materials in shade, under a bulb and wet.

| Family | Swatches and use |
| --- | --- |
| Tech-park architecture & road | Pale concrete `#C5C1B8` · dusty sidewalk tile `#B7ADA0` · window glass `#808D94` · asphalt `#68676A` · curb shadow `#494A4C` · summer leaves `#747744` |
| Weathered carts & packaging | Hero blue-grey `#627B83` · worn red enamel `#99544B` · tarp stripe `#485E82` · bare steel `#92918A` · weld oxide `#815841` · grease `#453B32` · kraft bag `#BD9366` · egg yellow `#E6B651` |
| Practical night bare-bulb islands | Bulb core `#FFF1CD` · lit hands/worktop `#DEA366` · office strips `#D4D0B8` · dim road `#292C34` · fence recess `#191D24` |
| Park guard | Fluorescent yellow `#D3E537` · navy `#232D42` · wide reflective band `#B8B9AE` |
| Urban-management enforcement officers | Sky-blue shirt `#8FAFD3` · navy trousers `#202C47` · dark shoulder tabs `#344466` |
| Police — distinct fictional family | Ink jacket `#182530` · slate shoulder yoke `#465B68` · light chest lettering `#E1E5DF`; no fluorescent bands or sky-blue shirt block |
| Ch6 rain / wet shift | Darkened tile `#726F6C` · wet asphalt `#373B42` · soaked kraft `#795C43` · thin sky reflection `#969DA2` · broken bulb reflection `#B68C5D` |

### Render and surface baseline

- **CANON** — Coarse, strongly flat-faceted 3D throughout. Use *Obsessed: Trace* and selected PSX-era artifacts as cues, not hardware emulation or a single retro filter. Crop, de-identify and simplify cleared photo sources; reduce, posterize and dither into broad patches. No pore detail, blanket corrosion or micro-scratch noise. Preserve crisp native-resolution UI and subtitles.
- **PROPOSAL (Pass 2 Roughness Lock)** — Lower surface frequency deliberately so the eye tracks **motion, posture and story props** first. Start with **64–128 px** material tiles with bold nearest-neighbor texels (filtered mips only where thin railings or distant asphalt alias harshly). Keep walls, tiles, asphalt and clothing to large, quiet value blocks; reserve localized dithered wear patches for narrative dirt (grease near griddle, weld seams, apron oil, wet storm edges). Use blocky/stylized rising steam puffs rather than wispy photographic smoke. Trial roughness: dry tile 0.85, dry asphalt 0.90 (matte on dry nights), wet Ch6 patches 0.35, worn painted metal 0.60, clean pan rim 0.35. Keep dirt, fresh scrapes and wet masks separate from base paint.
- **PROPOSAL** — Compare each world-only control independently against off: internal resolution 960×540 vs 1920×1080; color precision 5 vs 8 bits/channel; ordered 4×4 dither at half a quantization step vs none; vertex jitter up to 0.25 internal pixel vs zero; texture warp off vs slight on broad static surfaces. Avoid doubling baked grain. Exclude contact edges, faces and legible type from unstable motion; never move collision or sockets with the shader.
- **CANON** — Hot, hard, slightly polluted morning; almost windless. Poor public night lighting, active gate and late office labor. Cart lamps automatically draw battery while trading, dim or flicker at low voltage and switch off on packing. Steam rises from cookware; slight heat shimmer only at stoves. Keep exits, hands and marked vehicles visible through smoke and rain. **PROPOSAL** — Pair weakness with a sagging meter and weaker pool, not flashes alone.
- **CANON target** — Windows, GTX 1650 / 16 GB reference laptop, provisional 1920×1080 output at mandatory 60 FPS (16.67 ms/frame). Test crowded Ch6 with rain, wet surfaces, moving carts, smoke, lights, traffic and uniforms together. Instance repeated facade bays and stools, pool effects, bound transparent overlap and measure shadows and skinning. Use controlled LOD transitions, never short fog or abrupt popping. **OPEN:** counts, distances, budgets, final shader strengths and player-facing motion options.

## 3. Named cast & crowd visual matrix

**CANON** — Bespoke named vendors and narrative workers. Both leads are **21** (C01 source boundary) and share history, responsibilities, fatigue and capability. Other numerical ages and all final heights are **OPEN**. Uniform color families for guard and urban management are canonical; tailoring, civilian clothing and police swatches are **PROPOSAL**. Read posture and task before face detail.

| Role | CANON anchor or boundary | PROPOSAL silhouette / dress | PROPOSAL held or worn props | Draft continuity / conditional changes |
| --- | --- | --- | --- | --- |
| Protagonist M 主角 | Rural ex-rider, sells 鸡蛋饼, supports younger siblings | Short cropped hair, faded teal shell with silver stripe, pale tee, worn jeans, flat trainers | Old helmet, phone, insulated box, scraper, apron | C01 helmet left by door, jacket folded for heat; shoulders drop by close. C04/06 injury may restrict grip or bending; C07 bandage, tools or luggage as retained. |
| Protagonist F 主角 | Same work, story and capabilities | Practical low ponytail, same stripe, tee and trousers; adjust seams, not capability | Same kit and contact points | Same fatigue, wet sleeves, injury variants and retained possessions. Both leads can show the rider trace through the box when the shell is off. |
| Hotpot Boss 火锅老板 | Family operator; poses as diner and watches | Relaxed shoulders, plum camp shirt, pale towel | Empty disposable cup, rope, key | C01 sits amid empty tables → C06 cuts rope → C07 dust mask, scraper and balance slip. |
| Hotpot Wife 妻子 | Co-runs stall and move | Squared stance, clay shirt, dark waist apron | Stockpot, cylinder, pen and cost sheet | Folds chairs → strikes out three tables → checks second-hand equipment. |
| Hotpot Mother 母亲 | Family operator | Low bun, muted sage overshirt, straight trousers | Cloth, stools, ledger with old menu | Measures capacity by eye → wipes stools one by one → dust on cuffs among six tables. |
| Hotpot Brother 弟弟 | Moves the big cart first | Forward lean, rolled slate sleeves, tan work pants | Handlebar, tape measure, folding panel | C05 measures opening → C06 reverses wet cart → C07 measures outside clearance. |
| Meat-Egg-Burger Auntie 肉蛋堡大妈 | Brisk care, long queue, two children; leaves under pressure, fate unknown | Tied hair, faded brick print, stained cream apron, flat work shoes | Mold press, bag, clamps, strap | C05 clamps hot lid → C06 soaked at controls → C07 absence; recovered objects only, never a fate reveal. |
| Fried-Rice Husband 炒饭丈夫 | Accommodating, quick at work; loses cart | Relaxed elbows, grey-green tee, charcoal apron | Wok, spatula, gas cylinder | C04 possible treated wrist/sleeve → C06 wet hands on grips → C07 underlines missing items. |
| Fried-Rice Wife 炒饭妻子 | Co-operator responsible for orders and accounts | Upright, short indigo overshirt, ochre pocket apron | Clips, pen, bags, phone, ledger | C04 writes losses on cleanest bag → C06 wet hair, box under chin → C07 rebuilds from surviving records. |
| Egg-Pancake Uncle 灌蛋饼大叔 | Sells **灌蛋饼**, not the lead's dish; restrained comparison before confrontation | Close elbows, faded stone polo, narrow brown apron | Scraper, cloth, sign, flattened paper bags | C01 wipes clean counter → C04 moves boundary → C05 kicks failed frame → absent C06 → C07 strips parts. No villain styling. |
| Repair Shop Owner 修车铺老板 | Diagnoses, repairs, trades and observes junction | Deep squat, rolled olive coveralls, blackened palms | Wheel, chalk, debt book, phone | C01 listens before looking → C03 tests tread → C05 footage → C06 conditional help → C07 prices welds. |
| Luxury-Car Driver 豪车车主 | Real obstruction; complaint unconfirmed | Middle-aged read, pale pressed collar, seated torso leaning through window | VIP pass, wheel, phone, dashcam | C02 taps wheel by curb, may film. Later show only available images, never a complaint submission. |
| Rider 外卖骑手 | Active platform labor, distinct from lead | Helmet, ochre short shell, upright box profile | Navigation phone, e-bike, insulated carrier | C01 squeezes past, later waits by order suffix; shift variants, no real platform logo. |
| Park Guard 园区保安 | Fluorescent-yellow/navy traffic jacket; keeps gate clear | Banded broad torso, soft navy cap | Barrier switch, box, phone | C02 one hand through half-window → C04 calls police → C07 keeps turning lane open. |
| Urban-management enforcement officers 城市管理执法人员 | Identifiable sky-blue/navy uniform and marked vehicles; 城管 in dialogue | Short-sleeved two-pocket shirt, tabs, straight belt line | Radio, notice, camera phone, loading straps | C01 steady patrol → C05 posting and sweeps → C06 wet grip, loading and fixed-point photo. Not present at C04 dispute. |
| Police 民警 | Separate public-order role, not urban management | Dark continuous jacket, contrasting yoke, structured cap, distinct marked car | Radio, notebook and statement sheets | C04 arrive after guard's call, check injuries and take statements; not the cart-loading team. |
| Modular park crowd | Employees, contractors, cleaners, visitors, riders and drivers, not residential street life | Controlled combinations of lanyard/vest, shirt, trousers, shoes, hair, bag and gait in dust blue, sand and grey | Badge, file envelope, broom, suitcase, delivery crate, portrait phone | C01 commute → C03 late shift and visitors → C04 partial phone views → C06 shelter/pass through → C07 ordinary traffic. |

## 4. Hero tricycle & neighboring stalls

**CANON** — A narrow old electric tricycle, pushable and rideable, with a welded frame, unevenly worn tire and weak old battery. Ch1 diagnosis only, Ch2 small repair, Ch3 meaningful choices. Show labor, time and cost, not a menu of stat increases. Separate working/pickable items, state displays, reactive props and static dressing.

### Hero modules — PROPOSAL build list

| Module / scene | Geometry and state reads |
| --- | --- |
| Rolling chassis · C01-S01–03 | Separate steering stem, fork, front wheel, rear axle and wheels, step, saddle, battery case with pale sticker ghost, wiring, power switch, meter, headlamp, working bulb, bed rails and drawer. Mismatched weld colors on a newly assembled old frame. Clean worktop, no opening sign. |
| Kitchen · C01-S01/05/07 | Removable griddle and rack, insulated lock, lid, stove, gas cylinder and valve. Lidded batter bucket, egg shock tray, chopped scallions, sides, sauces, scraper, waste tub, utensil bags, clipped tablecloth, water pail and carton. Keep customer handoff beside, not across, the hot face. Final menu **OPEN**. |
| Rider kit / records · C01-S01, C02-S05, C04-S01 | Zip box with worn shoulder straps and torn sticker inside lid; phone clips into old navigation bracket. Drawer holds change, kraft bags, ledger, debt slip and later folded notice. Each can leave the cart; don't bake stock or paperwork onto the bed. |
| Wear and impact · C01-S02/03/09, C03-S11, C04-S08 | Inner rear tread rubbed, faint rub once per revolution, rightward steering pull worse loaded. Slightly bent rim only after impacts. Layer wall paint transfer, side/handle scratches, stiff rack latch, displaced lamp, cracked eggs, spilled sauce and later repair welds at actual contacts. Meter dips under load; lamp follows voltage, not a timed damage loop. |
| Correction / new rear tire · C03-S02, C04-S01 | Hands straighten bars; cheap correction can drift again. New tread with molding whiskers improves grip, not cargo space. Show cash/time spent and old tire tied on or left with removed parts. |
| Larger / dual battery study · C03-S02 | Shop stocks **two used packs of different capacities**. Draw a heavier replacement and a **PROPOSAL** paired-case variant in the same width. Longer running, lower tail, heavier push and longer charging. **OPEN:** actual pack arrangement; stock count does not establish two packs installed or a separate upgrade. |
| Wide used tricycle · C03-S02/05 | Different chassis, wider bed and folding work board, torn former shop name, cardboard mileage/parts/trade-in tag. Remount rack, gas and box individually. Extra capacity costs turning space; tail and sign project beyond the recess. |
| Load / pack variants · C01-S07/12, C03-S07/09, C06-S01/11 | Basic gaps → nearly full box → marked bags (trial order: twelve) or full egg crate tied aft/in bed, axle compressed → depleted rattling trays. Careful pack: flame off, pan locked, bucket sealed, box zipped, lamp off. Rushed: unsecured items shift or stay behind. Ch6 full/light/empty cargo run, on foot, peripheral or absent; never spawn a vehicle at a scene the player skipped. |

### Neighbor module matrix — PROPOSAL staging

| Set | Working kit | Persistent swaps / missing pieces |
| --- | --- | --- |
| Hotpot 火锅 | Large cart, folding side, mirror, awning frame, tarp, ropes, nine folding tables, cloths, stools, pots, cylinders, cups, stock boxes | C01 morning table marks, oil and folded frame only; late night eight occupied and broken half-board at wall. C03 nine full. C06 three stacks, cut rope, three tables and half awning outside in rain; six stacked inside, still not open C07. |
| Burger 肉蛋堡 | Mold press, bag stack, spare clamps under cart, cash box, mirror, throttle, side rail, rear lamp, high hot lid and double-threaded frame strap | Low cargo: tissues, child's cup, two medicine boxes and clear school craft bag. Wet paper sticks inside; show strap tension or load loss. Cracked cup, tissues or broken strap only where dropped/found. |
| Fried rice 炒饭 | Wok, spatula, cylinder/valve, pickup table, colored clips plus handwritten building/time/name, phone, cash box, ledger | Chipped corner and bent leg after C04. C06 oil, welds and building tape remain on loaded cart. C07 borrowed folding table: paper, phone, charging cable and crossed-out bags; no wok or substitute cart. |
| Uncle 灌蛋饼 | Pan, scraper, sign, stool, sauce crate, boundary cloth, eggs, paper bags, stand and mudguard | Sign inches outward → turned down for flight → knocked down/possibly broken C04 → wood splint then missing corner C05. Skewed right rear wheel, scraping guard, jammed stand. C07 sign face-down; lay removed gas frame, old battery, tire or pan rack on repair-shop concrete for sale. |
| Repair shop 修车铺 | Half-raised shutter, hanging and leaning tire patterns, black wheel tracks, camera. Controller shells and battery leads on wall; new tire, two used batteries, wide trade-in at back | Wall pile of used parts, debt book, charging corner and weld bench. Preserve door sightline to junction and C05 posting; C07 outside parts and vacant parking space. Not permanent refuge. |

### Hard clearance tests — PROPOSAL geometry, OPEN dimensions

Draw plan-view swept paths with steering at both locks. Include rider elbows, box corners, lamp, mirrors, panel, sign and rear overhang, not just wheel tracks. Show the following results **without scaling a mesh or clipping a wall**:

1. Home threshold: fork passes before the loaded box; rear wheel can catch. Allow a dismounted push stance and backward step.
2. C05-S06 repair-shop short alley: one cart at a time. Narrow cart turns in directly. Wide and hotpot carts must reverse to align; without run-up they need another route. Battery mass never buys width. A stair shortcut is foot-only.
3. C06-S05/11 storefront: hotpot cart clears the guides only with one side folded and a straight reverse; mirror grazes, wheel slips at sill. Later partial reopening or side gap admits at most a small cart or person with goods, not the wide replacement. Stored boxes consume actual space.
4. C06-S06/08: scattered boards and stopped traffic remove the fried-rice cart's turning length. Auntie's loaded tail needs clearance to swing, even with the nose straight. Draw the space a helper occupies as well as what they move.

## 5. Mainline story street & 8+ minute chase-and-run district

**CANON** — **One hero evolving mainline story street** (where the main cast, pitches, Repair Shop, Empty Storefront, and persistent Ch1→Ch7 residue live) embedded inside a **connected multi-street surrounding chase-and-run district** sized to support **at least 8 minutes of continuous pursuit, evasion, and cat-and-mouse gameplay** (CartDash's second core gameplay pillar alongside street-food trading). Exact district footprint, route lengths, travel speeds and building dimensions are **OPEN**; time interconnected Ring 0 / Ring 1 / Ring 2 chase loops with a loaded cart and real turns before locking distances. Distant horizon blocks beyond the bounded district do not promise an open-world city. See [Environment Visual Language](environment-visual-language.md) and [Chase-and-Run District Master Map](art-references/environment-pack/env-chase-district-map.png).

### Landmark checklist — PROPOSAL placement

- [ ] Campus side/rear gate: glass facade, repeated pale wall bays, badge readers, turnstiles, vehicle barrier, half-open booth window and button, visitor desk, gatepost notice and camera partially occluded by a tree. Keep shuttle stop, parcel lockers and corporate LED visible from working height.
- [ ] Across the asphalt: pale tiles, curb, shutters, sparse rentals, repair shop and adjacent Ch5–7 empty storefront. Lease phone sign, old floor holes, bare concrete, exposed wiring, exhaust opening without a working kitchen, shutter guides and sill. Track half-open → shoulder height → closed → waist height.
- [ ] Three unmarked pitches: Auntie's queue tail (traffic, poor turn); beside Uncle (flat, shared breakfast customers and audible sales); edge shutter recess (low traffic, temporary cover). Test a black sedan aimed at the gate with the right rear wheel at the curb: the queue really blocks its arc. No risk numbers or glowing plots.
- [ ] Approach and escape: east entry, west exit, south loading approach, main road, service road, front shutters, back street, construction detour, side branch, short alley, cross-alley and recess. Let the wall conceal where a **clearly marked** patrol turns. Ch2 walking cues: chained gate, moved bin, blue tarp, laundry and steps.
- [ ] Ch6 fork beyond the wall: low passage, main road, ramp behind construction fencing. A passing shuttle hides the tail lamp **before** the split. Keep camera with the protagonist; neither the shot nor a recovered object resolves Auntie's route.

### Residue ledger — PROPOSAL scene continuity under the bible's weather rules

Keep persistent marks in the same world positions. Change them by use, repair, rain or removal. Reframe the turning area from the same angle in Ch2, Ch6 and Ch7.

| Chapter | Weather / light | What the next visit must remember |
| --- | --- | --- |
| 1 | Pale dawn → hard hot morning → wind-borne title transition → night islands. Thin clear bag **PROPOSAL**; exact object/timing **OPEN**. | Old rope marks, table feet and oil precede the hotpot family. Add wheel transfer, first grease and sauce. Night brings tables, smoke, wrappers, first patrol and “新活力” screen. |
| 2 | Dry morning, growing overhead glare | Recess scuffs, shop tire tracks, moved bin, empty tray or cracked egg, debt note. Establish dashcam and gate camera sightlines at the blocked turn. |
| 3 | Launch-night dusk; much of glass facade still lit | Extra visitor desk, tighter parking, deeper tracks, pale rectangle beneath cloth, toppings in tile joints, new scratches, removed parts and unpaid repair entries. |
| 4 | Hot night, tree shadow across partial camera view | Keep dusty tracks. Add drag marks, spilled food, fallen sign, chipped pickup table and fresh “保持通行” on post. Only show injuries and damage from the actual branch. |
| 5 | Empty-street posting seen on camera; dry night, isolated stall lights and two clearing rounds | Stamped copy beside old reminder, patched sign, toppled stool, boxes, photo marks, new tracks and jammed stand. LED shows permitted market, not this street. Notice title, deadline and agencies **OPEN**. |
| 6 | Still heat, uncertain forecast → first drop on phone → sudden dense rain through escape → quick stop, pale night sky and dripping eaves. No lightning or thunder punctuation. | Steam off hot tile, softened bags, slipping wheels, abandoned tables and half tarp, shutter down, fried-rice oil patch. Puddle reflects “便民高效” during clearing photo. Local flooding, smeared notices and electrical damage are selective dressing, not mandatory losses. |
| 7 | Ordinary clear daylight; unimpeded turn | New lines, cleanup notice, adhesive, oil and foot marks, conspicuous empty pitches. Six dusty tables, receipts, borrowed folding table, stripped parts. LED returns to service info (C07-S03); old group asks twice unanswered (S11). No reset or public verdict. |

## 6. Animation-readiness & rigging contract

**CANON** — Interpolate grounded motion with restrained stiffness; never step frames or delay input for style. Routine prop physics yields to authored constraints at critical beats. Use close, shoulder-swappable framing. **PROPOSAL** — Check customer, cart, hands and peripheral exits from both shoulders. Keep physical conflict brief, heavy and contextual, without combat, combos or a win state (C04-S08).

### Mesh and contact tests — PROPOSAL

- Block adults at **7–7.75 heads** tall, trial 1.55–1.85 m standing range, arm span 0.96–1.04× height, hip joint near 0.52× height, fingertips around mid-thigh, elbow near waist and wrist near hip. Test both leads at the same controls. No chibi heads, stump forearms or fused mitten grips.
- Preserve faceted silhouettes with bend loops above, across and below elbows, knees and hips. Allow clavicle lift, shoulder roll, independent upper-arm and forearm twist, wrist flexion, palm cup, opposing thumb, independent index pinch and curling finger segments. Keep pelvis, spine, neck, ankle and toe roll available for squat, back-check and braced slip. Test brow, lids, gaze, jaw and mouth corners without muscle simulation. Final facial rig and retargeting **OPEN**.
- Split jacket deformation at shoulder, armpit, elbow and cuff. Keep stripe continuous through a reach. Anchor apron at neck and waist with separate skirt panels over each thigh. Let hems clear bent knees, straps ride loaded shoulders and wet cloth cling without welding sleeves to torso. Test seated steering, twist, deep crouch and overhead shutter pull.
- Publish local grip position, palm facing, finger clearance, approach/release direction and moving parent for each socket. Start with a 120 mm usable bar grip per hand and 50 mm clear knuckle space around closed grips. Sweep the **actual** hands, sleeves and forearms through full steering, lid travel and tool strokes. Keep grips clear of flame, drawer edges and the second person's hands. If a shorter actor cannot reach, adjust stance or socket before stretching a limb.
- Pose test with jitter off, then on, from both shoulders. Plant feet before taking weight. Transfer the prop once at shared contact; no teleport, duplicate, sliding palm or third free hand. Steer fork and bars together; spin wheels independently of chassis travel for slip. Drive bed pitch, rear compression, strap tension and loose-load lag from the same load state.

### Top 10 complex physical interactions — PROPOSAL socket and motion sheet

| # / screenplay action | Required grab sockets and paired anchors | Motion / clearance proof |
| --- | --- | --- |
| 1 · Loaded threshold push, C01-S02 | `bar.L/R`, `brake`, `step`, `box.corner` | Both hands follow fork lock; lean hip, shoulder check, plant on slope. Front clears before rear; cargo pitches on braking. |
| 2 · Cook and hand off, C01-S05 / C07-S12 | `batter.handle`, `egg.pinch`, `pan.rim`, `scraper.grip`, `bag.mouth`, `customer.receive` | Spread, crack, top, fold, bag, release. Free hand steadies bag away from heat; wrist clears rim. No VR-style micromanagement. |
| 3 · Emergency pack and strap, C01-S07 / C05-S09 / C06-S03 | `valve`, `lid.safe`, `rack.lock`, `bucket.cap`, `zip`, `strap.loop.A/B`, `buckle` | One hand holds hot lid by insulated grip; other or helper threads twice and tensions. Contrast secure lid and loose load under turn. |
| 4 · Drag and fold tables, C01-S08 / C05-S06 / C06-S02 | `edge.near.L/R`, `edge.far.L/R`, `leg.hinge`, `stack.rest` | Solo half-step drag versus two people lifting opposite ends. Legs scrape, fold and clear fingers; nine tables form three stacks. |
| 5 · Full egg crate, C03-S09/12 | `crate.under.L/R`, opposite supplier corners, `bed.slot`, `tail.tie` | Trade weight corner by corner, bend knees, settle and tie down. Tail dips, full crate delays turn; unload reverses compression. |
| 6 · Blocked cart contact, C04-S08 / C06-S08–09 | `brake`, `front.rail`, `bar.L/R`, `side.rail`, `power`, `lid.safe`, separate helper grip | Small cart shifts half a wheel; wide bars recoil. Stage Auntie's blocked wheel before side contact, wet foot slip, release and taut strap. No human impact targets. |
| 7 · Reverse into shop, C05-S06 / C06-S05 | `panel.latch`, `panel.pivot`, `bar.L/R`, `mirror.tip`, `rear.spot`, `sill` | Fold, look back, regrip, correct steering. Spotter outside wheel path. Mirror near guide; half-turn wheelspin without equal travel. |
| 8 · Repair and test turn, C03-S02 / C07-S07 | `hub`, `tire.tread`, `toe.stop`, `pack.end.A/B`, `rack.bolts`, `bar.L/R` | Squat, spin and stop wheel. Paired pack lift with separate hands; re-seat load, bind old tire, turn at shop and try narrow mouth. |
| 9 · Wet rescue transfer, C06-S06/07 | `box.base.L/R`, `chest.brace`, `drawer.pull`, `ledger.edge`, `phone`, `cash.handle`, `receiver.palm` | Box to chin, lower or hand off before pulling drawer. Wet sleeve slips; receiver supports before release. Filming occupies a hand. |
| 10 · Load confiscated cart and record street, C06-S07/12 | `wheel.contact`, `rail.A/B`, `strap.end`, `bed.tie`, `tag`, `phone.L/R`, `photo.mark` | Crew anchors take load; wheels lift, spatula swings, strap draws tight. Keep cart's oil and tape. Separate steady photo stance. Exact tools, staffing and paperwork **OPEN**. |

## 7. Stage 2 production art pack (`art-references/production-pack/`)

**Generated & anchored to Pass 2 (`style-lock-v2`) roughness (64–128 px flat-faceted low-poly).** Keep canonical identifiers and proposed variants labeled separately during 3D modeling and in-engine shader calibration.

| Stage 2 sheet | Path | Production lock & in-engine notes |
| --- | --- | --- |
| **Hero Cart States Sheet** | [hero-cart-states-sheet.png](art-references/production-pack/hero-cart-states-sheet.png) | Locks Day-1 narrow blue-grey base, full-load egg-crate suspension sag + warm bulb, Repair Shop swaps (fresh rear tire + heavier battery; wide second-hand tricycle with folding side work-board), and Ch5–6 scuffed/wet-packed low-voltage state. |
| **Full Named Cast Sheet** | [named-cast-full-sheet.png](art-references/production-pack/named-cast-full-sheet.png) | Completes the named cast alongside `cast-silhouette-uniforms-key-v2`: Female Protagonist, Fried-Rice Husband & Wife (colored bag clips + phone), Egg-Pancake Uncle (ordinary tired worker, no villain styling), Repair Shop Owner, and Hotpot Brother (tape measure) — articulated hands/limbs ready for complex animation. |
| **Institutional & Modular Crowd Sheet** | [institutional-crowd-sheet.png](art-references/production-pack/institutional-crowd-sheet.png) | Locks 3 visually separated fictional uniform + vehicle families (Park Security Guard + campus buggy, Urban-Management Officer + white/blue flatbed truck, Police Officer + dark-navy patrol car) plus 4 modular tech-park crowd archetypes (lanyard worker, overtime worker, ochre rider + e-scooter, cleaner). Zero real crests or plates. |
| **Ch6 Storm Cleanup Keyframe** | [street-storm-spatial-key.png](art-references/production-pack/street-storm-spatial-key.png) | Locks heavy rain without lightning/thunder, wet tile/asphalt reflections, collapsed striped hotpot awning + 3 abandoned tables, soaked paper bags, and advancing flatbed truck. **In-engine text fix:** replace placeholder `园区执法` on truck front with fictionalized urban-management marking (hard separation from park security) and replace LED slogan with canon `便民高效` / `新活力`. |
| **Diegetic UI & Subtitle Mockup** | [ui-diegetic-subtitle-mockup.png](art-references/production-pack/ui-diegetic-subtitle-mockup.png) | Locks crisp native-resolution Simplified Chinese taped-strip subtitle bar with speaker label + semantic audio cue (`[远处对讲机杂音]`), restrained corner taped workday slip, and `[E]` world interaction sticker over the rough 64–128 px 3D world. No personality or route meters; follow [accessibility policy](accessibility-replay-and-input-policy.md). **In-engine text note:** stock slip should show actual egg-pancake items (`鸡蛋/面糊`) rather than placeholder `面包`. |
