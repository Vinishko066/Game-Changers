Wave: 1

Mode: local. `gh` was not logged in, so no pull requests were opened. All merges are `--no-ff` merges into local `main`.
T01-T05 reached `origin/main` through the user's own push (8d34899d, 12:40). W01 and this summary are on local `main` only (not pushed).

Merged:
- T01 (local d60d16be): tasks with 2 or 3 options, seeded Fisher-Yates shuffle, 3-socket popup. 19 new tests.
- T02 (local aa9d0483): placeholder PNG generator (stdlib Python), 48 sprites, editor importer (32 PPU, point, bottom-center pivot).
- T03 (local cc308de0): `ChoiceListPopup` (vertical + horizontal navigation), `TaskUnsetView` for unset stations.
- T04 (local f3f41dab): `V3ContentBuilder` editor menu (Preview / Build) for 8 consequences, 3 tasks, 6 endings, GameConfig.
- T05 (local 15129590): 18-record ending table tests (in-memory + real assets).
- W01 (local fd908d98): scene wiring. 3-socket prefab, ChoiceListPopup prefab, v3 content built, Station_Server + Station_AC, 11 Now placeholders, 8 ConsequenceView + 1 TaskUnsetView holders, 16:9 ending art. 85/85 EditMode tests.

Failed / skipped: none.

Deferred checks still open (all human, see `_deferred-checks.md`):
- T01 6: outlet popup shows 3 sockets, highlight clamps, F1 shows the choice.
- T03 6: Station_Server (2) and Station_AC (3) list popups, both axes, Esc.
- T03 7: default NPC visible in the Future before the AC is set, hidden after.
- T04 7 (F1 part): F1 shows 3 / 2 / 3 options.

Known issues:
- T02 importer acts on first import only. When PNGs and the importer arrive in one import, the PNGs get default settings. Happened once in testing; the committed metas are correct.
- W01 round 1 BLOCKED: the Codex Windows sandbox runs as `CodexSandboxOffline/Online`, which cannot read the owner-only `Hackathon2026/Library/Pipeline/.unity-pipeline-port`, and cannot run the `unity` WindowsApps alias. Editor-driving tasks need the sandbox relaxed (round 2 used `danger-full-access` with user approval).
- Both choice stations share one neutral ChoiceListPopup skin (planned; skins later).
- IDEA §8.4 vs §10.1: the NPC's Future look comes only from the AC station (W01 follows §10.1). Open design question.
- Open IDEA questions kept as assumed: Q33 (ending I = Good), Q35 (one generic lose line), Q36 (plain choice), Q37 (remote on the desk).

How to try it (in the Editor):
1. Open `Assets/_Game/Scenes/Main.unity`, press Play.
2. Walk to the outlet, press E, pick a socket (↑/↓, E). Do the same at the server rack (2 options) and the AC remote (3 options).
3. Press F1 to see the current choices.
4. Travel to the Future to see the consequences of each station, then finish the run to see one of the 6 endings.
5. Content can be re-checked any time with `GameChangers/Content/Preview v3 content` (expected: 0 create, 0 update, 0 rename).

Leftover branches and worktrees (none deleted; ask before deleting):
- Worktrees: `../wt-T01` (feature/T01), `../wt-T02` (feature/T02), `../wt-T03` (feature/T03), `../wt-T04` (currently on `main`, switched at 12:53 outside the orchestrator), `../wt-T05` (feature/T05).
- Branches: feature/T01, feature/T02, feature/T03, feature/T04, feature/T05, feature/W01, wave1-summary.
- The main checkout stays on `feature/W01` because `main` is checked out in `wt-T04`.
- Raw logs: `../agent-logs/wave1/`.
