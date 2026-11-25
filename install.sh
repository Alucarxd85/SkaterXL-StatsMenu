#!/usr/bin/env bash
# Skater XL Stats Menu: the easy way to install the mod on Linux.
#
# What it does:
#   1. Looks for your Skater XL game folder and for BepInEx 5 in it.
#   2. Checks if Mono's C# compiler (mcs) is installed.
#        - It is installed: nothing is installed, it just goes on.
#        - It is not installed: it installs Mono with the package manager of your Linux
#          (pacman, apt, dnf or zypper). It asks for your password (sudo) for that.
#   3. Builds the mod and copies it into the game (chmod +x build.sh, then ./build.sh).
#
# Do this first, by hand: install BepInEx 5 and start the game once (see the README, Linux, Part 1).
#
# How to run it (in the folder that has StatsMenu.cs, build.sh and this file):
#   bash install.sh
# If your game is not in the normal Steam folder:
#   GAME="/path/to/Skater XL" bash install.sh
set -euo pipefail

HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$HERE"

say() { echo; echo "== $*"; }
die() { echo; echo "STOP: $*"; exit 1; }

[ -f "$HERE/StatsMenu.cs" ] || die "StatsMenu.cs is not in this folder ($HERE). Put StatsMenu.cs, build.sh and install.sh in the same folder."
[ -f "$HERE/build.sh" ]     || die "build.sh is not in this folder ($HERE). Put StatsMenu.cs, build.sh and install.sh in the same folder."

# ---- 1. the game folder and BepInEx (checked first, so that Mono is not installed for nothing)
say "Looking for the game"
if [ -z "${GAME:-}" ]; then
  for d in "$HOME/.local/share/Steam/steamapps/common/Skater XL" \
           "$HOME/.steam/steam/steamapps/common/Skater XL" \
           "$HOME/.var/app/com.valvesoftware.Steam/.local/share/Steam/steamapps/common/Skater XL"; do
    if [ -d "$d" ]; then GAME="$d"; break; fi
  done
fi
[ -n "${GAME:-}" ] && [ -d "$GAME" ] || die "The Skater XL folder was not found. Run it like this: GAME=\"/path/to/Skater XL\" bash install.sh"
export GAME
echo "Game folder: $GAME"
[ -f "$GAME/BepInEx/core/BepInEx.dll" ] || die "BepInEx is not installed in the game folder yet. Install BepInEx 5 and start the game once (README, Linux, Part 1). Then run this again."
echo "BepInEx: found."

# ---- 2. Mono
say "Checking Mono"
if command -v mcs >/dev/null 2>&1; then
  echo "Mono is already installed ($(command -v mcs)). Nothing to install."
else
  echo "Mono is not installed. Installing it now."
  SUDO=""
  if [ "$(id -u)" -ne 0 ]; then
    command -v sudo >/dev/null 2>&1 || die "Mono has to be installed, but 'sudo' was not found. Install Mono as the root user (see the README), then run this again."
    SUDO="sudo"
  fi
  if command -v pacman >/dev/null 2>&1; then
    echo "Found pacman (Arch, CachyOS, Manjaro, ...)."
    $SUDO pacman -S --needed --noconfirm mono
  elif command -v apt-get >/dev/null 2>&1; then
    echo "Found apt (Debian, Ubuntu, Mint, ...)."
    $SUDO apt-get update
    $SUDO apt-get install -y mono-mcs
  elif command -v dnf >/dev/null 2>&1; then
    echo "Found dnf (Fedora, ...)."
    $SUDO dnf install -y mono-devel
  elif command -v zypper >/dev/null 2>&1; then
    echo "Found zypper (openSUSE, ...)."
    $SUDO zypper --non-interactive install mono-devel
  else
    die "No known package manager was found (pacman, apt, dnf, zypper). Install Mono's C# compiler (the 'mcs' program) yourself, then run this again."
  fi
  command -v mcs >/dev/null 2>&1 || die "Mono was installed, but the 'mcs' program was not found. Open a new terminal and run this again, or install the package that has 'mcs' (mono-mcs or mono-devel) by hand."
  echo "Mono is installed now ($(command -v mcs))."
fi

# ---- 3. build and install the mod
say "Building the mod"
chmod +x "$HERE/build.sh"
bash "$HERE/build.sh"

say "Done. Start the game and press F9 to open the menu (on a laptop: Fn + F9)."
