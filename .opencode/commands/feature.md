---
description: Deliver a feature end-to-end using planner and coder subagents.
agent: orchestrator
---

Deliver the feature: $ARGUMENTS.

Follow the orchestrator workflow end-to-end:
1. Clarify scope/acceptance criteria.
2. Brainstorm if creative/new.
3. Dispatch `planner` to create the implementation plan (writing-plans).
4. Ask me to review the plan before coding (unless I already supplied an execution method).
5. Dispatch `coder` to implement the plan (executing-plans + relevant Unity architecture skills).
6. Verify compilation (unity_get_compilation_errors), tests, and review the diff.
7. Report files changed, results, rulings, and deferred minors.

Use the existing subagents; do not implement large changes directly.
