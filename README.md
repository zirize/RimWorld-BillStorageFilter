# Bill Storage Filter

![Preview](About/Preview.png)

Keeps the storage menus of a bill short. Stockpiles and storage groups that cannot hold the product are folded into one line instead of being listed one by one as "(incompatible)".

## Features

- **Only usable storage in the menu:** everything else is behind a single "Incompatible storage (N)..." line at the bottom.
- **Still there when you need it:** click that line to see which storage does not accept the product.
- **Both menus in the bill's details window:** where to take the product, and where to count it for "Do until you have X".

If only one storage is incompatible, the menu stays as it is.

## Compatibility

- RimWorld 1.7. Requires [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077).
- Changes only how the menus are listed. Which storage a bill can use is still up to the game.
- Safe to add or remove at any time: nothing is stored in your save.

Languages: English, Korean.

## Get it

Steam Workshop: https://steamcommunity.com/sharedfiles/filedetails/?id=3862166487

To install by hand, copy `About/`, `Assemblies/` and `Languages/` into `RimWorld/Mods/BillStorageFilter/`. The built DLL is included.

## Build

You need the .NET 10 SDK, a RimWorld 1.7 install, and the Harmony mod (its `0Harmony.dll` is looked up in the Workshop folder; override with `-p:HarmonyDll=/path/to/0Harmony.dll`).

```bash
dotnet build Source/BillStorageFilter.csproj -c Release -p:RimWorldDir=/path/to/RimWorld   # writes Assemblies/BillStorageFilter.dll
tools/deploy.sh /path/to/RimWorld                                            # builds and copies the mod into Mods/BillStorageFilter
```

`tools/deploy.sh` expects the SDK in `~/.dotnet` or on the `PATH`, and replaces the whole `Mods/BillStorageFilter` folder.

## License

MIT, see [LICENSE](LICENSE).
