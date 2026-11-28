# AGENTS.md

Instructions for Codex (and any coding agent) working in this repository.

## 0. Read first, every task

1. `AGENTS.md` (this file), all of it.
2. `ARCHITECTURE.md`: systems, events, folder layout, decoupling rules.
3. `ROADMAP.md`: find the step named in your task. That step is your whole scope.
4. `IDEA.md`: only for game content and wording. Don't use it to justify new systems.

If the task conflicts with `ARCHITECTURE.md`, **stop and report the conflict**. Do not silently "fix" the design.

## 1. Project facts

- Game: a 2D top-down single-player game for the Amusnet Hackathon. Themes: game development + the butterfly effect.
- Repo root = your working directory. The Unity project is in `Hackathon2026/`.
- Unity **6000.3.9f1** (Unity 6.3). Don't upgrade, don't downgrade.
- Render pipeline: **URP with the 2D Renderer** (`Assets/Settings/Renderer2D.asset`). Use `SpriteRenderer`, 2D lights only if a step asks for them. Never use 3D physics or 3D renderers.
- Input: **Input System package only** (`activeInputHandler: 1`). The legacy `UnityEngine.Input` API does not work in this project. Never use it.
- UI: uGUI + TextMeshPro (`TMPro`). No UI Toolkit. Don't drive UI navigation with the uGUI `EventSystem`; UI reads input through `InputReader`.
- Physics: `Rigidbody2D` / `Collider2D`. Unity 6 API: use `Rigidbody2D.linearVelocity`, not the obsolete `velocity`.
- Tests: Unity Test Framework, EditMode only, for pure logic.
- Do not add packages. Do not edit `Packages/manifest.json`.

## 2. Scope rules (most important)

- **Implement only the current roadmap step.** Not the next step, not "while I'm here" refactors.
- **Touch only the files that step needs.** If you must change a file from an earlier step (e.g. add an event to `GameEvents`, add a state to `GameFlowController`), keep the change minimal and list it in your report.
- **Never break an earlier step.** Existing public members keep their names and signatures unless the step says otherwise.
- **Scenes, prefabs and assets go through the Unity editor tools, never through text edits.** Never hand-edit `.unity`, `.prefab`, `.asset`, `.mat`, `.controller`, `.anim` or `.meta` YAML.
  - With the editor tools you may create and modify scenes, GameObjects, components, prefabs, ScriptableObject assets and sprites, as the step requires.
  - `ProjectSettings` (tags, layers, physics, graphics, build scene list) may be changed through the editor **only when the step lists the change**.
  - Text files you may write directly: `.cs`, `.asmdef`, `.md`, and `.inputactions` (JSON) when the step says so.
  - If the editor tools are unavailable, do not fall back to YAML. Put the editor work in the report's "Left for the human" list.
- **Don't touch the sandbox:** `Assets/Coop/`, `Assets/Scenes/LocalCoop.unity`, `Assets/Scenes/SampleScene.unity`, `Assets/InputSystem_Actions.inputactions`, `Assets/GraphicsMagi/`.
- After code changes, let the editor recompile and **check the Console: zero errors, zero warnings from `_Game`**. Fix them before reporting.
- You don't play-test gameplay. The human runs the step's "Done when" check. Never claim gameplay was tested. Say what you could not verify.

## 3. Where code goes

- All our code: `Hackathon2026/Assets/_Game/Scripts/<Module>/`.
- Tests: `Hackathon2026/Assets/_Game/Tests/EditMode/`.
- Assembly definitions:
  - `GameChangers.Runtime` (in `Scripts/`). References: `Unity.InputSystem`, `Unity.TextMeshPro`, `UnityEngine.UI`. Add `Unity.RenderPipelines.Universal.Runtime` only if a step needs URP APIs.
  - `GameChangers.Tests.EditMode` (in `Tests/EditMode/`). References `GameChangers.Runtime` + test assemblies, Editor platform only.
- Namespace = `GameChangers.<Module>`, matching the folder. Modules: `Core`, `Model`, `Input`, `Player`, `CameraRig`, `Interaction`, `Tasks`, `TimeTravel`, `Future`, `Endings`, `Flow`, `UI`, `DebugTools`.
- One public type per file. File name = type name.
- Never name a new namespace after a Unity type (`Camera`, `Physics`, `Debug`, `Time`): it shadows that type inside our code. `GameChangers.Input` is the one accepted exception.
- No new module folder without updating `ARCHITECTURE.md` §3 in the same change (and say so in the report).

## 4. Architecture rules (summary of ARCHITECTURE §8, non-negotiable)

1. **One writer per state.** `Run` is written only by `TaskPopupHost`. The flow state only by `GameFlowController`. The time layer only by `TimeTravelSystem`. `GameContext` only by `GameBootstrap`.
2. **Events for cross-system communication** through `GameChangers.Core.GameEvents` (static, typed C# events). The only allowed direct calls across systems: `Interactable.Interact`, `TaskPopupHost.Open`, `TimeTravelSystem.Travel`, and `GameFlowController` → `IntroScreen.Show` / `ConfirmDialog.Show` / `EndingScreen.Show`.
3. **Every event lives in the ARCHITECTURE §6 table.** A new event = add a table row in the same change.
4. **Views only listen.** UI and visual components never change game state.
5. **Only `InputReader` touches the Input System.** No `Keyboard.current`, `Gamepad.current`, `InputSystem.actions` or project-wide actions anywhere else.
6. **Content is data.** Tasks, consequences and endings are ScriptableObjects. Never branch on a specific asset or id in code. Never hard-code a task's option count (2 or 3): read `TaskDefinition.OptionCount`.
7. **Mini-game popups are sealed.** A `TaskPopupBase` subclass outputs only `Completed(int)` / `Cancelled`. It never reads `Run`, `GameContext` or other systems.
8. **No `FindObjectOfType` / `FindFirstObjectByType` / `GameObject.Find` / `FindWithTag`.** No singletons. Scene references are `[SerializeField] private` fields.
9. **Pure logic stays pure.** `RunSetup`, `Run`, `EndingEvaluator`: no `MonoBehaviour`, no scene access, no `UnityEngine.Random` (use `System.Random` with the seed). Cover them with EditMode tests.
10. **Co-op must stay possible.** Never assume one player. Pass `InputReader` through `InteractionContext`; don't look it up globally.

## 5. C# conventions

- Classes are `sealed` unless designed for inheritance (`Interactable`, `TaskPopupBase`).
- Fields: `[SerializeField] private` in camelCase, no `m_` or `_` prefix. No public fields. Expose read-only properties when needed.
- Types, methods, properties, events: PascalCase. Events are named in the past tense (`ChoiceChanged`). Raisers are `RaiseChoiceChanged(...)`.
- Static state (`GameEvents`, `GameContext`, `EndingProgress` caches) must be reset in a method marked `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]`. This keeps it safe when domain reload is disabled.
- Lifecycle:
  - subscribe in `OnEnable`, unsubscribe in `OnDisable`;
  - read `GameContext` in `Start` or later (`GameBootstrap` fills it in `Awake` with `[DefaultExecutionOrder(-1000)]`);
  - movement in `FixedUpdate`; no per-frame polling for things an event already reports.
- When overriding a base class's `Awake` / `OnEnable` / `OnDisable` (e.g. `Interactable`), call the base method first.
- Validate serialized references in `Awake`. On a missing reference: `Debug.LogError($"{name}: <field> is not assigned", this)` and `enabled = false`. Fail loudly, never silently.
- Use `[RequireComponent]` for hard component dependencies. Use `[Min]`, `[Range]`, `[Tooltip]` on tunables.
- ScriptableObjects get `[CreateAssetMenu(menuName = "GameChangers/<Kind>")]`.
- Coroutines or async for fades: use unscaled time.
- No magic numbers in logic. Tunables are serialized fields with sensible defaults.
- `Debug.Log` only behind a serialized `debugLog` bool, or inside `DebugTools`. No log spam in normal play.
- Comments: explain *why*, not *what*. English only.
- Code must compile with zero warnings in `_Game`.

## 6. Report format (end every task with this)

```
## Step <N> report
Files created:    <paths>
Files modified:   <paths + one line why>
What it does:     <3-6 bullets>
Editor work done (via editor tools): <scenes/objects/assets/settings changed>
Left for the human (numbered, exact; "none" if nothing):
  1. …
Console after recompile: <0 errors / 0 warnings in _Game, or the list>
How to test in the engine: <steps + expected result>
Not verified / assumptions: <list>
Deviations from ARCHITECTURE.md / ROADMAP.md: <none | list + reason>
```

## 7. Do not

- Do not implement future roadmap steps or "nice to have" features.
- Do not rename or move existing files or types.
- Do not add third-party code, packages or assets.
- Do not use `UnityEngine.Input`, `SendMessage`, `Invoke("string")`, or string-based `GetComponent`.
- Do not use `Resources.Load` or Addressables.
- Do not tick ROADMAP checkboxes. The human ticks them after the in-engine check.
