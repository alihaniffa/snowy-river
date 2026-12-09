# Snowy River: Game Design Document

## Overview

A 3D horse farm and breeding sim where players catch, train, breed and compete with horses whose behaviour is modelled on real horses. The training system is the centrepiece: a player who learns to read horses in the game should be able to carry some of that understanding to a real horse.

| | |
| --- | --- |
| Working title | Snowy River |
| Genre | Simulation, management, light adventure |
| Engine | Godot 4 (.NET) with C# |
| Platform | PC (Windows first), itch.io first, Steam release as a long term goal |
| Art style | Stylised low to mid poly (PS3 era) or cel shaded |
| Audience | Horse lovers and sim players, from casual riders to experienced horse people |
| Team | Solo developer |

### Design pillars

1. **Fun first, realism where it helps.** Real horse knowledge is used only where it creates interesting mechanics. Anything that would make the game laborious or boring is simplified, automated or cut.
2. **Real horsemanship, gamified.** Horses behave from an internal state, and players learn to read body language and use pressure and release.
3. **Every horse is an individual.** Genetics drive appearance, temperament and ability, so no two horses play the same.
4. **Effort earns the best horses.** Rarer, better looking horses are harder to catch and train.
5. **Systems over scripts.** Behaviour, genetics and the economy are simulations, not cutscenes.

### Portfolio goals

The project doubles as a software development and game development portfolio piece. It should show clean, data driven architecture, unit tested core systems, CI on GitHub, and a playable build with a short demo video.

## Core gameplay loop

The player catches or breeds horses, trains them, rides and competes, earns money, and upgrades the farm so rarer horses become catchable.

**Catch or breed → Train → Ride and compete → Earn → Upgrade farm → (rarer horses within reach) → Catch or breed**

Training sits at the centre: a better trained horse sells for more and wins more, which pays for the facilities needed to take on harder wild horses.

## Story

The story is a main part of the game and runs across two in game years, introducing each mechanic as part of the plot. After the story ends, the game continues as an open sandbox.

Full story details are kept in `docs/story.md`, which is private and excluded from the public repo.

## Player character and camera

- **Third person camera** for both riding and on foot.
- **Customisable character:** face, skin tone, hair, body type and clothing.
- **Muslim customisation options**, including hijab, sunnah taqiyyah (kufi) and modest clothing styles. Riding helmets are designed to sit over a hijab, so no option is locked out of riding.
- Riding gear (helmet, boots, jackets) can be customised and bought as the farm earns money.

## Time and horse life cycle

- **In game clock** with days, seasons and years. The story covers two in game years.
- **Seasons** affect grass, feed costs, weather and which events run.
- **Horses age** through life stages: foal, yearling, young horse, prime, senior.
- **Retirement:** senior horses can be retired to a paddock, where they still need care but no longer compete.
- **Death:** horses eventually die of old age, handled respectfully, with each horse's career record kept on the farm.
- Age, life stage and health are stored as variables and states on each horse, driving ability, value and behaviour.

## Horse behaviour and training

Each horse runs on hidden internal state, and its visible behaviour comes out of that state. Players never see a trust bar. They read ears, head height, tail and posture, as they would with a real horse.

### Internal state

| Value | Range | What it represents |
| --- | --- | --- |
| Tension | Calm to reactive | How close the horse is to flight or explosive behaviour |
| Trust | Per handler | Confidence in a specific person; a horse can trust the player but not a stranger |
| Focus | Handler to environment | Where the horse's attention is |
| Energy | Fresh to tired | Affects willingness, and how much a session can achieve |
| Comfort | Comfortable to sore | Pain from poor tack, hooves or overwork; shows as resistance |

Temperament genes set each horse's baseline and how quickly values shift.

### Body language signals

Behaviours are outputs of the state, picked by a utility AI where each possible behaviour scores itself against current needs. Example signals:

- Ears: on the handler (attention), swivelling (environment), pinned (irritation)
- Head: lowering (relaxing), high and braced (tension)
- Mouth: licking and chewing (releasing tension after pressure)
- Tail: swishing (irritation), clamped (fear), relaxed swing (calm movement)
- Feet: cocked hind leg (resting), pawing, freezing before a spook

### Pressure and release

The core training mechanic. The horse learns from the moment pressure stops, so timing is the skill.

- Release at the right moment: the cue is learned faster and trust rises.
- Release late or keep drilling: tension climbs and progress slips.
- Push a green horse too fast: setbacks such as bolting, refusals or a trust drop.

In the full game, pressure is applied with tools such as a flag, a lead rope or the handler's body. Each cue has a tool, an intensity and an ask (yield hindquarters, yield forequarters, back up, come forward), and the horse responds with that specific yield.

**Tension rules.** A worried horse can't learn, so trust only grows when the horse is calm enough to take in the lesson.

| Tension | Effect of a well timed release | Ongoing effect |
| --- | --- | --- |
| 0 to 60% | Trust up, tension down | None |
| 60 to 80% | No trust gained; tension still eases | None |
| Above 80% | No trust gained | Trust drains for as long as tension stays above 80% |

The thresholds are fixed game rules so players can learn them. Horses differ in how fast they reach them: effective sensitivity starts from the horse's temperament and drops as training desensitises it, so a well started horse stays in the learning zone far longer than a green one.

**Soak period.** After a good release the horse needs a few seconds to process (licking and chewing). Applying pressure again during the soak cancels most of the trust gain and raises tension slightly, so spamming pressure doesn't pay.

### Training activities

1. **Groundwork:** leading, yielding hindquarters and forequarters, backing up, standing tied, desensitising to objects.
2. **Lunging:** walk, trot and canter on the circle, transitions, voice cues, changing direction.
3. **Starting under saddle:** accepting the saddle, standing for mounting, first rides.
4. **Riding:** steering, gait transitions, obstacles, and later competition skills.

### Skill learning curves

Each cue has its own progress value. It improves with well timed sessions, fades only after long breaks, so horses never need daily drilling, and is held back by low energy, discomfort or low trust. Riding skills require their groundwork foundations first.

### Behaviour observation format

Behaviours are documented from observing real horses, one row each, then turned into game data.

| Behaviour | What it looks like | Internal state meaning | Common triggers | Correct handler response | Result if handled wrong |
| --- | --- | --- | --- | --- | --- |
| Licking and chewing | Mouth working, often with head lowering | Releasing tension, processing | Just after pressure is removed | Pause, give the horse a moment | Rushing on loses the learning moment |

## Riding and overworld maps

Riding is where training pays off: a horse responds to the rider only as well as it has been trained, so groundwork carries straight into the saddle.

### Controls

- Gait up and down (walk, trot, canter, gallop) rather than a single speed button
- Steering through rein cues, with response quality based on the horse's skills and focus
- Stamina management: pushing hard drains energy and raises tension

### Maps

Each map is its own Godot scene, loaded separately to keep performance manageable. Data that must survive map changes (horses, money, clock, story progress) lives in an autoloaded game state.

| Map | Purpose |
| --- | --- |
| Home farm | Paddocks, round yard, arena, stables; training and daily care |
| Bush trail | Early riding practice, light obstacles |
| River country | Water crossings, a confidence test for green horses |
| High country | Brumby territory, long rides, tracking missions |
| Competition grounds | Endurance rides; more competition types later |

### How training shows in riding

- Weak cue skills mean slow or wrong responses.
- Low confidence means spooks at water, gates or unfamiliar objects.
- Low trust means refusals to pass obstacles the horse has not seen before.
- A well prepared horse feels responsive, which is the reward for doing the groundwork properly.

### Riding rhythm system

Riding is a core activity, so moving through the world on horseback should be satisfying in itself, the way swinging is in Insomniac's Spider-Man. The base is a timing mechanic like Red Dead Redemption 2's, expanded so it mirrors what a real rider does.

**Each gait has its own beat.** Inputs follow the real footfall pattern, so the rhythm feels different at every gait:

| Gait | Real footfall | Player input |
| --- | --- | --- |
| Walk | 4 beat | Relaxed, optional; following the head nod gives a small recovery bonus |
| Trot | 2 beat | Rise and sit on the beat, like posting the trot |
| Canter | 3 beat | Sit and follow the rocking motion on the lead beat |
| Gallop | 4 beat, fast | Tighter window; strong reward and strong drain |

**Timing quality.** Each input lands as Perfect, Good or Miss.

- Perfect and Good inputs lower the stamina cost of the gait and keep the horse's tension down.
- Misses raise stamina cost and make the horse tense, which can grow into rushing or breaking gait.
- A run of good timing builds **flow**: stamina cost drops further, the camera settles, hoofbeats sync with the music, and the horse moves more freely.

**The horse is a partner, not a vehicle.**

- A hot horse rushes, so its beat speeds up and the player half halts to steady it.
- A lazy horse drags behind the beat and needs a timed leg cue to lift the rhythm.
- Better trained, calmer horses give wider timing windows, so training pays off in every ride.

**Terrain changes the rhythm.** Hills slow the beat and raise the cost, downhill needs steadying, and sand and mud stretch the timing. Obstacles such as logs, ditches and creek crossings need a set up (steady, then release on the right stride), which feels great when it lands.

**Smooth transitions are rewarded.** Changing gait on the beat keeps flow; a sloppy transition costs a little. Chaining clean transitions across changing terrain is where skilled play shows.

**What makes it satisfying (design goals):**

- Easy to keep going, hard to master: a missed beat costs stamina but never stops the ride.
- Strong feedback on every beat: hoof sound, saddle creak, rider posture, controller rumble, and the horse's ears and head relaxing.
- Momentum and flow that build over a ride, so long stretches feel better the longer you hold them.
- Varied routes that reward reading the land, picking a line, and timing obstacles.
- An assist option that keeps the rhythm automatically at a higher stamina cost, for players who just want to ride.

The rhythm system is prototyped early (milestone 2) with a greybox horse and track, and tuned until riding a plain loop already feels good.

## Wild horses and brumby missions

The most striking horses live in wild herds and are the hardest to catch and gentle. That difficulty comes from the genetics system, not from scripting.

### Rarity and temperament

- Rare coat colours and patterns appear more often in wild herds than in sale yards.
- Wild horses start with low trust and high baseline tension.
- A temperament gene can make a striking horse warier still, so the best looking horses demand the most skill.

### Mission structure

1. **Track:** find the herd in the high country using signs such as hoof prints, dung piles and water points.
2. **Read the herd:** spot the lead mare, who decides where the herd goes, and the stallion, who guards it.
3. **Herd with your dog:** ride and work a herding dog together to steer the herd towards a set of temporary yards with long wings. This is the fast, exciting riding part of the mission.
4. **Call in the relocation crew:** once the herd is yarded, the crew arrives to move the horses on for rehoming. The player picks which horse, if any, comes back to the farm.
5. **Gentle:** the chosen horse starts with low trust and moves into the normal training path.

### Herding mechanics

Herding uses the same pressure and release idea as groundwork, applied to a whole herd.

- **Herd stress meter:** steady pressure from the rider and dog keeps the herd moving. Too much pressure and the herd panics and scatters, and you have to regroup it. Ease off at the right moment and the herd settles and follows the lead mare.
- **Steer the lead mare:** turning her turns the herd, so positioning matters more than speed.
- **Dog commands:** send the dog left or right around the herd, tell it to hold, or call it back. Real working dog calls (such as come bye and away) can be used as flavour.
- **Terrain:** gullies, scrub and creeks can split the herd or offer escape routes; good riders use the land to funnel horses towards the wings.
- **Riding:** the riding rhythm system applies, so a smooth ride lets you keep up and position well without exhausting your horse.

### The herding dog

The player has a working dog that improves with use: better obedience, wider range and a calmer effect on the herd. The dog needs its own model and animations, so it is planned as part of milestone 4.

A slower alternative stays available for patient players: setting a passive trap yard at a water point and waiting. It catches fewer horses but leaves them calmer.

### Tone

Brumby management is a contentious topic in Australia, so missions focus on herding and rehoming. Roping is left out: herding keeps the chase exciting without looking cruel, and the crew handles relocation off screen.

## Genetics and breeding

Every horse carries a genome that sets its coat, build, temperament and ability. Foals inherit one allele per gene from each parent, so breeding outcomes are predictable in odds but never guaranteed.

### Coat colour genes

Based on real equine colour genetics, which gives the game believability and teaches real concepts.

| Gene | Alleles | Effect |
| --- | --- | --- |
| Extension | E, e | Black pigment possible (E) or red only (ee, chestnut) |
| Agouti | A, a | Restricts black to the points, turning black into bay |
| Cream | Cr, n | One copy: palomino, buckskin, smoky black; two copies: cremello, perlino |
| Dun | D, d | Lightens the body and adds primitive markings such as a dorsal stripe |
| Grey | G, g | Dominant; the horse greys out progressively with age |
| Silver | Z, n | Dilutes black pigment, lightening mane and tail |
| Roan | Rn, n | White hairs mixed through the body, head and legs stay dark |
| Tobiano | TO, n | White patches crossing the back |

White face and leg markings use a separate, partly random system so siblings still differ.

### Other heritable traits

- **Temperament:** baseline tension, trust gain rate, sensitivity to pressure
- **Build:** height, bone, body type, driving the mesh shape keys
- **Performance:** stamina, speed, recovery rate (important for endurance checkpoints), agility

### Breeding flow

1. Choose a mare and stallion; the game shows likely foal outcomes, with rarer genes revealed as the player discovers them.
2. Gestation runs over in game time; the mare needs extra feed and care.
3. The foal is born with its genome resolved and grows through foal, yearling and young horse stages.
4. Handling during the foal stage sets early trust and makes later training easier.

### Procedural appearance

One base horse mesh is used for all horses. Coat genes drive a layered shader (base colour, dilutions, points, markings), and build genes drive shape keys. This keeps art costs low while allowing thousands of distinct horses.

## Competitions

Endurance riding is the main competition type: long, multi stage races where horses canter and gallop between checkpoints but need breaks, water and care to keep going. The feel is closer to an adventure race like JoJo's Steel Ball Run than a strict endurance rulebook. Other competition types, such as horseback archery, can be added later.

**Design principle:** realism stays where it creates interesting decisions (pacing, rest, care) and goes where it would only slow the game down. Real Australian endurance riding is a reference, not the rulebook.

### Ride structure

- A race is split into stages across different landscapes, each ending at a checkpoint.
- Horses can canter and gallop freely, but stamina, hydration and soundness run down. Pushing too long without a break leads to slowing, refusals or being pulled at a checkpoint.
- Rival riders race alongside, each with their own horse and style (a reckless galloper, a careful planner), creating overtakes, shortcut gambles and dramatic moments.
- Longer races run over several days, with camps between stages where horse care sets up the next day.
- The winner is the first to finish with a horse that passes the final check.

The race progression loop (how players move up to bigger races) is still to be designed.

### Vet checks

Vets assess four areas, which map directly onto the horse's internal state:

| Vet check area | Game value it reads |
| --- | --- |
| Heart rate and respiration | Recovery, fitness, how hard the last loop was ridden |
| Metabolics (hydration, gut sounds, gums) | Water and electrolytes taken on course |
| Injuries, galls and soreness | Tack fit, hoof care, comfort |
| Gait (trot out for soundness) | Lameness from overwork, terrain or missed farrier visits |

Each horse has a recovery meter based on heart rate, which must drop into the safe zone before the horse can leave a checkpoint. Thresholds are tuning values for fun, not exact real world numbers. Failing a check badly means being pulled from the race.

### Checkpoint holds

At checkpoints the race clock keeps running until the horse passes its check. That creates the key decision at every stop: head in early and risk failing, or spend time cooling, watering and resting while rivals catch up.

### Ride preparation

Winning starts before the start line: the player plans the route, packs supplies and decides a pacing strategy.

**Route planning.** At ride briefing the player gets the course map, also shown on a GPS style device during the ride. It marks loops, distances, terrain types, water points and crew points. The player plans:

- Where to stop for water, and how long to stay
- Which sections to push and which to ease off (climbs, sand, rocky ground)
- A target time for each loop, shown on the GPS as ahead or behind plan

**Supplies.** Bought from the farm store or the ride day vendor before the ride, and carried in saddle bags or left with the crew at base camp. Saddle bag space and weight are limited, and extra weight raises stamina cost.

| Item | Effect | Carried by |
| --- | --- | --- |
| Water and buckets | Rehydration at crew points | Crew |
| Electrolytes | Supports metabolics on long loops | Rider or crew |
| Hay and soaked feed | Energy and gut function during holds | Crew |
| Carrots, apples, treats | Small energy top up, encourages eating and drinking | Rider |
| Sponges and scraper | Faster cooling, lower heart rate at checkpoints | Rider and crew |
| Spare hoof boot | Avoids lameness if a boot is lost | Rider |

**Mistakes have consequences.** Skipping water points hurts metabolics; going without feed during holds lowers energy for later loops; not packing a sponge slows cooling at checkpoints. A good plan makes the ride feel smooth, a poor one turns it into a struggle to finish.

### Pacing and crewing

- **Pacing:** the player chooses gait and speed across terrain; hills, heat and sand raise heart rate and drain energy.
- **Water and feed:** the horse should drink at water points on course; skipping them hurts metabolics.
- **Crewing at the checkpoint:** cooling with water, untacking, walking the horse in hand and keeping it calm all speed up heart rate recovery. A calm, trusting horse recovers faster, so training matters here too.
- **Rider stamina:** a light layer so very long rides ask the player to manage their own breaks.

Pacing on course uses the riding rhythm system: holding good rhythm saves stamina over long distances, so a skilled rider on a well prepared horse can hold a faster average speed and still pass the checks.

### Awards and progression

- **Placing:** for the fastest finishers that pass the final check.
- **Best Condition:** judged on recovery and soundness at the finish, rewarding care over speed.
- **Distance totals:** each horse builds a career distance record, which raises its sale value and the farm's reputation.

Real world reference: [AERA vetting guide](https://aera.asn.au/index.php/guides/vetting/the-examination), [AERA self assessment](https://aera.asn.au/index.php/guides/vetting/self-assessment), [vet gate into hold](https://aera.asn.au/index.php/guides/vetting/the-final-steps), [Pony Club Australia endurance guide](https://ponyclubaustralia.com.au/wp-content/uploads/2025/02/Endurance-DOTM-2023-1.pdf).

## Economy and farm management

The farm needs steady income to keep its horses fed and healthy, which pushes the player to train, sell and compete rather than just collect horses.

### Costs

| Cost | Frequency | Notes |
| --- | --- | --- |
| Feed and hay | Weekly | Rises in dry seasons and winter; more for working, pregnant or growing horses |
| Farrier | Every few weeks per horse | Skipping it causes soreness and lameness |
| Vet | As needed | Injuries, pregnancy checks, competition vet checks |
| Facilities upkeep | Monthly | Fences, yards, water troughs |
| Gear | One off and replacement | Halters, saddles, bridles, rugs |
| Entry fees | Per event | Higher for bigger races |

**Care stays light.** Costs are paid as simple weekly bills, and routine jobs such as feeding, farrier visits and rugging run automatically or are handed to hired farm hands once set up. The player makes decisions about care and money, not repetitive chores. Neglect still has consequences, but only when the player actively cuts corners.

### Income

- **Selling horses:** price scales with training level, temperament, looks, bloodline and the farm's reputation.
- **Training contracts:** start or fix other owners' horses for a fee.
- **Competition prize money:** endurance ride placings and Best Condition awards.
- **Government brumby contracts:** paid herding and relocation work.

### Facilities

Upgrades unlock or improve features: more paddocks, a covered arena for training in bad weather, a foaling stable, better horse transport for brumby missions, and pasture rotation to cut feed costs.

### Balancing approach

Costs, prices and rewards are modelled in a spreadsheet before they are coded. Values live in data files, so tuning does not need code changes.

## Art, animation and audio

A stylised look keeps the art workload manageable for a solo developer while leaving room for detail where it matters most: the horses.

### Visual style

Two candidates, to be decided after a prototype test:

- **PS3 era stylised realism** (Red Dead Redemption 1 feel): low to mid poly, 1K to 2K textures, natural lighting.
- **Cel shaded:** flat colour bands and outlines; cheaper textures, and coat patterns read clearly.

### Horse model

- Buy a rigged, animated base horse (FBX or GLB) with walk, trot, canter, gallop and idle, licensed for commercial games.
- The rig must include separate ear bones, a multi bone tail, and head, jaw and neck bones.
- Customise in Blender: shape keys for breeds, build and condition; foal proportions; coat masks for the genetics shader; mane and tail variants; tack.
- Purchased source files stay out of the public repo, since most asset licences forbid redistributing them.

### Animation layers

| Layer | Source | Examples |
| --- | --- | --- |
| Locomotion | Bought pack, blended by speed in an AnimationTree | Walk, trot, canter, gallop transitions |
| Additive clips | Made in Blender, layered with bone filters | Ear flicks, tail swish, licking and chewing, head toss |
| Code driven | Bone rotation and physics at runtime | Ears pointing at the focus target, tail spring physics, head height following tension |

Code driven body language links the behaviour system directly to what the player sees.

### Audio

Hoofbeats per gait and surface, snorts, nickers and whinnies, ambient bush and farm sound. Sourced from freesound.org with suitable licences, plus recordings of the real horses where possible.

## Technical design

The game is built in Godot 4 (.NET) with C#, with core systems written as plain C# classes that do not depend on the engine, so they can be unit tested on their own.

### Core modules

| Module | Responsibility | Engine dependent |
| --- | --- | --- |
| Genetics | Genomes, inheritance, phenotype calculation | No |
| Horse state | Tension, trust, focus, energy, comfort; update rules | No |
| Behaviour AI | Utility scoring, picks the current behaviour from state | No |
| Training | Cue skills, learning curves, pressure and release timing | No |
| Economy | Costs, income, prices, time based billing | No |
| Presentation | Animation, shaders, ear and tail control, UI | Yes |
| World | Maps, scene loading, time of day, weather | Yes |
| Save system | Serialising farm, horses and progress to JSON | Partly |

### Data driven content

Breeds, behaviours, cues, items, prices and events are defined in JSON or Godot resource files. New content is added without code changes, and the behaviour observation table maps straight into this data.

### Quality and workflow

- **Version control:** Git with GitHub, Git LFS for models, textures and audio; raw footage, purchased asset source files and private story notes kept outside the repo.
- **Testing:** unit tests for genetics, state rules and economy using GdUnit4 or a standard C# test framework.
- **CI:** GitHub Actions runs tests and builds on every push.
- **Docs:** README with setup, architecture overview and screenshots; this design doc in `docs/`; devlog for progress.

### Tools

| Tool | Use | Cost |
| --- | --- | --- |
| Godot 4.7 (.NET) | Engine | Free |
| .NET 10 SDK | C# build | Free |
| VS Code with C# Dev Kit | Code editor | Free |
| Blender | Model customisation, animation, tack | Free |
| Krita, Material Maker | Textures | Free |
| Audacity | Audio editing | Free |
| Base horse model pack | Horse mesh and gaits | About 50 to 150 USD |

## Scope and milestones

The first target is a vertical slice (groundwork plus a short ride), estimated at 150 to 300 hours with AI assistance, or about 4 to 7 months at 10 hours a week. That is roughly April to July 2027 if started in December 2026. The public GitHub repo and devlog go up from the start, so work in progress is visible while applying for jobs after graduation in early 2027.

| Milestone | Contents | Estimated hours |
| --- | --- | --- |
| 0. Setup and learning | Godot, C#, Git, project structure, placeholder horse | 30 to 60 (done) |
| 1. Groundwork prototype | One horse, round yard, internal state, body language, pressure and release, lunging | 100 to 200 |
| 2. First ride | Riding rhythm system, gait blending, one small map, training affecting riding | 100 to 170 |
| **Vertical slice** | Milestones 0 to 2, polished, tested, demo video | **150 to 300 (with AI help)** |
| 3. Genetics and breeding | Genome, inheritance, coat shader, foals | 70 to 140 |
| 4. Brumby missions | High country map, herd AI, herding dog, tracking, yards | 130 to 270 |
| 5. Competitions | Endurance rides: courses, pacing, crewing, vet checks, race progression loop | 100 to 200 |
| 6. Economy and farm | Costs, income, facilities, save and load, UI | 100 to 170 |
| 7. Art, audio and polish | Environments, tack, sound, bug fixing, balancing | 300 to 600 |
| 8. Story and character | Dialogue system, story missions, character creator, story finale | 150 to 300 |
| **Full game** | All milestones | **1,050 to 2,100 (with AI help)** |

At 10 hours a week the full game is roughly 2 to 4 years of work. Milestone estimates are rough and assume learning the tools along the way. Each milestone ends with a playable build and a devlog entry.

## Open questions

- [ ] Visual style: PS3 era stylised or cel shaded (decide after a prototype test)
- [ ] Which base horse model pack to buy
- [ ] Race progression loop for endurance rides
- [ ] How long an in game day lasts in real time
- [ ] Requirements for a future Steam release (store page, pricing, achievements)
