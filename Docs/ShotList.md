# Shot List – Boxing Showdown (~80 s)

Fighters: **Fighter_Red** = PartyMonsterDuo `C01`, **Fighter_Blue** = `C02` (Polyart style; `P01`/`P02` are the same two monsters in PBR style).
Crowd / referee: CubeAnimals `Fox` (duplicate + tint materials for a crowd, one Fox as referee).
Setting: **town-square showdown at dusk** (RPG Town asset pack). Fighters come from opposite streets and meet on the
PartyMonsterDuo `StageMesh` as a makeshift stage in the middle of the square (ropes optional). Fox crowd around the square.
Owners: **A/B = Christian** (Elli may take A or B), **C = Daria**.

| # | Time | Camera (Cinemachine) | What happens | Animation clips | VFX (Daria) | Light / Post (A) |
|---|---|---|---|---|---|---|
| 1 | 0:00–0:08 | `CM_Intro_Dolly` – slow dolly over the town rooftops, descending into the square | Town at dusk, lanterns flicker on one by one | Fox crowd `root_Idle` | `VFX_DustMotes` / drifting leaves in the air | Low warm sun + lanterns (Point Lights) animated on via Timeline |
| 2 | 0:08–0:16 | `CM_Entrance_Red` – low angle, tracks the fighter | Fighter_Red marches in from one street, jumps onto the stage, flexes | `Run01FWD`, `JumpOneTake`, `Victory01` | `VFX_LandingDust` puff on landing | Warm red rim light following |
| 3 | 0:16–0:24 | `CM_Entrance_Blue` – mirrored angle from the opposite street | Fighter_Blue enters and taunts | `Run01FWD`, `JumpOneTake`, `Dance01` | `VFX_LandingDust` | Cool blue rim light |
| 4 | 0:24–0:32 | `CM_FaceOff_Red` / `CM_FaceOff_Blue` – alternating over-the-shoulder close-ups, slow push-in | Stare-down; Fox referee walks between them | `Idle03`, referee `root_Walk` | – | **Depth of Field** focus pull, stronger **Vignette** |
| 5 | 0:32–0:46 | `CM_Brawl_Orbit` – orbiting wide shot | They charge each other and vanish in a cartoon dust ball; fists, stars and sparks pop out | `Run01FWD` → `Attack01`/`Attack02` (mostly hidden) | **`VFX_BrawlCloud`** (big looping smoke ball) + `VFX_HitSparks` + `VFX_Stars` bursts | Camera shake via **Cinemachine Impulse** on bursts |
| 6 | 0:46–0:56 | `CM_Exchange_Handheld` – quick cuts, slight noise | Cloud clears; trading blows, Blue blocks and gets hit | `Attack01`, `Defense`, `DefenseHit`, `GetHit` | `VFX_PunchImpact` on every hit (Timeline Signal or Activation) | Short **Bloom** flash on hits |
| 7 | 0:56–1:04 | `CM_FinalPunch_Slow` – dolly travelling with the fist, **slow motion** | Red winds up the final punch, contact in slow-mo | `Attack02` (clip speed 0.3 on Timeline) | Big `VFX_PunchImpact` + shockwave ring | Bloom spike, **Color Adjustments** saturation pop |
| 8 | 1:04–1:12 | `CM_KO` – low angle on Blue | Blue staggers, dizzy, falls | `Dizzy` → `Die01` | `VFX_KOStars` circling the head | Spotlight narrows onto the loser |
| 9 | 1:12–1:20 | `CM_Victory_Crane` – crane up and out over the town | Red celebrates, crowd cheers, fade to black → end menu | `Victory01`, crowd `root_Walk` / bounce | `VFX_Confetti` (or fireworks) | Fade out (Volume or UI) |

## Checklist vs. grading
- Cinemachine: 9+ shots, dolly / orbit / handheld / crane ✅ (min. 2)
- Timeline: one `TL_BoxingShowdown` driving cameras, animations, activations, signals ✅
- Particle Systems: DustMotes, LandingDust, BrawlCloud, HitSparks, Stars, PunchImpact, KOStars, Confetti ✅ (min. 2)
- Post-processing: Bloom, Vignette, Depth of Field, Color Adjustments ✅ (min. 2)
- Multiple lights: sun, lantern point lights, rim lights, ambient ✅
- Length: ~80 s ✅ (min. 60 s)

## Timeline track layout (suggestion)
1. Cinemachine Track (Main Camera brain) – all CM shots
2. Animation Track – Fighter_Red
3. Animation Track – Fighter_Blue
4. Animation Track – Referee / Crowd
5. Activation Tracks – VFX objects (one per effect)
6. Animation Track – lights (intensity/color)
7. Signal Track – impulse shakes / one-shot effects
