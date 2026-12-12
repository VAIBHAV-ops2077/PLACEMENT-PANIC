# Placement Panic – Viva & Technical Interview Preparation

## 1. Project Overview
- **Title**: PLACEMENT PANIC – From Backlogs to Boardrooms
- **Genre**: 2D Top-Down Roguelike / Arena Survival Shooter
- **Engine**: Unity `6000.7.0f1` (Unity 6.7 LTS) with Universal Render Pipeline (URP 2D)
- **Core Loop**: Move with `WASD` -> Auto-aim & shoot pencils at nearest Exam Paper -> Survive and reach `30` kills -> Defeat the Corporate Offer Boss -> Win ("CONGRATULATIONS! YOU ARE HIRED!").

---

## 2. Key Technical Questions & Answers

### Q1: How does player movement work in Unity 6?
`SurvivalPlayer` uses the **Unity Input System** (`com.unity.inputsystem@6.7.0`) by creating a `2DVector` composite `InputAction` bound to `W`/`S`/`A`/`D`. In `FixedUpdate()`, it clamps the input vector to magnitude `1` and sets `Rigidbody2D.linearVelocity` (the Unity 6 replacement for `velocity`) to keep diagonal movement at the same speed as cardinal movement.

### Q2: How does automatic targeting find the nearest enemy efficiently?
`SurvivalHealth` maintains a static `List<SurvivalHealth> Enemies` updated in `OnEnable()`, `OnDisable()`, and `TakeDamage()` when health reaches `0`. On each shot cooldown (`0.24s`), `SurvivalPlayer.Update()` scans `SurvivalHealth.Enemies` using `.sqrMagnitude` (avoiding expensive square-root calls) to pick the closest living enemy and launches a `SurvivalBullet`.

### Q3: How is the boss encounter triggered and isolated from normal waves?
In `SurvivalGame.OnEnemyDied()`, each non-boss kill increments `KillScore`. Once `KillScore >= _bossKillThreshold` (`30`) and `!_bossStarted`, `_bossStarted` is set to `true` (halting normal spawns in `Update()`), `ClearEnemies()` and `ClearBullets()` clean the arena, and `SpawnEnemy(true)` instantiates `_bossPrefab` and activates `_bossPanel`.

### Q4: How are hit feedback and animations handled without external Animator controllers?
`PlacementCharacterVisual` applies procedural animations in `LateUpdate()` using `Mathf.Sin(Time.time * ...)` for idle/walk bobbing, squash-and-stretch scaling, rotation sway, a `0.16s` red tint flash on damage, velocity-aligned rotation for pencils (`_pencil == true`), and burst particle instantiation (`PlacementBurst`) on damage/death.

### Q5: How does `SurvivalHealth` avoid tight coupling between gameplay and UI/VFX?
`SurvivalHealth` exposes C# events (`event Action<SurvivalHealth> Changed` and `event Action<SurvivalHealth> Died`). `SurvivalGame`, `PlacementPresentation`, and `PlacementCharacterVisual` subscribe to those events independently to update HUD bars, status text, particle bursts, and end-game state.

### Q6: Why disable compression and threads for GitHub Pages WebGL hosting?
GitHub Pages is a static file host that does not send custom `Content-Encoding: br` / `gzip` headers for Unity `.br`/`.gz` assets or `Cross-Origin-Opener-Policy` / `Cross-Origin-Embedder-Policy` headers required for `SharedArrayBuffer` (WASM threads). Disabling compression (`WebGLCompressionFormat.Disabled`) and keeping `threadsSupport = false` ensures clean browser loading without server header configuration.
