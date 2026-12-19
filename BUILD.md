# Building TerrainFlow

Open TerrainFlow.csproj in Rider or use .NET SDK 10.0.405. Supply your own Valheim 1.0.32 files and BepInEx 5.4.23.6 core. The project builds a managed AnyCPU assembly against local game libraries. No game binaries are distributed.

On macOS the default Steam location is detected. For a custom install or Windows, set ValheimRoot to the directory containing valheim_Data or valheim.app and CoreDir to the profile's BepInEx/core directory. Example for PowerShell from the repository root

    dotnet build TerrainFlow.csproj -c Release -warnaserror "-p:ValheimRoot=C:\Games\Valheim" "-p:CoreDir=C:\Profiles\Test\BepInEx\core"

For a default macOS installation

    dotnet build TerrainFlow.csproj -c Release -warnaserror

Run the offline checks with `dotnet run --project tests -c Release`. The checks compile the same source against lightweight stand-ins. They exercise scope, fallback, caching and session behaviour without starting the game. They cannot verify runtime Harmony binding or Unity behaviour.

Run `python3 -B pack.py` with Python 3.12 after building. The script writes the Thunderstore and source archives to dist.

## Scope and multiplayer checks

The plugin optimizes eligible DevGround1 paint and smoothing calls. It validates input pixels before paint reuse and reads live heights when applying cached smoothing weights. Other operations use native processing. No server component, custom network messages or support patches are included.

On a remote client, check for `TerrainFlow active on remote client` and `TerrainFlow used paint reuse and smoothing in this session` on a known affected route. Dedicated processes and multiplayer hosts should remain inactive.
