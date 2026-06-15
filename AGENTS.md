# ValheimBiggerInventory

Valheim BepInEx 5 mod (.NET Framework 4.6.2, HarmonyX) that expands player inventory by adding configurable rows/columns.

## Build

```powershell
.\build.ps1
```

Builds with local Valheim references (`C:\Program Files (x86)\Steam\steamapps\common\Valheim`) and deploys the DLL to `BepInEx/plugins/ValheimBiggerInventory/`.

## Project structure

- `Plugin.cs` — entrypoint, config binding, and all Harmony patches in one file
- `ValheimBiggerInventory.csproj` — hardcoded references to local Valheim + BepInEx DLLs

## Harmony patches (Plugin.cs)

| Target | Type | Purpose |
|---|---|---|
| `Inventory(string, Sprite, int, int)` ctor | Postfix | Overrides `m_width`/`m_height` via Traverse after original construction with vanilla (8,4) dimensions |
| `InventoryGrid.Awake()` | Postfix | Resizes `m_gridRoot.sizeDelta` to `(oldH + extraRows) * pitch` and calls `ExpandVisualAncestors` to resize parent/sibling rects |
| `InventoryGrid.UpdateInventory()` | Postfix | Re-applies `m_gridRoot.sizeDelta` after inventory refresh (e.g. container open/close) |
| `Game.Start()` | Postfix | Server logs config values to BepInEx log for diagnostics |
| `Game.SpawnPlayer()` | Postfix | Client verifies local inventory dimensions match expected `8+ExtraCols` x `4+ExtraRows`; warns on mismatch |

### ExpandVisualAncestors

Walks up the transform hierarchy from `m_gridRoot.parent`, resizing each non-stretch ancestor and its visible image-bearing siblings (Bkg, Darken, sunken, etc.) by `extraRows * pitch` in height. Deduplicates via `_resizedIds` (keyed on `RectTransform.GetInstanceID()`), safe for both player and container grids sharing ancestors.

## Config (BepInEx cfg, generated on first run)

- `ExtraRows` (int, default 4) — rows added to vanilla 8x4 grid
- `ExtraColumns` (int, default 0) — columns added
- `Debug` (bool, default false) — enables BepInEx log output for diagnostics

## Multiplayer

Server logs config at `Game.Start`. Client checks inventory after `Game.SpawnPlayer` and warns on mismatch. No RPC-based sync; all players must manually set matching config values.

## Logging

- Debug logging is controlled by the `Debug` config bool (default `false`).
- Set `Debug = true` in `BepInEx/config/com.github.valheimbiggerinventory.cfg` to enable detailed per-transform resize logs.
- For dedicated servers: set `Debug = true` only on the server's config file; keep clients at `false`.

## Known limits

- `InventoryGridAwakePatch` fires for all grids (player + hotkey bar). Hotkey bar uses the same Inventory object; its grid root will also be resized — safe but unnecessary.
- Shared ancestor transforms (`Inventory_screen`, `LoadingGUI`, `_GameMain`) are only resized once via a `HashSet<int>` of instance IDs, preventing double-resizing when both player and container grids fire Awake.
