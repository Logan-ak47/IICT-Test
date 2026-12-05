# Token Rush

A small timed collection game made in Unity: collect all **5 tokens in 30 seconds**.

Built for the *Junior Game Development Faculty* screening task (**Option B: Mini Gameplay Loop**). The task covered a playable loop, one measured improvement, and one documented bug fix.

## Submission contents
| Item | Where |
|---|---|
| Playable build (Windows .exe) | [Releases](../../releases): download `TokenRush-Windows.zip` |
| Source code | This repository (`Assets/Scripts/`) |
| Explanation document | [Docs/Explanation.md](Docs/Explanation.md) |
| Walkthrough video | Shared with the submission |
| Unity version, controls, run steps | Below |

## Requirements
- **Unity 6000.3.25f1** (Unity 6.3)
- Universal Render Pipeline, Input System package (both already set up in the project)

## Controls
| Action  | Input |
|---------|-------|
| Move    | WASD / Arrow keys / Gamepad left stick |
| Restart | **R** (any time) or the **Restart** button on the end screen |

## How to run
**Playable build (Windows 10/11, 64-bit):**
1. Download `TokenRush-Windows.zip` from [Releases](../../releases) and extract it.
2. Run `TokenRush.exe`. Keep all extracted files together; nothing needs installing.

**From source:**
1. Clone the repository and open the folder in Unity Hub with Unity 6000.3.25f1.
2. Open `Assets/Scenes/TokenRush.unity` and press **Play**.

## How it works
| Script | Responsibility |
|---|---|
| [`GameManager`](Assets/Scripts/GameManager.cs) | Single source of truth: game state (`Playing / Won / Lost`), score, timer, win/loss and `Restart()`. Raises `ScoreChanged` / `StateChanged` events. |
| [`PlayerController`](Assets/Scripts/PlayerController.cs) | Reads the `Player/Move` input action in `Update` and moves the Rigidbody in `FixedUpdate`. |
| [`Token`](Assets/Scripts/Token.cs) | On trigger with the player, asks the GameManager to count it, then hides itself. A `collected` flag means it can never count twice. |
| [`HUD`](Assets/Scripts/HUD.cs) | Score, timer and win/lose panel. Updates through events instead of every frame. |

Restart resets the player, tokens, score and timer in place, without reloading the scene.

## Improvement: event-driven HUD
The first HUD polled the GameManager and rebuilt its strings **every frame**, which allocated garbage on every frame even when nothing had changed. It now listens to `ScoreChanged` and `StateChanged`, and it updates the timer text only when the shown second changes. I verified the change in the Unity Profiler (`HUD.Update`, GC Alloc column): it went from allocating every frame to no allocation on most frames. The walkthrough video shows this before and after.

## Bug fix: timer kept running after a win
After all 5 tokens were collected, the timer kept counting down, and at 0 the win turned into "TIME'S UP!". The fix guards the timer with the game state, so the timer only runs while `State == Playing`:
```csharp
if (State != GameState.Playing) return;
```

Full details (how to reproduce it, the cause, the fix and how it was tested) are in [Docs/Explanation.md](Docs/Explanation.md).

## Project structure
```
Assets/
  Scenes/TokenRush.unity    the game scene
  Scripts/                  GameManager, PlayerController, Token, HUD
  Materials/                placeholder colours
  InputSystem_Actions.inputactions
Docs/
  Explanation.md            design & code breakdown
```

## AI disclosure
Claude (AI assistant) was used to help scaffold the C# scripts. The game design, architecture and technical decisions are my own. No third-party code or assets were used; the game uses only Unity primitives, the built-in font and official Unity packages.
