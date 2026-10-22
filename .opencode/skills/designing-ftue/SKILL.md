---
name: designing-ftue
description: Use when designing FTUE, tutorial, onboarding, prologue, scaffolding UI, Hook Line Sinker, retention in first minutes.
---

# Designing FTUE

Framework for an intuitive First-Time User Experience: teach mechanics without lecturing, protect retention in the critical first minutes.

## When to Use
- Designing tutorials, prologues/intros, and core gameplay introductions.
- High cognitive overload (many UI buttons, menus, mechanics) requiring scaffolding.
- Improving first-session retention.

## Core Concepts
1. **Flow State:** balance challenge vs skill; ramp difficulty gradually.
2. **Show, Don't Tell:** kinesthetic Just-in-Time info instead of text infodumps. Example: place a gap ahead plus a small button prompt only when approached.
3. **Hook, Line, Sinker:**
   - Hook (first 30s): stunning visual / strong mystery / frictionless action.
   - Line: introduce the core loop through a small intuitive challenge.
   - Sinker: valuable reward / story cliffhanger / new gameplay unlock.

## Design Matrix
| Element | Goal | Example |
|---|---|---|
| Core Loop Focus | Reduce early cognitive load | Hide trade UI, focus on build & harvest only |
| Power Fantasy | Give long-term aspiration | Play a level-100 character in the prologue, then reset to level 1 |
| Scaffolding | Guide visual focus | Lock shop/options menus during tutorial |
| Skip Button | Avoid veteran frustration | Skip Tutorial button at top-right |

## Application Flow
```
Instant hook action -> Prologue/Power Fantasy (optional) -> Narrative Reset -> Core Loop + Scaffolding -> Show Don't Tell -> Sinker reward/cliffhanger -> Unlock full UI
```

## Execution
1. 30s hook: instant action; avoid long registration, unskippable logos, boring opening cutscenes.
2. Scaffolding: `SetActive(false)` unneeded panels for the first 10 minutes, reveal gradually.
3. Core loop sequence: action-reaction diagram; teach A before B.
4. Skip: move state to Post-Tutorial and open all UI.

## See Also
- `deconstruct-mechanics`, `identify-core-loops`

## Vault Source
- `01-System-Deconstruction/Designing FTUE (First-Time User Experience).md`
