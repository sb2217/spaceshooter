# VIVA SURVIVAL GUIDE

## Space Shooter ("ORBIT BLAZE") + Snake and Ladder

This guide is written from the **actual current files** in:

- `S:\unity\SpaceShoot`
- `S:\unity\Snake and Ladder`

Every number below was checked on **5 November 2026**. If you change an Inspector value, a prefab, or a scene, the number can change. When that happens, trust the Inspector, not this guide.

**How to use this file**

1. Read "The 8 answers you must never get wrong" first.
2. Read the section for the game you are presenting.
3. Practise the "Psycho examiner" questions out loud.
4. Before the viva, open both scenes and count the objects yourself once. Your hand should know where everything is.

---

# THE 8 ANSWERS YOU MUST NEVER GET WRONG

| Question | Space Shooter | Snake and Ladder |
|---|---|---|
| How many objects are in the Game scene? | **47** GameObjects | **18** GameObjects |
| How many objects are in the Main Menu scene? | **11** GameObjects | **15** GameObjects |
| How many of your scripts are there? | **13** gameplay scripts, **773** lines | **4** gameplay scripts, **413** lines |
| How many prefabs? | **11** prefab assets containing **12** GameObjects | **0** prefabs |
| How many objects does your code create at runtime? | Enemies, lasers, power-ups, boss, boss bullets — no fixed total | **0** — every object is already in the scene |
| Where is the GameManager? | Root object at **(1.064, -1.752, 0)**, invisible | Root object at board centre **(2287.923, 0, -2.719)**, invisible |
| Why X and Y, no Z? | It is a **2D** game on the XY plane; Z is depth | The board is **3D** and flat on the XZ plane; Y is height |
| What is the win condition? | Kill the boss | Land exactly on square **100** |

**Two sentences that save you in almost every viva:**

> "The scene has a fixed number of authored objects. During play, the count changes because prefabs are instantiated and destroyed. I can give you both the authored count and the live count."

Never say "many objects", "some objects", or "a lot of scripts". Give the number or open the Hierarchy and count.

---

# PART A — SPACE SHOOTER

## A0. The game in one minute

You are a spaceship at the bottom of a 2D screen. The mouse moves the ship. The ship fires automatically. Red and purple enemies fly down; shooting them gives score. At **200 score** the enemy spawner stops, a warning blinks **5 times**, and the boss arrives. The boss moves left and right, fires bullets, and has **100 health**. Kill the boss to win. If the player's **100 health** reaches zero, the game is over. Power-ups can heal, shield, give a three-laser spread, or increase laser damage.

- Unity version: **6000.5.8f1**
- Render pipeline: **URP 2D**
- Product name: **ORBIT BLAZE**
- Default resolution in Project Settings: **1920 × 1080**, fullscreen
- Build scenes: **MainMenu (index 0)**, **Game (index 1)**
- Camera: **orthographic**, size **5**
- Controls: mouse to move, automatic shooting, **Escape** to pause, on-screen buttons for resume/restart/menu

### What changed in the theme, and what did not

The artwork and UI colours were redesigned in the previous batch:

- New player ship, red enemy, purple enemy, boss, lasers, shield, power-ups and logo.
- The old background was replaced in the same file slot (`Assets/Sprites/BackGround/SpaceBackground.png`). It is still a dark space scene, but it is now a **dark green nebula that fades into warm orange/brown at the bottom**, with a starfield. It is not the original plain dark background.
- UI was retinted: orange menu buttons, green action buttons, mint score/win text, orange boss warning, warm-orange game-over text, green health bars.
- The old artwork sources and the template leftovers were moved out of the project to `S:\unity\delete\SpaceShoot`. Nothing was deleted; the project folder now holds only the files the game uses.

**Gameplay was not changed.** Same movement, shooting, enemies, score trigger, boss behaviour, power-ups, pause, win and lose rules. The scripts were shortened and comments were removed, but the behaviour is the same.

If the examiner asks "what did you change?", the safe answer is:

> "I changed the visual theme and simplified the code. The gameplay logic is unchanged. The background is a new green/orange nebula, not the old dark image."

---

## A1. Exact object counts

### A1.1 The two scenes

| Scene | Total GameObjects | Root objects | Objects under Canvas | Non-UI objects |
|---|---:|---:|---:|---:|
| `Game.unity` | **47** | **11** | **35** | **12** |
| `MainMenu.unity` | **11** | **6** | **6** | **5** |

Proof method:

1. Open the scene.
2. Clear the Hierarchy search box.
3. Count the root objects at the top level.
4. Expand `Canvas`. It contains 35 objects in Game and 6 in MainMenu.
5. The rest are non-UI objects.

### A1.2 The 47 objects in the Game scene

**Canvas subtree — 35 objects**

```
Canvas
├── ScoreText
├── HealthText
├── HealthBar
│   ├── Background
│   └── Fill Area
│       └── Fill
├── BossWarning
├── BossUI
│   └── BossHealthBar
│       ├── Background
│       └── Fill Area
│           └── Fill
├── GameOverPanel
│   ├── GameOver
│   ├── Score
│   ├── RestartButton
│   │   └── Text (TMP)
│   └── MainMenuButton
│       └── Text (TMP)
├── WinPanel
│   ├── You Win
│   ├── Score
│   ├── RestartButton
│   │   └── Text (TMP)
│   └── MainMenuButton
│       └── Text (TMP)
└── PauseMenuPanel
    ├── PausedText
    ├── ResumeButton
    │   └── Text (TMP)
    ├── MainMenuButton
    │   └── Text (TMP)
    └── RestartButton (1)
        └── Text (TMP)
```

Count them: Canvas (1) + 7 direct children (2–8) + BossUI's 4 children/grandchildren (9–13) + GameOverPanel subtree 7 (14–20) + WinPanel subtree 7 (21–27) + PauseMenuPanel subtree 8 (28–35) = **35**.

**Non-UI objects — 12 objects**

```
Main Camera
BackGround
Global Light 2D
Player
├── ShieldEffect          (inactive at start)
└── Shooting Start
EventSystem
PauseManager
BossspawnPoint
PowerUpSpawner
GameManager
EnemySpawner
```

Count: 10 root non-UI objects + 2 Player children = **12**.

**Total = 35 + 12 = 47.**

### A1.3 The 11 objects in the Main Menu scene

```
Canvas
├── Logo
├── PlayButton
│   └── Text (TMP)
└── Exit Button
    └── Text (TMP)
SpaceBackground_0
EventSystem
Main Camera
MainMenuManager
GameMusic
```

Canvas subtree = 6 objects; five non-UI objects = **11**.

### A1.4 How many are actually active?

This is a favourite "psycho" question.

| State | Space Shooter Game scene |
|---|---:|
| GameObjects in the scene file | **47** |
| Objects with `activeSelf = true` after all `Start()` methods | **41** |
| Objects active in the hierarchy after all `Start()` methods | **18** |
| After the enemy spawner's immediate first spawn | **19** active in hierarchy |

Why 41 and not 47?

Six roots are switched off at runtime:

1. `BossWarning` — hidden by `GameManager.Start()`.
2. `BossUI` — hidden by `GameManager.Start()`.
3. `GameOverPanel` — already inactive in the scene file.
4. `WinPanel` — already inactive in the scene file.
5. `PauseMenuPanel` — hidden by `PauseMenu.Start()`.
6. `ShieldEffect` — hidden by `PlayerHealth.Start()`.

The six roots contain **29 objects** in total (their children are also inactive in the hierarchy). 47 − 29 = **18 active in the hierarchy**.

The `EnemySpawner` coroutine spawns one enemy immediately before its first `WaitForSeconds`, so by the end of the first frame there are **19** active-in-hierarchy objects. The number then rises and falls as enemies, lasers, power-ups and bullets are created and destroyed.

### A1.5 Prefabs

There are **11 prefab files** in `Assets/Prefab`, containing **12 GameObjects**:

| Prefab | GameObjects in it | What it is |
|---|---:|---|
| `EnemyRed` | 1 | Red enemy |
| `EnemyPurple` | 1 | Purple enemy |
| `BossShip` | 2 | Boss + child `BossFirePoint` |
| `BossBullet` | 1 | Boss bullet |
| `LaserNormal_0` | 1 | Normal player laser |
| `LaserMultiShot` | 1 | Multi-shot laser |
| `LaserDamage` | 1 | Damage-boost laser |
| `PowerUpHealth` | 1 | Health pickup |
| `PowerUpShield` | 1 | Shield pickup |
| `PowerUpMultiShot` | 1 | Multi-shot pickup |
| `PowerUpDamage` | 1 | Damage pickup |

The `BossShip` prefab is the only prefab with a child, which is why 11 prefabs contain 12 GameObjects.

### A1.6 Objects created at runtime

The code creates **no gameplay objects when the Game scene loads**. All 47 objects are authored in the scene. The following prefabs are instantiated later:

| Event | How many | Where they appear |
|---|---:|---|
| Enemy spawn | 1 every **1.5 s** | random X between **−7 and 7**, Y = **6**, Z = 0 |
| Player shot | **1** normal/damage laser, or **3** multi-shot lasers | at the player's fire point, Z = 0 |
| Power-up spawn | 1 every **5–12 s** | random X between **−7 and 7**, Y = **6**, Z = 0 |
| Boss arrival | **1 boss prefab**, which contains **2 GameObjects** | `BossspawnPoint` at **(−0.08, 8.9, 0)** |
| Boss shot | 1 every **1.3 s** | at the boss fire point, below the boss |
| Destruction | — | enemies below Y = −6, lasers after 5 s, power-ups below Y = −6, boss bullet after 5 s, or on a hit |

**Maximum alive at one time** (approximate):

- Red enemies: **4** (12 units of travel ÷ 2 speed = 6 s lifetime; 6 ÷ 1.5 s spawn = 4).
- Purple enemies: **8** (12 ÷ 1 = 12 s lifetime; 12 ÷ 1.5 = 8).
- Mixed enemies: expected about **6**.
- Normal/damage lasers: **12–13** (5 s lifetime ÷ 0.4 s fire interval).
- Multi-shot lasers: **36–39** (3 per volley).
- Boss bullets: **3–4** (5 s lifetime ÷ 1.3 s fire interval).
- Power-ups: at most **2** (6 s fall time, 5 s minimum delay).
- Boss: **1**.

So the safe answer to "How many objects have you created?" is:

> "At scene load, zero. The scene has 47 authored objects. During play I instantiate enemies, lasers, power-ups, the boss and boss bullets. There is no fixed total; at any moment it depends on how many are alive. The scene plus the live spawned objects is roughly 60–100 objects, depending on multi-shot and enemy mix."

### A1.7 Script and asset counts

- **13 gameplay scripts**, **773 lines**.
- **15 PNG sprite files**.
- **5 MP3 audio files**.
- **2 scenes in Build Settings**, and **only 2 `.unity` scene files on disk** (`Game.unity` and `MainMenu.unity`). The leftover template scene was moved out of the project to `S:\unity\delete\SpaceShoot`.
- **2 custom tags**: `Enemy`, `Boss`. `Player` is a built-in Unity tag.
- Layers: all default; no custom physics layers.
- No Animator, no Tilemap, no 3D physics, no NavMesh, no object pooling.

---

## A2. Where every important object is

### A2.1 Gameplay objects

| Object | Hierarchy path | Position | Scale | Components | Purpose |
|---|---|---|---:|---|---|
| Main Camera | root | (0, 0, −10) | 1 | Camera, AudioListener, URP 2D camera component | Sees the XY plane |
| BackGround | root | (0, 0, 0) | 1.24 | SpriteRenderer | Space background; sorting order −10 |
| Global Light 2D | root | (0, 0, 0) | 1 | Light 2D | 2D lighting |
| Player | root | (0, −3, 0) | 0.1 | SpriteRenderer, Rigidbody2D, BoxCollider2D, PlayerController, PlayerHealth, PlayerShooting, AudioSource | The ship |
| ShieldEffect | Player child | (−0.08, −1.32, 0) | 1.27 | SpriteRenderer | Shield bubble; inactive by default |
| Shooting Start | Player child | (0, 7.34, 0) | 10 | Transform | Fire point |
| EventSystem | root | (0, 0, 0) | 1 | EventSystem, Input System UI module | UI input |
| PauseManager | root | (0, 0, 0) | 1 | PauseMenu | Escape-key pause |
| BossspawnPoint | root | (−0.08, 8.9, 0) | 1 | Transform only | Boss spawn marker |
| PowerUpSpawner | root | (1.064, −1.752, 0) | 1 | PowerUpSpawner | Random power-up spawner |
| GameManager | root | (1.064, −1.752, 0) | 1 | GameManager | Score, boss trigger, win/loss |
| EnemySpawner | root | (1.064, −1.752, 0) | 1 | EnemySpawner | Random enemy spawner |
| Canvas | root | (0, 0, 0) | driven by Canvas | Canvas, CanvasScaler, GraphicRaycaster | All UI |

The three logic objects (`GameManager`, `EnemySpawner`, `PowerUpSpawner`) are stacked at the same position. This is not a mistake: they have no SpriteRenderer and no Collider, so their position has no effect. Keeping them together keeps the scene clean.

### A2.2 Key UI positions

| UI object | Anchor | Anchored position | Size | Purpose |
|---|---|---|---:|---|
| ScoreText | top-right | (−108.8, −25) | 681.2 × −4.8 | Score label |
| HealthBar | top-right | (−421.2, −134) | 151.3 × 20 | Player health slider |
| HealthText | top-right | (6.2, −113.6) | 783.2 × −4.8 | "100 / 100" |
| BossWarning | top-centre | (0, −270.5) | 200 × 50 | Blinking warning |
| BossUI | centre | (0, 0) | 100 × 100 | Container for boss bar |
| BossHealthBar | top-centre | (−24.8, 550.3) | 502.7 × 40.6 | Boss health slider |
| GameOverPanel | full stretch | (0, 0) | fills parent | Game-over overlay |
| WinPanel | full stretch | (0, 0) | fills parent | Win overlay |
| PauseMenuPanel | full stretch | (0, 0) | fills parent | Pause overlay |
| GameOver text | top-centre | (0, −325.3) | 200 × 50 | "GameOver" |
| You Win text | top-centre | (0, −325.3) | 200 × 50 | "You Win!!" |
| PausedText | centre | (0, 203.5) | 200 × 50 | "Paused" |

The two Score texts (one in each end panel), the two Restart buttons and the two MainMenu buttons have the same names because they live in different panels. Always give the full path when identifying them.

Button count in the Game scene: **7**

- GameOverPanel: RestartButton, MainMenuButton.
- WinPanel: RestartButton, MainMenuButton.
- PauseMenuPanel: ResumeButton, MainMenuButton, RestartButton (1).

All restart buttons call `GameManager.RestartGame`; all main-menu buttons call `GameManager.MainMenu`; Resume calls `PauseMenu.Resume`.

### A2.3 Main Menu objects

| Object | Position | Purpose |
|---|---|---|
| Main Camera | (0, 0, −10) | Orthographic menu camera |
| SpaceBackground_0 | (0, 0, 0), scale 1.31 | Menu background |
| MainMenuManager | (0, 0, 0) | `MainMenu` script |
| GameMusic | (2.37, −0.76, 0) | Looping menu music |
| EventSystem | (0, 0, 0) | UI input |
| Canvas | (0, 0, 0) | UI root |
| Logo | (6.1, 256.5) | Game logo |
| PlayButton | (−13.1, −92.1) | Calls `MainMenu.Play` |
| Exit Button | (−13.1, −233) | Calls `MainMenu.Exit` |

Menu button count: **2**.

### A2.4 Prefab values you must know

| Prefab | Important serialized values |
|---|---|
| EnemyRed | speed 2, health 3, damage 20, scoreValue 10, destroyY −6, moveSideways false, scale 0.1 |
| EnemyPurple | speed 1, health 5, damage 20, scoreValue 20, destroyY −6, moveSideways true, sideSpeed 2, sideAmount 1, scale 0.14 |
| BossShip | maxHealth 100, entrySpeed 1, stopY 5, moveSpeed 2, leftLimit −5, rightLimit 5, fireRate 1.3, scale 0.58 |
| BossBullet | speed 5, damage 20, lifetime 5 s (hard-coded in code) |
| LaserNormal_0 | speed 10, damage 1, lifetime 5 s |
| LaserMultiShot | speed 8, damage 1, lifetime 5 s |
| LaserDamage | speed 8, damage 3, lifetime 5 s |
| PowerUpHealth | type 0, speed 2, destroyY −6, healAmount 30 |
| PowerUpShield | type 1, speed 2, destroyY −6 |
| PowerUpMultiShot | type 2, speed 2, destroyY −6 |
| PowerUpDamage | type 3, speed 2, destroyY −6 |

**Important:** the prefab root's saved local position is not the position where it appears in the game. `Instantiate(prefab, position, rotation)` sets the new object's position. For example, `EnemyRed.prefab` is saved at Y = 5.11 and `LaserNormal_0.prefab` at Y = −1.1, but they appear at the positions passed by the spawner and the player fire point.

### A2.5 Collider sizes: local size vs world size

The BoxCollider2D sizes look huge because they are in the prefab's **local** units. The world size is:

```
world size = local collider size × object scale
```

| Object | Local collider size | Scale | Approximate world size |
|---|---:|---:|---:|
| Player | 17.35751 × 15.237509 | 0.1 | 1.736 × 1.524 |
| EnemyRed | 16.2 × 15.09 | 0.1 | 1.62 × 1.509 |
| EnemyPurple | 16.53 × 14.4 | 0.14 | 2.314 × 2.016 |
| Boss | 16.18 × 14.1 | 0.58 | 9.384 × 8.178 |
| BossBullet | 1.78 × 11.96 | 0.12 | 0.214 × 1.435 |
| LaserNormal | 2.66 × 11.96 | 0.07 | 0.186 × 0.837 |
| LaserDamage | 1 × 12.33 | 0.22 × 0.1 | 0.22 × 1.233 |
| LaserMulti | 1.92 × 11.99 | 0.07 | 0.134 × 0.839 |

This is a very common viva trap: "Your collider is 17 units tall, but the screen is only 10 units tall. How?" Answer: the player's scale is 0.1, so the world-space collider is only 1.524 units tall.

---

## A3. Script-by-script explanation

All scripts are in `Assets/Scripts`. The folder was renamed from the original typo `Scipts`; every reference survived because the folder `.meta` kept its GUID.

### A3.1 PlayerController.cs — 38 lines

Attached to: **Player**.

Public fields:

- `minX = -8`, `maxX = 8`
- `minY = -4`, `maxY = 4`

Private fields:

- `mainCamera`, `rb`, `mousePosition`.

What it does:

1. `Start()` caches `Camera.main` and the `Rigidbody2D`.
2. `Update()` reads the mouse position in pixels.
3. `ScreenToWorldPoint` converts pixels to world coordinates.
4. `Mathf.Clamp` limits X and Y.
5. The result is stored in a `Vector2` (no Z).
6. `FixedUpdate()` calls `rb.MovePosition(mousePosition)`.

Why input in `Update` and movement in `FixedUpdate`:

- Mouse input is frame-based; reading it in `Update` avoids missing a frame.
- Physics movement belongs in `FixedUpdate`, which matches the physics step. Calling `MovePosition` in `Update` can jitter because physics may run a different number of times.

Why `ScreenToWorldPoint`:

- The mouse gives screen pixels, for example (960, 540). The ship lives in world units, for example (0, 0). Without the conversion, the ship would be moved to a pixel coordinate.

Why clamp:

- The camera is orthographic with size 5, so the visible half-height is 5 units and the visible half-width is `5 × aspect`. At 16:9 the half-width is about 8.89. Clamping X to ±8 and Y to ±4 keeps the ship inside the view with a small margin.
- Without clamping, the ship would follow the mouse off-screen.

Why a `Vector2`:

- This is a 2D game. A `Vector2` has only X and Y. Passing it to `MovePosition` also sets Z to 0, which matches the player's Z = 0.

Weak spot: if there is no mouse, `Mouse.current` is null, so `Update` returns. `mousePosition` keeps its default value `(0, 0)`, and `FixedUpdate` can move the ship to the world origin. The null guard prevents a crash, but the ship does not stay at its starting position. A cleaner version would initialize `mousePosition = transform.position` in `Start()`.

### A3.2 PlayerShooting.cs — 94 lines, class name `PlayerShooting`

Attached to: **Player**.

**Naming:** the file and the class both say `PlayerShooting`. The original file was `PlayerShoot.cs`; it was renamed during cleanup. The component still works because Unity links scripts by the `.meta` GUID, not by the file name, and the one reference in `PowerUp.cs` was never broken. If the examiner asks, say:

> "The file name and class name now match. The rename was safe because Unity remembers the script by its meta GUID, not by the file name."

Public fields and actual scene values:

- `normalLaser`, `multiLaser`, `damageLaser` — prefab references.
- `firePoint` — the `Shooting Start` child.
- `fireRate = 0.4` (scene value; script default 0.5).
- `multiDuration = 8`, `damageDuration = 10`, `multiAngle = 20`.
- `shootSound` — audio clip.

Private fields:

- `audioSource`, `nextFireTime`, `multiActive`, `damageActive`, `multiRoutine`, `damageRoutine`.

What it does:

1. `Start()` gets the AudioSource.
2. Every frame, if `Time.time >= nextFireTime`, it calls `Shoot()`.
3. `Shoot()` chooses the laser:
   - damage laser if `damageActive`;
   - otherwise multi laser if `multiActive`;
   - otherwise normal laser.
4. It plays the shoot sound once.
5. If `multiActive`, it instantiates **three** lasers at rotations 0°, +20° and −20°.
6. Otherwise it instantiates **one** laser with no rotation.
7. `nextFireTime = Time.time + fireRate`.

Important behaviours:

- The first shot happens almost immediately because `nextFireTime` starts at 0 and `Time.time` is already greater than 0.
- `fireRate` is the **delay in seconds**, not shots per second. At 0.4 s the player fires 2.5 volleys per second.
- If both damage and multi-shot are active, `laser` becomes the damage laser **and** the multi branch still runs. The result is three damage lasers at −20°, 0° and +20°. This is intentional stacking from the branch order.
- Collecting the same power-up again restarts its timer instead of adding a second timer.
- The sound is played once per volley, not once per laser.

Why the diagonal lasers move diagonally:

- `Laser.cs` uses `transform.Translate(Vector2.up * speed * Time.deltaTime)`. `Translate` defaults to **local space**. A laser rotated by 20° has its local "up" rotated by 20°, so it moves diagonally. If the code used `Space.World`, all three lasers would move straight up.

### A3.3 PlayerHealth.cs — 82 lines

Attached to: **Player**.

Public fields:

- `maxHealth = 100`
- `currentHealth` (serialized as 0, set to 100 in `Start()`)
- `healthBar`, `healthText`, `shieldEffect`
- `shieldDuration = 5`

Private fields:

- `shieldActive`, `shieldRoutine`.

What it does:

1. `Start()` sets `currentHealth = maxHealth`, sets the slider max and value, hides the shield effect, and calls `UpdateHealth()`.
2. `TakeDamage(int damage)`:
   - returns immediately if the shield is active;
   - subtracts damage;
   - clamps health at 0;
   - updates the UI;
   - calls `Die()` at 0.
3. `Heal(int amount)` adds health and clamps at `maxHealth`.
4. `ActivateShield()` stops any old shield coroutine and starts a new one.
5. `Shield()` sets `shieldActive = true`, shows the effect, waits 5 seconds, then turns both off.
6. `Die()` calls `GameManager.PlayerDied()` and destroys the player object.

Why `currentHealth` shows 0 in the Inspector before play:

- It is a serialized public field and the scene saved 0. `Start()` overwrites it with 100. This is a classic examiner trap. The runtime value is 100.

Why the shield restarts instead of stacking:

- `StopCoroutine(shieldRoutine)` cancels the old timer, then the new 5 seconds begin. Picking up another shield does not give 10 seconds.

What the shield protects against:

- Everything that calls `TakeDamage`: enemy contact, boss bullets. While the shield is active, damage is ignored. The enemy or bullet is still destroyed because the other script destroys itself after calling `TakeDamage`.

### A3.4 GameManager.cs — 118 lines

Attached to: **GameManager** root object.

Public fields:

- `score = 0` (scene saved 200, reset to 0 in `Start()`)
- `scoreText`
- `bossScore = 500` by script default, but **200 in the scene**
- `boss`, `bossSpawnPoint`, `enemySpawner`
- `bossWarning`, `bossUI`, `bossHealthBar`
- `gameOverPanel`, `winPanel`, `gameOverScore`, `winScore`

Private fields:

- `bossStarted`, `gameEnded`.

What it does:

1. `Start()`:
   - sets `Time.timeScale = 1`;
   - resets score to 0 and updates the score text;
   - hides the warning, boss UI, game-over panel and win panel.
2. `AddScore(int amount)`:
   - ignores the call if the game has ended;
   - adds score and updates the text;
   - if `score >= bossScore` and the boss has not started, starts `StartBoss()`.
3. `StartBoss()`:
   - sets `bossStarted = true` (so only one boss);
   - stops the enemy spawner;
   - runs `BlinkWarning()`;
   - shows the boss UI and instantiates the boss prefab at `BossspawnPoint`.
4. `BlinkWarning()`:
   - repeats 5 times: warning on, wait 0.3 s, warning off, wait 0.3 s;
   - total warning time = **3 seconds**.
5. `UpdateBossHealth(current, max)` sets the boss slider's max and value.
6. `PlayerDied()`:
   - guard: if already ended, return;
   - sets `gameEnded = true`;
   - shows the final score and game-over panel;
   - sets `Time.timeScale = 0`.
7. `BossDefeated()`:
   - guard: if already ended, return;
   - sets `gameEnded = true`;
   - hides the boss UI, shows final score and win panel;
   - sets `Time.timeScale = 0`.
8. `RestartGame()` sets time scale to 1 and reloads the active scene.
9. `MainMenu()` sets time scale to 1 and loads `"MainMenu"`.

Critical Inspector values:

- Script default `bossScore = 500`.
- Scene value `bossScore = 200`.
- At runtime the scene value wins. The boss therefore appears at 200 score.
- `score` is saved as 200 in the scene but `Start()` resets it to 0.
- The boss trigger uses `>=`, not `==`. If score jumps from 190 to 210, the boss still starts once.

Why use a coroutine for the warning:

- The warning needs 10 timed steps (on/off × 5). A coroutine keeps the sequence readable without a timer field in `Update`.

Why `Time.timeScale = 0` on end:

- It freezes movement, spawning, bullets and physics while the end panel is shown.
- `Update()` still runs, so the UI buttons still work.
- `WaitForSeconds` is scaled time; it also freezes.

What the manager does **not** do:

- It does not add score for defeating the boss; the win panel shows the score earned from enemies.
- It does not destroy remaining enemies or bullets when the boss dies.
- It does not stop the power-up spawner when the boss appears. Only the enemy spawner stops.

### A3.5 Enemy.cs — 68 lines

Attached to: both enemy prefabs.

Public fields:

- `speed`, `health`, `damage`, `scoreValue`, `destroyY`
- `moveSideways`, `sideSpeed`, `sideAmount`
- `explosionSound`

Private field: `startX`.

What it does:

1. `Start()` stores the spawn X. This is necessary because the enemy changes its X when it moves sideways.
2. `Update()`:
   - copies the position;
   - subtracts `speed * Time.deltaTime` from Y (moves down);
   - if `moveSideways`, sets X = `startX + Mathf.Sin(Time.time * sideSpeed) * sideAmount`;
   - writes the position back;
   - destroys itself below `destroyY`.
3. `TakeDamage(int laserDamage)` subtracts health and calls `Die()` at 0 or below.
4. `Die()` plays the explosion sound, finds the GameManager, adds `scoreValue`, and destroys the enemy.
5. `OnTriggerEnter2D` checks for the `Player` tag, damages the player, and destroys the enemy.

Red vs purple:

| Property | Red | Purple |
|---|---:|---:|
| Speed | 2 | 1 |
| Health | 3 | 5 |
| Damage | 20 | 20 |
| Score | 10 | 20 |
| Sideways | No | Yes |
| Scale | 0.1 | 0.14 |

Why the red enemy takes 3 normal hits and the purple takes 5:

- Normal laser damage = 1. Red health 3, purple health 5.

Why the purple's sine movement works without extra state:

- `Mathf.Sin(Time.time * sideSpeed)` depends only on time, so the enemy oscillates smoothly around its spawn X. There is no velocity variable to update.
- Period = `2π / sideSpeed` = `2π / 2` ≈ **3.14 seconds**.
- Amplitude = `sideAmount` = **1 unit**.

Why the enemy destroys itself below the screen:

- The camera's bottom is Y = −5; `destroyY = −6` is safely below it. This prevents objects accumulating forever.

### A3.6 EnemySpawner.cs — 50 lines

Attached to: **EnemySpawner** root object.

Public fields:

- `redEnemy`, `purpleEnemy`
- `minX = −7`, `maxX = 7`, `spawnY = 6`
- `spawnDelay = 1.5` (scene value; script default 2)

Private field: `spawning`.

What it does:

1. `Start()` starts the coroutine.
2. `SpawnEnemies()` loops while `spawning`:
   - calls `SpawnEnemy()`;
   - waits `spawnDelay`.
3. `SpawnEnemy()`:
   - picks a random X between −7 and 7;
   - starts with the red prefab;
   - if `Random.Range(0, 2) == 1`, switches to the purple prefab;
   - instantiates at `(x, 6, 0)`.
4. `StopSpawning()` sets `spawning = false`.

Key details:

- The first enemy spawns **immediately**, before the first wait.
- The enemy type is a 50/50 choice.
- `Random.Range(0, 2)` is the **integer** version: minimum inclusive, maximum exclusive, so it returns 0 or 1.
- X is the **float** version: maximum is inclusive, so X can be exactly 7.
- Spawn Y = 6 is above the camera's top edge (5), so enemies enter from off-screen.
- The spawner's own position is irrelevant; only the values matter.

### A3.7 Laser.cs — 32 lines

Attached to all three player laser prefabs.

Public fields: `speed`, `damage`.

What it does:

1. `Start()` schedules `Destroy(gameObject, 5f)`.
2. `Update()` moves the laser along its local up direction.
3. `OnTriggerEnter2D`:
   - if the other object has tag `Enemy`, calls `Enemy.TakeDamage(damage)` and destroys the laser;
   - if tag `Boss`, calls `BossController.TakeDamage(damage)` and destroys the laser.

Key facts:

- Normal laser: speed 10, damage 1.
- Damage laser: speed 8, damage 3.
- Multi laser: speed 8, damage 1.
- All lifetimes are hard-coded to 5 seconds.
- The laser does not hit other lasers, the player, or power-ups; its trigger code only looks for Enemy and Boss.
- It destroys itself on the first valid hit, so it cannot pierce through multiple enemies.
- The 5-second life also allows a laser to keep travelling above the visible screen and hit an enemy or the boss while it is still entering.

Why the laser moves along its own local up:

- `Translate` defaults to local space. This is what makes the ±20° multi-shot lasers spread out.

### A3.8 BossController.cs — 92 lines

Attached to: **BossShip** prefab root.

Public fields:

- `maxHealth = 100`, `currentHealth`
- `entrySpeed = 1.5` default, but prefab value 1
- `stopY = 3` default, but prefab value 5
- `moveSpeed = 2`, `leftLimit = −5`, `rightLimit = 5`
- `bossBullet`, `firePoint`
- `fireRate = 1.2` default, but prefab value 1.3
- `explosionSound`

Private fields:

- `entered`, `direction`, `nextFireTime`, `gameManager`.

What it does:

1. `Start()` sets health to max, finds the GameManager, and updates the boss health bar.
2. `Update()`:
   - if not entered: `Enter()`;
   - otherwise: `Move()` and `Shoot()`.
3. `Enter()` moves down until Y ≤ 5, then snaps to Y = 5 and sets `entered = true`.
4. `Move()` moves right or left at 2 units/s and flips direction at X = 5 or X = −5.
5. `Shoot()` fires when `Time.time >= nextFireTime`, then sets `nextFireTime = Time.time + 1.3`.
6. `TakeDamage()` subtracts health, clamps at 0, updates the bar, and calls `Die()` at 0.
7. `Die()` plays the explosion sound, calls `GameManager.BossDefeated()`, and destroys the boss.

Entry math:

- Spawn Y = 8.9.
- Stop Y = 5.
- Distance = 3.9 units.
- Entry speed = 1 unit/s.
- Entry time = **3.9 seconds**.

Firing position:

- The boss is at Y = 5.
- The child fire point is at local Y = −5.4.
- Boss scale = 0.58.
- World offset = −5.4 × 0.58 = **−3.132**.
- Fire point world Y ≈ **1.868**.
- Boss bullets move down at 5 units/s.

Boss contact does **not** damage the player. The boss has a trigger collider, but `BossController` has no `OnTriggerEnter2D`. Only the boss bullets and enemy contacts damage the player.

### A3.9 BossBullet.cs — 26 lines

Attached to: **BossBullet** prefab.

Public fields: `speed = 5`, `damage = 20`.

What it does:

1. `Start()` schedules destruction after 5 seconds.
2. `Update()` moves down.
3. `OnTriggerEnter2D` checks for `Player`, calls `PlayerHealth.TakeDamage(20)`, and destroys the bullet.

Player math: 100 health ÷ 20 damage = **5 boss bullets** to die, unless healed or shielded.

### A3.10 PowerUp.cs — 66 lines

Attached to: all four power-up prefabs.

Public fields:

- `type` (enum: Health = 0, Shield = 1, MultiShot = 2, Damage = 3)
- `speed = 2`, `destroyY = −6`
- `healAmount = 30`
- `collectSound`

What it does:

1. `Update()` moves down and destroys the pickup below Y = −6.
2. `OnTriggerEnter2D` checks for `Player`.
3. `GivePowerUp` gets `PlayerHealth` and `PlayerShooting` from the player object and applies the effect:
   - Health: `Heal(30)`.
   - Shield: `ActivateShield()`.
   - MultiShot: `ActivateMultiShot()`.
   - Damage: `ActivateDamageBoost()`.
4. Plays the collect sound and destroys the pickup.

Details:

- Health at full is capped; the pickup is still consumed.
- Shield lasts 5 seconds and restarts if collected again.
- Multi-shot lasts 8 seconds.
- Damage lasts 10 seconds.
- Damage + MultiShot together produce three damage lasers.
- The enum value must match the prefab: changing the enum order would silently change every prefab's effect.

### A3.11 PowerUpSpawner.cs — 49 lines

Attached to: **PowerUpSpawner** root object.

Public fields:

- four prefab references;
- `minX = −7`, `maxX = 7`, `spawnY = 6`;
- `minDelay = 8`, `maxDelay = 15` as script defaults, but **5 and 12 in the scene**.

What it does:

1. `Start()` starts `SpawnPowerUps()`.
2. The loop waits a random delay, then spawns one power-up.
3. The X position is random between −7 and 7.
4. `Random.Range(0, 4)` picks 0, 1, 2 or 3, so each type has a 25% chance.

Key difference from the enemy spawner: the first power-up waits for the delay; it does not spawn immediately.

The power-up spawner is **not** stopped when the boss appears. Power-ups can still spawn during the boss fight.

### A3.12 PauseMenu.cs — 43 lines

Attached to: **PauseManager** root object.

Public field: `pausePanel`.

Private field: `paused`.

What it does:

1. `Start()` hides the pause panel.
2. `Update()` checks `Keyboard.current != null` and the Escape key.
3. Escape toggles `Pause()` and `Resume()`.
4. `Pause()` shows the panel, sets `Time.timeScale = 0`, and remembers the state.
5. `Resume()` hides the panel, sets `Time.timeScale = 1`, and clears the state.

Why the null check:

- On a device or headless run with no keyboard, `Keyboard.current` is null. Without the check, `Update()` throws a NullReferenceException every frame. The guard was added after a headless test exposed this.

Weak spot:

- `PauseMenu` does not check whether the game has ended. If the player presses Escape after the win or game-over panel appears, `paused` is false, so it calls `Pause()` and sets time scale to 0. Pressing Escape again resumes and sets it to 1, letting the frozen game run behind the end panel. The UI still blocks most interaction, but this is a logic flaw. A clean fix is to make `PauseMenu` ignore input when the game has ended, or to give `GameManager` a public `IsGameOver` property.

### A3.13 MainMenu.cs — 15 lines

Attached to: **MainMenuManager**.

Methods:

- `Play()` loads `"Game"`.
- `Exit()` calls `Application.Quit()`.

`Application.Quit()` does nothing in the Unity Editor; it works in a built player.

There is no click sound in this script. The `GameMusic` object plays the menu music.

---

## A4. Complete game flow

### A4.1 Scene load

Unity runs `Start()` on all objects. The order between objects is not guaranteed, and the scripts do not depend on a particular order.

What each script does:

- `GameManager` resets time scale, score, and hides the warning, boss UI and end panels.
- `PlayerHealth` sets health to 100 and hides the shield.
- `PlayerShooting` caches its AudioSource.
- `EnemySpawner` starts its coroutine and spawns the first enemy immediately.
- `PowerUpSpawner` starts its coroutine and waits for the first delay.
- `PauseMenu` hides the pause panel.

After the first frame: 18 static active-in-hierarchy objects plus 1 enemy = **19** active objects.

### A4.2 Normal play loop

Every frame:

- `PlayerController.Update` reads the mouse and sets the target position.
- `PlayerController.FixedUpdate` moves the Rigidbody2D.
- `PlayerShooting.Update` fires when the cooldown has elapsed.
- Every enemy moves down and possibly sideways.
- Every laser and boss bullet moves.
- Every power-up moves down.
- The spawners wait on their coroutines.

When a laser hits an enemy:

1. `Laser.OnTriggerEnter2D` calls `Enemy.TakeDamage(damage)`.
2. Enemy health decreases.
3. If health ≤ 0: play sound, add score, destroy enemy.
4. The laser is destroyed.

When an enemy touches the player:

1. `Enemy.OnTriggerEnter2D` sees the Player tag.
2. `PlayerHealth.TakeDamage(20)`.
3. The enemy is destroyed.
4. If health reaches 0: `PlayerDied()`, game-over panel, time scale 0.

### A4.3 Boss sequence

1. Score reaches 200.
2. `AddScore` starts `StartBoss`.
3. `bossStarted` becomes true, so no second boss.
4. Enemy spawner stops. Existing enemies stay alive.
5. Warning blinks five times: 3 seconds total.
6. Boss UI appears.
7. Boss prefab is instantiated at Y = 8.9.
8. Boss moves down for 3.9 seconds to Y = 5.
9. Boss moves left/right between −5 and +5.
10. Boss fires a bullet every 1.3 seconds.
11. Player shoots the boss; each hit updates the boss slider.
12. At 0 health: boss plays a sound, calls `BossDefeated`, and is destroyed.
13. Win panel appears; time scale 0.

### A4.4 End states

- **Win:** boss health 0 → `BossDefeated` → win panel, final score, time scale 0.
- **Lose:** player health 0 → `PlayerDied` → game-over panel, final score, time scale 0.
- If both happen in the same frame, whichever method runs first sets `gameEnded`; the other returns immediately. There is no priority rule. This is a rare race condition and an honest answer is: "Whichever callback executes first wins; there is no explicit tie-breaker."
- **Restart:** reloads the active scene; all runtime state resets.
- **Main Menu:** loads the MainMenu scene; time scale is reset to 1 first.

---

## A5. The math chapter

This is the section an examiner will use to test whether you understand the code or only memorised it.

### A5.1 The four basic operators

| Operator | Where it is used | Why |
|---|---|---|
| `+` | `score += amount`, `currentHealth += amount`, `Time.time + fireRate`, `nextFireTime` | Add score, heal, schedule the next shot |
| `−` | `health -= damage`, `position.y -= speed * dt`, `currentHealth -= damage` | Damage and downward movement |
| `*` | `speed * Time.deltaTime`, `multiAngle`, `sideAmount`, `scale × collider size` | Convert per-second speed into per-frame movement; scale values |
| `/` | Not used in the Space Shooter gameplay scripts | No division is needed; the only "/" is inside the health text string, which is display text, not arithmetic |

### A5.2 `Time.deltaTime`

Definition:

> The time in seconds between the previous frame and the current frame.

At 60 FPS it is about 0.0167. If an object moves at speed 5, then:

```
movement per frame = 5 × 0.0167 = 0.0835 units
```

Without `deltaTime`, the object would move 5 units **per frame**, so it would move twice as fast at 120 FPS as at 60 FPS. Multiplying by `deltaTime` makes the speed frame-rate independent.

Used in:

- enemy movement;
- boss entry and side movement;
- laser and boss-bullet movement;
- power-up movement;
- Snake and Ladder's `MoveTowards`.

### A5.3 `Time.time`

Definition:

> The time in seconds since the game started, affected by `Time.timeScale`.

Used for cooldowns:

```
if (Time.time >= nextFireTime)
{
    Shoot();
    nextFireTime = Time.time + fireRate;
}
```

Why this pattern:

- It does not need a timer variable that is incremented every frame.
- It compares the current clock with a stored future time.
- The first shot is immediate because `nextFireTime` starts at 0.

This is used for player shooting and boss shooting.

### A5.4 `Time.timeScale`

Definition:

> A multiplier for game time. 0 = frozen, 1 = normal, 2 = double speed.

Used in:

- `GameManager.Start()`: set to 1.
- `PlayerDied()` and `BossDefeated()`: set to 0.
- `PauseMenu.Pause()`: set to 0.
- `PauseMenu.Resume()`, `RestartGame()`, `MainMenu()`: set to 1.

What freezes at 0:

- `Time.deltaTime` becomes 0, so script movement stops.
- Physics `FixedUpdate` stops.
- `WaitForSeconds` does not advance, so coroutines wait.
- `Update` still runs, so the pause and end-panel buttons still work.

This is why the pause menu can be used while the game is frozen.

### A5.5 `Mathf.Clamp`

Definition:

```
Clamp(value, min, max) = the value, but never below min and never above max
```

Used in `PlayerController`:

```
float x = Mathf.Clamp(worldPosition.x, -8, 8);
float y = Mathf.Clamp(worldPosition.y, -4, 4);
```

Why: keep the player inside the play area.

Without it: the ship would follow the mouse outside the camera and disappear.

### A5.6 `Mathf.Sin`

Definition:

> The sine of an angle in radians. The result is always between −1 and +1.

Used in `Enemy.Update`:

```
position.x = startX + Mathf.Sin(Time.time * sideSpeed) * sideAmount;
```

Why:

- It produces a smooth back-and-forth oscillation with no velocity or direction variable.
- `sideAmount` controls how far left and right it goes.
- `sideSpeed` controls how fast it oscillates.
- Period = `2π / sideSpeed`. At sideSpeed 2, the period is about 3.14 seconds.

Without it: the purple enemy would move straight down like the red one.

### A5.7 `Random.Range` — the two versions

**Float version:**

```
Random.Range(minX, maxX)
```

- Returns a float.
- The maximum is **inclusive**.
- Used for enemy X, power-up X, and power-up delay.

**Integer version:**

```
Random.Range(0, 2)
Random.Range(0, 4)
```

- Returns an int.
- The minimum is inclusive; the maximum is **exclusive**.
- `Random.Range(0, 2)` returns 0 or 1.
- `Random.Range(0, 4)` returns 0, 1, 2 or 3.

Why this matters:

- If the integer maximum were inclusive, `Random.Range(0, 2)` could return 2. The enemy code checks `== 1`, so a 2 would still produce a red enemy, but the distribution would be wrong.
- `Random.Range(0, 4)` must return exactly four values for the four power-ups. If it returned 4, the `if` chain would fall through and default to health, giving health a double chance.

### A5.8 `Quaternion.identity`

Definition:

> No rotation: (0, 0, 0).

Used when instantiating an enemy, laser, power-up or boss. The object keeps the prefab's default orientation.

### A5.9 `Quaternion.Euler(0, 0, angle)`

Definition:

> A rotation of `angle` degrees around the Z axis.

Used for multi-shot:

```
Quaternion.Euler(0, 0, multiAngle)   // +20°
Quaternion.Euler(0, 0, -multiAngle)  // -20°
```

In a 2D game, rotating around Z rotates the sprite in the screen plane. Because `Laser` moves in local space, the rotated laser travels diagonally.

### A5.10 `Vector2.up`, `Vector2.down`, `Vector2.right`

Definitions:

- `up` = (0, 1)
- `down` = (0, −1)
- `right` = (1, 0)

Multiplying by a speed and `deltaTime` gives a movement vector.

### A5.11 `transform.Translate`

Definition:

> Moves the object by a vector. By default the vector is in the object's local space.

Used for:

- enemies moving down;
- the boss entering and moving sideways;
- lasers moving up;
- boss bullets moving down;
- power-ups moving down.

The local-space default is what makes the rotated multi-shot lasers spread.

### A5.12 `Rigidbody2D.MovePosition`

Definition:

> Moves a 2D physics body to a target position during the physics step.

Used for the player. It is smoother and more physics-friendly than assigning `transform.position` every frame.

Why not `velocity`:

- The player follows the mouse directly. Setting a velocity would add inertia and would require calculating a direction and speed. `MovePosition` is simpler for direct control.

### A5.13 `Camera.ScreenToWorldPoint`

Definition:

> Converts a screen pixel position into a world position.

Used because the mouse gives pixels, but the ship moves in world units.

### A5.14 Instantiate and Destroy

`Instantiate(prefab, position, rotation)`:

- Creates a copy of a prefab in the scene.
- Used for enemies, lasers, power-ups, boss and boss bullets.

`Destroy(gameObject)`:

- Removes the object.
- Used on enemy death, laser hit, laser timeout, boss bullet hit/timeout, power-up collection/fall, boss death, player death.

`Destroy(gameObject, 5f)`:

- Removes the object after 5 seconds of game time.
- Used for lasers and boss bullets as a safety cleanup.

### A5.15 `WaitForSeconds`

Definition:

> A coroutine instruction that waits for a number of seconds of scaled game time.

Used in:

- enemy spawn delay;
- power-up delay;
- warning blink;
- player fire cooldown is **not** WaitForSeconds; it uses `Time.time`;
- boss fire cooldown is **not** WaitForSeconds; it uses `Time.time`;
- shield and power-up durations;
- boss warning.

Because it uses scaled time, pausing stops these waits.

### A5.16 `Slider`

`maxValue` and `value` are the two numbers behind a health bar. The fill width is:

```
fill fraction = value / maxValue
```

The player bar has max 100 and value 100 at start. The boss bar's max is set to 100 in `UpdateBossHealth`.

### A5.17 Screen and camera math

The game camera is orthographic with size 5. That means:

```
visible height = 2 × size = 10 units
visible width  = height × aspect ratio
```

At 16:9:

```
width = 10 × 16/9 ≈ 17.78 units
half-width ≈ 8.89
```

The player clamp is ±8 X and ±4 Y, so the ship stays inside a 16:9 view.

At 4:3:

```
width = 10 × 4/3 ≈ 13.33
half-width ≈ 6.67
```

The ±8 X clamp is now wider than the screen, so the ship can leave the visible area. This is an aspect-ratio weakness. The correct fix is to clamp using the camera's actual bounds:

```
float halfWidth = camera.orthographicSize * camera.aspect;
```

### A5.18 Health, damage and score math

- Player health: 100.
- Enemy contact damage: 20.
- Boss bullet damage: 20.
- Hits to kill the player: 100 ÷ 20 = **5**.
- Heal amount: 30. From 10 health, three heals reach 100 (10 → 40 → 70 → 100, capped).
- Boss health: 100.
- Normal laser damage: 1 → 100 hits.
- Damage laser: 3 → 34 hits (33 hits do 99, the 34th kills).
- Multi-shot: 3 lasers × 1 damage = 3 per volley if all hit.
- Multi + damage: 3 lasers × 3 damage = 9 per volley if all hit.
- Boss trigger: 200 score.
- Red enemy score: 10 → 20 red kills reach 200.
- Purple enemy score: 20 → 10 purple kills reach 200.
- Mixed kills can overshoot 200; the boss still starts once.

### A5.19 Probability

- Enemy type: 50% red, 50% purple.
- Power-up type: 25% each.
- Dice (Snake): 1/6 each face.
- Power-up delay: uniform random between 5 and 12 seconds.
- Enemy X: uniform random between −7 and 7.

### A5.20 Counting formulas

- Enemies alive ≈ lifetime ÷ spawn interval.
  - Red: 6 ÷ 1.5 = 4.
  - Purple: 12 ÷ 1.5 = 8.
  - Mixed expected: about 6.
- Lasers alive ≈ 5 ÷ 0.4 = 12.5 → 12 or 13 volleys.
- Multi lasers alive ≈ 3 × 12.5 = 37.5 → 36–39 objects.
- Boss bullets alive ≈ 5 ÷ 1.3 ≈ 3.8 → 3 or 4.
- Boss entry time = (8.9 − 5) ÷ 1 = 3.9 s.
- Enemy fall time = (6 − (−6)) ÷ speed = 12 ÷ speed.

### A5.21 Why X and Y, and no Z — Space Shooter

Unity's 3D axes are X right, Y up, Z forward. A 2D game uses only X and Y:

- The camera is at Z = −10 and looks toward +Z.
- All gameplay objects are at Z = 0.
- The player's `Rigidbody2D` and `BoxCollider2D` are 2D physics components; they work on X and Y.
- `Vector2` has no Z.
- The UI is a Screen Space Overlay Canvas; it uses screen coordinates, not world Z.
- Z is still used for depth: the camera's Z = −10, and sorting order controls which sprite draws in front (background −10, player 1, shield 2).
- If you changed an object's Z, it could move closer to or farther from the camera, and in a 2D setup that can make it invisible or change overlap. The code deliberately keeps gameplay at Z = 0.

Why the player script stores a `Vector2`: because 2D movement has two degrees of freedom. Passing it to `MovePosition` implicitly converts it to `Vector3(x, y, 0)`.

---

## A6. Unity concepts the examiner will ask about

### GameObject vs Component vs Prefab vs Scene

- **GameObject**: a container with a name, Transform and components. It is not the thing that draws; components do the work.
- **Component**: a behaviour or data attached to a GameObject (SpriteRenderer, Collider2D, your script).
- **Prefab**: a reusable saved GameObject template in the Project window. Instantiating it creates a scene copy.
- **Scene**: a saved collection of GameObjects and settings.

### Tag vs Layer vs Sorting Layer

- **Tag**: a text label used by code (`CompareTag("Enemy")`). The Space Shooter uses Player, Enemy and Boss.
- **Layer**: a number used by the physics collision matrix and raycasts. This project uses the Default layer for gameplay, plus UI.
- **Sorting Layer / Sorting Order**: 2D render order. Background is −10, player is 1, shield is 2.

### Collider2D vs Trigger vs Rigidbody2D

- A **Collider2D** defines a shape for 2D physics.
- A **trigger** collider detects overlaps but does not physically block movement.
- A **Rigidbody2D** gives the object a physics body. At least one of the two objects in a trigger pair needs a Rigidbody2D.
- **Dynamic** bodies are affected by physics; the player is Dynamic with gravity 0.
- **Kinematic** bodies are moved by code and ignore gravity; enemies, lasers, power-ups, boss and bullets are Kinematic.
- The prefabs show `gravityScale = 1`, but gravity does nothing to a Kinematic body. This is a favourite trap question.

### Collision vs Trigger

- Collision callbacks (`OnCollisionEnter2D`) are for solid contacts and physical response.
- Trigger callbacks (`OnTriggerEnter2D`) are for overlap detection.
- This project uses triggers for every gameplay hit; nothing physically blocks anything.
- The player can pass through enemies and power-ups while the trigger code runs.

### Coroutine vs Update

- `Update` runs once per frame.
- A coroutine can pause and continue over several frames with `yield return`.
- Used for: enemy spawning, power-up spawning, warning blink, shield duration, multi-shot duration, damage duration, boss warning.
- A coroutine is not a new thread; it runs on the main Unity thread.

### Canvas, Anchor, Pivot, CanvasScaler

- **Canvas**: the root of UI rendering. Render Mode 0 = Screen Space Overlay.
- **Anchor**: the point on the parent that the UI element is positioned relative to. Top-right anchors keep score/health in the corner.
- **Pivot**: the element's own rotation/scaling point; 0.5, 0.5 means centre.
- **CanvasScaler**: controls UI scaling. This project uses **Constant Pixel Size**, scale factor 1. The reference resolution 800 × 600 is stored but **ignored** in this mode.
- Weak spot: because the UI is Constant Pixel Size, positions are tuned for a large screen (default 1920 × 1080). At a much smaller resolution, elements can crowd or move off-screen. A Scale With Screen Size setup would adapt better.

### AudioSource vs AudioClip

- **AudioClip**: the sound file (MP3).
- **AudioSource**: the component that plays a clip.
- `PlayOneShot` plays a sound without interrupting the current clip.
- `PlayClipAtPoint` creates a temporary audio source at a world position, used for explosions and pickups.

### Serialization

- Public fields are serialized and shown in the Inspector.
- Scene and prefab values override the script's default values.
- This is why `bossScore` is 200 in the game even though the script says 500.
- If you change a script default after a prefab is saved, the prefab keeps its saved value.

---

## A7. Known weak spots and safe answers

Do not hide these. A good examiner respects an honest, precise answer more than a bluff. Each answer below is short enough to memorize.

### 1. File name vs class name (already fixed)

**Question:** "Does any script file name disagree with its class name?"

**Answer:** "Not any more. In the original project the file was `PlayerShoot.cs` while the class was `PlayerShooting`. I renamed the file to `PlayerShooting.cs` during cleanup. The component still works because Unity links scripts by the `.meta` GUID, so the `PowerUp` reference was never broken."

### 2. `bossScore` is 500 in code but 200 in the scene

**Question:** "Your code says 500. Why does the boss come at 200?"

**Answer:** "The script default is 500. The Game scene serialized 200 in the Inspector, and the scene value overrides the default. I tuned it to 200 for a shorter demo. The default only applies to a newly added component."

### 3. Score is 200 in the Inspector but starts at 0

**Question:** "Why does the Inspector say score 200 before play?"

**Answer:** "That is a stale serialized value in the scene. `GameManager.Start()` resets score to 0 and updates the text. The runtime start value is 0."

### 4. `currentHealth` is 0 in the Inspector but starts at 100

**Question:** "Is the player dead at start?"

**Answer:** "No. `PlayerHealth.Start()` sets `currentHealth = maxHealth`, so it becomes 100. The serialized 0 is overwritten before gameplay."

### 5. Pause after game over

**Question:** "Can you pause after winning?"

**Answer:** "The pause menu does not check `gameEnded`, so pressing Escape after the end panel can set time scale to 0 and then back to 1. The end panel still blocks play, but it is a logic flaw. The fix is to ignore pause input when the game has ended."

### 6. Boss contact does not hurt

**Question:** "What happens if the boss touches the player?"

**Answer:** "Nothing. The boss has a trigger collider, but there is no `OnTriggerEnter2D` on the boss, and the player does not handle collisions. Only boss bullets and enemy contacts damage the player. If contact damage were required, I would add a handler to the boss or a contact-damage component."

### 7. Canvas scaling

**Question:** "Why is the reference resolution 800 × 600 if the game is 1920 × 1080?"

**Answer:** "The CanvasScaler is in Constant Pixel Size mode, so the reference resolution is ignored. It is a leftover default. The UI positions are tuned for 1920 × 1080. For proper resolution independence I would switch to Scale With Screen Size and set the reference to 1920 × 1080."

### 8. Player leaves the screen at 4:3

**Question:** "What happens on a 4:3 screen?"

**Answer:** "The X clamp is ±8, but a 4:3 view is only about ±6.67 wide. The ship can move off-screen. The camera size and clamps assume 16:9. I would calculate the clamp from `camera.orthographicSize * camera.aspect`."

### 9. No mouse

**Question:** "What happens if there is no mouse?"

**Answer:** "The null guard stops the crash, but the ship can move to `(0,0)` because `mousePosition` starts at zero. In a real build I would initialize it to the player's start position."

### 10. Power-up spawner keeps running during the boss

**Question:** "Do power-ups stop when the boss arrives?"

**Answer:** "No. Only the enemy spawner stops. The power-up spawner continues, which is intentional: it gives the player a chance to heal or shield during the boss fight."

### 11. Boss killed during entry

**Question:** "Can the boss be killed before it reaches the screen?"

**Answer:** "In theory yes. Player lasers live for 5 seconds and can travel above the visible screen. The boss has a trigger collider and is damageable as soon as it is instantiated. With enough damage, especially multi-shot plus damage boost, it can die during entry. The win logic does not care where it died."

### 12. No visual explosion

**Question:** "Where is the explosion effect?"

**Answer:** "There is no particle effect; the explosion is the sound clip plus destruction of the object. A particle system would be a visual upgrade, not a gameplay requirement."

### 13. No music in the Game scene

**Question:** "Why does the music stop when the game starts?"

**Answer:** "The `GameMusic` object is only in the MainMenu scene. It is not marked `DontDestroyOnLoad`, so it is destroyed when the Game scene loads. The Game scene has sound effects but no background music. Adding a persistent music object would fix it."

### 14. No unused files in the project

**Question:** "Why were there extra scenes and folders?"

**Answer:** "The project started from a Unity URP template. I moved the template scene, the template settings and the art-source folder `_ThemeBuild` out of the project to `S:\unity\delete\SpaceShoot`. Nothing was deleted, but the project now contains only `Game.unity`, `MainMenu.unity` and the assets the game actually uses."

### 15. Folder name typo (already fixed)

**Question:** "Wasn't the scripts folder misspelled `Scipts`?"

**Answer:** "Yes, that was the original spelling. I renamed the folder to `Scripts` in the cleanup. Unity kept every script reference because the folder's `.meta` file, and therefore its GUID, stayed the same."

### 16. No object pooling

**Question:** "Why do you instantiate and destroy so many objects?"

**Answer:** "The game is small and the counts are low. Instantiate/Destroy is simple and safe. For a larger game I would pool lasers and enemies to avoid garbage collection spikes."

### 17. `FindAnyObjectByType` on every death

**Question:** "Is searching for the GameManager expensive?"

**Answer:** "It is a scene search, so it is more expensive than a cached reference, but it runs only when an enemy dies or the player dies, not every frame. The boss caches it once in `Start()`. For a large game I would use a singleton or inject the reference."

### 18. No high score

**Question:** "Is the score saved?"

**Answer:** "No. `score` is an int in `GameManager`; it resets to 0 when the scene reloads. There is no `PlayerPrefs` or save file. Adding persistence would be a separate feature."

### 19. Multi + damage stacking

**Question:** "What if the player has multi-shot and damage at the same time?"

**Answer:** "The code chooses the damage laser because `damageActive` is checked first, and the multi branch still fires three lasers. So the player fires three damage lasers at −20°, 0° and +20°. Each does 3 damage. This is a consequence of the branch order, and it is the strongest attack in the game."

### 20. Boss health bar reference

**Question:** "How does the boss bar know the boss?"

**Answer:** "The boss does not find the bar. `BossController.Start()` finds the GameManager and calls `UpdateBossHealth(currentHealth, maxHealth)`, which sets the slider's max and value. On every hit it calls the same method."

---

## A8. Examiner question bank — Space Shooter

### A8.1 Counting and hierarchy

**Q1. How many GameObjects are in the Game scene?**
**A.** 47. 35 under Canvas, 12 non-UI. 11 roots.

**Q2. How many are in the Main Menu?**
**A.** 11. 6 under Canvas, 5 non-UI.

**Q3. How many are active at runtime?**
**A.** 47 authored. After `Start()`: 41 activeSelf, 18 active in hierarchy. The first enemy makes it 19. During play, spawned objects change the count.

**Q4. How many objects are inactive in the Game scene file?**
**A.** Four: GameOverPanel, WinPanel, PauseMenuPanel, ShieldEffect. `GameManager.Start()` also hides BossWarning and BossUI, making six inactive roots after Start.

**Q5. How many roots does the Game scene have?**
**A.** 11: Canvas, Main Camera, BackGround, Global Light 2D, Player, EventSystem, PauseManager, BossspawnPoint, PowerUpSpawner, GameManager, EnemySpawner.

**Q6. How many children does Player have?**
**A.** Two: ShieldEffect and Shooting Start.

**Q7. How many objects are under Canvas?**
**A.** 35, including inactive panels and their children.

**Q8. How many prefabs are there?**
**A.** 11 prefab assets, 12 GameObjects because BossShip has a child fire point.

**Q9. Which prefab has two GameObjects?**
**A.** BossShip: BossShip and BossFirePoint.

**Q10. How many scripts are attached in the Game scene?**
**A.** Seven custom script components: PlayerController, PlayerHealth, PlayerShooting, GameManager, EnemySpawner, PowerUpSpawner, PauseMenu. `MainMenu` is only in the menu scene.

**Q11. How many custom tags?**
**A.** Two: Enemy and Boss. Player is built-in.

**Q12. How many scenes are in Build Settings?**
**A.** Two: MainMenu at index 0, Game at index 1. Four `.unity` files exist on disk; the other two are template leftovers.

**Q13. How many sprite files?**
**A.** 15 PNGs.

**Q14. How many audio files?**
**A.** 5 MP3s.

**Q15. How many lines of gameplay code?**
**A.** 773 lines across 13 scripts.

**Q16. Where is the GameManager?**
**A.** Root object at (1.064, −1.752, 0). It has no renderer, so it is invisible.

**Q17. Why are GameManager, EnemySpawner and PowerUpSpawner at the same position?**
**A.** They are logic-only objects with no renderer or collider. Position has no effect. Keeping them together is tidy.

**Q18. Where is the boss in the scene?**
**A.** It is not in the scene. It is a prefab, instantiated at `BossspawnPoint` (−0.08, 8.9, 0) after the 3-second warning.

**Q19. Where is the player?**
**A.** Root at (0, −3, 0), scale 0.1.

**Q20. Where is the fire point?**
**A.** The `Shooting Start` child of Player, local (0, 7.34, 0), scale 10. With the parent's 0.1 scale, its world offset is +0.734 Y. It is at about (0, −2.266) when the player is at (0, −3).

**Q21. Where is the shield effect?**
**A.** Child of Player, local (−0.08, −1.32, 0), scale 1.27, inactive by default.

**Q22. Where is the boss spawn marker?**
**A.** Root Transform `BossspawnPoint` at (−0.08, 8.9, 0). It has no renderer.

**Q23. Where is the score text?**
**A.** Canvas/ScoreText, anchored top-right, anchored position (−108.8, −25).

**Q24. Where is the boss health bar?**
**A.** Canvas/BossUI/BossHealthBar, top-centre, anchored position (−24.8, 550.3).

**Q25. Where is the boss warning?**
**A.** Canvas/BossWarning, top-centre at (0, −270.5), inactive after Start, blinked 5 times when the boss starts.

**Q26. Where is the pause panel?**
**A.** Canvas/PauseMenuPanel, full-screen, inactive by default.

**Q27. How many buttons are in the Game scene?**
**A.** Seven: 2 in GameOverPanel, 2 in WinPanel, 3 in PauseMenuPanel.

**Q28. What does each button call?**
**A.** Restart buttons → `GameManager.RestartGame`; MainMenu buttons → `GameManager.MainMenu`; Resume → `PauseMenu.Resume`.

**Q29. How many objects does the code create at scene load?**
**A.** Zero gameplay objects. The scene is authored. The first enemy is created immediately by the spawner coroutine during Start, so it is effectively created on the first frame.

**Q30. How many objects can be alive at once?**
**A.** Roughly 4 red or 8 purple enemies, 12–13 laser volleys, 3–4 boss bullets, 2 power-ups, 1 boss (2 objects). With multi-shot, the laser count triples. Exact counts depend on timing.

**Q31. How many components are in the Game scene?**
**A.** 136 components in the scene file, including Transform/RectTransform and UI components. The number is a trivia answer; the object count is 47.

**Q32. How many components are in the MainMenu scene?**
**A.** 33.

### A8.2 Locations and coordinates

**Q33. Why is the camera at Z = −10?**
**A.** The camera looks along +Z. Sprites at Z = 0 must be in front of it. Z = −10 is safely inside the near/far range (0.3 to 1000).

**Q34. What is the camera's orthographic size?**
**A.** 5. Visible height = 10 units; visible width = 10 × aspect.

**Q35. What is the player's Z?**
**A.** 0. `MovePosition` receives a `Vector2`, which becomes `Vector3(x, y, 0)`.

**Q36. Why is the background at Z = 0 too?**
**A.** It is drawn behind by Sorting Order −10. The player's order is 1 and the shield's order is 2.

**Q37. Why is the player's scale 0.1?**
**A.** The source sprite is large. A scale of 0.1 makes the ship about one world unit wide. The collider's local size is also multiplied by 0.1.

**Q38. Why is the player collider 17 units tall?**
**A.** That is its local size. World size = 17.35751 × 0.1 = 1.736 units wide and 15.237509 × 0.1 = 1.524 units tall.

**Q39. Why does the fire point local Y = 7.34 put it only 0.734 units above the ship?**
**A.** The child inherits the parent's 0.1 scale. 7.34 × 0.1 = 0.734.

**Q40. Why is the boss fire point at Y = 1.868?**
**A.** Boss stop Y = 5; child local Y = −5.4; boss scale 0.58; 5 − (5.4 × 0.58) = 1.868.

**Q41. Where do enemies spawn?**
**A.** X random in [−7, 7], Y = 6, Z = 0.

**Q42. Where are enemies destroyed?**
**A.** Below Y = −6.

**Q43. Where do power-ups spawn?**
**A.** X random in [−7, 7], Y = 6.

**Q44. Where is the boss after entering?**
**A.** Y = 5, X moving between −5 and +5.

**Q45. Where do boss bullets spawn?**
**A.** At the boss's child fire point, which is about 3.132 units below the boss centre.

**Q46. Where is the main menu logo?**
**A.** Canvas/Logo at (6.1, 256.5).

**Q47. Where are the menu buttons?**
**A.** PlayButton at (−13.1, −92.1), Exit Button at (−13.1, −233).

### A8.3 Code and flow

**Q48. What happens first when the Game scene loads?**
**A.** `Start()` methods run. GameManager resets score/time/UI, PlayerHealth sets 100, spawners start coroutines, PauseMenu hides its panel. The enemy spawner creates one enemy immediately.

**Q49. Who moves the player?**
**A.** `PlayerController.Update` reads the mouse and `FixedUpdate` calls `Rigidbody2D.MovePosition`.

**Q50. Why not move the player in Update?**
**A.** Movement is physics-based; `MovePosition` belongs in `FixedUpdate` to match the physics step and avoid jitter.

**Q51. Who shoots?**
**A.** `PlayerShooting.Update` automatically fires when `Time.time >= nextFireTime`.

**Q52. How often does the player fire?**
**A.** Scene fireRate 0.4 s → 2.5 volleys per second.

**Q53. How many lasers per shot?**
**A.** One normally; three with multi-shot; three damage lasers if damage and multi are both active.

**Q54. Why do the lasers spread?**
**A.** Rotations of −20°, 0°, +20° around Z, plus local-space `Translate`.

**Q55. What happens when a laser hits an enemy?**
**A.** Enemy takes damage; laser is destroyed; if enemy health reaches 0, score is added and the enemy is destroyed.

**Q56. What happens when an enemy reaches the player?**
**A.** Player takes 20 damage unless shielded; enemy is destroyed.

**Q57. What happens when the player reaches 0 health?**
**A.** `PlayerDied()` shows the game-over panel, sets time scale 0, and the player object is destroyed.

**Q58. What happens when score reaches 200?**
**A.** `StartBoss()` stops the enemy spawner, blinks the warning 5 times, shows boss UI, and instantiates the boss.

**Q59. How long is the warning?**
**A.** 5 × (0.3 on + 0.3 off) = 3 seconds.

**Q60. Can the boss spawn twice?**
**A.** No. `bossStarted` becomes true on the first trigger.

**Q61. What if score jumps past 200?**
**A.** The `>=` check still starts the boss once.

**Q62. What if the player never reaches 200?**
**A.** The boss never appears; the game continues with enemies and power-ups indefinitely.

**Q63. How does the boss move?**
**A.** It enters to Y = 5, then moves sideways at 2 units/s, flipping at ±5.

**Q64. How does the boss shoot?**
**A.** A timer with `Time.time`; one bullet every 1.3 seconds after entry.

**Q65. How many hits to kill the boss?**
**A.** 100 normal hits, 34 damage-laser hits, or fewer with multi-shot.

**Q66. What happens when the boss dies?**
**A.** Sound, `BossDefeated()`, win panel, final score, time scale 0, boss destroyed.

**Q67. What happens to enemies when the boss appears?**
**A.** The spawner stops, but existing enemies remain and can still be killed.

**Q68. Do power-ups stop when the boss appears?**
**A.** No. The power-up spawner keeps running.

**Q69. What does the shield do?**
**A.** Ignores all damage for 5 seconds and shows the shield sprite. It does not absorb a limited number of hits; it is time-based.

**Q70. Can the shield stack?**
**A.** No. A new shield restarts the 5-second timer.

**Q71. Can multi-shot stack?**
**A.** No. A new pickup restarts the 8-second timer.

**Q72. Can damage stack?**
**A.** No. A new pickup restarts the 10-second timer.

**Q73. What do health pickups do at full health?**
**A.** Heal is capped at 100; the pickup is consumed with no effect.

**Q74. What does the pause menu do?**
**A.** Escape toggles the panel and sets `Time.timeScale` 0/1.

**Q75. Why do UI buttons still work when paused?**
**A.** `Update` still runs; only scaled time, physics and `WaitForSeconds` are frozen. UI input is not time-scaled.

**Q76. How do you restart?**
**A.** `GameManager.RestartGame` sets time scale 1 and reloads the active scene.

**Q77. How do you return to the menu?**
**A.** `GameManager.MainMenu` sets time scale 1 and loads "MainMenu".

**Q78. What is the win condition?**
**A.** The boss's health reaches 0.

**Q79. What is the lose condition?**
**A.** The player's health reaches 0.

**Q80. Is there a score for killing the boss?**
**A.** No. The score is only from enemies. The win panel shows that score.

### A8.4 Math and "why"

**Q81. Why multiply by `Time.deltaTime`?**
**A.** To make movement per second instead of per frame; frame-rate independent.

**Q82. What is `Time.time`?**
**A.** Seconds since game start, scaled by timeScale. Used for cooldowns.

**Q83. What is `Time.timeScale`?**
**A.** A time multiplier. 0 freezes gameplay and scaled coroutines.

**Q84. Why does the first shot fire immediately?**
**A.** `nextFireTime` starts at 0 and `Time.time` is already greater than 0.

**Q85. Why is `fireRate` 0.4 not 0.4 shots per second?**
**A.** It is the interval in seconds. 1 ÷ 0.4 = 2.5 shots per second.

**Q86. What does `Mathf.Clamp` do?**
**A.** Limits a value to a minimum and maximum. Used to keep the player on screen.

**Q87. What does `Mathf.Sin` do?**
**A.** Returns a value between −1 and 1 for an angle, producing smooth oscillation. Used for the purple enemy's sideways movement.

**Q88. What is the purple enemy's oscillation period?**
**A.** 2π ÷ sideSpeed = 2π ÷ 2 ≈ 3.14 seconds.

**Q89. What is the difference between the two `Random.Range` versions?**
**A.** Float: max inclusive. Int: max exclusive.

**Q90. Why does `Random.Range(0, 2)` return 0 or 1?**
**A.** Integer maximum is exclusive, so 2 is never returned.

**Q91. Why does `Random.Range(0, 4)` give four power-up types?**
**A.** It returns 0, 1, 2, 3, each with 25% probability.

**Q92. What does `Quaternion.identity` mean?**
**A.** No rotation.

**Q93. What does `Quaternion.Euler(0, 0, 20)` mean?**
**A.** Rotate 20 degrees around the Z axis, in the 2D screen plane.

**Q94. Why do diagonal lasers move diagonally if the code says `Vector2.up`?**
**A.** `Translate` uses local space by default, so "up" is rotated with the object.

**Q95. What would `Space.World` do?**
**A.** All three lasers would move straight up, ignoring their rotation.

**Q96. What does `MovePosition` do?**
**A.** Moves a Rigidbody2D to a target during the physics step.

**Q97. What does `ScreenToWorldPoint` do?**
**A.** Converts mouse pixels to world units.

**Q98. Why is the visible width about 17.78 units?**
**A.** Orthographic size 5 → height 10; 16:9 → width 10 × 16/9 ≈ 17.78.

**Q99. Why do the clamps not work on a 4:3 screen?**
**A.** The clamps are fixed at ±8, but 4:3 half-width is about 6.67. The clamp should use the camera aspect.

**Q100. How many boss bullets kill the player?**
**A.** 100 ÷ 20 = 5, unless healed or shielded.

**Q101. How many red enemy kills reach the boss?**
**A.** 200 ÷ 10 = 20.

**Q102. How many purple enemy kills reach the boss?**
**A.** 200 ÷ 20 = 10.

**Q103. How long does the boss take to enter?**
**A.** (8.9 − 5) ÷ 1 = 3.9 seconds.

**Q104. How long does a red enemy live?**
**A.** 12 units ÷ 2 = 6 seconds.

**Q105. How long does a purple enemy live?**
**A.** 12 ÷ 1 = 12 seconds.

**Q106. Why is the enemy X movement not clamped?**
**A.** Sine is bounded between −1 and +1, so X stays within startX ± sideAmount (1 unit).

**Q107. Why is the boss X movement clamped?**
**A.** Direction flips at ±5; it is not a clamp, but it keeps the boss in a fixed patrol range.

**Q108. Does `Time.time` stop when the game is paused?**
**A.** Yes. It is scaled time, so it stops at timeScale 0.

**Q109. Does `Update` stop when paused?**
**A.** No. `Update` still runs, but `Time.deltaTime` is 0 and `Time.time` is frozen. Physics and scaled coroutines stop.

**Q110. Does `WaitForSeconds` work when paused?**
**A.** Yes, but it does not advance until timeScale is greater than 0.

### A8.5 "What if" questions

**Q111. What if you delete the GameManager object?**
**A.** Enemy death, player death and boss death have no manager to call; score and end panels stop working; NullReferenceExceptions occur. The game breaks.

**Q112. What if you delete the EventSystem?**
**A.** UI buttons stop receiving clicks; the keyboard pause may still work.

**Q113. What if you delete the Canvas?**
**A.** No UI is visible, but the game logic can still run. Score and health still update in code but cannot be seen.

**Q114. What if you change the Player tag?**
**A.** Enemies, boss bullets and power-ups no longer detect the player; the player stops taking damage and collecting pickups.

**Q115. What if you change the Enemy tag?**
**A.** Player lasers no longer damage enemies. Enemies still damage the player.

**Q116. What if you change the Boss tag?**
**A.** Lasers pass through the boss; the boss cannot be killed. The game cannot be won.

**Q117. What if you remove the Rigidbody2D from the player?**
**A.** `MovePosition` has no body to move; the player controller throws a NullReferenceException in `FixedUpdate`. Also, trigger events need a Rigidbody2D somewhere in the pair.

**Q118. What if you remove the Rigidbody2D from an enemy?**
**A.** The player has a Rigidbody2D, so trigger events can still occur between the player and the enemy. But the enemy code itself does not need a Rigidbody2D for movement. The prefab keeps one for reliable trigger detection.

**Q119. What if you make the player's collider a trigger?**
**A.** Trigger events still occur because the player is also a trigger; the player would no longer physically block anything, which it already does not. The code would still work, but the physics setup would be less conventional.

**Q120. What if you set `Time.timeScale = 0` at start?**
**A.** `GameManager.Start` sets it to 1, so the game runs. If another script set it to 0 after Start, movement and physics would freeze; UI would still work.

**Q121. What if `bossScore` is 0?**
**A.** The boss does not start at scene load because `AddScore` is only called on an enemy death. The first kill starts the boss.

**Q122. What if `bossScore` is 1000?**
**A.** The boss does not appear until 1000 score. With only 10/20 points per enemy, that is a long game.

**Q123. What if the boss prefab reference is missing?**
**A.** `Instantiate(boss, ...)` throws; the boss warning plays, the spawner stops, but no boss appears. The game cannot be won.

**Q124. What if `explosionSound` is null?**
**A.** `PlayClipAtPoint(null, ...)` logs an error or plays nothing; the enemy still dies. It is not a gameplay blocker.

**Q125. What if the audio source is missing on the player?**
**A.** `PlayerShooting.Start` gets null, and `PlayOneShot` throws every time it fires. The project assigns an AudioSource.

**Q126. What if two enemies die in the same frame at score 200?**
**A.** The first `AddScore` starts the boss coroutine and sets `bossStarted` before yielding; the second sees `bossStarted` true. One boss.

**Q127. What if the player dies during the warning?**
**A.** `PlayerDied` sets time scale 0. The warning coroutine freezes because `WaitForSeconds` is scaled time; the boss is not instantiated while the game-over panel is up. The game is over.

**Q128. What if the player and boss die on the same frame?**
**A.** Whichever method runs first sets `gameEnded`; the other returns. There is no priority rule. One end panel is shown.

**Q129. What if the player is shielded and touches an enemy?**
**A.** `TakeDamage` returns without damage; the enemy still destroys itself. The shield is not consumed; it expires by time.

**Q130. What if the player collects a shield while already shielded?**
**A.** The old coroutine is stopped and a new 5-second timer starts. The effect stays visible.

**Q131. What if the player has multi-shot and collects damage?**
**A.** Both flags are true. The code chooses the damage laser and the multi branch fires three of them. Three damage lasers.

**Q132. What if the player has damage and collects multi-shot?**
**A.** Same result: damage is checked first, multi branch fires three damage lasers.

**Q133. What if damage expires while multi is active?**
**A.** `damageActive` becomes false; `multiActive` is still true, so the player returns to three normal multi lasers.

**Q134. What if the player never moves the mouse?**
**A.** The ship stays at the last `mousePosition`. If the mouse has never moved, the default `(0,0)` can pull the ship to the world origin on a FixedUpdate. This is the no-mouse edge case.

**Q135. What if the game runs at 30 FPS instead of 60?**
**A.** `deltaTime` is larger, so movement per frame is larger, but movement per second is the same. Cooldowns use `Time.time`, so firing rate is unchanged.

**Q136. What if the game runs at 120 FPS?**
**A.** Same behaviour; smaller movement per frame. Timers stay in seconds.

**Q137. What if the player pauses during the boss warning?**
**A.** The warning coroutine freezes in its current on/off state. Resuming continues the remaining waits. The total 3 seconds of game time is preserved.

**Q138. What if the player pauses during a shield?**
**A.** The shield timer freezes; the shield lasts 5 seconds of game time, not 5 seconds of real time.

**Q139. What if the player restarts after winning?**
**A.** The scene reloads with time scale 1, score 0, health 100, no boss, and fresh spawners. All runtime state is gone.

**Q140. What if the menu scene is not first in Build Settings?**
**A.** The game still loads by scene name, but the built game would start in a different scene. The intended first scene is MainMenu.

**Q141. What if the Game scene is not in Build Settings?**
**A.** `SceneManager.LoadScene("Game")` fails at runtime; the menu button cannot load the game.

### A8.6 Psycho examiner questions

These are the questions designed to make you panic. The answers are short on purpose.

**P1. "You said 47 objects. Prove it without counting one by one."**
Open the scene, count 11 roots, expand Canvas (35), add 12 non-UI. 35 + 12 = 47. Or count the 12 non-UI and the Canvas subtree.

**P2. "How many objects are visible on the first frame?"**
18 active in hierarchy plus the first enemy = 19. The other 29 objects are inside switched-off UI panels or the shield effect. "Visible" is not the same as "present".

**P3. "How many objects did you create?"**
At scene load, zero gameplay objects. The scene is authored. The spawner creates one enemy immediately, then one every 1.5 s; shooting creates lasers; power-ups every 5–12 s; boss and bullets later. No fixed total.

**P4. "Where is the 48th object?"**
There is no 48th authored object. In play, spawned objects can make the count 48, 49, 50 and so on. The scene count is fixed; the live count is not.

**P5. "Your collider is 17 units tall. The screen is 10. Explain."**
The collider is 17.35751 in local space. The player's scale is 0.1, so the world collider is 1.524 units tall. The screen is 10 world units tall.

**P6. "Why is the score 200 in the Inspector but 0 in the game?"**
The scene serialized 200, but `GameManager.Start()` resets it to 0. The Inspector shows the serialized value before play.

**P7. "Why is the boss threshold 500 in code but 200 in the game?"**
The scene value overrides the script default. The script default is only for a newly added component; the saved scene value is 200.

**P8. "Why is the player's health 0 in the Inspector?"**
The serialized value is 0, but `PlayerHealth.Start()` sets it to 100. The runtime value is 100.

**P9. "If you renamed the script file, why did the player still shoot?"**
Unity links components through the `.meta` GUID, not the file name. The file and folder were renamed together with their `.meta` files kept, so every reference still points at the same script.

**P10. "What happens if the boss touches the player?"**
Nothing. No contact-damage code on the boss. Only bullets and enemy contacts damage the player.

**P11. "What happens if the player has no mouse?"**
No crash because of the null guard, but `mousePosition` stays (0,0) and the ship can move to the origin on the next FixedUpdate. The intended fix is to initialise it to the player's position.

**P12. "What happens at 4:3?"**
The X clamp ±8 is wider than the visible half-width 6.67, so the ship can leave the screen. The clamp should use camera aspect.

**P13. "What happens if you pause after winning?"**
The pause script does not check game end, so Escape can set time scale 0 and then 1; the game can move behind the win panel. It is a logic flaw.

**P14. "What happens if you kill the boss during its entry?"**
The boss is damageable immediately; if it dies before Y = 5, `BossDefeated` still runs and the player wins. The win logic does not require the boss to finish entering.

**P15. "What happens if the player and boss die in the same frame?"**
A race: whichever end method runs first sets `gameEnded`; the other returns. One panel appears. There is no tie-breaker.

**P16. "How can the purple enemy move sideways if its script only subtracts Y?"**
The script also sets X with `Mathf.Sin`. It is not only subtracting Y; the sideways branch runs for the purple prefab.

**P17. "How can the laser move diagonally if `Vector2.up` is straight up?"**
`Translate` is local space; the object's rotation turns local up into a diagonal.

**P18. "What if you set `Space.World`?"**
All lasers move straight up; multi-shot stops spreading.

**P19. "What is the exact boss fire point Y?"**
5 − (5.4 × 0.58) = 1.868 world units.

**P20. "How many boss bullets are on screen at once?"**
5-second life ÷ 1.3-second fire interval ≈ 3.8, so 3 or 4.

**P21. "How many lasers are off-screen but still alive?"**
A laser crosses the 10-unit screen in about 1 second at speed 10, but lives 5 seconds. Most of its lifetime is off-screen. At 2.5 shots/s, about 12–13 normal lasers are alive, and many are above the screen. This is why laser count is not the same as visible lasers.

**P22. "Why not destroy lasers when they leave the screen?"**
The simple version uses a 5-second timeout. Destroying above Y = 6 would reduce object count. It is an optimisation, not a correctness requirement.

**P23. "What is the maximum number of enemies if every spawn is red?"**
4. If every spawn is purple, 8. Mixed average ~6.

**P24. "If the player has multi-shot, how many lasers can exist at once?"**
3 per volley × 12.5 volleys ≈ 36–39.

**P25. "What if the power-up spawner's minDelay is greater than maxDelay?"**
`Random.Range` still returns a number between them, but the range is inverted; Unity's float Range handles min/max by swapping? Do not rely on it. Set min < max.

**P26. "What if the player collects a health power-up at 100 health?"**
Heal clamps at 100; the pickup disappears with no benefit.

**P27. "What if the player collects a shield at 1 health?"**
The shield prevents damage for 5 seconds, but it does not heal. At 1 health, any hit after the shield expires kills.

**P28. "What if an enemy is destroyed below the screen?"**
No score. Score is only added in `Die()`, which is called by laser damage, not by the destroy-below-screen path.

**P29. "What if a laser hits two enemies in one frame?"**
It cannot; the first hit destroys the laser. `Destroy` is deferred, but the code destroys the laser on the first valid hit, so it does not intentionally pierce.

**P30. "What if the boss reaches the player's Y?"**
It can overlap because both colliders are triggers/non-blocking, but there is no contact damage. The player can fly through the boss.

**P31. "Does the boss have gravity?"**
No effective gravity. Its Rigidbody2D is Kinematic, so gravityScale is ignored. The code moves it with `Translate`.

**P32. "Does the player have gravity?"**
No. It is a Dynamic Rigidbody2D with gravityScale 0.

**P33. "Do enemies have gravity?"**
No effective gravity. They are Kinematic and moved by code.

**P34. "Why do the prefabs say gravityScale = 1 if they do not fall?"**
Because the body type is Kinematic; kinematic bodies ignore gravity. The value is irrelevant unless the body type is changed to Dynamic.

**P35. "What is the difference between a trigger and a collision?"**
A trigger reports overlap without physical blocking; a collision reports a solid contact with physics response. This game uses triggers for all hits.

**P36. "What is the difference between a tag and a layer?"**
A tag is a name used by code; a layer is a physics/render category used by the collision matrix and masks. This game uses tags for identification and default layers.

**P37. "Why does the player need a Rigidbody2D if it is moved by script?"**
`MovePosition` is a Rigidbody2D method, and trigger events are reliable when a Rigidbody2D is involved. It also gives the player a physics body for 2D collision detection.

**P38. "Why do the enemies need Rigidbody2D?"**
The player already has one, which is enough for trigger detection, but the prefabs include Kinematic bodies so the trigger setup is explicit and consistent. The script moves the Transform, not the body.

**P39. "What happens if you delete the PauseManager?"**
Escape no longer pauses. The pause panel cannot open. The game still runs.

**P40. "What happens if you delete the EventSystem?"**
All UI buttons stop working. The keyboard pause still works because it does not use the EventSystem.

**P41. "What happens if you delete the BossWarning object?"**
`GameManager.Start()` calls `bossWarning.SetActive(false)` and would throw a NullReferenceException. The game would break before play.

**P42. "What happens if you delete the ScoreText?"**
`scoreText.text` throws in Start/AddScore. The game breaks.

**P43. "What happens if you delete the ShieldEffect?"**
`shieldEffect.SetActive` in PlayerHealth throws. The player cannot start correctly.

**P44. "What happens if you delete the Background?"**
The game is still playable; the camera's clear colour is shown behind the sprites.

**P45. "What happens if you move the camera?"**
The view changes. The player clamps are world coordinates, so the ship may leave the visible area. The UI is a screen overlay, so it stays on screen.

**P46. "What happens if you change orthographic size to 10?"**
You see twice as much world; the player clamp is now well inside the view, so the ship cannot reach the screen edge.

**P47. "What happens if you set the camera to perspective?"**
The 2D layout still renders, but sprite sizes change with distance and the mouse-to-world mapping is different. The game is designed for orthographic.

**P48. "What is the product name?"**
ORBIT BLAZE.

**P49. "What is the company name?"**
DefaultCompany (the Unity default).

**P50. "What is the default resolution?"**
1920 × 1080, fullscreen.

**P51. "What is the first scene in the build?"**
MainMenu, build index 0. Game is index 1.

**P52. "How does the menu open the game?"**
`MainMenu.Play()` calls `SceneManager.LoadScene("Game")`.

**P53. "Why does Exit do nothing in the Editor?"**
`Application.Quit()` is ignored in the Editor; it works in a built player.

**P54. "Why is there no music in the Game scene?"**
The music object is only in the MainMenu scene and is not marked DontDestroyOnLoad. It is destroyed on scene change. The Game scene has sound effects only.

**P55. "Why does the menu music loop?"**
The AudioSource on GameMusic has loop enabled and volume 0.2.

**P56. "What is the font?"**
TextMeshPro (TMP) text components. The project uses the default TMP font asset.

**P57. "Why use TextMeshPro instead of UI Text?"**
Sharper text, better scaling, and the project template already uses it.

**P58. "Why is there a Global Light 2D?"**
The project uses URP 2D; the light provides the 2D lighting setup. The visible result depends on the sprite materials.

**P59. "Why no Animator?"**
Movement and effects are done with transforms, sprites and sound. No frame animations are required.

**P60. "Why no particle system?"**
The explosion is sound plus destruction. A particle effect is optional polish.

---

## A9. 90-second demo script

Use this if the examiner says "show me the game".

1. Open `MainMenu`. Say: "This scene has 11 objects: Canvas, 3 UI children, background, camera, manager, EventSystem and music."
2. Press Play. Say: "The Play button calls `MainMenu.Play`, which loads the Game scene."
3. In the Game scene, stop and show the Hierarchy. Say: "47 objects: 35 under Canvas, 12 gameplay. The GameManager, EnemySpawner and PowerUpSpawner are the invisible logic objects at (1.064, −1.752, 0)."
4. Select Player. Show the three scripts and say: "PlayerController moves with the mouse, PlayerHealth manages 100 HP and shield, PlayerShooting fires every 0.4 s."
5. Show GameManager in the Inspector. Say: "The script default bossScore is 500, but the scene value is 200, so the boss comes at 200."
6. Play. Move the mouse, let the ship shoot. Say: "The first shot is immediate because nextFireTime starts at 0."
7. Kill enemies until 200. Say: "20 red kills or 10 purple kills; red is 10 points, purple is 20."
8. When the warning blinks, say: "Five on/off pairs at 0.3 seconds each, so 3 seconds. The enemy spawner has stopped; the power-up spawner has not."
9. When the boss arrives, say: "It enters from 8.9 to 5 at 1 unit per second, so 3.9 seconds. It has 100 HP and fires every 1.3 seconds."
10. Press Escape. Say: "Time scale 0 freezes gameplay but not UI. Resume sets it back to 1."
11. Kill the boss. Say: "BossDefeated shows the win panel, final score, and time scale 0. Restart reloads the scene."
12. If asked about the background: "The old background was replaced with this dark green/orange nebula. Gameplay is unchanged."

---

## A10. Space Shooter flashcards

Memorize these one-line facts:

- Game scene: **47** objects; menu: **11**.
- Canvas: **35** game / **6** menu.
- Prefabs: **11** assets / **12** objects.
- Scripts: **13** / **773** lines.
- PNG: **15**; MP3: **5**.
- Build scenes: **2**; scene files on disk: **4**.
- Tags: **2** custom (Enemy, Boss) + built-in Player.
- Player: **100 HP**, **5** bullet hits, shield **5 s**.
- Boss: **100 HP**, stop Y **5**, entry **3.9 s**, fire every **1.3 s**, patrol ±**5**.
- Boss trigger: **200** score.
- Warning: **5** blinks × **0.6** s = **3 s**.
- Fire interval: **0.4 s** → **2.5** volleys/s.
- Multi-shot: **3** lasers at **±20°**, **8 s**.
- Damage boost: **10 s**, damage **3**.
- Enemy spawn: **1.5 s**, X **−7..7**, Y **6**.
- Power-up: **5–12 s**, four types, **25%** each.
- Player clamp: **±8 X**, **±4 Y**.
- Camera: orthographic **5**, at Z **−10**.
- Player scale **0.1**; collider world **1.736 × 1.524**.
- Fire point world Y **−2.266**.
- Background sorting **−10**; player **1**; shield **2**.
- Boss bullet: **20** damage, **5** speed.
- Win: boss dead. Lose: player dead.
