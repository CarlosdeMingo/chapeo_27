# CHAPEO 27 · Bottle Cap Football

Turn-based bottle cap football game for PC and Mac, made in **Unity 6** as the final project for a university Programming course.

Each team takes turns flicking one of its caps: drag back to aim (like a slingshot) and release to shoot, and everything bounces with real physics. The team with the most goals when the turns run out wins; a draw goes to golden goal.

**▶ Play it on itch.io:** [carlosdemingo.itch.io/chapeo-27](https://carlosdemingo.itch.io/chapeo-27) (Windows and macOS)
## Features

- **Two modes:** 1 player vs the AI (easy, medium or hard) or 2 players on the same computer.
- **Six teams** with their own stats (weight and power): light teams are faster, heavy teams hold their ground in collisions.
- **Fast turns:** the next team can play while caps and ball are still moving, and goals count at any moment.
- **Boosters:** special ice and earthquake rounds, plus turbo and giant caps that can be picked up on the pitch.
- **3D stadium at dusk** with floodlights, post-processing, a camera that follows the ball and shakes on goals, and character celebrations.
- **Sound:** whistles, hits that depend on impact strength, crowd, turn countdown and end-of-match jingles.
- **Languages:** Spanish and English, selectable from the main menu.

## Controls

| Action | Control |
|---|---|
| Aim and shoot | Click one of your caps, drag back and release |
| Pause | Esc |

Each team has 18 turns of 15 seconds. If time runs out, the turn is lost.

## Opening the project

1. Install **Unity 6000.6.8f1** from Unity Hub (with *Windows Build Support* and *Mac Build Support (Mono)* if you want to make builds).
2. Clone the repository and open it from Unity Hub (*Add project from disk*).
3. Open `Assets/Scenes/MainMenu.unity` and press Play.

> Play starts the scene that is currently open. With `Game.unity` open, a match starts straight away with the default teams.

## Architecture

Logic and physics are 2D (top-down, XY plane); the 3D models are decoration only. The code is organised by responsibility and uses these patterns:

| Pattern | Where | Why |
|---|---|---|
| **State** | `StateMachine` + match states (`Kickoff`, `AwaitingShot`, `Simulating`, `ResolveTurn`, `Goal`, `MatchEnd`) | Avoids an `Update()` full of `if`s |
| **Observer** | Events on `GameManager`, `Ball`, `Chapa` and `BoosterManager` | UI, camera, effects and sound react without the game logic knowing about them |
| **Strategy** | `IShotProvider`: `HumanShotProvider` (mouse) and `AIShotProvider` (AI) | The turn doesn't know who is shooting |
| **Command** | `ShotCommand` | Human and AI produce the same shot object |
| **Data-driven Strategy** | `BoosterEffect` (ScriptableObject) and its subclasses | Adding a booster doesn't change existing code |
| **Factory** | `TeamSpawner`, `PickupSpawner` | Centralised creation of caps and boosters |
| **Scene Singleton** | `GameManager` | Single access point to the match |

The design is data-driven: teams, match settings, AI levels, boosters, sounds and translations are **ScriptableObjects**, so they can be tweaked in the Inspector without touching code.

```
Assets/
  Scripts/
    Core/       GameManager, MatchData, StateMachine and states, SceneLoader, MatchConfig, Localization
    Gameplay/   Chapa, Ball, Goal, TeamSpawner, RestDetector, WallBumper
    Shots/      IShotProvider, HumanShotProvider, AIShotProvider, AIShotPlanner, ShotCommand
    Boosters/   BoosterEffect and effects, BoosterManager, PickupSpawner, BoosterPickup
    Effects/    MatchCamera, GoalCelebration, IceView, EarthquakeView, AudioManager
    UI/         HUD, EndPanel, PauseMenu, menus, team selection, credits, languages
    Data/       TeamData, MatchSettings, FormationData, AIDifficulty, SoundLibrary, LocalizationTable
    Editor/     tools that build the scenes (Chapas menu)
  ScriptableObjects/   teams, boosters, AI levels and settings
  Scenes/              MainMenu and Game
```

### Editor tools

The scenes are built with the tools in Unity's **Chapas** menu, which can be run again at any time. To rebuild everything, run them in this order:

*Aplicar arte 3D* → *Montar escena F3* → *Montar UI de partida (F4)* → *Montar efectos de partida (F8)* → *Montar boosters (F6)* → *Montar menú principal (F4)* → *Montar IA y modos (F7)* → *Aplicar posprocesado (F8)* → *Encender focos (F8)* → *Montar idiomas (F8)* → *Montar sonido (F8)*

*Montar sonido (F8)* always goes last, because it is the one that gives every button its sounds.

## Authors

- **Jorge Beltrán Zamora**
- **Carlos de Mingo Domínguez**

Teacher: Arturo Serrano Martínez.

Developed with the help of **Claude** (Anthropic) as a programming assistant.

## Asset credits

| Asset | Author |
|---|---|
| [Football Essentials 3D](https://lightning-poly.itch.io/football-essentials-3d) (stadium, goals, ball and characters) | Lightning Poly |
| [18 Team Badges (Original 32x32)](https://mikobrzu.itch.io/team-badges-original-pixel-art) (team badges) | mikobrzu |
| Impact Sounds, Interface Sounds, Digital Audio and Music Jingles | [Kenney](https://kenney.nl) |
| [metal whistle](https://freesound.org/people/strongbot/sounds/568995/) (whistle) | strongbot (Freesound) |
| [Crowd Cheer](https://freesound.org/s/397434) (goal) | FoolBoyMedia (Freesound) |
| [Sports Crowd Various Sounds](https://freesound.org/people/FlatHill/sounds/324756/) (crowd ambience) | FlatHill (Freesound) |
| [G43-11 Earth Quake](https://freesound.org/people/craigsmith/sounds/438690) (earthquake) | craigsmith (Freesound) |
| LiberationSans SDF (font) | TextMesh Pro (Unity) |
