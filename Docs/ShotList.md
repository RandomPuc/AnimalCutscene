# Shot List – Boxing Showdown (~80 s)

Fighters: **Fighter_Red** = PartyMonsterDuo `C01`, **Fighter_Blue** = `C02` (Polyart style).
Crowd / referee: CubeAnimals `Fox`, 18 crowd foxes (`Fox_Crowd_01–18`) in recoloured variants plus a grey `Fox_Referee`, all under `--- CHARACTERS --- / Crowd`.
Setting: **RPG village square** (RPG Town pack, `--- ENVIRONMENT ---`). Paved/wooden paths run out from a sand
**plaza** in the middle of the village (`rpgpp_Sand_Arena_Foundation_*`, centre ≈ (68.7, 22, 44)). The fighters come
in along the paths from two houses at opposite ends of the village and meet on the plaza. The fox crowd stands on the grass
around the plaza (mostly on the east side, in front of the well and barrels, with two small groups to the west) and keeps the paths
clear. The referee stands right next to the fighters on the east side.
Owners: **A/B = Christian** (Elli may take A or B), **C = Daria**.

## What already exists in the scene (Timeline `TL_BoxingShowdown`, Director under `--- SETUP ---`)

| Time | Fighter_Red | Fighter_Blue |
|---|---|---|
| 0:00–0:10.5 | `Idle03` at the top-right house (start of the NE path) | Warm-up at the bottom-left house (start of the SW path): `JumpOneTake` ×2, `Dance01`, `JumpOneTake` ×2, `Dance01`, `Victory01`, then `Idle03` from 8.4 s |
| 0:10.5–0:20.5 | `Run01FWD` along the path: south, a right turn west across the junction, then south onto the plaza | idle |
| 0:16–0:22 | – | `Run01FWD` along the SW path, bending north onto the plaza |
| 0:20.1–0:22 | `Victory01` (flex) on the plaza | – |
| 0:21.7–0:24.5 | `Idle03` | `Dance01` (taunt) |
| 0:24.5–0:32 | `Idle03`, facing Blue (~2.8 m apart) | `Idle03`, facing Red |

The fighters' Root objects move along the paths through the `Fighter_* Root (path)` tracks (`Fighter_*_Root_PathMove.anim`:
position, turns and ground height). If a run's timing or route changes, those clips have to be regenerated.

## Fight (0:32–1:20) – built on the Timeline
Charge (32–32.85) → brawl of single alternating hits with pauses, one every 1.35 s (to 46) → exchange of six hits with pauses, each with a matching reaction (46–56) →
Red `Attack02` and Blue `GetHit` at 0.3× speed, Blue knocked back 1.1 m (57–59.8) → Blue `Dizzy` → `Die01` (67.5, held) → Red `Victory01` + `Dance01` (72–80).
The referee steps back east at 32–34.8. The Director holds its last frame at the end. Cameras: `CM_Brawl_Orbit` (half circle), `CM_Exchange_Handheld_A/B` (handheld noise),
`CM_FinalPunch_Slow` (push-in), `CM_KO`, `CM_Victory_Crane`.
**VFX slots for Daria:** `--- VFX --- / Fight_VFX_Slots` holds empty, inactive objects (BrawlCloud, HitSparks, PunchImpact, KOStars, Confetti), each switched on at the right
moments by its own Activation track (`VFX_*`). Put the particle system inside the matching object and it will fire on time.

## Shots

| # | Time | Camera (Cinemachine) | What happens | Animation clips | VFX (Daria) | Light / Post (A) |
|---|---|---|---|---|---|---|
| 1 | 0:00–0:10 | `CM_Intro_Dolly` – slow dolly over the village rooftops, descending onto the plaza | Village in late afternoon/dusk, fox crowd idling around the empty plaza, lanterns come on | Crowd `Fox_Idle_Loop` | `VFX_DustMotes` / drifting leaves | Low warm sun + lantern Point Lights animated on via Timeline |
| 2 | 0:10–0:16 | `CM_Entrance_Red` – low angle, tracking ahead of Red down the NE path (dolly on a spline following the path) | Red sets off from his house and runs toward the square, turning at the junction | `Run01FWD` | `VFX_RunDust` puffs at the feet (optional) | Warm red rim light following Red |
| 3 | 0:16–0:20 | `CM_Entrance_Blue` – mirrored low tracking shot on the SW path | Blue charges in from the other side of the village | `Run01FWD` | `VFX_RunDust` | Cool blue rim light |
| 4 | 0:20–0:24.5 | `CM_Arrival_Wide` – wide shot from the west path at fighter height: plaza, crowd and well in the background | Red reaches the plaza and flexes, then Blue arrives and taunts; the crowd reacts | Red `Victory01`, Blue `Dance01`, crowd idle | `VFX_LandingDust` puff as each one stops | – |
| 5 | 0:24.5–0:32 | `CM_FaceOff_Profile` (24.5–27.5, side-on two-shot) → `CM_FaceOff_Red` / `CM_FaceOff_Blue` over-the-shoulder close-ups | Stare-down; Fox referee walks in from the crowd (25–27.8) and stops between them | `Idle03`, referee `Fox_Walk_Loop` ✅ | – | **Depth of Field** focus pull (currently off in `VP_TownDusk`), stronger **Vignette** |
| 6 | 0:32–0:46 | `CM_Brawl_Orbit` – orbiting wide shot around the plaza | They charge each other and vanish in a cartoon dust ball; fists, stars and sparks pop out | `Run01FWD` → `Attack01`/`Attack02` (mostly hidden) | **`VFX_BrawlCloud`** (big looping smoke ball) + `VFX_HitSparks` + `VFX_Stars` bursts | Camera shake via **Cinemachine Impulse** on bursts |
| 7 | 0:46–0:56 | `CM_Exchange_Handheld` – quick cuts, slight noise | Cloud clears; trading blows, Blue blocks and gets hit | `Attack01`, `Defense`, `DefenseHit`, `GetHit` | `VFX_PunchImpact` on every hit (Timeline Signal or Activation) | Short **Bloom** flash on hits |
| 8 | 0:56–1:04 | `CM_FinalPunch_Slow` – dolly travelling with the fist, **slow motion** | Red winds up the final punch, contact in slow-mo | `Attack02` (clip speed 0.3 on Timeline) | Big `VFX_PunchImpact` + shockwave ring | Bloom spike, **Color Adjustments** saturation pop |
| 9 | 1:04–1:12 | `CM_KO` – low angle on Blue | Blue staggers, dizzy, falls on the plaza | `Dizzy` → `Die01` | `VFX_KOStars` circling the head | Spotlight narrows onto the loser |
| 10 | 1:12–1:20 | `CM_Victory_Crane` – crane up and out over the village | Red celebrates, the foxes cheer and crowd in (some walk toward the plaza), fade to black → end menu | `Victory01`, crowd `Fox_Walk_Loop` / bounce | `VFX_Confetti` (or fireworks) | Fade out (Volume or UI) |

## Checklist vs. grading
- Cinemachine: 10+ shots, dolly / orbit / handheld / crane ✅ (min. 2), still to build
- Timeline: one `TL_BoxingShowdown` driving cameras, animations, activations, signals (animations up to 0:32 are done)
- Particle Systems: DustMotes, LandingDust, BrawlCloud, HitSparks, Stars, PunchImpact, KOStars, Confetti (min. 2), still to build
- Post-processing ✅: `VP_TownDusk` base grade (now enabled on Main Camera) + Timeline-animated volumes under `--- LIGHTING --- / PostFX`: face-off/KO focus (Gaussian DoF + vignette), hit flashes (Bloom, exposure, chromatic aberration), slow-mo colour pop, fade to black 78.3–80
- Multiple lights ✅: warmer sun, 4 plaza lanterns that switch on one after another at 2–8 s (`LIGHT Lanterns` track), red/blue rim lights following the fighters
- Camera shake ✅: Cinemachine Impulse (`FX_Impulse`) fired by the `FX Camera shake` Signal track on every hit, big one on the slow-mo punch
- Length: ~80 s ✅ (min. 60 s)

## Timeline track layout
1. Cinemachine Track (Main Camera brain): all CM shots
2. Animation Track: Fighter_Red ✅
3. Animation Track: Fighter_Red Root (path) ✅
4. Animation Track: Fighter_Blue ✅
5. Animation Track: Fighter_Blue Root (path) ✅
6. Animation Tracks: Fox_Referee + Fox_Referee Root (walk-in) ✅; crowd cheer via `FX Crowd cheer` Signal (72.3 s) → `CrowdCheer` on Crowd ✅ (Play mode only)
7. Activation Tracks: VFX objects (one per effect) ✅ (empty slots)
8. Animation Track: lights (intensity/color)
9. Signal Track: impulse shakes / one-shot effects ✅
10. Audio Tracks ✅: `AUDIO Music` (stomp-rap, 120 bpm: intro prolonged by repeating its 3-bar riser (9.07–15.07) twice, so its drop (19.07) lands on the charge at 32 s and the song then runs through the fight and ends on the bar at 58 s (slow-mo); quiet suspense track (vol 0.4) 58.2–68.6 crossfading into mechanical-chimes from its 58 s mark start at 68 s when Blue hits the ground, fade out 78.3–80) and `AUDIO SFX` (punch on every hit cue, KO thud, crowd cheer from 72.3 s). All audio is free, no credits needed.
