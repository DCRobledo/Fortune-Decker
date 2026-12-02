# Fortune Decker

**A 2D top-down survivors-like shooter where your weapon is a deck of cards: survive enemy waves, level up, and draft new cards mid-run.**

![Unity](https://img.shields.io/badge/Unity-2021.3.10f1-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-.NET-512BD4?logo=csharp)
![Platforms](https://img.shields.io/badge/platforms-Windows%20%7C%20WebGL-blue)
![License](https://img.shields.io/badge/code-MIT-green)

## The idea

A survivors-like where you don't pick passive upgrades; you build a deck. Every attack, spell and dash is a card with limited charges, so the build-up of a run comes from deciding what goes into your deck and when to cycle your hand. Runs scale with your level: new enemies unlock, card offers get stronger, and the run ends when you die or when you find and play the final card, *Obliteration*.

Fortune Decker started at a game jam. The team then kept working on it as a small studio.

## Features

- **Your weapons are cards.** 35 cards in 5 types: *Shoot* (regular, burst, piercing, shotgun, multiple, surround), *AOE* spells (fire blast, mine, push, root), *Effect* (heal, speed boost, extra damage, slow, zero cooldowns), *Dash* (frost dash, killer dash) and the *Final* card that wins the run.
- **Hand and deck cycle.** Each card has charges and a cooldown. When a card runs out it's discarded, the next card comes in, and the deck reshuffles when it's empty.
- **Level-up draft.** Killing enemies gives XP. On level-up you pick a new card, and it becomes your next card in hand. Offers are filtered by player level (5 bands) and weighted by rarity.
- **Scaling enemies.** Enemy types are data-driven (ScriptableObjects), with spawn windows and spawn chances that ramp up with player level. Enemies use A* pathfinding.
- **Bullet time for gamepad aiming.** When you aim an AOE card with a gamepad, time slows to 25% for up to 3 seconds, so stick aiming feels as precise as mouse aiming.
- **Keyboard + mouse and gamepad**, both supported through Unity's Input System.

## My role

I'm a co-founder of the team. I ran team operations and was the main programmer on the gameplay code: 186 of the 199 commits in the repo are mine.

Systems I built:
- **Card system:** the `Card` class hierarchy, card data as ScriptableObjects, deck/hand/discard logic, and the level-up draft (`CardRepository`).
- **Core architecture:** a Service Locator for the cross-cutting services (audio, camera, particles, pause, bullet time, input, coroutines, instantiation). I also refactored singleton calls into an event-driven (Observer) design.
- **Input:** the Command pattern on top of Unity's Input System, with device detection for keyboard/mouse and gamepad.
- **Gameplay and game flow:** player movement and dash, enemy interactions (push, root, mine, fire blast, slow), damage, death and XP, object pooling for projectiles and AOEs, and the start, game-over and win sequences.
- **Presentation:** HUD, level-up and end menus, Cinemachine cameras, the audio service, and integrating the team's VFX into gameplay.

**The team**

| Who | Role |
|---|---|
| Daniel Cano Robledo ([@DCRobledo](https://github.com/DCRobledo)) | Co-founder, operations, gameplay programming |
| Javi | Design & art |
| Ignacio | Art |
| María | Production |
| Fer | Design |
| Kevin | VFX (shot, collision, level-up and heal FX, pixelate shader) |

The first version of enemy spawning and pathfinding was written by CodinaFJ. I later merged and refactored it into the spawn system.

**How we worked:** we used a feature-branch workflow (43 branches in the repo) with naming conventions (`feature/`, `polish/`, `hotfix/`, `release/`, `build/`), and nothing that didn't work got merged into `main`. The full convention is below.

## How it's built

- **Engine:** Unity 2021.3.10f1 (2D, Universal Render Pipeline), about 5.7k lines of C# of our own
- **Packages:** Input System, Cinemachine, TextMesh Pro, Timeline
- **Third-party:** A* Pathfinding Project (Free), LeanTween

```
Assets/Scripts/
├── Cards/            Card base class + Shoot/AOE/Effect/Dash/Final subclasses, CardSOs, deck controller, draft repository
├── Entities/         Player, enemies, projectiles and AOEs, built from shared Movement/Stats/Skills/Graphics/Collisions components
├── Commands/         Player and UI commands (Command pattern)
├── ServiceLocator/   Service registry + a single controller that registers every service at startup
├── Audio/ Cameras/ VFX/ BulletTime/ Coroutines/ Instantiation/   one service each
├── ObjectPooling/    Generic pools for projectiles and AOEs
├── Gameflow/         Game state, pause, start/win/game-over sequences
└── UI/               HUD, level-up draft, end menu
```

Key decisions:

1. **Cards are data, behaviour is code.** Each card is a ScriptableObject (damage, charges, cooldown, rarity, level, VFX, SFX), and its `CardType` maps to a C# subclass that implements `Execute()`. That way a card can be added or rebalanced in the editor without touching code.
2. **Service Locator + events instead of singletons.** Early on, systems called each other through static `instance` references, which tightly coupled every system to the others. We moved shared systems behind interfaces (`IAudioService`, `ICameraService`…) and replaced direct calls with C# events, so systems depend on contracts, not on each other.
3. **Input as commands.** Every action (move, dash, use card, change card, pause, draft) is a `Command` object, so the same gameplay code works with keyboard/mouse and gamepad, and the input can be disabled during cutscenes.
4. **Object pooling** for projectiles and AOEs, because a survivors-like spawns many short-lived objects every second.

## Play it / Build it

**Pre-built:** a Windows build is in `Builds/Windows/v0.1/` and a WebGL build is in `Builds/WebGL/v0.1/`.

**From source:**
1. Install **Unity 2021.3.10f1** (other 2021.3 LTS versions should also work).
2. Clone the repo and open the folder from Unity Hub.
3. Import the paid Asset Store packages the project uses but doesn't redistribute (see *Credits & license*): **All In 1 Sprite Shader** and **Amplify Shader Editor**. Put them in `Assets/Lib/`.
4. Open `Assets/Scenes/dani.unity` and press Play, or build it via *File → Build Settings*.

**Controls**

| Action | Keyboard + mouse | Gamepad |
|---|---|---|
| Move | WASD | Left stick |
| Aim | Mouse | Right stick |
| Use card | Left click | Right trigger |
| Dash | Right click | Left trigger |
| Next / previous card | Mouse wheel | RB / LB |
| Choose new card (level-up) | Tab | Select |
| Pause | Esc | Start |

## Credits & license

Made by Daniel Cano Robledo, Javi, Ignacio, María, Fer and Kevin.

- **Code:** [MIT](LICENSE).
- **Art, audio and game design:** © the Fortune Decker team, all rights reserved.
- **Third-party:**
  - [A* Pathfinding Project](https://arongranberg.com/astar/) (Free version) by Aron Granberg
  - [LeanTween](https://github.com/dentedpixel/LeanTween) (MIT)
  - TextMesh Pro (Unity Companion License), Liberation Sans (OFL)
  - *Alagard* font by Hewett Tsoi
  - *All In 1 Sprite Shader* and *Amplify Shader Editor*: paid Unity Asset Store packages, not included in this repo

<details>
<summary><b>Team branch naming convention</b> (from the original README)</summary>

- If two people are working on the same feature and you want to avoid code conflicts, you can add your name before the branch name (i.e. dani/feature/player_controller)
- Please use the snake_case convention (i.e. ~~feature/playerMovement~~ feature/player_movement)
- Avoid pushing code to the main branch; instead, create a release branch to work from
- Do not merge non-working code into the main branch :)

| Branch Purpose              | Name Structure         | Example                           |
|-----------------------------|------------------------|-----------------------------------|
| Most recent working version | main                   | main                              |
| Specific feature            | feature/<feature_name> | feature/player_movement           |
| Specific version            | release/<release_name> | release/mvp                       |
| Bug solving                 | hotfix/<bug_name>      | hotfix/double_jump_when_spamming  |
| Specific build              | build/v<build_number>  | build/v0.8                        |
| Polish task                 | polish/<task>          | polish/refactor_player_controller |
| Test task                   | test/<task>            | test/player_jump                  |

</details>
