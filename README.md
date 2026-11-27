# HideHUD Cursor Fix

RedLoader add-on for [HideHUD](https://sotf-mods.com/ru/mods/andreypz1/hidehud) by Andrey_PZ (Sons of the Forest). It keeps the inventory cursor visible while the rest of the HUD is hidden. HideHUD itself is required and is not included here.

## How it works

The game draws the inventory cursor (`PlayerUI/ScreenSpaceCanvas/SoftwareCursor`) on the same canvas as the vitals, pause menu, chat and subtitles. HideHUD hides the HUD by disabling whole canvases, so it could only keep the cursor by keeping the entire HUD.

This mod applies Harmony postfixes to HideHUD's `HudController`:

- `IsExcluded`: tells HideHUD to leave the main HUD canvas and the cursor canvas enabled.
- `HideAll`: fades the main HUD canvas out with a `CanvasGroup` (alpha 0, raycasts off). The first time, it also gives `SoftwareCursor` its own `Canvas` and a `CanvasGroup` with `ignoreParentGroups`, so the cursor still renders.
- `ShowAll`: fades the HUD back in.

HideHUD's files are not modified. If a future HideHUD update renames these methods, this mod logs an error and does nothing.

## Build

Install RedLoader and launch the game once so it generates `_Redloader/Game`, then set `SOTF_GAME_DIR` to the game installation directory or pass `-p:GameDir=<game-directory>` to `dotnet build`.

The project targets `net6.0`, matching the RedLoader runtime. Release builds omit debug symbols.

## Mod files

The build places `HideHUDCursorFix.dll` at the output root and copies `manifest.json` into the `HideHUDCursorFix` subfolder for the RedLoader package layout.

## License

MIT, see `LICENSE`.
