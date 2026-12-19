# TerrainFlow

**Does Valheim hitch every time you walk past the same hillside or approach your base?** If the ground there has been heavily reshaped, TerrainFlow may make that journey smoother.

As you move, Valheim sometimes repeats work to rebuild nearby ground. TerrainFlow remembers parts of that work and reuses them when the ground still matches. It won’t fix network lag or every cause of low frame rates.

TerrainFlow is designed to have minimal overhead in areas where terrain has not been extensively modified. Performance improvements will vary depending on the amount and type of terrain editing in your world.

## Where to install it

**Client only.** Install TerrainFlow on the computer you play on. It works in single-player and is designed for players joining a dedicated server. The server doesn’t need TerrainFlow. The mod stays off when you host a multiplayer game yourself.

Use **Valheim 1.0.32** and **BepInExPack Valheim 5.4.2360**. Install TerrainFlow through r2modman on Windows or Macheim on Mac. There’s nothing to configure. LivingMap and ShoreSync are optional.

## What we tested

We tested on Windows and Mac in one heavily edited world, both locally and on a modded dedicated server. With LivingMap and ShoreSync running, we walked the same route twice in each direction with TerrainFlow off and on. We also explored freely.

On the guided multiplayer route, pauses longer than a tenth of a second dropped from **69 to 2 on Windows** and **31 to 0 on Mac**. Each comparison covered 32 seconds per setting. These were short trials with a development build. Starting positions and camera angles varied slightly. Your world may behave differently.

## Before you play

**Experimental release.** Try a backup copy first. TerrainFlow leaves Valheim’s building support rules in place, but changing when terrain loads can affect when the game checks support. We saw support readings change with and without TerrainFlow. The four pieces we watched stayed at full health during our checks.

We tested one player at a time. We haven’t confirmed what happens when players with and without TerrainFlow meet or whether differences persist after a server restart. Avoid combining terrain optimizers while testing.

To remove TerrainFlow, quit Valheim and disable it in your mod manager. [Report a problem on GitHub](https://github.com/rug243/Valheim-TerrainFlow/issues) with your game version, other mods and what you noticed.
