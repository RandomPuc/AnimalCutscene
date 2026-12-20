# AnimalCutscene – Boxing Showdown

Real-time cinematic made in Unity 6 (6000.6.8f1, URP) for Game Prototype 2.01.
Two cartoon animals meet in a boxing ring, face off and fight in an over-the-top anime style brawl.

## Required packages
Install via **Window > Package Manager > Unity Registry**:
- **Timeline**
- **Cinemachine** (3.x)

## Folder structure
```
Assets/
  _Project/                  Everything we make ourselves
    Animations/              Animator Controllers, Animation Clips
    Audio/                   Music, SFX
    Materials/               Environment and character materials
    Models/                  Our own meshes (ring, ropes, props)
    Prefabs/                 Reusable objects (Ring, Fighter_Pig, ...)
    Scenes/                  BoxingShowdown.unity (main scene)
    Scripts/Runtime/         C# scripts (namespace AnimalCutscene)
    Settings/PostProcessing/ Volume Profiles
    Textures/
    Timelines/               Timeline assets (TL_BoxingShowdown)
    VFX/                     Particle System prefabs, materials, textures
  ThirdParty/                Imported Asset Store packs (move them here inside Unity)
  Settings/                  URP assets created by the template (leave as is)
```
Always move or rename assets **inside the Unity Project window**, never in Finder/Explorer.

## Naming conventions
| Type | Prefix | Example |
|---|---|---|
| Scene | – | `BoxingShowdown` |
| Timeline | `TL_` | `TL_BoxingShowdown` |
| Cinemachine camera | `CM_` | `CM_Intro_Dolly`, `CM_FaceOff_Close` |
| Material | `M_` | `M_RingCanvas` |
| Texture | `T_` | `T_Rope_Albedo` |
| Animation clip | `A_` | `A_Pig_Punch` |
| Animator controller | `AC_` | `AC_Fighter` |
| Particle prefab | `VFX_` | `VFX_PunchImpact`, `VFX_DustCloud` |
| Volume profile | `VP_` | `VP_Arena` |
| Light | `L_` | `L_Spot_RingCenter` |

PascalCase, no spaces, English only.

## Scene hierarchy
```
--- SETUP ---        CinematicController, Director (PlayableDirector)
--- CAMERAS ---      Main Camera (CinemachineBrain), CM_* cameras
--- LIGHTING ---     Directional light, spotlights, Global Volume
--- ENVIRONMENT ---  Ring, Crowd, Props
--- CHARACTERS ---   Fighter_A, Fighter_B, Referee
--- VFX ---          VFX_* instances
```
Use empty GameObjects named `--- NAME ---` as separators.

## Start / Replay
`CinematicController` (Scripts/Runtime) shows a start screen, plays the Timeline and shows Replay / Quit at the end.
1. Create an empty GameObject `CinematicController` and add the component.
2. Assign the scene's **PlayableDirector** and untick **Play On Awake** on the director.

Keys: **Enter/Space** play · **R** replay · **Esc** skip to end / quit.

## Team
| Role | Owner | Area |
|---|---|---|
| A | Christian (Elli may take over) | Environment, lighting, post-processing |
| B | Christian (Elli may take over) | Characters, animation, Cinemachine, Timeline |
| C | Daria | Particle effects and their Timeline tracks |

## Git workflow
- Install Git LFS once (`brew install git-lfs && git lfs install`): models and textures go through LFS.
- Close Unity or save everything before `git pull`; commit small, push often.
- Only one person edits `BoxingShowdown.unity` at a time; build your part as a **prefab** and drop it into the scene.
- Never commit `Library/`, `Temp/`, `Logs/` (handled by `.gitignore`).
