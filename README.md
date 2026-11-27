# Animals at Work Vehicle Cargo Fix

Shows the real cargo capacity of [Vehicle Framework](https://steamcommunity.com/sharedfiles/filedetails/?id=3014915404) vehicles in their inspect panel when [Animals at Work - Plowing](https://steamcommunity.com/sharedfiles/filedetails/?id=3766198499) is active.

## Why this exists

Animals at Work - Plowing adds a "Cargo: X / 300 kg" line to every pawn that carries cargo. The 300 kg is its animal cart limit, and it is also shown on vehicles. A Vanilla Vehicles Expanded Mule with 620 kg of capacity looked like it had been cut in half.

## What it does

On vehicles, the 300 in that line is replaced with the vehicle's real cargo capacity from Vehicle Framework (for example "Cargo: 605 / 620 kg"). Animals keep the original line.

Only the text changes. Neither mod's carrying or hauling logic is touched.

## Compatibility

- Requires Vehicle Framework and Animals at Work - Plowing.
- If Animals at Work changes this line in an update, the fix turns itself off and says so in the log. Log tag: `[Animals at Work Vehicle Cargo Fix]`.

## AI disclosure

This mod was coded with AI assistance. I directed the work, made the design decisions and tested it in my own game with about 500 mods.

## Requirements

- RimWorld 1.7
- Harmony
- Vehicle Framework
- Animals at Work - Plowing

## Saves

Safe to add to or remove from an existing save. It stores nothing in the save.

## Building

Requires the .NET 10 SDK, RimWorld 1.7 and Vehicle Framework installed. From `Source/`:

```
dotnet build -c Release
```

The project references the game's `Assembly-CSharp.dll` and Vehicle Framework's 1.7 assemblies directly. Animals at Work is found at runtime by name, so it is not needed to build. Set `RimWorldDir` and `VehicleFrameworkDir` if yours are elsewhere:

```
dotnet build -c Release -p:RimWorldDir="C:\Games\RimWorld" -p:VehicleFrameworkDir="C:\...\294100\3014915404\1.7\Assemblies"
```

The output is written to `1.7/Assemblies/`.

## License

[Creative Commons Attribution-NonCommercial 4.0 International (CC BY-NC 4.0)](LICENSE). You can share and adapt this mod for non-commercial purposes, as long as you credit SirApoka and indicate any changes.

Portions of the materials used to create this content/mod are trademarks and/or copyrighted works of Ludeon Studios Inc. All rights reserved by Ludeon. This content/mod is not official and is not endorsed by Ludeon.
