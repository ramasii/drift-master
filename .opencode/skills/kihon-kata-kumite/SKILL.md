---
name: kihon-kata-kumite
description: Use ONLY when designing learning curves and encounter design for high skill-ceiling action games; 3-stage Kihon Kata Kumite isolation-pattern-dynamic mastery.
---

# Kihon-Kata-Kumite

Action-oriented framework for learning curves and encounter design across 3 stages: risk-free isolation (Kihon), patterned repetition (Kata), dynamic release (Kumite). Builds muscle memory and precision, not narrative structure.

## When to Use
- High skill ceiling: precise platformers (Celeste), soulslike/action (Sekiro), fighting, roguelike, shooter games.
- Replace tutorial infodumps with learning by doing.
- Designgrunt vs mini-boss vs boss encounters with different predictability.
- Do NOT force onto cozy/puzzle/exploration genres — use `identify-core-loops` instead.

## Stages
**Kihon (foundation):** sterile zero-risk area, no enemies/pits, clear telegraphs. Gate: player must execute the mechanic at least 3 times successfully.
**Kata (pattern):** real scenario with repeated rhythmic predictable challenges, Low Stakes High Frequency, close checkpoints. Example: 3 sequential grapples Slash-Release-Land.
**Kumite (free):** unpredictable fast complex High Stakes multi-tasking. Example: boss plus collapsing lava floor plus multi-directional shots plus moving/one-shot anchors.

| Stage | Risk | Pattern | Checkpoint |
|---|---|---|---|
| Kihon | Zero | Free experiment | N/A |
| Kata | Low | Static, repeated | Very close |
| Kumite | High | Random/AI-driven | Far |

## How to Use
1. Kihon: disable enemies/timers/death penalties, high-contrast telegraphs, build as transition corridor before the big challenge.
2. Kata: gradual spatial progression, close checkpoints, combine 2 basic moves (Run-Slide-Grapple).
3. Kumite: break predictability (random/AI/physics), raise failure cost, force multi-threat processing.
4. Enemies: grunts = Kata (slow, clear telegraphs), bosses = Kumite (read player, cancel attacks, adaptive combos).

## See Also
- `identify-core-loops`, `deconstruct-mechanics`

## Vault Source
- `01-System-Deconstruction/Framework Kihon-Kata-Kumite (Learning Curve & Encounter Design).md`
