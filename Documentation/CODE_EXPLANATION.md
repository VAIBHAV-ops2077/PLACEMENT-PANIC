# Placement Panic – C# Code Explanation

All gameplay and presentation scripts live under `UnityProject/Assets/Survival/Scripts/`. An Editor build helper lives at `UnityProject/Assets/Editor/WebGLBuilder.cs`.

---

## 1. `SurvivalGame.cs`
Central game state controller (`MonoBehaviour`):
- **Fields**: Holds serialized scene references (`_player`, `_enemyPrefab`, `_bossPrefab`, HUD `TMP_Text` / `Image` bars, `_bossPanel`, `_endPanel`, `_restartButton`) and arena parameters (`_arenaHalfSize = (12, 7)`, `_spawnRadius = 5`, `_spawnInterval = 0.85f`, `_bossKillThreshold = 30`).
- **`Start()`**: Subscribes to `_player.Health.Died`, `_player.Health.Changed`, and `_restartButton.onClick`, then calls `Restart()`.
- **`Update()`**: Spawns normal enemies on `_spawnInterval` while `!Ended && !_bossStarted`.
- **`SpawnPosition()`**: Samples up to 80 random points inside `_arenaHalfSize - Vector2.one` that are at least `_spawnRadius` away from `_player.transform.position`, falling back to the opposite arena corner if none qualify.
- **`OnEnemyDied(SurvivalHealth health)`**: If `health.IsBoss`, calls `Finish(true)`. Otherwise increments `KillScore`, updates HUD, and upon reaching `_bossKillThreshold` clears enemies/bullets and spawns the boss.
- **`Finish(bool win)`**: Marks `Ended = true`, disables `_player.Playing`, zeroes player velocity, clears active enemies/bullets, populates `_endText`, and shows `_endPanel`.
- **`Restart()`**: Clears enemies/bullets, resets `KillScore`, `Ended`, `_bossStarted`, hides `_endPanel` and `_bossPanel`, calls `_player.ResetPlayer()`, and refreshes HUD.

---

## 2. `SurvivalPlayer.cs`
Requires `Rigidbody2D` and `SurvivalHealth`:
- **`Awake()` / `OnEnable()` / `OnDisable()` / `OnDestroy()`**: Creates and manages a Unity Input System `InputAction` (`"Move"`) with a `2DVector` composite bound to `W`/`S`/`A`/`D`.
- **`FixedUpdate()`**: Moves `_body.linearVelocity` clamped to unit magnitude multiplied by `_moveSpeed` (`5f`) while `Playing && !_health.IsDead`.
- **`Update()`**: Every `_shotInterval` (`0.24f`), iterates over `SurvivalHealth.Enemies` to find the nearest living enemy by squared distance, instantiates `_bulletPrefab`, and calls `bullet.Launch(direction)`.
- **`ReceiveContactDamage(int damage)`**: Enforces `_damageCooldown` (`0.8f`) invulnerability frames before forwarding damage to `_health.TakeDamage(damage)`.
- **`ResetPlayer()`**: Resets position and velocity to `Vector2.zero`, resets cooldown timers, sets `Playing = true`, and resets health.

---

## 3. `SurvivalEnemy.cs`
Requires `Rigidbody2D` and `SurvivalHealth` (used on both `NormalEnemy.prefab` and `Boss.prefab`):
- **`Initialize(SurvivalPlayer player)`**: Stores target player reference at spawn time.
- **`FixedUpdate()`**: Sets `_body.linearVelocity` toward `_player.transform.position` at `_moveSpeed` while the player is playing and the enemy is alive.
- **`OnCollisionEnter2D` / `OnCollisionStay2D`**: Calls `Attack(collision)`, applying `_contactDamage` to `_player` via `ReceiveContactDamage`.

---

## 4. `SurvivalBullet.cs`
Requires `Rigidbody2D` and `CircleCollider2D` (trigger):
- Maintains `public static readonly List<SurvivalBullet> Active` in `OnEnable()` / `OnDisable()` so `SurvivalGame.ClearBullets()` can clean up all projectiles between phases/restarts.
- **`OnEnable()`**: Schedules fallback self-destruction after `_lifetime` (`3f`).
- **`Launch(Vector2 direction)`**: Sets `_body.linearVelocity = direction.normalized * _speed` (`14f`).
- **`OnTriggerEnter2D(Collider2D other)`**: Ignores player/non-enemy `SurvivalHealth` and dead enemies, applies `_damage` (`10`) once (`_hit` guard), deactivates, and destroys the projectile.

---

## 5. `SurvivalHealth.cs`
Shared health component for Player, NormalEnemy, and Boss:
- Maintains `public static readonly List<SurvivalHealth> Enemies` for active enemies (`_isEnemy == true`).
- Raises `event Action<SurvivalHealth> Changed` and `event Action<SurvivalHealth> Died`.
- **`TakeDamage(int damage)`**: Clamps `Current` down to `0`, updates the world-space health bar (`_barFill.localScale`), fires `Changed`, and if `IsDead`, removes itself from `Enemies`, fires `Died`, and destroys enemy GameObjects.

---

## 6. `PlacementPresentation.cs`
Handles narrative HUD banners and win confetti:
- Subscribes to `_studentHealth.Changed` to display reactive feedback (`"Internal marks deducted!"` or `"Attendance below 75%!"` when `<= 25` HP).
- Detects `_bossPanel.activeSelf` to announce `"Placement season has begun!"`.
- While `_game.Ended && !_studentHealth.IsDead`, activates `_victoryDecoration` and animates each `RectTransform` in `_confetti` with sinusoidal horizontal drift, vertical wrapping, and continuous rotation.

---

## 7. `PlacementCharacterVisual.cs`
Procedural 2D animation and hit feedback:
- For projectiles (`_pencil == true`), rotates `_visual.transform.localRotation` to match `_body.linearVelocity` angle.
- For characters (`_pencil == false`), applies sinusoidal bobbing, subtle squash-and-stretch, tilt oscillation, and a `0.16s` red damage tint (`_flashUntil`), plus spawning `_damageBurst` (for player damage) and `_deathBurst` (for enemy deaths).

---

## 8. `PlacementBurst.cs`
Lightweight helper attached to particle burst prefabs (`PaperDeathBurst.prefab`, `StudentDamageBurst.prefab`) that calls `Destroy(gameObject, _lifetime)` (`0.75f`) in `OnEnable()`.

---

## 9. `Assets/Editor/WebGLBuilder.cs`
Headless Editor build script (`WebGLBuilder.BuildWebGL`) used to produce reproducible non-development WebGL 2.0 builds from the CLI with `CompressionFormat.Disabled`, `ManagedStrippingLevel.Low`, `Il2CppCodeGeneration.OptimizeSize`, and `WasmCodeOptimization.DiskSize`.
