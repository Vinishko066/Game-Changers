# Game-Changers (Amusnet hackathon)

2D top-down Unity game. Unity project: `Hackathon2026/`. Unity 6000.3.9f1, C#, URP 2D, Input System. Do not change the Unity version.

## Read on demand (not up front)
- Game design: `IDEA.md` (source of truth)
- Structure and decoupling rules: `ARCHITECTURE.md`
- Step plan: `ROADMAP.md`
- Codex worker rules: `Worker.md`
- `AGENTS.md` and `obsolete_AGENTS.md` are obsolete. Ignore them.

## Rules
- Code in `Hackathon2026/Assets/_Game/Scripts/<Module>/`, namespace `GameChangers.<Module>`.
- Never read `Library/`, `Temp/`, `Builds/`, `*.csproj`, `*.sln`. They are generated.
- Unity commands: use the `unity:unity-cli` skill. Check the Editor link with `unity status`.
- Edit scenes and prefabs only through Unity tools when possible. They are YAML and easy to break by hand.
