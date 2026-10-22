---
name: unity-state-management
description: Use when managing game states with enum FSM prototyping, State Pattern IState StateMachine, centralized GameManager Singleton events.
---

# Unity State Management

Manage MainMenu/Playing/Paused/GameOver from fast enum prototyping to a full class-based FSM plus centralized GameManager.

## 1. Simple Enum FSM (prototyping)
```csharp
public enum GameState { MainMenu, Playing, Paused, GameOver }
```
- Do not add states before the prototype needs them. Pivot? Delete/rewrite the enum freely — that is the point.
- Flow: MainMenu --Play--> Playing --Pause--> Paused --Resume--> Playing; Playing --Lose/Win--> GameOver --Restart--> MainMenu/Playing.
- Migrate to class-based once transitions grow complex and stable.

## 2. Full State Pattern
```csharp
public interface IState { void Enter(); void Execute(); void Exit(); }
public class StateMachine {
  public IState CurrentState { get; private set; }
  public void Initialize(IState s) { CurrentState = s; s.Enter(); }
  public void TransitionTo(IState n) { CurrentState.Exit(); CurrentState = n; n.Enter(); }
  public void Execute() => CurrentState?.Execute();
}
```
- One class per state, move switch logic into `Execute()`, transition via `TransitionTo`.
- Use when 3+ states switch mutually (Idle/Walk/Jump, Patrol/Chase/Attack). Two simple states → stay with enum.
- Advanced: `AbstractState`, `DelayState`, `EventLink/SO Link` for event-driven transitions, `SuperState` for hierarchies (Grounded to Walk/Run).

## 3. Centralized GameManager
```csharp
public static GameManager Instance { get; private set; }
public GameState CurrentState { get; private set; }
public static event Action<GameState> OnStateChanged;
public void UpdateState(GameState s) {
  CurrentState = s;
  Time.timeScale = (s==GameState.Paused||s==GameState.GameOver) ? 0f : 1f;
  OnStateChanged?.Invoke(s);
}
```
- `CurrentState` has a private setter — the only legal mutation path is `UpdateState()`.
- Setup: one GameObject in the first scene plus `DontDestroyOnLoad` for multi-scene games.
- Subscribe: `OnEnable => OnStateChanged += Handle; OnDisable => -= Handle;` — always unsubscribe to prevent leaks.
- Trade-off: Singleton events are fast for prototypes but couple to GameManager; for full decoupling use Event Channels (see `unity-audio-architecture`).

## See Also
- `unity-arch-foundations`, `unity-decoupling-events`, `identify-core-loops`

## Vault Source
- `Simple FSM Berbasis Enum (Game State Prototyping).md`, `State Pattern (Unity FSM).md`, `Centralized State Manager (GameManager Singleton & Event).md`
