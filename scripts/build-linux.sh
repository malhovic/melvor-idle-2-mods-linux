#!/usr/bin/env bash
set -euo pipefail

die() {
    printf 'Error: %s\n' "$*" >&2
    exit 1
}

repo_root=$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)
game_dir=${1:-${MELVOR_GAME_DIR:-}}
if [[ -z "$game_dir" ]]; then
    shopt -s nullglob
    candidates=(
        "$HOME/.local/share/Steam/steamapps/common/Melvor Idle 2"
        "$HOME/.steam/steam/steamapps/common/Melvor Idle 2"
        /run/media/"$USER"/*/SteamLibrary/steamapps/common/'Melvor Idle 2'
    )
    for candidate in "${candidates[@]}"; do
        if [[ -x "$candidate/MelvorIdle2.x86_64" ]]; then
            game_dir=$candidate
            break
        fi
    done
fi
[[ -n "$game_dir" ]] || die 'Pass the Melvor Idle 2 directory as the first argument or set MELVOR_GAME_DIR.'
game_dir=$(cd -- "$game_dir" 2>/dev/null && pwd) || die "Game directory not found: $game_dir"

command -v dotnet >/dev/null 2>&1 || die 'The .NET 10 SDK is required (dotnet was not found on PATH).'

game_data="$game_dir/data_GamesByMalcs.Melvor2_linuxbsd_x86_64"
[[ -f "$game_data/GamesByMalcs.Melvor2.dll" ]] || die "Linux game data not found: $game_data"

dist_root="$repo_root/dist/linux"
package_root="$dist_root/MelvorModLoader-linux-x64"
publish_dir="$package_root/data_MelvorModLoader_linuxbsd_x86_64"

rm -rf -- "$package_root"
mkdir -p -- "$publish_dir"

dotnet publish "$repo_root/LinuxLoader/MelvorModLoader.csproj" \
    -c Release -r linux-x64 --self-contained true \
    -p:GameData="$game_data" -p:UseAppHost=false -o "$publish_dir"

find "$publish_dir" -maxdepth 1 -type f -name '*.pdb' -delete

for mod in UnlimitedOffline ModViewer PassiveCooking PassiveSmelting; do
    mod_dir="$package_root/mods/$mod"
    dotnet build "$repo_root/$mod/$mod.csproj" \
        -c Release \
        -p:GameDir="$game_dir" \
        -p:GameData="$game_data" \
        -p:LoaderData="$publish_dir" \
        -p:OutputPath="$mod_dir/"

    for asset in README.txt group.txt 3am.mod; do
        if [[ -f "$repo_root/$mod/$asset" ]]; then
            cp -- "$repo_root/$mod/$asset" "$mod_dir/"
        fi
    done
done
cp -- "$repo_root/scripts/install-linux.sh" "$package_root/install.sh"
cp -- "$repo_root/scripts/uninstall-linux.sh" "$package_root/uninstall.sh"
cp -- "$repo_root/LinuxLoader/README.md" "$package_root/README-LINUX.md"
cp -- "$repo_root/LinuxLoader/THIRD-PARTY-NOTICES.md" "$package_root/THIRD-PARTY-NOTICES.md"
cp -- "$repo_root/LICENSE" "$package_root/LICENSE.txt"
printf '[dotnet]\n\nproject/assembly_name="MelvorModLoader"\n' > "$package_root/override.cfg"
chmod +x "$package_root/install.sh" "$package_root/uninstall.sh"

version=$(sed -n 's/.*<Version>\([^<]*\)<\/Version>.*/\1/p' "$repo_root/LinuxLoader/MelvorModLoader.csproj")
archive="$dist_root/MelvorModLoader-$version-linux-x64.zip"
if command -v zip >/dev/null 2>&1; then
    rm -f -- "$archive"
    (
        cd -- "$dist_root"
        zip -qr "$(basename -- "$archive")" "$(basename -- "$package_root")"
    )
    printf 'Package: %s\n' "$archive"
else
    printf 'zip is not installed; prepared unpacked package only.\n'
fi

printf 'Package directory: %s\n' "$package_root"
