#!/bin/bash
# Build the mod and copy the loadable parts into RimWorld's Mods folder.
# Usage: tools/deploy.sh [RimWorldDir]   Undo: rm -rf "<RimWorldDir>/Mods/BillStorageFilter"
set -euo pipefail
cd "$(dirname "$0")/.."
RW="${1:-/mnt/steam/SteamLibrary/steamapps/common/RimWorld}"
export DOTNET_ROOT="$HOME/.dotnet" PATH="$HOME/.dotnet:$PATH" DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
dotnet build Source/BillStorageFilter.csproj -c Release -p:RimWorldDir="$RW" -v q -nologo
DEST="$RW/Mods/BillStorageFilter"
# The in-game uploader writes the Workshop ID into the deployed copy; keep it in the repo.
if [ -f "$DEST/About/PublishedFileId.txt" ] && [ ! -f About/PublishedFileId.txt ]; then
    cp "$DEST/About/PublishedFileId.txt" About/
fi
rm -rf "$DEST"
mkdir -p "$DEST"
cp -r About Assemblies Languages "$DEST/"
echo "deployed to $DEST"
