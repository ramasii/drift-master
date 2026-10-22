---
name: unity-arch-foundations
description: Use when structuring Unity project architecture, SSOT, SOLID, lifecycle separation, layered stabilization; prevents overengineering and hidden coupling.
---

# Unity Arch Foundations

Architectural foundation: one rightful owner per datum (SSOT), 5 SOLID rules, lifecycle separation, gradual anti-overengineering roadmap.

## 1. SSOT — Single Source of Truth
Before creating a new variable, ask: "can this be computed from existing data?" If yes, make it computed, not stored.
```csharp
// Wrong: duplicated truth
public int Health = 100; public bool IsDead = false;
// Right:
public int Health = 100; public bool IsDead => Health <= 0;
```
- Same status used by many systems (Paused/Playing)? Centralize in 1 Manager and broadcast via event.
- Repeated strings/numbers (scenes, anims, keys)? Use `enum` / `static class Constants`.
- Diagnosis: sync bug? Check whether data is stored in more than one place, then fix via computed / centralization / enum / event.

## 2. SOLID (Unity summary)
- **SRP:** 1 class = 1 reason to change, target <300 lines, split plus thin facade.
- **OCP:** add variants without editing old code via abstract/interface plus override.
- **LSP:** subclasses must substitute cleanly; smells are `NotImplemented`, empty methods, scattered `is/as` — fix with split interfaces plus composition.
- **ISP:** 1 interface with 2-4 methods; e.g. `IDamageable / IMovable / IExplodable`.
- **DIP:** depend on `ISwitchable`, not concrete `Door`; inject via Inspector.
- Unity: `[SerializeField] MonoBehaviour obj; if (obj is IInteractable i) i.Interact();`

## 3. Runtime State Separation
Group variables: Persistent (full run) / Runtime (one round) / Temporary (one action). Boundary rule: Temporary logic must not directly mutate Persistent data (hidden coupling). Structure: `RunSessionState` holding modular sub-states.

## 4. Layered Stabilization Roadmap
Stability → Separation → Transformation → Interaction → Expansion. Build a deterministic core first, extract scoring, add a transformation layer, inject event-driven architecture only when relationship complexity grows.

## 5. Advanced Patterns (when to apply)
- Piling `if-else` / phase flags → Strategy (split calculations), Command (actions as objects), State (phases as classes).

## See Also
- `unity-state-management`, `unity-decoupling-events`, `unity-spawn-performance`

## Vault Source
- `Single Source of Truth (SSOT).md`, `SOLID Principles (Unity).md`, `Runtime State Separation.md`, `Layered Architecture Stabilization.md`, `Advanced Architecture Patterns.md`
