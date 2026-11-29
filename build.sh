#!/usr/bin/env bash
# Builds SkaterXLStatsMenu.dll from StatsMenu.cs and installs it into BepInEx/plugins.
#
# Needs Mono's C# compiler (`mcs`; package is usually called mono-mcs or mono-devel)
# and BepInEx 5 (x64) already installed in the game folder (run the game once so it creates BepInEx/core).
#
# Override the game location with:  GAME="/path/to/Skater XL" ./build.sh
#
# The script first compiles against the game's OWN .NET libraries (SkaterXL_Data/Managed/mscorlib.dll etc.).
# Skater XL runs on an older Mono than the one on your computer, so a method that exists on your machine
# but not in the game would otherwise build fine and then crash in the game. Compiling against the game's
# libraries turns that into a build error here. If that strict build fails, the script falls back to your
# system libraries and says so.
set -euo pipefail

GAME="${GAME:-$HOME/.local/share/Steam/steamapps/common/Skater XL}"
MANAGED="$GAME/SkaterXL_Data/Managed"
BEPINEX_DLL="$GAME/BepInEx/core/BepInEx.dll"
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
OUT="$HERE/SkaterXLStatsMenu.dll"

command -v mcs >/dev/null || { echo "mcs not found. Install Mono's C# compiler (mono-mcs / mono-devel)."; exit 1; }
[ -d "$MANAGED" ]    || { echo "Managed folder not found: $MANAGED (set GAME=...)"; exit 1; }
[ -f "$BEPINEX_DLL" ] || { echo "BepInEx not found: $BEPINEX_DLL (install BepInEx 5 x64 and run the game once)"; exit 1; }

refs=()
for f in "$MANAGED"/UnityEngine*.dll "$MANAGED"/SkaterXL.*.dll "$MANAGED"/Assembly-CSharp*.dll; do
  [ -e "$f" ] && refs+=("-r:$f")
done
refs+=("-r:$BEPINEX_DLL")

# Harmony (ships with BepInEx) is used to change the sideways kick when you ollie out of a grind.
HARMONY_DLL="$GAME/BepInEx/core/0Harmony.dll"
[ -f "$HARMONY_DLL" ] || { echo "0Harmony.dll not found: $HARMONY_DLL (it comes with BepInEx 5; reinstall BepInEx if it is missing)"; exit 1; }
refs+=("-r:$HARMONY_DLL")
# Harmony's own helper libraries; referenced so the compiler can resolve every type Harmony mentions.
for f in "$GAME"/BepInEx/core/MonoMod*.dll "$GAME"/BepInEx/core/Mono.Cecil*.dll; do
  [ -e "$f" ] && refs+=("-r:$f")
done

build() {
  mcs -target:library -debug- -nowarn:0618 -out:"$OUT" "$@" "${refs[@]}" "$HERE/StatsMenu.cs"
}

strict=()
if [ -f "$MANAGED/mscorlib.dll" ] && [ -f "$MANAGED/System.dll" ] && [ -f "$MANAGED/System.Core.dll" ]; then
  strict=(-noconfig -nostdlib "-r:$MANAGED/mscorlib.dll" "-r:$MANAGED/System.dll" "-r:$MANAGED/System.Core.dll")
fi

if [ ${#strict[@]} -gt 0 ] && build "${strict[@]}"; then
  echo "Built against the game's own .NET libraries."
else
  if [ ${#strict[@]} -gt 0 ]; then
    echo
    echo "NOTE: the strict build failed (errors above). Retrying with your system's Mono libraries."
    echo "      If errors say a method or overload does not exist, that is a real incompatibility: send me the output."
    echo
  fi
  build
  echo "Built against your system's Mono libraries (not checked against the game's runtime)."
fi

mkdir -p "$GAME/BepInEx/plugins"
cp -f "$OUT" "$GAME/BepInEx/plugins/"
echo "Installed: $GAME/BepInEx/plugins/SkaterXLStatsMenu.dll"
# a "fingerprint" of the file (the maker puts it on the release page, so that people can check their download)
if command -v sha256sum >/dev/null 2>&1; then
  echo "SHA-256 of the mod file: $(sha256sum "$OUT" | cut -d' ' -f1)"
fi
