# ORBIT BLAZE (Space Shooter)

A 2D top-down arcade space shooter built with **Unity 6000.5.8f1**. Pilot your starfighter with the mouse, dodge incoming alien waves, collect power-ups, and defeat the final boss.

## Gameplay & Mechanics
- **Wave Combat:** Red and purple enemy ships (`EnemySpawner`, `Enemy`) descend from the top of the screen (with sinusoidal side-to-side movement supported on enemies) and deal `20` damage on collision.
- **Boss Fight:** Reaching `500` points triggers a blinking boss warning, halts regular enemy spawns, and deploys the Boss (`BossController`), which patrols horizontally and fires `BossBullet` projectiles. Defeating the boss wins the game.
- **Power-Ups:** Randomly dropped every `8–15` seconds (`PowerUpSpawner`, `PowerUp`):
  - **Health:** Restores `30` HP (up to `100` max health).
  - **Shield:** Grants `5` seconds of invulnerability.
  - **Multi-Shot:** Fires a 3-way laser spread (`0°`, `+20°`, `-20°`) for `8` seconds.
  - **Damage Boost:** Upgrades laser projectiles for `10` seconds.

## Controls
- **Move Ship:** Mouse cursor (`PlayerController`, clamped to play bounds)
- **Fire Lasers:** Automatic fire (`PlayerShooting`)
- **Pause / Resume:** `Esc` (`PauseMenu`)

## Project Structure
- `Assets/Scenes/` — `MainMenu.unity`, `Game.unity`
- `Assets/Scripts/` — `PlayerController.cs`, `PlayerHealth.cs`, `PlayerShooting.cs`, `Laser.cs`, `Enemy.cs`, `EnemySpawner.cs`, `BossController.cs`, `BossBullet.cs`, `PowerUp.cs`, `PowerUpSpawner.cs`, `GameManager.cs`, `MainMenu.cs`, `PauseMenu.cs`
- `VIVA_GUIDE.md` — Detailed architecture and scene reference guide

## Running in Unity
1. Clone this repository and open the folder in **Unity Hub** using **Unity 6000.5.8f1** (or compatible Unity 6 editor).
2. Open `Assets/Scenes/MainMenu.unity` and press **Play**.
