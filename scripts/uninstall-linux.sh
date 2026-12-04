#!/usr/bin/env bash
set -euo pipefail

die() {
    printf 'Error: %s\n' "$*" >&2
    exit 1
}

package_dir=$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)
game_dir=${1:-${MELVOR_GAME_DIR:-}}
[[ -n "$game_dir" ]] || die 'Pass the Melvor Idle 2 directory as the first argument.'
game_dir=$(cd -- "$game_dir" 2>/dev/null && pwd) || die "Game directory not found: $game_dir"

loader_dir="$game_dir/data_MelvorModLoader_linuxbsd_x86_64"
if [[ -d "$loader_dir" ]]; then
    rm -rf -- "$loader_dir"
    printf 'Removed %s\n' "$loader_dir"
fi

override="$game_dir/override.cfg"
backup="$game_dir/override.cfg.pre-melvor-linux-loader"
if [[ -f "$override" ]] && cmp -s -- "$override" "$package_dir/override.cfg"; then
    rm -- "$override"
    if [[ -f "$backup" ]]; then
        mv -- "$backup" "$override"
        printf 'Restored the previous override.cfg.\n'
    else
        printf 'Removed the loader override.cfg.\n'
    fi
elif [[ -f "$override" ]]; then
    printf 'Left override.cfg unchanged because it is not owned by this loader.\n'
fi

printf 'Installed mods and their settings were retained.\n'
