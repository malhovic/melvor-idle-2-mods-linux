#!/usr/bin/env bash
set -euo pipefail

die() {
    printf 'Error: %s\n' "$*" >&2
    exit 1
}

find_game() {
    local candidate
    shopt -s nullglob
    local candidates=(
        "$HOME/.local/share/Steam/steamapps/common/Melvor Idle 2" \
        "$HOME/.steam/steam/steamapps/common/Melvor Idle 2" \
        /run/media/"$USER"/*/SteamLibrary/steamapps/common/'Melvor Idle 2'
    )
    for candidate in "${candidates[@]}"; do
        if [[ -x "$candidate/MelvorIdle2.x86_64" ]]; then
            printf '%s\n' "$candidate"
            return
        fi
    done
    return 1
}

package_dir=$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)
game_dir=${1:-${MELVOR_GAME_DIR:-}}
if [[ -z "$game_dir" ]]; then
    game_dir=$(find_game) || die 'Game not found. Pass the Melvor Idle 2 directory as the first argument.'
fi
game_dir=$(cd -- "$game_dir" 2>/dev/null && pwd) || die "Game directory not found: $game_dir"

[[ -x "$game_dir/MelvorIdle2.x86_64" ]] || die "MelvorIdle2.x86_64 not found in: $game_dir"
[[ -f "$game_dir/data_GamesByMalcs.Melvor2_linuxbsd_x86_64/GamesByMalcs.Melvor2.dll" ]] ||
    die 'The native Linux C# game data folder was not found.'
[[ -f "$package_dir/data_MelvorModLoader_linuxbsd_x86_64/MelvorModLoader.dll" ]] ||
    die 'The loader payload is missing from this package.'
[[ -f "$package_dir/override.cfg" ]] || die 'The package override.cfg is missing.'

override="$game_dir/override.cfg"
backup="$game_dir/override.cfg.pre-melvor-linux-loader"
if [[ -f "$override" ]] && ! cmp -s -- "$override" "$package_dir/override.cfg"; then
    if [[ ! -e "$backup" ]]; then
        cp -a -- "$override" "$backup"
        printf 'Backed up existing override.cfg to %s\n' "$backup"
    else
        die "An unrelated override.cfg and an existing backup are both present. Resolve them manually: $game_dir"
    fi
fi
loader_source="$package_dir/data_MelvorModLoader_linuxbsd_x86_64"
loader_dest="$game_dir/data_MelvorModLoader_linuxbsd_x86_64"
mkdir -p -- "$loader_dest"
loader_changed=0
for source in "$loader_source/"*; do
    destination="$loader_dest/${source##*/}"
    if ! cmp -s -- "$source" "$destination"; then
        cp --remove-destination -p -- "$source" "$destination"
        loader_changed=1
    fi
done
if ! cmp -s -- "$package_dir/override.cfg" "$override"; then
    cp --remove-destination -- "$package_dir/override.cfg" "$override"
    loader_changed=1
fi
if (( loader_changed )); then
    printf 'Installed or updated the Linux loader.\n'
else
    printf 'Linux loader is already up to date.\n'
fi

mods_dir=${MELVOR_MODLOADER_MODS:-"$game_dir/mods"}
mods_dir=$(realpath -m -- "$mods_dir")
disabled_dir="${mods_dir%/*}/mods-disabled"
shopt -s nullglob nocasematch

install_mod() {
    local source_dir=$1 name=$2 root dll asset destination
    for root in "$mods_dir" "$disabled_dir"; do
        for dll in "$root/"* "$root/"*/*; do
            if [[ -f "$dll" && ( ${dll##*/} == "$name.dll" || ${dll##*/} == "$name.dll"-* ) ]]; then
                printf 'Skipped %s (already present at %s).\n' "$name" "$dll"
                return
            fi
        done
    done

    destination="$mods_dir/$name"
    mkdir -p -- "$destination"
    for asset in "$source_dir/"*; do
        if [[ ! -e "$destination/${asset##*/}" && ! -L "$destination/${asset##*/}" ]]; then
            cp -p -- "$asset" "$destination/"
        fi
    done
    printf 'Added %s.\n' "$name"
}

for source_dir in "$package_dir/mods/"*/; do
    source_dir=${source_dir%/}
    name=${source_dir##*/}
    [[ -f "$source_dir/$name.dll" ]] || continue
    install_mod "$source_dir" "$name"
done

printf 'Game: %s\n' "$game_dir"
printf 'Log:  %s/MelvorModLoader-linux.log\n' "$game_dir"
printf 'Start Melvor Idle 2 normally through Steam.\n'
