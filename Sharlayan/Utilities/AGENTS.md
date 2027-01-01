# Utilities

Turns raw bytes into public objects, and holds the logic `Reader` shares.

| Files | Purpose |
|---|---|
| `ActorItemResolver.cs`, `PartyMemberResolver.cs`, `PlayerInfoResolver.cs`, `JobResourceResolver.cs` | Build `Core/` objects from a byte buffer |
| `GaugeBitField.cs` | Positions of gauge values that share a byte |
| `SharlayanBitConverter.cs` | Bounds-checked conversions |
| `ChatLogReader.cs`, `ChatLogResumePoint.cs`, `ChatEntry.cs`, `ChatCleaner.cs`, `XMLCleaner.cs` | Read, position, parse and clean chat |
| `ActionLookup.cs`, `StatusEffectLookup.cs`, `ZoneLookup.cs`, `LocalizationHelper.cs` | Names by id and language |
| `LoggedInStateLatch.cs` | Keeps the player through brief gaps in zone changes |
| `JsonUtilities.cs` | Public JSON helpers; not used internally |

- **Bytes are untrusted.** Use `SharlayanBitConverter.TryTo...` or check bounds, and clamp lengths before allocating. Chat includes text written by other players.
- One bad field should give a default, not lose the rest of the object.
- Declare packed bits in `GaugeBitField.cs`; don't mask inline.
- Resolvers run for hundreds of actors per read. Avoid allocations, and use `[ThreadStatic]` for reused buffers, since consumers may call from several threads.
- Keep decisions in pure classes like `ChatLogResumePoint` so they can be tested without a game.
- `JsonUtilities` must keep `TypeNameHandling.None`; anything else lets untrusted JSON create arbitrary types.
