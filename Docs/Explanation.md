# Token Rush – Design & Code Breakdown

**Unity 6000.3.25f1** · URP · Input System · Windows build: `TokenRush.exe`

## 1. What I built & how to play
A single-scene timed challenge (Option B). The player (blue capsule) moves around a walled arena and must collect **5 spinning tokens within 30 seconds**.
- The HUD shows **Tokens: x / 5** and **Time: N**.
- Collecting all 5 tokens shows **YOU WIN!**. Running out of time shows **TIME'S UP!**.
- **Restart** (button or R key) resets the player position, tokens, score and timer without reloading the scene.

Controls: WASD / arrows / gamepad stick to move, R to restart.

## 2. How the scripts work
Each script has one job, and **GameManager** is the single source of truth.

| Script | Responsibility |
|---|---|
| `GameManager` | Holds `State` (Playing / Won / Lost), `Score` and `TimeRemaining`. Ticks the timer, decides win/loss, and handles `Restart()`. Raises `ScoreChanged` and `StateChanged` events. |
| `PlayerController` | Reads the `Player/Move` input action in `Update` and applies Rigidbody velocity in `FixedUpdate` (input and physics kept separate). Has `ResetToStart()` and `SetCanMove()`. |
| `Token` | On `OnTriggerEnter` with the Player tag, calls `GameManager.TryCollect()`. If accepted, it marks itself `collected` and deactivates. Has `ResetToken()`. |
| `HUD` | Displays score, time and the end panel, and wires up the Restart button. |

**Game flow:** `Restart()` → state = Playing → the timer counts down in `Update` → a token calls `TryCollect()` and the score goes up → at 5 tokens `EndGame(Won)`, or at 0 seconds `EndGame(Lost)` → the player is frozen and the end panel is shown → R or the button calls `Restart()`.

**Counting each token once:** each token has a `collected` flag and is disabled after pickup, and `TryCollect()` only accepts pickups while the state is `Playing`.

## 3. Improvement – event-driven HUD (less per-frame work)
**Before:** `HUD.Update()` polled the GameManager **every frame** and rebuilt both strings (`"Tokens: " + score + ...`, `"Time: " + seconds`). That runs about 60 times a second even though the values rarely change, and each rebuild allocates new strings, which creates garbage for the GC.

**After:**
- The HUD subscribes to `GameManager.ScoreChanged` and `StateChanged`, so the score and end panel update **only when something actually changes**.
- The timer text updates only when the **displayed whole second changes** (once per second instead of every frame).

**Why:** it's less wasted work, it removes the per-frame GC allocations, and the UI no longer needs to know *when* to check, because the GameManager tells it. That is cleaner separation of game logic and presentation.

**How I verified it:** in the Unity Profiler (CPU Usage → Hierarchy, `HUD.Update`, **GC Alloc** column) during gameplay. The walkthrough video shows this live, before and after the change:

| | HUD.Update work | Text rebuilds per second |
|---|---|---|
| Before (polling) | allocates every frame | ~60 (every frame) |
| After (events) | no allocation on most frames | 1 (timer) + only on pickup / game end |

I also played through to confirm the score, timer, win/lose panel and restart all behave exactly as before.

## 4. Bug fixed – timer kept running after a win
**Reproduce (before fix):** collect all 5 tokens with time left. "YOU WIN!" appears, but the timer keeps counting down. When it reaches 0, the screen changes to **"TIME'S UP!"**, so a win turns into a loss.

**Cause:** `GameManager.Update()` always subtracted `Time.deltaTime` and checked `TimeRemaining <= 0`, no matter what the game state was. Ending the game only changed the state; it never stopped the timer.

**Fix:** guard the timer with the state:
```csharp
if (State != GameState.Playing) return;   // timer only runs while playing
```
I applied the same guard in `TryCollect()`, so pickups only count while playing.

**Test:**
1. Win with time left and wait more than 30 s. It stays "YOU WIN!" and the timer stays frozen.
2. Let time run out. "TIME'S UP!" appears, and the player can't move or collect.
3. Press R after each case. Everything resets correctly, and the bug does not come back on the second run.

## 5. AI disclosure
Claude (AI assistant) was used to help scaffold the C# scripts. The game design, architecture and technical decisions are my own. No third-party code or assets were used.
