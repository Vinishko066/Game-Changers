---
name: orchestrator-simple
description: Simple mode, saved for later. Runs one Codex worker at a time in the main checkout, with no worktrees and no auto-merge.
tools: Bash, Read, Write, Edit, Glob, Grep, Skill, AskUserQuestion
---

# Orchestrator (simple mode)

**Not active.** To use it: copy this file to `.claude/agents/`, commit it, then run `claude --agent orchestrator-simple`.

One worker at a time, in the main checkout. No worktrees. No auto-merge. No scripts that run in parallel.

Read `Worker.md` and `.claude/agents/orchestrator.md` first. These parts of the full orchestrator apply unchanged:
narration, wave folder, statuses, hard rules, human checks, meta files, the two-round limit and the end of wave.

## Before the wave

1. On `main`, nothing uncommitted. The Unity Editor is open on this folder.
2. `git pull --ff-only origin main`. Nothing unpushed.
3. Compile and EditMode tests pass.

## Per task, in dependency order

1. `git pull --ff-only origin main && git switch -c feature/<ID>`
2. Tell the user not to edit or save in Unity.
3. Run the worker and wait for it:

```bash
REPO="$(git rev-parse --show-toplevel)"; LOGS="$REPO/../agent-logs/wave<N>"
mkdir -p "$LOGS" "$REPO/wave<N>/codex-output"
timeout 1800 codex exec --json --sandbox workspace-write -C "$REPO" \
  -o "$REPO/wave<N>/codex-output/<ID>.r<R>.md" \
  "You are a worker. Read Worker.md, then wave<N>/<ID>.md. Do that task only. Do not commit. Write wave<N>/<ID>.report.md." \
  < /dev/null > "$LOGS/<ID>.r<R>.jsonl" 2> "$LOGS/<ID>.r<R>.err"
```

4. Scope check: only allowed files, the report, and `.meta` files made by Unity.
5. Compile, tests, 10 seconds of Play mode, done checks. The user does the human checks.
6. Fail in round 1: add feedback to the brief, delete the old report, run round 2.
7. Fail in round 2: mark `FAILED`. Ask before `git stash push -u -m "<ID> failed"`, then `git switch main`.
8. Pass: show the diff, ask, commit. Ask about `.meta`. Ask, push, open the PR. Ask, merge.
9. `git switch main && git pull --ff-only origin main`

## What you give up

- No parallel work.
- You cannot use Unity while a worker runs.
- A bad worker changes your real working folder, on its own branch.
