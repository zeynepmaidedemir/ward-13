# Ward 13

A first-person survival-horror game built in **Unity (2019.4 LTS)** with C#.
The player explores an abandoned hospital/village environment, fights off
zombies and enemies, solves keypad and item-based puzzles, and progresses
through multiple levels to escape.

> **Note:** Heavy third-party binary assets (3D models, textures, large images)
> are **not included** in this repository to keep it within GitHub's size limits.
> All of my own C# source code, scenes, prefabs and project settings are present.
> To run the game with full visuals, the original Unity Asset Store packs listed
> below need to be re-imported.

## Gameplay

- First-person movement and interaction (`PlayerRay` raycast-based inspect/pickup)
- Combat with a pistol, ammo management and headshot detection
- Enemy AI (zombies, a doctor and "Jill") with chase/attack behaviour and jump-scares
- Survival mechanics: player health, damage screen, med-kits, collectible flashlight
- Puzzles: keypad codes, keys, locked doors, security gates and inspectable notes/papers
- Full game flow: main menu → intro/opening cutscene → levels → game-over / dead scene
- Multiple scenes with portal-based level transitions

## My code

All gameplay logic I wrote lives in [`Assets/Scripts`](Assets/Scripts):

| Folder | Scripts |
|---|---|
| `Player` | `PlayerHealth`, `PlayerRay` |
| `Weapon` | `Pistol` |
| `Enemy` | `EnemyAI`, `EnemyHealth`, `Jill`, `JumpScare` |
| `Gate` | `Keypad`, `SecurityGate`, `GateSystem`, `ClosedDoor`, `DoorOpen`, `ExitLevel` |
| `Object` | `GetAmmo`, `GetKey`, `GetPistol`, `InspectManager` |
| `Manager` | `KeyManager` |
| `Menu` | `MainMenu`, `IntroScene`, `DeadManager`, `ButtonSounds`, `Auto01`, `Auto02` |
| `Sequence` | `Opening` |
| root | `FlashLight`, `GetFlashLight`, `HeadShoot`, `MedKit`, `Paper`, `DoorController`, `ScenePortal`, `Destroyer` |

## Third-party assets

This repository includes free/sample asset packs and models (character models,
environment kits, props, particles and audio) used to build the playable levels.
All rights belong to their respective authors; they are included here solely to
keep the prototype runnable.

## Running the project

1. Install **Unity 2019.4.1f1** (via Unity Hub).
2. Clone this repository and open the folder as a Unity project.
3. Re-import the third-party asset packs (models/textures were excluded for size),
   then open a scene from `Assets/Scenes` and press Play.

> Unity regenerates the `Library/` folder automatically on first open, so it is
> intentionally not committed.

## Tech

- Unity 2019.4 LTS · C# · first-person controller · NavMesh enemy AI
