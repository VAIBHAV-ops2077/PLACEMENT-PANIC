# PLACEMENT PANIC – From Backlogs to Boardrooms

A 2D top-down roguelike arena survival game built in **Unity 6.7 LTS (`6000.7.0f1`)**, where a student fights through relentless waves of **Exam Papers** using auto-targeting pencils before facing the ultimate **Corporate Offer** boss.

Live Link - https://vaibhav-ops2077.github.io/PLACEMENT-PANIC/
---

## Game Objective
Survive the classroom onslaught, destroy **30 Exam Papers** to trigger the final **Corporate Offer** boss encounter, and defeat the boss before your **Student Energy** drops to `0`.

---

## Gameplay Features
- **Top-Down Arena Survival**: Smooth 2D movement inside a classroom arena (`12 x 7` half-size) with dynamic wave spawning.
- **Automatic Pencil Combat**: Automatically locates the nearest active enemy and fires homing-aimed pencil projectiles every `0.24s`.
- **30-Kill Boss Encounter**: Reaching `30` Exam Paper kills clears remaining waves, reveals the **Corporate Pressure** boss health bar, and spawns the **Corporate Offer** boss (`300` HP).
- **Reactive Campus Presentation**: Live HUD energy/score tracking, humorous placement-season status banners (`PlacementPresentation`), hit flashes, particle bursts, and animated victory confetti.
- **Win, Game Over & Instant Restart**: Full end-screen flow with final kill count and one-click restart.

---

## Controls
| Action | Input |
| :--- | :--- |
| **Move** | `W`, `A`, `S`, `D` |
| **Shoot Pencils** | Automatic (targets nearest enemy) |
| **Restart Match** | Click **Restart** button on end screen |

---

## Unity Version & Tech Stack
- **Unity Version**: `6000.7.0f1` (`Unity 6.7 LTS`)
- **Render Pipeline**: Universal Render Pipeline (URP 2D, `17.7.0`)
- **Input System**: Unity Input System (`6.7.0`)
- **UI**: Unity UI (`2.7.0`) & TextMeshPro

---

## Repository Structure

```text
Placement-Panic/
├── UnityProject/
│   ├── Assets/
│   ├── Packages/
│   ├── ProjectSettings/
│   └── README.md
├── Documentation/
│   ├── ARCHITECTURE.md
│   ├── GAMEPLAY.md
│   ├── CODE_EXPLANATION.md
│   ├── TESTING_REPORT.md
│   ├── BUG_FIXES_AND_IMPROVEMENTS.md
│   └── VIVA_PREPARATION.md
├── README.md
└── .gitignore
```

---

## Main C# Scripts (`UnityProject/Assets/Survival/Scripts/`)
| Script | Responsibility |
| :--- | :--- |
| `SurvivalGame.cs` | Wave spawning, kill tracking, 30-kill boss trigger, HUD updates, win/loss flow, and match restart. |
| `SurvivalPlayer.cs` | WASD Input System movement, nearest-enemy targeting, auto-shooting, and contact damage cooldowns. |
| `SurvivalEnemy.cs` | Enemy and boss chase movement and 2D collision contact damage. |
| `SurvivalBullet.cs` | Active bullet tracking, velocity launch, trigger hit detection, and lifetime cleanup. |
| `SurvivalHealth.cs` | Shared health state, static `Enemies` registry, world-space health bars, and `Changed`/`Died` events. |
| `PlacementPresentation.cs` | Dynamic placement-season status messages and victory confetti animation. |
| `PlacementCharacterVisual.cs` | Procedural bobbing/squash-stretch, red damage flash, pencil rotation, and burst spawning. |
| `PlacementBurst.cs` | Timed auto-destruction of spawned hit/death burst prefabs. |

---

## How to Run the Unity Project
1. Clone this repository:
   ```bash
   git clone https://github.com/VAIBHAV-ops2077/PLACEMENT-PANIC.git
   ```
2. Open **Unity Hub** -> **Add** -> **Add project from disk** and select `PLACEMENT-PANIC/UnityProject`.
3. Open with Unity **`6000.7.0f1`**.
4. Open `Assets/Scenes/SampleScene.unity` and press **Play**.

---

## Play & Downloads
- **Source Repository**: https://github.com/VAIBHAV-ops2077/PLACEMENT-PANIC
- **Browser Playable (WebGL)**: *Pending WebGL build completion and GitHub Pages deployment.*
- **Windows Standalone Build**: *Packaged separately outside the source repository (`Placement-Panic-Windows.zip`); pending GitHub Release upload.*

---

## AI Tools & External Resources Disclosure
- The Unity project includes Unity's official AI packages (`com.unity.ai.assistant` and `com.unity.ai.inference`) in `Packages/manifest.json`, and 2D classroom/character artwork assets (`Assets/Survival/PlacementArt/`) originated with Unity's asset generation workflow.
- Standard Unity packages used: URP 2D, Input System, UGUI/TextMeshPro (with included LiberationSans font), and 2D Animation/Sprite/Tilemap/Physics tooling.
