# Core

The public types consumers receive. `Reader` returns results from `Models/ReadResults/`, and those contain the objects defined here. Changing anything public is an API change for every consumer.

| Files | Purpose |
|---|---|
| `ActorItemBase.cs`, `ActorItem.cs`, `PartyMember.cs` | Characters, monsters and NPCs, with HP, position, statuses and distance helpers |
| `PlayerInfo.cs` | The local player's stats, and level and EXP per job |
| `ActionContainer.cs`, `ActionItem.cs` | Hotbars and their slots |
| `InventoryContainer.cs`, `InventoryItem.cs` | Bags and their contents |
| `ChatLogItem.cs`, `StatusItem.cs`, `EnmityItem.cs`, `TargetInfo.cs`, `Coordinate.cs` | Chat lines, status effects, enmity, targets, positions |
| `JobResourcesContainer.cs` | One property per job gauge |
| `Enums/`, `Interfaces/`, `JobResources/` | Supporting enums, matching interfaces, gauge types |

- These hold **values**. The classes with the same names in `Models/Structures/` hold **offsets**.
- No memory reading here. Resolvers in `Utilities/` fill these objects.
- Add a property to the matching interface as well; the compiler won't remind you.
- `Y` and `Z` are swapped relative to the game's own vector. Consumers rely on it, so keep it.
- `IsAgroed` means in combat, not hostile. A training dummy isn't hostile but can be engaged.
