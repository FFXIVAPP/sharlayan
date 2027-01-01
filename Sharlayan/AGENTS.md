# Sharlayan library

The NuGet package itself: attaches to the game, finds data in its memory and returns it as C# objects.

## How a value gets read

1. `SharlayanMemoryManager.cs` creates a `MemoryHandler.cs` for a process.
2. `Resources/` builds signatures and field offsets from FFXIVClientStructs (FCS), and loads names through Lumina.
3. `Scanner.cs` finds the signatures in the background and fills `Scanner.Locations`.
4. `Reader.*.cs` reads memory at those locations, using offsets from `Models/Structures/`.
5. Resolvers in `Utilities/` turn the bytes into the public types in `Core/`.

## Files here

| Files | Purpose |
|---|---|
| `Reader.cs`, `Reader.*.cs` | The public read API, one partial file per area |
| `MemoryHandler.cs`, `MemoryLocation.cs`, `UnsafeNativeMethods.cs` | Process access and pointer chains |
| `Scanner.cs`, `Signatures.cs` | Signature scan and the scanner key names |
| `SharlayanConfiguration.cs`, `SharlayanMemoryManager.cs` | Settings and entry point for consumers |
| `LuminaLookup.cs` | Name to id lookups |
| `ClearingArrayPool.cs`, `Constants.cs` | Buffer pool, shared constants |
| `Sharlayan.csproj`, `version.props`, `ILRepack.targets` | Build, packaging and version |

Other folders: `Delegates/` (actors remembered between reads), `Models/`, `Enums/`, `Extensions/`, `Properties/`. `FFXIVClientStructs/` is a third-party submodule; don't edit it.

## Reading memory

Consumers poll these methods many times a second.

- Read a contiguous block once and parse it, rather than one call per field.
- Resolve a `Scanner.Locations[...]` entry once per call; each access walks its pointer chain again.
- Rent from `BufferPool` and return in a `finally`. Rented arrays can be longer than requested.
- Use `Peek` when failure matters. `GetInt32` and similar return `0` for both a failed read and a real zero.
- On its first successful call `GetChatLog()` skips lines already buffered, unless `ChatLogFirstRunReadsBacklog` is set.
- `ActionItem.KeyBinds` comes from `_popUpKeybindHint`; `_keybindHint` is packed binary.

## Adding a job

1. Get the job id and `ExpArrayIndex` from the game's `ClassJob` sheet.
2. Update `Core/Enums/Actor.cs`, both `PlayerInfo` classes, `IPlayerInfo`, `PlayerInfoMapper` and `PlayerInfoResolver`.
3. If FCS has a gauge, add the `Core/JobResources/` and `Models/Structures/` types, the property on both containers, and the mapper, resolver and `Reader.JobResource.cs` entries.
4. Add tests and update `DEPENDENCY.md`.

## Packaging

- FCS and `InteropGenerator.Runtime` are merged into `Sharlayan.dll` and made internal, so never expose their types. Lumina, NLog and Newtonsoft.Json stay normal dependencies that consumers inherit.
- `Sharlayan.xml` and `NLog.xsd` are generated but tracked. Commit them when their content really changes.
