---
name: identify-core-loops
description: Use when identifying core loops, primary action, sequential flow, moment-to-moment rhythm before writing code or GameManager prototype.
---

# Identify Core Loops

Define the player action cycle and system feedback that form the backbone of the entire play experience.

## When to Use
Use early in development before creating classes or writing code, to identify the repeated rhythm and structure the player will experience each session.

## Workflow
1. **Isolate Primary Action:** find the single main action repeated every round.
2. **Document Sequential Flow:** record the flow from action to score calculation to reward.
3. **Build Dummy Prototype:** implement a simple `GameManager` to test loop smoothness before adding complex features.

## See Also
- `deconstruct-mechanics` — analytical blade for evaluating loop quality.
- `unity-state-management` — defines when runtime data is cleared each loop cycle.

## Vault Source
- `01-System-Deconstruction/Identify Core Loops.md`
