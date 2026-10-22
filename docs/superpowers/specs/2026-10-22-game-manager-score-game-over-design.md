# GameManager + Score + Game Over — Design

Date: 2026-10-22
Feature: GameManager, Score, Game Over

## Intent & Why

Complete the round lifecycle that the core gameplay already supports: the
car drifts on an endless track, and `PlayerCarController` already raises
`FellOutOfTrack` when it falls. What is missing is the layer that turns
that event into a finished round — tracking how far the player traveled as
a score, showing a Game Over screen, letting them restart, and remembering
their best score. Main menu navigation is deliberately deferred.

## Goals

- `GameManager` orchestrates round state (`Playing` / `GameOver`) and
  subscribes to `PlayerCarController.FellOutOfTrack`.
- `ScoreTracker` accumulates distance traveled (horizontal path length)
  while playing and exposes the current score.
- Game Over UI panel shows final score, high score, a functional Restart
  button, and a Main Menu button (placeholder for now).
- In-game HUD shows the current score during play.
- High score persisted in `PlayerPrefs` under key `"HighScore"`.
- Restart reloads the active scene.

## Non-Goals

- Main menu functionality (deferred to a later feature).
- Cosmetic car selection.
- Audio feedback (separate feature).
- Leaderboard (nice-to-have, deferred).
- Pause.

## Constraints

- Unity 6 (6000.x), URP, WebGL target.
- Namespaces follow `DriftMaster.*` under `Assets/Scripts/`.
- Prefer serialized Inspector references; avoid `FindObjectOfType` where
  a reference can be wired.
- Reuse existing hooks: `PlayerCarController.FellOutOfTrack`,
  `PlayerCarController.GroundedChanged`.
- Scene reload via `UnityEngine.SceneManagement.SceneManager`.

## Parts

### GameManager (`DriftMaster.Game`)

- MonoBehaviour placed in the scene (scene-scoped; restart recreates it).
- Serialized references: `player` (`PlayerCarController`), `scoreTracker`
  (`ScoreTracker`), `scoreHud` (`ScoreHud`), `gameOverUi` (`GameOverUi`).
- State enum `RoundState { Playing, GameOver }`, initial `Playing`.
- `Awake`/`OnEnable`: subscribe to `player.FellOutOfTrack`.
- On fell: set state `GameOver`, call `scoreTracker.Stop()`, read
  `scoreTracker.CurrentScore`, update high score if greater, persist via
  `PlayerPrefs`, show `gameOverUi`.
- `Restart()`: `SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex)`.
- `MainMenu()`: placeholder (e.g. `Debug.Log` or no-op) — deferred.

### ScoreTracker (`DriftMaster.Scoring`)

- Component referencing the player `Transform` (or `PlayerCarController`).
- Accumulates horizontal distance moved per frame while `IsTracking` is true.
- `StartTracking()` / `Stop()`; `CurrentScore` (float, internal) and an
  int-friendly value for display.
- Reset is implicit via scene reload.

### GameOverUi (`DriftMaster.UI`)

- Canvas panel with serialized `finalScoreText`, `highScoreText`,
  `restartButton`, `mainMenuButton`.
- `Show(float finalScore, int highScore)` / `Hide()`.
- Restart button `onClick` -> `GameManager.Restart`.
- Main menu button `onClick` -> `GameManager.MainMenu` (placeholder).

### ScoreHud (`DriftMaster.UI`)

- Canvas text showing current score during play; hidden/ignored on game over.

## Data Flow

1. Play: `ScoreTracker` accumulates horizontal distance each frame while
   `GameManager.State == Playing`.
2. Fall: `PlayerCarController.FreezeAtFallLimit()` sets `HasFallen` and
   invokes `FellOutOfTrack`.
3. `GameManager.OnFell`: state -> `GameOver`; `ScoreTracker.Stop()`;
   update high score in `PlayerPrefs` if current > high; `GameOverUi.Show`.
4. Restart button -> `GameManager.Restart` -> scene reload -> fresh round.

## Acceptance Criteria

- During play, the score HUD increases as the car travels.
- On fall, the Game Over panel appears, score tracking stops, and final
  score + high score are displayed.
- Restart button reloads the scene and a new round starts with score 0.
- High score persists across restarts and application restarts.
- Main Menu button is present and does not crash (may be a no-op).
- Compilation clean (`unity_get_compilation_errors`).

## Builder Decisions (minor)

- Distance accumulation uses horizontal transform-position deltas to avoid
  physics jitter (vs. integrating Rigidbody velocity).
- Score is stored as float internally and displayed as int (meters).
- `ScoreTracker` is a separate component per SRP; may be merged into
  `GameManager` if simpler, but keep the public interface
  (`CurrentScore`, `StartTracking`, `Stop`).
- High score key `"HighScore"`; stored as int via `PlayerPrefs.SetInt`.
- UI uses `UnityEngine.UI.Text` (or TMP if available) — builder picks based
  on project packages; Text is the safe default.
- `GameManager` is scene-scoped (not `DontDestroyOnLoad`) since restart
  reloads the scene.
- Game Over UI hidden by default in scene; shown via `SetActive(true)` or
  CanvasGroup — builder's call.
Ruling: Spec created; implementation deferred to plan.<|end|><|start|><|start|>assistant to=write<|channel|>analysis <|constrain|>xml<|message|><rfl:parameter name="content">
# GameManager + Score + Game Over — Design

Date: 2026-10-22
Feature: GameManager, Score, Game Over

## Intent & Why

Complete the round lifecycle that the core gameplay already supports: the
car drifts on an endless track, and `PlayerCarController` already raises
`FellOutOfTrack` when it falls. What is missing is the layer that turns
that event into a finished round — tracking how far the player traveled as
a score, showing a Game Over screen, letting them restart, and remembering
their best score. Main menu navigation is deliberately deferred.

## Goals

- `GameManager` orchestrates round state (`Playing` / `GameOver`) and
  subscribes to `PlayerCarController.FellOutOfTrack`.
- `ScoreTracker` accumulates distance traveled (horizontal path length)
  while playing and exposes the current score.
- Game Over UI panel shows final score, high score, a functional Restart
  button, and a Main Menu button (placeholder for now).
- In-game HUD shows the current score during play.
- High score persisted in `PlayerPrefs` under key `"HighScore"`.
- Restart reloads the active scene.

## Non-Goals

- Main menu functionality (deferred to a later feature).
- Cosmetic car selection.
- Audio feedback (separate feature).
- Leaderboard (nice-to-have, deferred).
- Pause.

## Constraints

- Unity 6 (6000.x), URP, WebGL target.
- Namespaces follow `DriftMaster.*` under `Assets/Scripts/`.
- Prefer serialized Inspector references; avoid `FindObjectOfType` where
  a reference can be wired.
- Reuse existing hooks: `PlayerCarController.FellOutOfTrack`,
  `PlayerCarController.GroundedChanged`.
- Scene reload via `UnityEngine.SceneManagement.SceneManager`.

## Parts

### GameManager (`DriftMaster.Game`)

- MonoBehaviour placed in the scene (scene-scoped; restart recreates it).
- Serialized references: `player` (`PlayerCarController`), `scoreTracker`
  (`ScoreTracker`), `scoreHud` (`ScoreHud`), `gameOverUi` (`GameOverUi`).
- State enum `RoundState { Playing, GameOver }`, initial `Playing`.
- `Awake`/`OnEnable`: subscribe to `player.FellOutOfTrack`.
- On fell: set state `GameOver`, call `scoreTracker.Stop()`, read
  `scoreTracker.CurrentScore`, update high score if greater, persist via
  `PlayerPrefs`, show `gameOverUi`.
- `Restart()`: `SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex)`.
- `MainMenu()`: placeholder (e.g. `Debug.Log` or no-op) — deferred.

### ScoreTracker (`DriftMaster.Scoring`)

- Component referencing the player `Transform` (or `PlayerCarController`).
- Accumulates horizontal distance moved per frame while `IsTracking` is true.
- `StartTracking()` / `Stop()`; `CurrentScore` (float, internal) and an
  int-friendly value for display.
- Reset is implicit via scene reload.

### GameOverUi (`DriftMaster.UI`)

- Canvas panel with serialized `finalScoreText`, `highScoreText`,
  `restartButton`, `mainMenuButton`.
- `Show(float finalScore, int highScore)` / `Hide()`.
- Restart button `onClick` -> `GameManager.Restart`.
- Main menu button `onClick` -> `GameManager.MainMenu` (placeholder).

### ScoreHud (`DriftMaster.UI`)

- Canvas text showing current score during play; hidden/ignored on game over.

## Data Flow

1. Play: `ScoreTracker` accumulates horizontal distance each frame while
   `GameManager.State == Playing`.
2. Fall: `PlayerCarController.FreezeAtFallLimit()` sets `HasFallen` and
   invokes `FellOutOfTrack`.
3. `GameManager.OnFell`: state -> `GameOver`; `ScoreTracker.Stop()`;
   update high score in `PlayerPrefs` if current > high; `GameOverUi.Show`.
4. Restart button -> `GameManager.Restart` -> scene reload -> fresh round.

## Acceptance Criteria

- During play, the score HUD increases as the car travels.
- On fall, the Game Over panel appears, score tracking stops, and final
  score + high score are displayed.
- Restart button reloads the scene and a new round starts with score 0.
- High score persists across restarts and application restarts.
- Main Menu button is present and does not crash (may be a no-op).
- Compilation clean (`unity_get_compilation_errors`).

## Builder Decisions (minor)

- Distance accumulation uses horizontal transform-position deltas to avoid
  physics jitter (vs. integrating Rigidbody velocity).
- Score is stored as float internally and displayed as int (meters).
- `ScoreTracker` is a separate component per SRP; may be merged into
  `GameManager` if simpler, but keep the public interface
  (`CurrentScore`, `StartTracking`, `Stop`).
- High score key `"HighScore"`; stored as int via `PlayerPrefs.SetInt`.
- UI uses `UnityEngine.UI.Text` (or TMP if available) — builder picks based
  on project packages; Text is the safe default.
- `GameManager` is scene-scoped (not `DontDestroyOnLoad`) since restart
  reloads the scene.
- Game Over UI hidden by default in scene; shown via `SetActive(true)` or
  CanvasGroup — builder's call.
Ruling: Spec created; implementation deferred to plan.