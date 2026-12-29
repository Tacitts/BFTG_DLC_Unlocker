# DlcUnlocker

A BepInEx plugin for **Power Rangers: Battle for the Grid** that forces the
game's DLC ownership checks to return `true`, making locked DLC characters
selectable in local play.

## Requirements

| | |
|---|---|
| Game | Power Rangers: Battle for the Grid (PC) |
| Mod loader | [BepInEx 6 IL2CPP (bleeding-edge build)][bepinex-builds] |
| Runtime (build only) | [.NET SDK 6 or newer][dotnet-sdk] |

BepInEx 5 (Mono) will **not** work — this plugin is built for the IL2CPP
variant of BepInEx 6.

[bepinex-builds]: https://builds.bepinex.dev/projects/bepinex_be
[dotnet-sdk]: https://dotnet.microsoft.com/download

---

## Install (end user — no SDK needed)

1. Download the latest release from the [releases page](../../releases/latest)
   and keep it aside for a later step.
   > **SKIP STEP 2 and 3 if you already have this from GrimbaHack.**
2. Download a BepInEx 6 IL2CPP build for your operating system. BepInEx is a
   mod loader for Unity games and is required for this mod to work:
   [BepInEx bleeding-edge builds][bepinex-builds]


   On Windows, pick the file named
   `BepInEx-Unity.IL2CPP-win-x64-*.zip`.

3. Extract the BepInEx zip into the game's install directory. This is usually:

   ```text
   Windows: C:\Program Files (x86)\Steam\steamapps\common\Power Rangers Battle for the Grid
   Linux:   ~/.steam/steam/steamapps/common/Power Rangers Battle for the Grid
   ```

4. Launch the game once, then close it. This lets BepInEx generate its
   folders and `LogOutput.log`, and confirms the loader itself is working.

5. Copy `DlcUnlocker.dll` to:

   ```text
   <GameDir>\BepInEx\plugins\DlcUnlocker\DlcUnlocker.dll
   ```

   Create the `DlcUnlocker` folder if it doesn't exist.

6. Launch the game offline and check `<GameDir>\BepInEx\LogOutput.log` for:

   ```text
   DlcUnlocker loaded. Patched N method(s).
   ```

More detail on BepInEx itself is in the
[official installation guide][bepinex-docs].

[bepinex-docs]: https://docs.bepinex.dev/master/articles/user_guide/installation/index.html

---

## Build from source

The project resolves the game folder automatically from common Steam
library paths. If your install isn't found, use one of the fallbacks below.

```powershell
dotnet build DlcUnlocker.csproj -c Release
```

**Path resolution order**

1. `-p:GameDir="D:\path\to\game"` on the command line
2. `BFTG_DIR` environment variable
3. `game.txt` next to the `.csproj` — one line containing the game path
4. Auto-detected standard Steam library locations

**Output**

```text
bin\DlcUnlocker.dll
```

Only the `.dll` needs to be distributed. Do **not** ship the `.pdb` file —
it contains local source paths.

---

## Troubleshooting

**`Patched 0 method(s)` in the log**
The game checks DLC ownership through native Steam calls rather than
managed `SteamApps`, so this plugin has nothing to patch. A CreamAPI-style
`steam_api64.dll` replacement is the alternative route.

**Plugin not listed in the log at all**
BepInEx didn't load it. Confirm the DLL is under `BepInEx\plugins` and that
you're running BepInEx 6 IL2CPP (not BepInEx 5 Mono). Check that
`BepInEx\core` contains `BepInEx.Core.dll` and `BepInEx.Unity.IL2CPP.dll`.

**Stopped working after a game update**
Interop layouts change between game versions. Rebuild the plugin from
source against the current install.

**Antivirus / SmartScreen warning**
Unsigned custom DLLs are sometimes flagged. This is a false positive from
reputation-based scanning, not evidence of anything malicious.

---

## Disclaimer

Unofficial community project. Not affiliated with or endorsed by the
developers or publishers of Power Rangers: Battle for the Grid. For personal,
offline use.

## License

See [LICENSE](LICENSE).
