# headQuater.unity — Scene Guide

Scene-specific rules and layout for `Assets/Scenes/headQuater.unity` (hub: character select + inventory).
Project-wide rules stay in [`../../.agents/AGENTS.md`](../../.agents/AGENTS.md).
Work log: [`headQuater_history.md`](headQuater_history.md).

## Scene roots
- `CharacterSelectCanvas` - all new UI (character select panel + inventory panel + buttons).
- `level`, `background`, `Global Light 2D` - HQ scenery (keep; the old `hq`/`door` sprites live under `level`).
- `Main Camera`, `camerapoint`, `EventSystem`, `GameSaver` (`GameSaveManager` + `MasterManager`), `allPlayer` (`playerspwner` roster), `teamManager`, `InventorySystem`.
- Old-game roots (`dialog`, `Dialog Prefab`, `hqState`, `playerSwitcher`, `Game Logic Controller`, old `UI`) are deleted by the build tools.

## Character select (`CharacterSelectUI.cs`)
- Closed by default. Opened by the top-centre **Play** button or `P`; `Esc` closes. The Play button hides while open.
- Layout: 17% tabs (Stat / Weapon) / 34% preview (icon + name) / 49% team chips 1-4 + stats + 3 skills / 27% card strip.
- The 3 skill icons are `SkillHolder.Skill1` / `Skill2` / `ultimate` of the character prefab (Skill 1/2 come from the equipped weapon; Skill 1 falls back to `normalAttack` for now).
- Cards come from `Assets/prefab/cha.prefab`; clicking previews + assigns to the selected chip (swap if already in the team, auto-advance to the next empty slot).
- `ยืนยัน` saves the team and closes; level select is not implemented yet (`Confirm()` only logs).
- Team persistence: `TeamManager` stores `chaId` strings in PlayerPrefs (`TeamChaIds`) and resolves them per scene against `playerspwner.allplayerspawner`; `selectedCharacterIDs` stays available for level scripts.
- Roster: King, Pawn, Pawn 1, Knight, Bishop, Queen. Bishop/Knight are locked by `GameSaveManager` flags. `Pawn 1` uses `chaId = Cha_Pawn_02`.

## Inventory (`InventorySystem.cs`, `InventoryUI.cs` -> class `InventoryPanelUI`, `InventorySlotUI.cs`)
- Opened by the top-right "ของ" button or `B`; `Esc` closes.
- 20 slots (`capacity`), stacks respect `ItemSO.itemMax`, auto-saves to PlayerPrefs `Inventory.v1` (flushed on pause/quit/disable).
- Slots show icon + count; hover shows a tooltip (icon, name, category, count); click fills the detail panel (icon, name, category, amount/max, description, stats).
- The Use button appears only for `ItemCategory.Consumable` and applies `buffStat` to `PlayerStatus` (no player in HQ -> no-op).
- `startingItems` seed only when no save exists or a save resolves to nothing.

## Item data (`Assets/Database SO/ItemDatabase/SO`)
- `ItemSO`: `itemName`, `itemSprite`, `itemDesc`, `itemMax`, `category` (Normal/Consumable/Equipment), `buffStat`, `buffAmount`.
- `WeaponSO` adds `damage`; `ArmorSO` adds `defense`.
- `ItemDatabase.asset` must only list existing item assets (dangling GUIDs empty the bag). `FindByName` resolves saves.

## Build tools (run in this order, edit mode only)
1. `Tools/Build Character Select UI` (`Assets/Editor/BuildCharacterSelectUI.cs`) - recreates `CharacterSelectCanvas` (this deletes the inventory UI too).
2. `Tools/Build Inventory UI` (`Assets/Editor/BuildInventoryUI.cs`) - adds the bag panel, buttons and `InventorySystem`.

## Theme / language
- Pixel-art palette sampled from `Assets/sprite/scene/hq.png`: ink `#1B1C38`, cream `#E9DCBB`, tan `#FAD5A7`, indigo `#3F51B5`, purple `#7373DE`, paper `#FFF6E3`; panels get a 2-layer `Outline` border.
- Thai text uses the Mitr dynamic font as TMP fallback (`Assets/TextMesh Pro/Resources/TMP Settings.asset`); LiberationSans SDF has no Thai glyphs.
- `UIScaleEnforcer` (shared, runtime) forces every root screen-space canvas here to Scale With Screen Size + Expand as well.

## Scene-specific paths
- `CharacterSelectUI.cs`, `InventoryUI.cs` (class `InventoryPanelUI`), `InventorySlotUI.cs` - `Assets/Script/UI` / `Assets/Script/Inventory`
- `InventorySystem.cs` - `Assets/Script/Inventory`
- `cha.cs`, `teamManager.cs`, `playerspwner.cs` - `Assets`
- `ItemSO.cs`, `WeaponSO.cs`, `ArmorSO.cs` - `Assets/Database SO/ItemDatabase/SO`
- `BuildCharacterSelectUI.cs`, `BuildInventoryUI.cs` - `Assets/Editor`

## Verify
- `dotnet build` both assemblies -> 0 errors.
- Play mode: HQ art + Play + ของ buttons; `P` opens select (Play hides), `ยืนยัน` closes; `B` opens the bag, tooltip on hover, detail on click, counts shown.
