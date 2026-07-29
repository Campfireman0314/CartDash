# Cart Dash: World Model and Feedback Notes

Status: Pre-production design notes  
Captured: 2026-07-23

## Purpose

Cart Dash should not be framed as a conventional life simulation or as a small-scale
open-world crime game. Its central experience is an ordinary livelihood becoming an
escape under institutional pressure.

The simulation exists to support that dramatic transformation. It should make the
player understand what they are trying to preserve, how the city is turning against
them, and what each act of resistance will cost.

## Working Identity

> A street vendor tries to make enough money to live while navigating rules designed
> to make that livelihood impossible. The cart is income, inventory, mobility,
> evidence, collision mass, and something the player cannot afford to abandon.

This distinguishes Cart Dash from a wanted-level sandbox. Pursuit is not punishment
for recreational chaos. It emerges from trying to work, remaining visible, and
resisting confiscation.

## Reference Constellation

No single reference game contains the complete Cart Dash structure. The useful model
is a combination of several games:

| Reference | Relevant mechanism | What to study |
| --- | --- | --- |
| [PAKO 2](https://treemengames.com/pako2/) | Vehicle escape under accumulating police pressure | Pursuer injection, route pressure, readable escalation, and vehicle handling |
| [Pizza Possum](https://www.pizzapossum.com/) | Accumulate value, attract patrols, and decide when to retreat | Risk-versus-reward during a run and the temptation to stay too long |
| [Parcel Corps](https://store.steampowered.com/app/2015960/Parcel_Corps/) | Human-scale vehicle traversal through a satirical city | Shortcuts, street readability, and movement connected to precarious labor |
| [Crazy Taxi](https://en.wikipedia.org/wiki/Crazy_Taxi) | Loose arcade handling through populated streets under time pressure | Turning traffic, alleys, slopes, and obstacles into movement grammar |
| [The Simpsons: Hit & Run](https://simpsons-hit-and-run.fandom.com/wiki/Hit_%26_Run) | Disruptive acts accumulate into police intervention | Clear causality between player behavior and escalation |
| [Ape Out](https://store.steampowered.com/app/447150/APE_OUT/) | Escape momentum combined with physical knockdowns | Making impact part of movement rhythm and using reactive sound to reinforce pressure |
| [Bully](https://bully.fandom.com/wiki/Trouble_Meter) | Contextual rules, witnessed infractions, pursuit, and hiding | Authority responding to social context instead of tracking a player-shaped target |
| [Streets of Rogue](https://store.steampowered.com/app/512900/Streets_of_Rogue/) | Citizens, factions, police, and objects form a reactive city | Pedestrians as participants and incident chains rather than decorative obstacles |
| [Militsioner](https://www.criticalreflex.com/militsioner) | Escape through a socially reactive town under disproportionate observation | Oppressive presence, civic relationships, schedules, and the city as a judging force |

Working shorthand:

> PAKO's pursuit pressure + Pizza Possum's risky accumulation + Parcel Corps' street
> traversal + Bully's rule enforcement + Militsioner's oppressive social world.

## World Model

The world currently has five connected layers.

### 1. Livelihood

- Find or negotiate a place to sell.
- Carry stock and maintain, repair, or replace the electric vending tricycle.
- Serve customers and earn enough for a concrete need.
- Decide whether another sale is worth continued exposure.

### 2. Exposure

- Visibility varies by location, time, crowd density, complaints, and patrol routes.
- Remaining in a profitable place should gradually increase risk.
- Exposure is not identical to guilt. The player may be targeted before breaking a
  clearly communicated rule.

### 3. Enforcement

- Authority should escalate through recognizable behavior rather than instantly
  switching from idle to lethal pursuit.
- On-duty city-management officers must appear in recognizable work uniforms. Once
  vendors confirm their presence, evacuation is the default street response; routine
  on-site interviews, stall-by-stall surveys, and voluntary registration while trade
  continues are outside the world model.
- Direct conversation begins only after a vendor, vehicle, or goods have been blocked,
  caught, or entered formal handling. Route, schedule, and relationship intelligence
  must already come from complaints, observation, footage, property sources, or other
  off-street records.
- A possible dramatic ladder is off-street observation, a posted warning, uniformed
  point clearance, route obstruction, confiscation, restraint, pursuit,
  reinforcement, and retaliation.
- Patrol schedules, traffic, customers, and minor incidents use controlled randomness
  inside authored chapter envelopes. Major dramatic events and required causal order
  remain authored.
- Across one campaign, enforcement may learn escape habits only from credible
  observation, footage, complaints, or witnesses. Changed patrol routes and blocked
  exits must be telegraphed before they remove an option, and this learned history
  resets for a new campaign.
- Exact stages and thresholds remain deferred until the story establishes what kind
  of city and institution these officers represent.

### 4. Street Society

- Pedestrians can be customers, witnesses, obstacles, helpers, informants, competing
  vendors, residents, or frightened bystanders.
- Crowd reactions should propagate information and change available routes.
- People should hold local attitudes rather than share one universal opinion of the
  player.

### 5. Consequences

- Escape can cost stock, money, cart condition, health, relationships, or access to a
  neighborhood.
- Officer knockdowns and property damage should have consequences beyond the current
  encounter.
- Failure should produce story and altered circumstances, not only a reset screen.

## Vehicle Progression And The Repair Shop

- The starting vehicle is a small, aging electric vending tricycle that can also be
  pushed through narrow passages or when its battery sags.
- The street repair shop owns diagnosis, repair, modification, and vehicle trade-in.
  It is a physical place in the street, not a detached upgrade menu.
- Tires affect grip, steering stability, puncture risk, and the readable sound of
  wheel damage. A larger battery extends usable range and sustained escape power at
  the cost of cash, weight, and charging burden.
- A larger tricycle increases stock and work-surface capacity, but also increases
  turning radius, visibility, hiding difficulty, and the time needed to clear a busy
  vending position.
- Repairs and upgrades consume money and trading time. Vehicle condition must remain
  legible through lean, wheel noise, voltage sag, acceleration, steering, and cargo
  movement rather than a single abstract vehicle score.
- The repair-shop owner can observe the nearby junction and participate in the
  warning network, but the fixed shop is not an unconditional safe house.

## Feedback Structure

The working play loop is:

```text
prepare -> sell -> become exposed -> face enforcement -> escape or submit
        -> absorb consequences -> return to a changed daily life
```

Feedback needs to operate at four timescales:

| Timescale | Purpose | Possible channels |
| --- | --- | --- |
| Immediate | Communicate weight, contact, and danger | Cart lean, wheel slip, cargo noise, officer formation, crowd flinching |
| Encounter | Communicate the current enforcement state | Body language, whistles, radios, barriers, route closure, camera compression |
| Daily | Show practical consequences | Missing stock, repair cost, reduced income, changed vending locations, injuries |
| Long-term | Show that the city remembers | Neighborhood trust, officer recognition, policy changes, recurring characters, accumulated heat |

## Tuning Principles

1. **Causality must be legible.** The player should understand why pressure changed,
   even when the rule itself is unfair.
2. **Escalation should be proportional but institutionally biased.** Small actions can
   have excessive consequences, but the sequence must feel authored rather than random.
3. **Pressure should remain continuous.** Menus, combat modes, and reward popups should
   not dissolve the feeling of escape.
4. **Resistance should buy time, not produce uncomplicated power.** Knocking down an
   officer opens space while worsening later consequences.
5. **The crowd should complicate every moral reading.** Bystanders can help, obstruct,
   judge, panic, exploit the situation, or simply protect themselves.
6. **Loss should be playable.** Damaged goods, missed income, and compromised routes
   are more expressive than binary success and failure.
7. **The cart should unify the systems.** Movement, economy, vulnerability, memory,
   and identity should all be perceptible through its condition and contents.
8. **Satire should emerge from rules and consequences.** Dialogue can sharpen the
   humor, but the institution's absurd logic must be visible in play.
9. **Vehicle upgrades should exchange constraints, not erase them.** More range,
   stability, or capacity must introduce a visible cost in cash, weight, size, charge,
   route access, or repair dependency.

## Risks To Avoid

- Becoming a generic wanted-level game in which chaos is its own reward.
- Treating poverty as a collection of meters without personal stakes.
- Making officers either faceless monsters or harmless slapstick targets.
- Using pedestrians only as collision objects.
- Letting the player abandon the cart without meaningful loss.
- Explaining injustice entirely through exposition instead of enacted rules.
- Tuning first and inventing narrative justification afterward.

## Deferred Until After Story Planning

The following should not be fixed yet:

- Exact heat thresholds and decay rules.
- Day length, income targets, and economy values.
- The final number of enforcement stages.
- Whether arrest, confiscation, injury, or debt is the primary failure pressure.
- Which pedestrians can help and why.
- Exact retention, weighting, telegraph timing, and counterplay for campaign-local
  patrol learning and neighborhood memory.
- Exact controlled-randomness pools inside each authored chapter and escape envelope.
- Exact battery capacity, tire wear, repair prices, trade-in values, and whether every
  vehicle configuration remains available in later chapters.

These decisions depend on the protagonist's needs, the city's political logic, the
story timespan, and the intended ending.

## Story Planning Handoff

Story planning should establish the answers that the simulation will later express:

- Who is the vendor when no pursuit is happening?
- What immediate need makes earning today non-negotiable?
- Who depends on the vendor, and who benefits from their precarity?
- What kind of city tolerates, needs, and persecutes street vending at the same time?
- What incident changes ordinary harassment into the central conflict?
- Are individual officers antagonists, victims of the same system, or both?
- What relationships can be damaged or strengthened by escape?
- How does black humor coexist with fear, exhaustion, and material loss?
- What can the protagonist win, and what cannot be restored?

System design should resume only after these narrative foundations are stable enough
to constrain the feedback loops.
