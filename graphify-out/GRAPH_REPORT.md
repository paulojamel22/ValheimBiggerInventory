# Graph Report - C:\Users\paulo\source\repos\ValheimBiggerInventory\graphify-out  (2026-06-13)

## Corpus Check
- Corpus is ~1,406 words - fits in a single context window. You may not need a graph.

## Summary
- 45 nodes · 41 edges · 9 communities (7 shown, 2 thin omitted)
- Extraction: 100% EXTRACTED · 0% INFERRED · 0% AMBIGUOUS
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- [[_COMMUNITY_Community 0|Community 0]]
- [[_COMMUNITY_Community 1|Community 1]]
- [[_COMMUNITY_Community 2|Community 2]]
- [[_COMMUNITY_Community 3|Community 3]]
- [[_COMMUNITY_Community 4|Community 4]]
- [[_COMMUNITY_Community 5|Community 5]]

## God Nodes (most connected - your core abstractions)
1. `ValheimBiggerInventory mod` - 18 edges
2. `InventoryGrid Awake Postfix` - 8 edges
3. `BiggerInventoryPlugin` - 4 edges
4. `Inventory ctor Prefix (name, Sprite, w, h)` - 4 edges
5. `InventoryConstructorPatch` - 2 edges
6. `InventoryGridAwakePatch` - 2 edges
7. `build.ps1 (hardcoded Valheim path)` - 2 edges
8. `Inventory ctor: (string name, Sprite bkg, int w, int h)` - 2 edges
9. `InventoryGrid.Awake() is protected - use string name in Harmony` - 2 edges
10. `ValheimBiggerInventory` - 1 edges

## Surprising Connections (you probably didn't know these)
- `ValheimBiggerInventory mod` ----> `All players need mod for MP sync`  [EXTRACTED]
  Plugin.cs → AGENTS.md
- `ValheimBiggerInventory mod` ----> `BepInEx config file (generated on first run)`  [EXTRACTED]
  Plugin.cs → AGENTS.md
- `ValheimBiggerInventory mod` ----> `Hotkey bar grid also resized`  [EXTRACTED]
  Plugin.cs → AGENTS.md
- `ValheimBiggerInventory mod` ----> `InventoryGui panel may clip extra rows`  [EXTRACTED]
  Plugin.cs → AGENTS.md
- `ValheimBiggerInventory mod` ----> `build.ps1 (hardcoded Valheim path)`  [EXTRACTED]
  Plugin.cs → build.ps1

## Import Cycles
- None detected.

## Communities (9 total, 2 thin omitted)

### Community 0 - "Community 0"
Cohesion: 0.14
Nodes (14): Plugin.cs entrypoint, .csproj (local DLL refs, no NuGet), Player inventory expansion, All players need mod for MP sync, BepInEx config file (generated on first run), ExtraColumns config (default 0), ExtraRows config (default 4), BepInEx 5 (local DLL refs) (+6 more)

### Community 1 - "Community 1"
Cohesion: 0.18
Nodes (7): BaseUnityPlugin, InventoryGrid, BiggerInventoryPlugin, InventoryConstructorPatch, InventoryGridAwakePatch, ValheimBiggerInventory, string

### Community 2 - "Community 2"
Cohesion: 0.25
Nodes (5): InventoryGrid.m_elementSpace (float), InventoryGrid.m_gridRoot (RectTransform), InventoryGrid.Awake() is protected - use string name in Harmony, InventoryGrid Awake Postfix, Valheim InventoryGrid UI class

### Community 3 - "Community 3"
Cohesion: 0.50
Nodes (4): Player inventory 8x4 vanilla, Inventory ctor: (string name, Sprite bkg, int w, int h), Inventory ctor Prefix (name, Sprite, w, h), Valheim Inventory class

## Knowledge Gaps
- **24 isolated node(s):** `ValheimBiggerInventory`, `string`, `InventoryGrid`, `net462`, `Microsoft.NET.Sdk` (+19 more)
  These have ≤1 connection - possible missing edges or undocumented components.
- **2 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `ValheimBiggerInventory mod` connect `Community 0` to `Community 2`, `Community 3`, `Community 5`?**
  _High betweenness centrality (0.334) - this node is a cross-community bridge._
- **Why does `InventoryGrid Awake Postfix` connect `Community 2` to `Community 0`?**
  _High betweenness centrality (0.149) - this node is a cross-community bridge._
- **Why does `Inventory ctor Prefix (name, Sprite, w, h)` connect `Community 3` to `Community 0`?**
  _High betweenness centrality (0.054) - this node is a cross-community bridge._
- **What connects `ValheimBiggerInventory`, `string`, `InventoryGrid` to the rest of the system?**
  _24 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Community 0` be split into smaller, more focused modules?**
  _Cohesion score 0.14285714285714285 - nodes in this community are weakly interconnected._