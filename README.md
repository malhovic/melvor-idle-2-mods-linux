<a href="https://discord.gg/jFWUQeFjeZ"><img src="https://cdn.simpleicons.org/discord/5865F2" height="28" alt="Discord"></a>

# Melvor Idle 2 mods for Linux

This is my personal project to get a few Melvor Idle 2 mods working on my native Linux Steam install.
3amlatte's original repository is the authoritative source for the mods, their documentation, and
upstream releases. [Original Melvor Idle 2 mods repository](https://github.com/3amlatte/melvor-idle-2-mods)

The Linux loader adapts 3amlatte's [Mod Loader for MacOS](https://github.com/3amlatte/Mod-Loader-for-MacOS)
and follows the core API of falorfrozen's [Melvor Mod Loader](https://github.com/falorfrozen-cmd/MelvorModLoader).
For Linux builds and installation, see [the Linux guide](LinuxLoader/README.md). The catalog below links
to upstream mod downloads.

| Mod | What it does | Install |
|:--|:--|:--|
| [UnlimitedOffline](UnlimitedOffline) | Removes the 24-hour offline progress cap. | [Nexus](https://www.nexusmods.com/melvoridle2/mods/27) |
| [PassiveSmelting](PassiveSmelting) | Runs the selected smelting recipe passively while you train another skill; 1–3 bars by level. | [Nexus](https://www.nexusmods.com/melvoridle2/mods/34) |
| [PassiveCooking](PassiveCooking) | Runs the selected recipe base or basic food passively, with the same tiers and a Cooking milestones entry. | [Nexus](https://www.nexusmods.com/melvoridle2/mods/61) |
| [ModViewer](ModViewer) | F2 mod list, developer groups, themes, mods-folder button, enable/disable, settings, mod windows, restart. | [Nexus](https://www.nexusmods.com/melvoridle2/mods/43) |

The Linux loader **0.2.0** was smoke-tested with game **0.11.8-alpha.1**.

> These are personal, fan-made mods. Some make the game easier than designed — that is the point.
> Nothing is affiliated with Games by Malcs or Jagex.

## Native Linux installation

This repository includes a loader for UnlimitedOffline, Mod Viewer, Passive Cooking
and Passive Smelting. Build it with `./scripts/build-linux.sh`, then run the generated `install.sh`
with the native Linux game directory. You can also drop compatible mods into the game's `mods/`
folder and restart. See [the Linux guide](LinuxLoader/README.md).

## Releases

Follow the original repository and Nexus links above for upstream release information. The Linux
package can be built from this repository using the Linux guide.

## Offline behaviour

Production and automation mods must hook `Game.SaveLoaded` so they are active before the
game's load-time offline ticks; binding only on `GameView` is too late on the first load.
See [OFFLINE.md](OFFLINE.md) for the pattern and the checklist every new mod follows.

## License

MIT — free to use, change and share, including commercially. See [LICENSE](LICENSE).
