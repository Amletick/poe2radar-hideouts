# Hideout rewards fork (POE2Radar + hideout reward reader)

This is a fork of [Sikaka/POE2Radar](https://github.com/Sikaka/POE2Radar) (MIT), pinned to
upstream **v0.21.0**, with additions focused on Atlas hideouts plus a quieter default config.

## What was added

**Core (`src/POE2Radar.Core/Game/Poe2Atlas.cs`, `Poe2Offsets.cs`)**
- `AtlasNodeLive.Reward` — reward display name for player-hideout nodes (null otherwise).
- Player hideouts are recognized both as `PlayerAtlasHideout` and as claimed hideout tileset nodes
  (`HideoutDivine` = "Apex of Divinity Hideout", shown in-game as "<owner>#1234's Hideout"), classified
  as Kind `Player Hideout`.
- `ResolveTags` reads the reward from the node's `HideoutRewards` row: node `+0x400` → row pointer,
  reward display text at the row's unaligned `+0x1E` pointer (legacy `+0x3F8` offset and a node-struct
  scan are kept as fallbacks).
- Hidden Atlas Hideout map nodes (`MapHideout*`, e.g. `MapHideoutFelled_Claimable`) are classified
  as Kind `Atlas Hideout`, so they can be highlighted / routed / arrowed even while locked/fogged.
- `AtlasHideout` offsets live in `Poe2Offsets.cs` (`RowPtr`, `LegacyRowPtr`, `RowTextPtr`).

**Overlay (`src/POE2Radar.Overlay/RadarApp.cs`)**
- `/api/atlas` now returns:
  - `nodeList[].reward`
  - `hideouts[]` with `gridX, gridY, reward, unlocked, visited, accessible, visible, hops, type`
    (`type` = `player` or `atlas-map`; `hops` = fewest maps to run from the accessible-now frontier,
    via the existing `Poe2Atlas.RoutesFromSources` multi-source BFS; null when unreachable/done)
  - `allRewards[]` (distinct reward names + counts)
  - `hideoutDebug` (offsets-discovery diagnostics)
- Atlas highlight/route rule matching also matches `Reward`, so a rule named `Mageblood`
  rings / routes to every hideout with that reward.
- A matched hideout's in-game label shows its reward name instead of "Player Hideout".
- A selected/clicked atlas node gets the off-screen arrow too.

**Dashboard (`src/POE2Radar.Overlay/Web/DashboardHtml.cs`)**
- **Hideouts** card on the Atlas tab: grid, reward, maps-to-run, state (`visited` / `unlocked` /
  `fogged`), map name, type (`player` / `atlas-map`); search filter (e.g. `Mageblood`),
  `fogged only` checkbox, click row = highlight in-game.
- Reward rows in the filter table + `Hideouts` / `Mageblood` quick presets and a `Reward`
  group button; `Atlas Hideout` kind with its own colour.

**Defaults (config only, no functionality removed)**
- `RadarSettings.cs`, `DisplayRules.cs`, `default_watched.json`: out of the box the overlay draws
  **only hideouts on the Atlas** (`Player Hideout` + `Atlas Hideout`: ring, arrow, route) and
  **only mechanics on the in-game map** (Expedition, Ritual, Breach, Strongbox, Essence, Shrine)
  plus the **Expedition price check** (Monolith Rewards: map marker, nearby panel, Runeshape
  Combinations prices). Everything else (monsters, HP bars, terrain, ground loot prices, hover
  price, exchange, pathing, landmarks, campaign markers, etc.) is off by default and can be
  re-enabled in the dashboard.

**Icon**
- `src/POE2Radar.Overlay/Assets/app.ico` embedded as the exe icon and used for the tray icon.

**Russian UI (optional, "Special for silly Fotoshka")**
- `RadarSettings.RussianLanguage` (`russianLanguage` in `/api/settings`) enables the Russian
  interface. Toggle in **Settings → Language → Russian translation**; the dashboard reloads and
  the in-overlay labels / tray menu switch immediately.
- Dashboard translation lives in `Web/DashboardRussian.cs` (dictionary + runtime DOM/attribute
  translator; game data like map/item/mod names stays in English).
- Overlay / tray strings use `UiText.T(...)` (`UiText.cs`): hideout kind labels, navigation filters,
  monolith / currency-exchange / Sekhemas / battlefield panels, tray tooltip and menu.

## Build

Requires the .NET 10 SDK (project targets `net10.0-windows`).

```powershell
dotnet publish src/POE2Radar.Overlay/POE2Radar.Overlay.csproj -c Release -r win-x64 `
  --self-contained true -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true `
  -p:DebugType=none -p:DebugSymbols=false -o publish
```

Run `publish/POE2Radar.Overlay.exe` as Administrator with PoE 2 running, open the Atlas in-game,
open the dashboard (`http://localhost:7777`, or F12 in-game) and press **Refresh** on the Atlas tab.

A ready build (single-file, self-contained win-x64) and the raw patch against upstream v0.21.0 are
attached to the GitHub Releases of this fork; the same patch is also committed as
`poe2radar-hideouts-v0.21.0.patch`.

## Notes / limitations

- **Patch resilience (2026-12-24 game patch):** the patch moved the Atlas canvas edge-vector offset
  from `0x5F8` to `0x648` (+0x50), which broke routing / `hops` (Maps to run) until fixed.
  `Poe2Offsets.AtlasGraph` now points to `0x648` (legacy `0x5F8`/`0x5F0`/`0x5E8` kept as
  fallbacks), and `Poe2Atlas.TryDiscoverGraph` scans the canvas for the 20-byte edge vector with
  ≥90% endpoint agreement so future offset shifts self-heal.

- Read-only: the overlay only reads game memory; it does not inject or write to the game.
- The reward text is read from the client's own loaded `HideoutRewards` table, so no atlas
  seed is needed and unexplored (fogged) nodes are read the same way as revealed ones if the
  client keeps them in the atlas canvas.
- If the reward reader cannot find the reward row on a future patch, the hideouts card still lists
  hideouts (kind `Player Hideout`) but with an empty reward; re-check `AtlasHideout` in
  `Poe2Offsets.cs`.
- Ritual reward pricing also covers the **Nameless Rite** Favours window: the window signature now
  matches `Favours` and `Tribute` (e.g. `0 Tribute`) in addition to `Rituals Remaining` /
  `OFFER TRIBUTE TO THE KING`.
