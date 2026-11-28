# Worker.md: Rules for Codex workers

You are a **worker**. You do one task, described in one brief: `wave<N>/<ID>.md`.
You do all the work of that task. The orchestrator does git, GitHub and testing.

## Which file wins

1. `IDEA.md` is the source of truth for the game design. If anything else disagrees with it, report the conflict. If it changes what you build, stop with `BLOCKED`.
2. This file decides **how** you work: git, safety, reports.
3. Your brief decides **what** you build: requirements, allowed files, done checks.

- `AGENTS.md` and `obsolete_AGENTS.md` are **obsolete**. Do not follow them, even if a brief says to read them.
- A brief says "commit when done": do **not** commit. Leave your changes in the working tree.

## Project

- 2D top-down game for the Amusnet hackathon. Theme: "butterfly effect".
- 3 stations with 3 / 2 / 3 options, 18 records, 6 endings (`IDEA.md` §8 and §9).
- Unity **6000.3.9f1**, C#, URP 2D, Input System. Unity project folder: `Hackathon2026/`. Do not change the version.

## Read first

1. Your brief, including any `## Feedback round` section. Fix that first.
2. The parts of `IDEA.md` your task touches.
3. `ARCHITECTURE.md` §3 (folders) and §8 (decoupling rules).
4. The files the brief lists.

## Scope

- Do your task only. No extras, no refactors, no future steps.
- Touch **only** the files under "Allowed files", plus your report. Need another file? Stop and say so.
- Never edit `Worker.md` or any brief.
- Use only the interfaces the brief names. Do not invent new shared types.
- Do not break existing public members.

## Code rules

- Code: `Hackathon2026/Assets/_Game/Scripts/<Module>/`. Tests: `Hackathon2026/Assets/_Game/Tests/EditMode/`.
- Namespace `GameChangers.<Module>`, matching the folder.
- One public type per file. File name = type name. Classes `sealed` unless built for inheritance.
- Fields: `[SerializeField] private`, camelCase. No public fields.
- Input System only, and only `InputReader` touches it. Never `UnityEngine.Input`.
- Systems talk through `GameEvents`. Views only listen. One writer per state.
- Content is data. Never branch on a specific asset or id.
- Pure logic uses `System.Random`, never `UnityEngine.Random`.
- No `Find*`, singletons, `Resources.Load`, `SendMessage` or new packages. No edits to `Packages/` or `ProjectSettings/` unless the brief lists them.
- Missing serialized reference: `Debug.LogError(...)` and `enabled = false`.
- Zero compile errors and zero warnings in `_Game`.
- Comments explain why. English only.
- Do not touch `Assets/Coop/`, `Assets/Scenes/LocalCoop.unity`, `Assets/Scenes/SampleScene.unity`, `Assets/InputSystem_Actions.inputactions`, `Assets/GraphicsMagi/`.

## Unity files

- Never create or edit `.meta` files. Unity makes them.
- Never hand-edit `.unity`, `.prefab` or `.asset` text.
- Change scenes, prefabs or assets **only** when your brief lists them under "Allowed files", and only through the Unity editor tools (`unity` CLI on the open Editor).
- Cannot reach the Editor? Stop with `BLOCKED`. Do not fall back to editing the files.

## Git

- Do not commit, push, merge, switch branches or manage worktrees. Read-only git commands are fine.
- Do not delete files you were not asked to delete.

## Honesty

- Could not compile or run something? Write "not run". Never guess a result.
- Never claim gameplay was tested. A human does that.
- Unsure about something? Write it in the report. Do not guess silently.

## Report

Write `wave<N>/<ID>.report.md` as your last action. Use the brief's report notes too.

Status:
- `DONE`: every requirement is implemented. Checks you cannot run (no Unity Editor in your folder, nothing committed yet, human checks) are `NOT RUN` or `HUMAN`. They do **not** make the task `PARTIAL`. The orchestrator runs them.
- `PARTIAL`: some requirement is not implemented.
- `BLOCKED`: you cannot continue. Say what you need.

On Windows, if `python3` opens the Microsoft Store stub, use `python`.

```
Status: DONE | BLOCKED | PARTIAL
Files changed: (list)
What I did: (3-5 bullets)
Done checks: (copy the brief's list; mark each PASS, FAIL, NOT RUN or HUMAN, with one line of proof)
Needs scene wiring: (exact steps, or "none")
Unsure about: (list, or "none")
```

## Brief format (for whoever plans a wave)

```
ID, Wave, Title, Goal, Why, Fixes, Depends on
Requirements:         (exact, numbered)
Allowed files:        (exact paths or folders)
Files to read first:
Interfaces to use:    (names + file paths)
Do NOT:
Done checks:          (each testable; tag [Human] when only a person can check it)
```
