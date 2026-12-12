# Placement Panic – Gameplay Guide

**PLACEMENT PANIC – From Backlogs to Boardrooms** is a 2D top-down roguelike arena survival game set in a college classroom during placement season.

---

## Objective
Survive waves of incoming **Exam Papers** (`NormalEnemy`), defeat **30 Exam Papers** to trigger the final boss (**Corporate Offer**), and defeat the boss without letting your **Student Energy** reach `0`.

---

## Controls
- **Move**: `W`, `A`, `S`, `D` (bound via Unity Input System `2DVector` composite in `SurvivalPlayer.cs`)
- **Attack**: **Automatic** – the student automatically aims and launches pencils toward the nearest active enemy every `0.24s`.
- **Restart**: Click the **Restart** button (`_restartButton`) on the end screen after winning or losing.

---

## Core Mechanics & Progression
1. **Classroom Arena (`SampleScene.unity`)**:
   - Playable arena half-size: `12 x 7` units (`_arenaHalfSize`).
   - Enemies spawn at intervals of `0.85s` (`_spawnInterval`) at random positions at least `5` units (`_spawnRadius`) away from the player.
2. **Student (Player)**:
   - Maximum Energy (HP): `100`
   - Move Speed: `5` units/sec
   - Contact Damage Cooldown: `0.8s` (`_damageCooldown`)
   - Auto-fires `Bullet` (Pencil) projectiles at speed `14`, dealing `10` damage per hit with a `3s` lifetime.
3. **Exam Papers (Normal Enemies)**:
   - Health: `20` HP (defeated in 2 pencil hits)
   - Move Speed: `2` units/sec
   - Contact Damage: `10` HP
4. **Boss Encounter (`Corporate Offer`)**:
   - Triggered automatically once `KillScore` reaches `30` (`_bossKillThreshold = 30`).
   - Remaining normal enemies and active bullets are cleared, the boss HUD panel (`_bossPanel`) activates, and the **Corporate Offer** boss spawns.
   - Boss Health: `300` HP, Move Speed: `2.3` units/sec, Contact Damage: `20` HP.
5. **Win & Loss Conditions**:
   - **Victory**: Defeating the boss displays *"CONGRATULATIONS! YOU ARE HIRED!"* along with animated UI confetti (`PlacementPresentation`).
   - **Game Over**: Losing all Student Energy displays *"GAME OVER – Backlogs won this round."*
   - Both end screens display the final `Exam Papers Destroyed` count and offer a **Restart** button.

---

## Dynamic Classroom HUD Messages
`PlacementPresentation` updates the status banner dynamically during gameplay:
- Rotating campus/placement quips (`"Another assignment? Seriously?"`, `"Internal marks deducted!"`, `"Attendance below 75%!"`, `"Placement season has begun!"`)
- Damage alert when Student Energy drops (`"Internal marks deducted!"`, switching to `"Attendance below 75%!"` at `<= 25` HP)
- Boss arrival announcement (`"Placement season has begun!"`) when `_bossPanel` activates.
