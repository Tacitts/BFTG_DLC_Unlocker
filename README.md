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

1. Download the latest DlcUnlocker release and keep it aside for a later step.
(SKIP STEP 2 and 3 IF YOU HAVE THIS FROM GRIMBAHACK)
2.  Download BepInEx 6 IL2CPP for your operating system. 
   BepInEx is a mod loader for Unity games and is required for this mod.

   Windows: https://builds.bepinex.dev/projects/bepinex_be
            (look for a file named BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.*.zip)

   Linux:   the same bleeding-edge page, but you will need to build or
            obtain the IL2CPP Linux package separately — this mod was
            tested on Windows.

3. Extract the BepInEx zip into the game's install directory.
   This is usually:
     Windows: C:\Program Files (x86)\Steam\steamapps\common\Power Rangers Battle for the Grid
     Linux:   ~/.steam/steam/steamapps/common/Power Rangers Battle for the Grid

4. Run the game once and then close it. This lets BepInEx generate its
   folders and LogOutput.log, and confirms the loader itself is working.

5. Copy DlcUnlocker.dll to:
     <GameDir>\BepInEx\plugins\DlcUnlocker\DlcUnlocker.dll

6. Launch the game offline and check <GameDir>\BepInEx\LogOutput.log for:
     "DlcUnlocker loaded. Patched N method(s)."
