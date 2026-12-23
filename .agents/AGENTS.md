## Core Principles

- **Think Before Coding**: Addresses wrong assumptions, hidden confusion, missing tradeoffs.
- **Always Update history after any prompt**: Append a dated entry to the matching log - `Assets/Scenes/<scene>/<scene>_history.md` for scene work, or [`.agents/history.md`](history.md) for project-wide/shared work. Update AGENTS.md / the scene guide only when a rule, path, or stable doc changes.
- **Always Answer In Thai**: Ensure conversational responses are in Thai.
- **Simplicity First**: Addresses overcomplication, bloated abstractions.
- **Optimize Code**: Keep code performant as well as correct. Cache component/object references instead of calling `GetComponent`, `FindObjectOfType`, or `Camera.main` every frame; avoid per-frame allocations and LINQ/`foreach` GC churn in `Update`; reuse collections and prefer non-allocating APIs (e.g. `TryGetComponent`, `NonAlloc` physics queries, `StringBuilder`); guard hot paths and avoid work when values have not changed. Never trade readability for micro-optimizations without a measured reason.
- **Surgical Changes**: Addresses orthogonal edits, touching code you shouldn't.
- **Goal-Driven Execution**: Addresses leverage through tests-first, verifiable success criteria.
- **Concise Tooltips**: Keep `[Header]` and `[Tooltip]` text short — state only what the field does. No examples, no long explanations, no parenthetical tutorials.
- **English Only for AGENTS.md**: All content in this AGENTS.md file must be strictly written in English, with the sole exception of exact file names.
- **Avoid Token-Heavy Git Commands**: Do NOT run `git diff` or `git log` on large/binary files (prefabs, scenes, assets). These produce massive output and waste tokens. Prefer targeted checks like `Select-String` to narrow output, or skip git verification entirely for prefab changes — trust Unity MCP logs instead.
- **if new .cs file get create or access make a path file at Projecte Path**
- **Play-Test Before Done**: After fixing or adding code, enter Play Mode via Unity MCP (`manage_editor` start play), read the console for runtime errors/warnings, identify the root cause of each, and fix them before marking the task as done. Stop play mode afterwards.
---

# Project Context

## About This Project
- **Project Name:** dungeon-scenario1
- **Type:** Unity 2D Game Project
- **Unity Editor:** 6000.3.5f2 (upgraded from 2022.3.62f3)
- **Key Features:** Features A* pathfinding, dialogue systems, state machines (e.g., fairy queen, level states), level selection, and an input system.

## Note
- The game must be completed before 06/2027.

## Scene Docs
Scene-specific rules, layout, build tools and paths now live next to the scenes:
- `Assets/Scenes/chess/chess.md` + `chess_history.md` - turn-based chess battle scene.
- `Assets/Scenes/headQuater/headQuater.md` + `headQuater_history.md` - hub scene (character select + inventory).
Read the matching scene guide before working on a scene; keep scene-only details out of this file.

## Latest/Current Work
- Project-wide work log: [`history.md`](history.md) in this folder.
- Scene work log: `Assets/Scenes/<scene>/<scene>_history.md` (e.g. `chess_history.md`, `headQuater_history.md`).
- After finishing a prompt, append a dated entry to the matching scene history; use the project-wide `history.md` only for cross-scene/shared work. Do NOT grow this file with the work log - it is for stable rules, paths and project docs.

## Tools
- Have unity mcp (accessible via http://127.0.0.1:8080 or built-in MCP).
- GitHub CLI: `C:\Program Files\GitHub CLI\gh.exe` (not on the bash PATH, logged in as `ginozaza691`). Use it for PRs/reviews instead of prefilled compare links.
- Unity MCP testing notes:
  - `execute_code` (codedom) is unreliable: it often fails with `Line 1:` after 1-2 calls per domain reload. Prefer a temporary editor script (`Assets/Editor/<Name>SmokeTest.cs` with a `[MenuItem]`), run it with `execute_menu_item`, read results from `%LOCALAPPDATA%\Unity\Editor\Editor.log`, then delete the script.
  - `read_console` returns errors but usually not `Debug.Log` lines; grep `Editor.log` for test output.
  - When the Editor window is not focused the player loop barely ticks. For frame-based checks set `Time.captureDeltaTime = 1/60f`, pause, and call `EditorApplication.Step()` from `EditorApplication.update`.
  - New/renamed scripts need `refresh_unity` (compile) before `dotnet build`, because Unity regenerates the `.csproj` file lists.
  - If MCP stops answering pings, a modal dialog is usually open in the Editor (e.g. scene modified externally); ask the user to close it.

## Version Control
- The project uses both Git (GitHub `ginozaza691/dungeonsenario_chess`) and Unity Version Control (Plastic, workspace files in `.plastic/`, ignore rules in `ignore.conf`).
- `.git` must never be versioned in Plastic: a Plastic merge once overwrote `.git/HEAD`, `index`, `config` and local branch refs. `ignore.conf` lists `.git`; it still has to be removed from the Plastic repository (keep local).
- After any Plastic merge, check `git status` / `.git/HEAD` first. Repair without touching the working tree: back up `.git/HEAD`, `config`, `index`, `refs`; point `HEAD` at the branch; `git read-tree HEAD`; recreate missing branches from `origin`.
- Feature work is pushed as stacked branches/PRs; fix review findings on the lowest branch that introduced them and merge upward.
- For text assets with CRLF line endings (`.md`, `.asset`, `.meta`), edit with the Edit tool or byte-level writes; rewriting them with LF turns a 2-line change into a whole-file diff.

## Telegram Bridge (agent-side)
- Global Pi extension: `~/.pi/agent/extensions/telegram.ts` (not part of this repo). Config: `~/.pi/agent/telegram.json`.
- Profile is chosen by `TELEGRAM_PROFILE` (default `default`). A profile maps `token` / `chatId`; a `$VAR` value is read from the environment, so secrets stay out of the repo.
- Behaviour: when a run finishes, the last assistant reply is pushed to the chat (one push per run, capped at 4000 chars); Telegram text from the whitelisted chat id is injected into the session as a user message.
- **Tool `telegram_send_photo`** (for screenshots):
  - `path` - image path (absolute, or relative to the current working directory)
  - `caption` - optional, max 1024 chars
  - `asDocument` - optional, send as an uncompressed file instead of a compressed photo
  - Supports `.png`, `.jpg`, `.jpeg`, `.webp`; other extensions require `asDocument`.
- Screenshot flow: Unity MCP `manage_camera` action `screenshot` -> file under `Assets/Screenshots/` -> `telegram_send_photo` with that path.
- After editing the extension run `/reload` (new sessions pick it up automatically); a profile that cannot resolve its token reports a warning at session start instead of silently going quiet.

## Project Structure
- `Assets/dungeonse/` : **old game only**. Mirrors the old layout: legacy scripts (root + `Script/` leftovers), old scenes (`Scenes/level1..4`, `open`, `SampleScene`, `TestScene`, inventory test scene), legacy art packs (`karsiori`, `Cave Platformer Tileset`, `Cainos`, `BigManJD`, ...), old prefabs/data (`prefab/`, `Database SO/armor|weapon`, `AllItem`), dialogue systems, timelines and old UI. Nothing in the new game should reference it by hardcoded path.
- Files kept outside `dungeonse/` are either new-game or **shared** (referenced by `chess.unity` / `headQuater.unity` or by the new code):
- `Assets/Script/` : new + shared code (`Chess/`, `Inventory/`, `UI/`, `skill/`, plus shared `Character/`, `player/`, `monster/` files used by prefabs).
  - `Chess/` : turn-based grid logic (e.g., `ChessTurnManager.cs`, `ChessPieceManager.cs`, `ChessPiece.cs`, `PlayerMana.cs`).
  - `Inventory/` : Inventory + bag UI (e.g., `InventorySystem.cs`, `InventoryUI.cs`, `InventorySlotUI.cs`).
  - `UI/` : UI scripts (e.g., `SkillUIManager.cs`, `PlayerManaBar.cs`, `CharacterSelectUI.cs`).
  - `player/` : shared player resources (e.g., `HealthPotionManager.cs`, `StaminaPoint.cs`, `PlayerStatus.cs`).
  - `Manager/`, `Character/`, `Stat/`, `gameplay/` : shared/new gameplay code.
- `Assets/Database SO/` : shared/new ScriptableObjects (`ItemDatabase/`, `CharacterDatabase/`, `SkillStatSO/`).
- `Assets/AstarPathfindingProject/` : A* library (must stay at this exact path).
- `Assets/prefab/`, `Assets/sprite/`, `Assets/audio/`, `Assets/Animations/` : only the parts referenced by the new scenes/prefabs.
- `Assets/Scenes/` : only `chess.unity` and `headQuater.unity` (old scenes live in `Assets/dungeonse/Scenes/`).
- `Assets/Resources/` : assets loaded by name at runtime (e.g. `UIGrayscale.shader` for the death portrait).

## Projecte Path (shared)
Paths for shared scripts used by more than one scene. Scene-specific paths are listed in each scene guide.
- `HealthPotionManager.cs` path `G:\dungeonchess\dungeonsenario_chess\Assets\Script\player`
- `PlayerStatus.cs` path `G:\dungeonchess\dungeonsenario_chess\Assets\Script\player`
- `GameSaveManager.cs` path `G:\dungeonchess\dungeonsenario_chess\Assets\Script`
- `SkillHolder.cs` (weapon + Skill1/Skill2, used by chess and HQ character select) path `G:\dungeonchess\dungeonsenario_chess\Assets\Script\skill`
- `money.cs` path `G:\dungeonchess\dungeonsenario_chess\Assets\Script\player`
- `UIScaleEnforcer.cs` (forces Scale With Screen Size + Expand on every root canvas, all scenes) path `G:\dungeonchess\dungeonsenario_chess\Assets\Script\UI`
- `CharacterSO.cs` (`weaponType`) path `G:\dungeonchess\dungeonsenario_chess\Assets\Database SO\CharacterDatabase\CS File`
- `WeaponSO.cs` (`skill1` / `skill2`) path `G:\dungeonchess\dungeonsenario_chess\Assets\Database SO\ItemDatabase\SO`
- `MonsterStatus.cs` (defense formula, weaken debuff) path `G:\dungeonchess\dungeonsenario_chess\Assets\Script\monster`
