# Codex commands (saved for later)

Checked on 2026-11-28 against online docs. **Nothing here was run**: Codex is not installed on this machine.

## Install (Windows)

Use one of these:

```powershell
powershell -ExecutionPolicy ByPass -c "irm https://chatgpt.com/codex/install.ps1 | iex"
```

```powershell
npm install -g @openai/codex
```

The npm package (0.172.0 that day) asks for Node 16 or newer. This machine has Node 20.9.0.

## Sign in

```bash
codex login
codex login status    # exit code 0 = signed in
```

`codex login` opens a browser for the ChatGPT sign-in.

## Smoke test (do this before the first wave)

Checks that Codex can write files on Windows. Run in Git Bash.

```bash
mkdir -p ~/codex-smoke && cd ~/codex-smoke && git init -q
codex exec --sandbox workspace-write -o ../codex-smoke.last.md "Create hello.txt containing: hi" < /dev/null
cat hello.txt
```

Expected output: `hi`. If the write is rejected, stop and fix the Windows sandbox first.

## Worker command (used by the orchestrator)

```bash
timeout 1800 codex exec --json --sandbox workspace-write -C "<worktree>" \
  -o "<repo>/wave1/codex-output/T01.r1.md" \
  "You are a worker. Read Worker.md, then wave1/T01.md. Do that task only. Do not commit. Write wave1/T01.report.md." \
  < /dev/null > "<logs>/T01.r1.jsonl" 2> "<logs>/T01.r1.err"
```

| Part | Meaning |
|---|---|
| `exec` | run one task without the interactive screen |
| `--json` | print events as one JSON object per line (the live log) |
| `--sandbox workspace-write` | may write only inside its working folder |
| `-C` | the working folder |
| `-o` | write the final message to this file |
| `< /dev/null` | give it no extra input, so it does not wait |

## Not verified

- Native Windows sandbox. One [report (closed by its author)](https://github.com/openai/codex/issues/34958) had `codex exec` rejecting all writes.
- Whether a sandboxed worker can reach the open Unity Editor (needed for scene wiring).
- `.git` is reported [read-only in this sandbox](https://github.com/openai/codex/issues/7071). Workers do not commit, so it should not matter.

## Sources

- <https://github.com/openai/codex>
- <https://learn.chatgpt.com/docs/developer-commands?surface=cli>
- <https://learn.chatgpt.com/docs/non-interactive-mode>
