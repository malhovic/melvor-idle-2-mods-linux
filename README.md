# Melvor Idle 2 mods for Linux

This is my personal project to get a few Melvor Idle 2 mods working on my native Linux Steam install.
All of the work within this repository have been created with Codex. This is AI written.
3amlatte's original repository is the authoritative source for the full mod catalog, documentation,
upstream downloads, and Windows or macOS setup. [Original Melvor Idle 2 mods repository](https://github.com/3amlatte/melvor-idle-2-mods)

The Linux loader adapts 3amlatte's [Mod Loader for MacOS](https://github.com/3amlatte/Mod-Loader-for-MacOS)
and follows the core API of falorfrozen's [Melvor Mod Loader](https://github.com/falorfrozen-cmd/MelvorModLoader).

The Linux package includes:

- [UnlimitedOffline](UnlimitedOffline), which removes the 24-hour offline progress cap.
- [Mod Viewer](ModViewer), which opens the installed mod list with F2.
- [Passive Cooking](PassiveCooking) and [Passive Smelting](PassiveSmelting), which run eligible recipes while you train another skill.

The Linux loader **0.2.0** was smoke-tested with game **0.11.8-alpha.1**.

> These are personal, fan-made mods. Some make the game easier than designed — that is the point.
> Nothing is affiliated with Games by Malcs or Jagex.

## Native Linux installation

Build the package with `./scripts/build-linux.sh`, then run the generated `install.sh`
with the native Linux game directory. You can also drop compatible mods into the game's `mods/`
folder and restart. See [the Linux guide](LinuxLoader/README.md).

## License

MIT — free to use, change and share, including commercially. See [LICENSE](LICENSE).
