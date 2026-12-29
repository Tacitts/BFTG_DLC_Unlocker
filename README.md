# DlcUnlocker (Power Rangers: Battle for the Grid)

BepInEx 6 IL2CPP plugin that forces DLC ownership checks to return true
(offline use only).

## Requirements
- .NET SDK 6 or newer (to build)
- BepInEx 6 IL2CPP already installed in the game folder (to run)

## Build
    dotnet build DlcUnlocker.csproj -c Release

The game folder is found automatically from common Steam library paths.
If it isn't found, pick one:
    - dotnet build DlcUnlocker.csproj -c Release -p:GameDir="D:\path\to\game"
    - set BFTG_DIR environment variable
    - copy game.txt.example to game.txt and write the path on one line

Output: bin\DlcUnlocker.dll

## Install (end user — no SDK needed)
Copy bin\DlcUnlocker.dll to:
    <GameDir>\BepInEx\plugins\DlcUnlocker\DlcUnlocker.dll

Launch the game offline. Check BepInEx\LogOutput.log for:
    DlcUnlocker loaded. Patched N method(s).

## Notes
- Offline only. Do not use in online lobbies.
- Back up your save file before testing.
