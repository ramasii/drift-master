# GameManager + Score + Game Over Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox syntax for tracking.

**Goal:** Turn PlayerCarController.FellOutOfTrack into a finished round: track horizontal distance as score, show Game Over UI with final/high score, restart via scene reload, persist best score in PlayerPrefs.

**Architecture:** Four small MonoBehaviours. ScoreTracker accumulates horizontal transform deltas while tracking. GameManager (scene-scoped) owns round state, subscribes to the fall event, updates high score, and drives the two UI components. ScoreHud and GameOverUi are thin view components bound by GameManager. All references are serialized Inspector fields; no FindObjectOfType.

**Tech Stack:** Unity 6 (6000.6.0f1), URP, com.unity.ugui (UnityEngine.UI.Text/Button), com.unity.inputsystem, UnityEngine.SceneManagement.

**Spec:** docs/superpowers/specs/2026-10-22-game-manager-score-game-over-design.md

## Global Constraints

- Unity 6 (6000.x), URP, WebGL target.
- Namespaces follow DriftMaster.* under Assets/Scripts/: DriftMaster.Game, DriftMaster.Scoring, DriftMaster.UI.
- Prefer serialized Inspector references; avoid FindObjectOfType.
- Reuse PlayerCarController.FellOutOfTrack (and GroundedChanged if needed).
- Scene reload via UnityEngine.SceneManagement.SceneManager.
- High score key "HighScore"; stored as int via PlayerPrefs.SetInt + PlayerPrefs.Save().
- UI uses UnityEngine.UI.Text (no TMP package installed).
- GameManager is scene-scoped (not DontDestroyOnLoad).

## Review Focus

- FellOutOfTrack must fire only once per fall (FreezeAtFallLimit already guards with HasFallen); GameManager must also guard state so a duplicate cannot double-update high score.
- GameOverUi may be inactive in the scene at startup, so its Awake is deferred; button wiring must happen regardless of active state (GameManager binds in Start).
- Score must stop accumulating the moment the fall is detected; Stop() must be called before any further Update tick counts distance.
- High score must be persisted on WebGL, requiring an explicit PlayerPrefs.Save().
- ScoreTracker.target (player Transform) must be wired; null target must not throw and must yield score 0.
- ScoreHud must tolerate a missing Text/ScoreTracker reference without throwing.

---

### Task 1: ScoreTracker component

Files:
- Create: Assets/Scripts/Scoring/ScoreTracker.cs

Interfaces:
- Produces: DriftMaster.Scoring.ScoreTracker : MonoBehaviour with serialized Transform target; float CurrentScore { get; }; int DisplayScore { get; } (Mathf.FloorToInt(CurrentScore)); bool IsTracking { get; }; void StartTracking() (records baseline lastPosition from target, sets IsTracking = true); void Stop() (sets IsTracking = false).

- Step 1: Create Assets/Scripts/Scoring/ScoreTracker.cs

Approach: in Update, when IsTracking && target != null, add Vector2.Distance(new Vector2(target.position.x, target.position.z), lastPosition) to CurrentScore, then update lastPosition. Guard null target. StartTracking resets lastPosition but does not reset CurrentScore (reset is implicit via scene reload).

- Step 2: Compile check

Run: unity_get_compilation_errors (port 7891). Expected: no errors.

- Step 3: Commit

git add Assets/Scripts/Scoring/ScoreTracker.cs
git commit -m "feat(scoring): add ScoreTracker horizontal-distance accumulator"

---

### Task 2: GameOverUi component

Files:
- Create: Assets/Scripts/UI/GameOverUi.cs

Interfaces:
- Consumes: DriftMaster.Game.GameManager (bind via Bind).
- Produces: DriftMaster.UI.GameOverUi : MonoBehaviour with serialized UnityEngine.UI.Text finalScoreText, highScoreText; serialized UnityEngine.UI.Button restartButton, mainMenuButton; void Show(float finalScore, int highScore) (sets texts, gameObject.SetActive(true)); void Hide() (gameObject.SetActive(false)); void Bind(GameManager manager) (adds onClick listeners: restart -> manager.Restart, main menu -> manager.MainMenu, guarded against duplicate binding via a flag).

- Step 1: Create Assets/Scripts/UI/GameOverUi.cs

Approach: Bind stores the manager and adds listeners once (bound flag). Show formats scores as int meters. Null-guard all serialized refs.

- Step 2: Compile check

Run: unity_get_compilation_errors. Expected: no errors.

- Step 3: Commit

git add Assets/Scripts/UI/GameOverUi.cs
git commit -m "feat(ui): add GameOverUi panel"

---

### Task 3: ScoreHud component

Files:
- Create: Assets/Scripts/UI/ScoreHud.cs

Interfaces:
- Consumes: DriftMaster.Scoring.ScoreTracker.
- Produces: DriftMaster.UI.ScoreHud : MonoBehaviour with serialized ScoreTracker scoreTracker, UnityEngine.UI.Text scoreText; void Show() / void Hide() (SetActive); in Update, if both refs non-null, set scoreText.text = "Score: " + Mathf.FloorToInt(scoreTracker.CurrentScore).

- Step 1: Create Assets/Scripts/UI/ScoreHud.cs

- Step 2: Compile check

Run: unity_get_compilation_errors. Expected: no errors.

- Step 3: Commit

git add Assets/Scripts/UI/ScoreHud.cs
git commit -m "feat(ui): add ScoreHud"

---

### Task 4: GameManager component

Files:
- Create: Assets/Scripts/Game/GameManager.cs

Interfaces:
- Consumes: DriftMaster.Player.PlayerCarController (serialized player), DriftMaster.Scoring.ScoreTracker (serialized scoreTracker), DriftMaster.UI.ScoreHud (serialized scoreHud), DriftMaster.UI.GameOverUi (serialized gameOverUi).
- Produces: DriftMaster.Game.GameManager : MonoBehaviour with enum RoundState { Playing, GameOver } (nested public enum GameManager.RoundState); RoundState State { get; private set; } initial Playing; void Restart() (SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex)); void MainMenu() (placeholder Debug.Log).

Behavior:
- Awake: State = RoundState.Playing.
- OnEnable: subscribe player.FellOutOfTrack += OnFell (null-guard).
- OnDisable: unsubscribe.
- Start: scoreTracker?.StartTracking(); scoreHud?.Show(); gameOverUi?.Hide(); gameOverUi?.Bind(this).
- OnFell: if State != Playing return; State = GameOver; scoreTracker?.Stop(); compute final = FloorToInt(scoreTracker?.CurrentScore ?? 0); high = PlayerPrefs.GetInt("HighScore", 0); if final > high { high = final; PlayerPrefs.SetInt("HighScore", high); PlayerPrefs.Save(); } gameOverUi?.Show(final, high); scoreHud?.Hide().

- Step 1: Create Assets/Scripts/Game/GameManager.cs

Need using UnityEngine; using UnityEngine.SceneManagement; using DriftMaster.Player; using DriftMaster.Scoring; using DriftMaster.UI;.

- Step 2: Compile check

Run: unity_get_compilation_errors. Expected: no errors.

- Step 3: Commit

git add Assets/Scripts/Game/GameManager.cs
git commit -m "feat(game): add GameManager round state and fall handling"

---

### Task 5: Scene wiring

Files:
- Modify: Assets/Scenes/SampleScene.unity (via MCP, not text)

Steps (execute with MCP Unity tools, port 7891):

- Step 1: Create Score Tracker GameObject (empty, root). Add ScoreTracker component. Set target = Player Car Transform.
- Step 2: Create Game Manager GameObject (empty, root). Add GameManager component. Leave refs to be set in Step 6.
- Step 3: Create UI Canvas. Create GameObject UI Canvas with Canvas, CanvasScaler, GraphicRaycaster. Set Canvas render mode Screen Space - Overlay. (EventSystem already exists.)
- Step 4: Create Score Hud under Canvas. Add Text component (anchor top-left) and ScoreHud component. Set ScoreHud scoreTracker = Score Tracker's ScoreTracker, scoreText = its own Text. Text default "Score: 0".
- Step 5: Create Game Over Panel under Canvas (inactive by default). Add Image (dark semi-transparent background) filling screen. Children:
  - Final Score Text (Text)
  - High Score Text (Text)
  - Restart Button (Button with child Text "Restart")
  - Main Menu Button (Button with child Text "Main Menu")
  Add GameOverUi component on the panel; wire finalScoreText, highScoreText, restartButton, mainMenuButton.
- Step 6: Wire GameManager references. On Game Manager's GameManager: player = Player Car's PlayerCarController, scoreTracker = Score Tracker's ScoreTracker, scoreHud = Score Hud's ScoreHud, gameOverUi = Game Over Panel's GameOverUi.
- Step 7: Save scene (unity_scene_save).
- Step 8: Compile check

Run: unity_get_compilation_errors. Expected: no errors.

- Step 9: Commit

git add Assets/Scenes/SampleScene.unity
git commit -m "feat(scene): wire GameManager score and game over UI"

---

### Task 6: Play-mode verification

- Step 1: Enter Play mode (unity_play_mode play). Observe Score Hud increases while driving. Exit play.
- Step 2: Trigger fall. In play mode, drive off track edge until PlayerCarController.FreezeAtFallLimit fires (Y < -20). Verify Game Over Panel appears with final score and high score, tracking stops.
- Step 3: Test Restart. Click Restart; scene reloads; score HUD shows 0 and tracking resumes.
- Step 4: Test persistence. Note high score; stop play; re-enter play; fall with lower score; high score unchanged. (PlayerPrefs persists in editor.)
- Step 5: Test Main Menu button. Click Main Menu; no crash (console log acceptable).
- Step 6: Exit play mode. Save scene if any runtime changes persisted (none expected).

---

## Self-Review

Spec coverage check:
- GameManager orchestrates state + subscribes to FellOutOfTrack -> Task 4. OK
- ScoreTracker accumulates horizontal distance -> Task 1. OK
- Game Over UI final/high score, Restart, Main Menu -> Task 2 + Task 5. OK
- In-game HUD -> Task 3 + Task 5. OK
- High score PlayerPrefs "HighScore" -> Task 4. OK
- Restart reloads scene -> Task 4. OK
- Compilation clean -> Tasks 1-5 verification. OK

Type consistency: RoundState nested in GameManager; ScoreTracker.CurrentScore float; GameOverUi.Show(float,int); ScoreHud.Show/Hide. All consistent.

Open questions/assumptions:
- No automated test assembly exists; verification is compilation + manual play-mode acceptance. If desired later, add EditMode tests for ScoreTracker distance math by extracting a pure accumulator.
- UI uses UnityEngine.UI.Text because no TMP package is installed.
- Scene wiring assumes an existing EventSystem (present in SampleScene).
- ScoreTracker.target is wired to the Player Car Transform (not the controller), matching the spec's "Transform (or PlayerCarController)" option.
