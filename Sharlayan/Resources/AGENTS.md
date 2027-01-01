# Resources

Supplies what the library needs to understand the game: where things are, how they are laid out, and what ids mean.

| Item | Purpose |
|---|---|
| `Providers/` | Build signatures and load game data |
| `Mappers/` | Work out field offsets |
| `IResourceProvider.cs` | Contract for a source of offsets, signatures and names |
| `ResourceProviderFactory.cs`, `ResourceProviderKind.cs` | Choose a provider; there is currently one |
| `PeHeaderReader.cs` | Reads an executable's image base; not currently used |

`MemoryHandler` uses these at startup. FFXIVClientStructs (FCS) supplies layouts and signatures, and Lumina supplies names.

- Consumers can't plug in their own provider: the factory only knows the enum's values.
- Work here runs once, so reflection is fine. Cache the results, because readers run many times a second.
- Losing one source shouldn't break the rest. Without game files, names are missing but memory reads still work.
