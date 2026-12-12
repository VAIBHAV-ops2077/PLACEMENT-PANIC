# Placement Panic – Architecture & Technical Documentation

## Overview
**PLACEMENT PANIC – From Backlogs to Boardrooms** is a 2D top-down roguelike arena survival game built with **Unity 6.7 LTS (`6000.7.0f1`)**, Universal Render Pipeline (URP 2D), TextMeshPro, and the Unity Input System.

The player controls a student armed with auto-targeting pencils inside a classroom arena, surviving waves of incoming **Exam Papers** until defeating **30 Exam Papers** triggers the final **Corporate Offer** boss encounter.

---

## Repository Structure

```text
Placement-Panic/
├── UnityProject/
│   ├── Assets/
│   │   ├── Scenes/SampleScene.unity
│   │   ├── Settings/                  # URP 2D, InputSystem_Actions, PhysicsCoreSettings2D, Build Profiles
│   │   ├── Survival/
│   │   │   ├── Materials/Shapes.mat
│   │   │   ├── PlacementArt/          # Classroom, Student, ExamPaper, CorporateOffer, Pencil artwork + Sprite assets
│   │   │   ├── Prefabs/               # Player, NormalEnemy, Boss, Bullet, PaperDeathBurst, StudentDamageBurst
│   │   │   ├── Scripts/               # Core gameplay & presentation C# scripts
│   │   │   └── Sprites/               # Base fallback/health-bar sprites
│   │   └── TextMesh Pro/              # Fonts, materials, shaders, TMP settings
│   ├── Packages/
│   │   ├── manifest.json
│   │   └── packages-lock.json
│   └── ProjectSettings/
├── Documentation/
│   └── ARCHITECTURE.md
├── README.md
└── .gitignore
```

---

## Core C# Scripts (`Assets/Survival/Scripts/`)

| Script | Responsibility |
| :--- | :--- |
| `SurvivalGame.cs` | Orchestrates the game loop: enemy wave spawning around the arena outside `_spawnRadius`, kill counter (`KillScore`), boss spawn at `_bossKillThreshold` (30 kills), HUD updates (`_healthText`, `_scoreText`, `_bossPanel`), win/loss end screen (`Finish`), and full state reset (`Restart`). |
| `SurvivalPlayer.cs` | Handles player WASD movement via Unity Input System `InputAction` (`2DVector` composite), automatic targeting of the nearest active enemy in `SurvivalHealth.Enemies`, firing `SurvivalBullet` projectiles on `_shotInterval`, contact damage cooldown (`_damageCooldown`), and `ResetPlayer()`. |
| `SurvivalEnemy.cs` | Drives enemy and boss movement toward the player in `FixedUpdate` and applies `_contactDamage` on `OnCollisionEnter2D` / `OnCollisionStay2D`. |
| `SurvivalBullet.cs` | Tracks active projectiles (`Active` list), launches along normalized direction at `_speed`, applies `_damage` to enemies on `OnTriggerEnter2D`, and destroys itself on hit or after `_lifetime`. |
| `SurvivalHealth.cs` | Shared health component for player, enemies, and boss. Maintains the static `Enemies` registry, updates world-space health bar scale (`_barFill`), raises `Changed` and `Died` events, and destroys enemy GameObjects when health reaches 0. |
| `PlacementPresentation.cs` | Drives contextual classroom/placement-themed HUD messages (rotating quips, low-energy warning at `<= 25` HP, boss arrival banner) and animates victory confetti `RectTransform`s when the player wins. |
| `PlacementCharacterVisual.cs` | Adds procedural squash-and-stretch/bobbing animations, red damage flash, particle burst spawning (`_damageBurst`, `_deathBurst`), and velocity-aligned rotation for pencil projectiles (`_pencil`). |
| `PlacementBurst.cs` | Automatically destroys spawned visual burst particle prefabs after `_lifetime` seconds. |

---

## Key Gameplay & Prefab Parameters

- **Player (`Player.prefab`)**: `100` Max HP, move speed `5`, shot interval `0.24s`, damage cooldown `0.8s`.
- **Normal Enemy (`NormalEnemy.prefab`)**: `20` Max HP, move speed `2`, contact damage `10`.
- **Boss (`Boss.prefab`)**: `300` Max HP, move speed `2.3`, contact damage `20`, spawned after `30` normal enemy kills (`_bossKillThreshold = 30`).
- **Bullet (`Bullet.prefab`)**: `10` damage, speed `14`, lifetime `3s`.
- **Arena (`SampleScene.unity`)**: Half-size `(12, 7)`, minimum enemy spawn radius `5`, spawn interval `0.85s`.
