---
name: unity-gameplay-modifiers
description: Use when adding dynamic runtime modifiers and swappable behaviors via Decorator layered wrapping and Strategy ScriptableObject abilities.
---

# Unity Gameplay Modifiers

Add dynamic effects/modifiers without `if-else` piles: Decorator for layering, Strategy for swapping.

## 1. Decorator
- Use when base behavior is stable (base score/damage) but many optional runtime variations are needed.
- Flow: shared calculation interface to concrete component (base value) to abstract base decorator (holds inner reference) to specific decorators (`FireDecorator`) with cumulative modification.
- Often combined with Observer so decorators attach automatically on specific events.

## 2. Strategy (Ability SO)
```csharp
public abstract class Ability : ScriptableObject { public string abilityName; public abstract void Use(GameObject go); }
[CreateAssetMenu(fileName="RadarPulseAbility", menuName="Abilities/RadarPulse")]
public class RadarPulse : Ability { public override void Use(GameObject go){ /* ... */ } }
public class AbilityRunner : MonoBehaviour {
  public Ability currentAbility;
  void Update(){ if(Input.GetKeyDown(KeyCode.Space)) currentAbility.Use(gameObject); }
}
```
- Replace `enum+switch` with one `Ability` field. Swap triggers: streak/input/HP/state. Designers create variants via CreateAssetMenu without programmers.
- Keep it decoupled: pass data via `Use(go)` plus events, not cross `GetComponent`. Other examples: movement (Walk/Dash/Fly), AI (Offensive/Defensive), attacks (Melee/Ranged/Area), difficulty.
- State vs Strategy: State = internal phase, Strategy = swappable behavior. Static behavior means Strategy is overkill.

## See Also
- `unity-decoupling-events`, `unity-spawn-performance`, `unity-arch-foundations`

## Vault Source
- `Decorator Pattern Modifiers.md`, `Strategy Pattern (Unity Ability).md`
