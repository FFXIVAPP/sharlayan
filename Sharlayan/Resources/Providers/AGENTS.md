# Providers

Build the scanner's signatures and load names from the game's files.

| File | Purpose |
|---|---|
| `FFXIVClientStructsDirectProvider.cs` | The active provider. Maps each of the 22 scanner keys to a type and offsets |
| `FFXIVClientStructsSignatureExtractor.cs` | Finds `[StaticAddress]` attributes and converts them to signatures |
| `LuminaXivDatabaseProvider.cs` | Loads actions, statuses and zones |
| `LuminaGameDataCache.cs` | Finds `sqpack` and shares one open Lumina instance |

- Don't write byte patterns by hand; take them from FFXIVClientStructs (FCS).
- FCS types are looked up **by name**. If one is renamed, its key silently disappears, so each name needs an entry in `FCSDependencyIntegrityTests`.
- `CHATLOG`, `HOTBAR` and `RECAST` follow a chain of pointers that is only valid once the game's UI has loaded.
- Right after a patch, Lumina.Excel may not match the game's sheets. Catch the error, and carry on without that sheet.
- When adding a key, also update `Signatures.cs`, `DEPENDENCY.md` and the count of 22 in this file, `Sharlayan.Harness/AGENTS.md` and `DEPENDENCY.md`.
