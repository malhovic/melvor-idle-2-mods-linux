# Melvor Mod Loader for Linux

This is a native Linux bootstrap for Melvor Idle 2's Godot/.NET export. The package includes
UnlimitedOffline, Mod Viewer, Passive Cooking and Passive Smelting.

## Install

Build a package with `./scripts/build-linux.sh`, then run its installer:

```bash
./dist/linux/MelvorModLoader-linux-x64/install.sh "/path/to/Melvor Idle 2"
```

The installer adds:

- `data_MelvorModLoader_linuxbsd_x86_64/` beside the game's own data folder
- `override.cfg`, which tells Godot to start `MelvorModLoader` first
- Missing bundled mods under `mods/<ModName>/`

You can also copy a compatible mod's folder into `mods/`, or put a standalone DLL directly in
`mods/`. The loader scans both layouts at startup. For example, place Passive Cooking at
`mods/PassiveCooking/PassiveCooking.dll` and restart the game. Press F2 to open Mod Viewer.

Rerunning the installer updates loader files whose contents have changed and adds missing bundled
mods. It keeps existing mod DLLs and settings, including mods in `mods-disabled/`. To update an
existing mod manually, replace its DLL in its current location. If you set `MELVOR_MODLOADER_MODS`,
use the same value for installation and launch.

It does not replace the game executable or the game's managed assembly. Start the game normally through
Steam. Diagnostics are written to `MelvorModLoader-linux.log` in the game directory (falling back to
`$XDG_STATE_HOME/MelvorModLoader` or `/tmp`).

Create an empty `safe-mode` file in the game directory to launch without mods.

## Uninstall

Run `uninstall.sh "/path/to/Melvor Idle 2"`. It removes only the loader data directory and the
loader-owned `override.cfg`. Installed mods and their settings stay in place.

## Build requirements

- .NET 10 SDK
- the native Linux Melvor Idle 2 installation
- `zip` (only needed for the distributable archive)

Set `MELVOR_GAME_DIR` if the game is not in a standard Steam library, or pass the game directory as the
first argument to `scripts/build-linux.sh`.

The bootstrap is derived from the MIT-licensed clean-room macOS loader by 3amlatte, which implements the
same public binary contract as the original Windows Melvor Mod Loader.
