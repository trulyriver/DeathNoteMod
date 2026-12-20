#!/usr/bin/env bash
# Builds DeathNoteMod-Steam.zip: everything a player unzips into their Among Us folder.
set -euo pipefail

OUT=package
rm -rf "$OUT" DeathNoteMod-Steam.zip
mkdir -p "$OUT/BepInEx/plugins" "$OUT/CorsacCosmetics/Hats"

NUGET="$HOME/.nuget/packages"
find_dll() { find "$1" -path '*lib/net6.0/*' -name "$2" | head -n 1; }

# 1. The mod itself, plus the frameworks it runs on (exact versions it was built against).
cp DeathNoteMod/bin/Release/net6.0/DeathNoteMod.dll "$OUT/BepInEx/plugins/"
# Prefer the freshly built Reactor (supports newer game versions); fall back to the NuGet one.
REACTOR_DLL=$(find ext/Reactor/Reactor/bin/Release -name Reactor.dll 2>/dev/null | head -n 1 || true)
[ -z "$REACTOR_DLL" ] && REACTOR_DLL=$(find_dll "$NUGET/reactor/2.5.0-ci.371" Reactor.dll)
echo "Using Reactor: $REACTOR_DLL"
cp "$REACTOR_DLL" "$OUT/BepInEx/plugins/"
cp "$(find_dll "$NUGET/allofus.miraapi/0.6.1" MiraAPI.dll)" "$OUT/BepInEx/plugins/"

# 2. CorsacCosmetics (MIT licensed) loads the custom hats, plus the hats themselves.
if curl -fsSL -o "$OUT/BepInEx/plugins/CorsacCosmetics.dll" \
     https://github.com/XtraCube/CorsacCosmetics/releases/download/4.0.0/CorsacCosmetics.dll; then
  cp Cosmetics/Hats/* "$OUT/CorsacCosmetics/Hats/"
else
  echo "::warning::Could not download CorsacCosmetics; hats left out of this zip."
  rm -f "$OUT/BepInEx/plugins/CorsacCosmetics.dll"
fi

# 3. BepInEx (the mod loader), 64-bit Windows build used by the current Steam version of Among Us.
BEP_URL="https://builds.bepinex.dev/projects/bepinex_be/735/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.735%2B5fef357.zip"
if curl -fsSL -o bepinex.zip "$BEP_URL"; then
  unzip -q -o bepinex.zip -d "$OUT"
  rm -f bepinex.zip
else
  echo "::warning::Could not download BepInEx; players must install BepInEx be.735 (x64) themselves."
fi

# 4. Mini.RegionInstall (GPL-3.0) adds community servers made for modded games
#    ("Modded NA", "Modded EU", "Modded Asia"). Official Among Us servers don't allow modded lobbies.
mkdir -p "$OUT/BepInEx/config"
if curl -fsSL -o "$OUT/BepInEx/plugins/Mini.RegionInstall.dll" \
     https://github.com/miniduikboot/Mini.RegionInstall/releases/download/v1.2.0/Mini.RegionInstall.dll; then
  cp BepInExConfig/at.duikbo.regioninstall.cfg "$OUT/BepInEx/config/"
else
  echo "::warning::Could not download Mini.RegionInstall; modded servers left out of this zip."
  rm -f "$OUT/BepInEx/plugins/Mini.RegionInstall.dll"
fi

cp INSTALL.txt "$OUT/"
(cd "$OUT" && zip -q -r ../DeathNoteMod-Steam.zip .)
echo "Built DeathNoteMod-Steam.zip"
