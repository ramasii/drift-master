---
name: unity-decoupling-events
description: Use when decoupling systems via Observer events publish-subscribe and Command pattern Execute Undo redo replay queues.
---

# Unity Decoupling Events

Tight-coupling-free communication: Observer for broadcasts, Command for action history.

## 1. Observer Pattern
- Use when one object changes (round won, card played, life lost) and many systems (UI, audio, achievements, analytics) must react automatically.
- Pattern: Subject manages subscriber list → Observers implement `onNotify()` → register → react automatically on trigger.
- In modern Unity: `event Action<T>` / ScriptableObject Event Channel. Always unsubscribe in `OnDisable/OnDestroy`.

## 2. Command Pattern
```csharp
public interface ICommand { void Execute(); void Undo(); }
public static class CommandInvoker {
  static readonly Stack<ICommand> undoStack = new();
  public static void ExecuteCommand(ICommand c) { c.Execute(); undoStack.Push(c); }
  public static void UndoCommand() { if (undoStack.Count>0) undoStack.Pop().Undo(); }
}
public class MoveCommand : ICommand {
  PlayerMover mover; Vector3 dir;
  public MoveCommand(PlayerMover m, Vector3 d){mover=m;dir=d;}
  public void Execute()=>mover.Move(dir); public void Undo()=>mover.Move(-dir);
}
```
- Use when input needs history: puzzle undo, plan-then-execute strategy, combos, replays.
- Collections: `Stack` LIFO undo, second stack redo (new action clears redo), `Queue` FIFO playback/combo buffer, `List+index` cursor. Cap size (e.g. 50).
- InputManager creates commands; never call logic directly. Validate in the Receiver (`IsValidMove` raycast), keep history in the Command.
- Skip for one-shot actions without history — over-structure.
- Combo: Observer plus Command forms an ordered event queue; State decides when commands may run.

## See Also
- `unity-state-management`, `unity-audio-architecture`

## Vault Source
- `Observer Pattern Events.md`, `Command Pattern (Unity Undo).md`
