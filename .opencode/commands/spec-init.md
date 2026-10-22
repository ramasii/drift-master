---
description: Initialize a feature spec/design doc, then plan it via the planner subagent (no coding yet).
agent: orchestrator
---

Initialize a feature spec for: $ARGUMENTS.

Follow this flow:
1. Clarify scope and acceptance criteria; ask if ambiguous.
2. If creative/new behavior, load `brainstorming` first.
3. Create/update a spec document under `docs/superpowers/specs/YYYY-MM-DD-<feature-name>.md`.
4. Dispatch the `planner` subagent with the spec to produce an implementation plan under `docs/superpowers/plans/`.
5. Summarize the spec + plan paths and ask me to review before any coding.

Do not implement code in this command.
