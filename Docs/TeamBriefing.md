# Team Briefing – Boxing Showdown (for Daria & Eliana)

**Deadline: Wednesday 23 Dec, 24:00** (ZIP upload on Moodle)
Repository: https://github.com/RandomPuc/AnimalCutscene · Unity **6000.6.8f1** (URP) · Scene: `Assets/_Project/Scenes/BoxingShowdown.unity`

---

## 1. Where we stand

The 80-second cinematic plays from start to end: two fighters (Red and Blue) run into the village plaza, face off and fight. Red wins with a slow-motion punch, Blue gets knocked out, and the fox crowd cheers.

### Done ✅
| Brief requirement | Status |
|---|---|
| Timeline drives the whole sequence | ✅ `TL_BoxingShowdown` (80 s): fighters, roots, referee, cameras, lights, post, signals, audio |
| Cinemachine cameras with cuts/blends | ✅ 13 shots (dolly, orbit, handheld noise, crane, push-in), see `Docs/ShotList.md` |
| Animation tracks / character animation | ✅ fighters, referee walk-in, path movement |
| Signals / events | ✅ camera shakes (Cinemachine Impulse) on every hit, crowd cheer at 72.3 s |
| Lighting | ✅ dusk sun, 4 lanterns switching on, rim lights per fighter |
| Volume post-processing, 2+ effects | ✅ bloom, color adjustments, vignette, depth of field, plus animated hit flash / slow-mo / fade volumes |
| Audio | ✅ music edit, punch SFX on every hit, deep slow-mo impact, crowd cheer |

### Missing ❌
| What | Who | Notes |
|---|---|---|
| **At least 2 Particle Systems** (graded!) | **Daria** | There are currently **0** in the scene. The empty slots are ready and timed, see section 3 |
| Start + replay in the build | Christian/Claude | `CinematicController.cs` exists but isn't in the scene yet |
| Windows PC build | Christian/Claude | after the VFX are in |
| `Repository.txt` + `TeamMembers.txt` | Christian | go into the ZIP |
| Final check: clean hierarchy/naming, English code | all | |

---

## 2. Missing VFX

> **Update (branch `test/complete-submission`):** placeholder particle systems now exist for all five slots (`Assets/_Project/VFX/Prefabs/VFX_*.prefab`), so the 2-particle-system requirement is covered. Daria: improve or replace them. Keep the prefab names, or delete the placeholder child under the slot and drop yours in.

**Required (graded): at least 2 Particle Systems.** All five slots below are already switched on and off by the Timeline. Each one only needs a Particle System inside it. Priority 1 + 2 are enough to pass. Everything else is a bonus.

| Prio | Slot | What it shows |
|---|---|---|
| 1 | `VFX_PunchImpact` | big impact burst on the final slow-mo punch |
| 1 | `VFX_HitSparks` | small spark burst on each hit in the exchange |
| 2 | `VFX_KOStars` | stars circling Blue's head while he's dizzy |
| 2 | `VFX_Confetti` | confetti over the plaza for the winner |
| 3 | `VFX_BrawlCloud` | cartoon dust cloud during the brawl |
| optional | (new) `VFX_RunDust`, `VFX_LandingDust`, `VFX_DustMotes` | dust at the fighters' feet, floating dust in the intro. No slot yet; ask Claude to add a track |

---

## 3. Step-by-step guide for Daria

### 3.1 Get the project
1. Install **Git LFS** once: `git lfs install` (audio and models are stored with LFS; without it the files are empty).
2. Clone: `git clone https://github.com/RandomPuc/AnimalCutscene.git`
3. Open the folder with **Unity Hub → Add → `AnimalCutscene`**, using Unity **6000.6.8f1**.
4. Open the scene: `Assets/_Project/Scenes/BoxingShowdown.unity`.
5. Open the Timeline: select `--- SETUP --- / Director` in the Hierarchy, then go to **Window → Sequencing → Timeline**.

If you already have a clone: `git pull` first. Please **close Unity before pulling**, and don't move files in Finder/Explorer while Unity is open.

### 3.2 Where things go
- **Prefabs:** `Assets/_Project/VFX/Prefabs/`
- **Materials:** `Assets/_Project/VFX/Materials/`
- **Textures:** `Assets/_Project/VFX/Textures/`
- **Naming:** `VFX_<Name>` for prefabs (e.g. `VFX_PunchImpact.prefab`), `MAT_VFX_<Name>` for materials, `TEX_VFX_<Name>` for textures. Names in English, no spaces.
- Use **URP particle shaders** (`Universal Render Pipeline/Particles/Unlit` or `Lit`), otherwise the particles show up pink.

### 3.3 How a slot works
Each slot is an **empty, inactive GameObject** under
`--- VFX --- / Fight_VFX_Slots / VFX_<Name>`.
A Timeline **Activation track** with the same name switches it **on** at the times below, and off again afterwards.

So: **drop your Particle System prefab as a child of the slot**, at local position 0,0,0, and set it up like this:
- **Play On Awake = ON**: it plays every time the slot is switched on.
- **Looping**: OFF for bursts (sparks, impact), ON for continuous effects (cloud, stars, confetti).
- **Stop Action** doesn't matter, because the Timeline switches the object off.

Move the **slot** (not your prefab) if the effect is in the wrong place. Scrub the Timeline to the time and check in the Scene/Game view. The fight happens at the plaza centre, around world position **(68.7, 22, 44)**.

### 3.4 The slots

| Slot (Hierarchy path) | Timeline: ON → OFF | What it should look like |
|---|---|---|
| `--- VFX --- / Fight_VFX_Slots / VFX_BrawlCloud` | **32.70 → 46.20** (one long clip) | Big cartoon dust/smoke ball around both fighters, slowly churning. Looping, soft grey-beige puffs, about 2–3 m wide. Small fists/stars popping out are a bonus. |
| `--- VFX --- / Fight_VFX_Slots / VFX_HitSparks` | 6 short clips: **46.40, 48.33, 50.20, 52.13, 53.80, 55.30** (each 0.35 s) | A quick spark/star burst at the contact point between the fighters, about 0.3 s. Non-looping burst of ~15–30 particles, bright yellow/white, short lifetime (0.2–0.4 s). It fires once per clip, because each clip re-enables the object. |
| `--- VFX --- / Fight_VFX_Slots / VFX_PunchImpact` | **58.15 → 59.15** (the slow-mo punch) | **The hero effect.** A big burst plus a shockwave ring where Red's glove hits Blue. The scene runs in slow motion here, so make it big and readable: a white/orange flash, a ring expanding ~2 m, debris/stars flying out. Non-looping. |
| `--- VFX --- / Fight_VFX_Slots / VFX_KOStars` | **60.00 → 72.00** | 3–5 cartoon stars (or birds) circling **above Blue's head** while he's dizzy and lying down. Looping, use Orbital velocity in the Velocity over Lifetime module. Place it above Blue's head: scrub to ~64 s to see where he stands, and Blue falls at ~68 s. |
| `--- VFX --- / Fight_VFX_Slots / VFX_Confetti` | **72.00 → 80.00** | Colourful confetti raining over the plaza while Red celebrates and the crowd cheers. Looping, many small coloured quads, slow fall, some rotation. Emit from a box ~6×6 m about 4 m above the plaza. |

### 3.5 How to test
- **Quick:** scrub the Timeline to the slot's time. In Edit mode, particles often don't simulate while scrubbing, so also select your Particle System and use **Play** in the small Particle Effect panel in the Scene view.
- **Real:** press **Play** in Unity. The cinematic runs from 0 s. To jump ahead, select the Director during Play and drag the Timeline playhead.

### 3.6 How to commit
```bash
git pull
git add Assets/_Project/VFX Assets/_Project/Scenes/BoxingShowdown.unity
git commit -m "VFX: add PunchImpact and HitSparks particle systems"
git push
```
- Save the scene first (Ctrl/Cmd+S), then close Unity before `git pull` if someone else pushed.
- Only commit what you changed. If `git status` shows lots of unrelated changes in the scene, tell Christian before pushing, because the scene file conflicts easily. **Only one person edits the scene at a time.**
- Please push **PunchImpact + HitSparks first** (so the 2 required Particle Systems are in), then the rest.

---

## 4. Timeline / who does what
| When | What | Who |
|---|---|---|
| asap, by **22 Dec** | 2 required particle systems (PunchImpact, HitSparks) | Daria |
| 22 Dec | remaining VFX (KOStars, Confetti, BrawlCloud) | Daria |
| 22–23 Dec | CinematicController in the scene, Windows build, ZIP with `Repository.txt` + `TeamMembers.txt` | Christian (+ Claude) |
| 23 Dec, 24:00 | **upload to Moodle** | Christian |

If the VFX can't make it in time, Claude can build two simple placeholder particle systems so the requirement is still met.
