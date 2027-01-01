# Models

Supporting types that carry data between parts of the library.

| Item | Purpose |
|---|---|
| `ReadResults/` | What each `Reader.Get...()` method returns |
| `Structures/` | Byte offsets, filled by the mappers |
| `XIVDatabase/` | Action, status and zone data from the game's files |
| `ProcessModel.cs` | The game process to attach to |
| `Signature.cs` | A pattern to scan for, and the pointer path to follow |
| `Localization.cs` | One name in several languages |
| `ChatLogPointers.cs` | Chat buffer **addresses** for one read |

- `ChatLogPointers` also exists in `Structures/`, where it holds offsets. Check which one a file imports.
- Keep these as plain data. Logic belongs in `Utilities/` or `Resources/`.
