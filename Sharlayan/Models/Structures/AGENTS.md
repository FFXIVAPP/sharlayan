# Structures

Where each field sits in game memory. Every `int` here is a **byte offset**, not a value.

Mappers in `Resources/Mappers/` fill these from FFXIVClientStructs (FCS), `StructuresContainer.cs` groups them, and readers and resolvers use them through `MemoryHandler.Structures`.

| Files | Describe |
|---|---|
| `ActorItem.cs`, `PartyMember.cs`, `PlayerInfo.cs`, `StatusItem.cs` | Characters and statuses |
| `TargetInfo.cs`, `EnmityItem.cs`, `HateItem.cs` | Targets, monsters attacking you, enmity on your target |
| `HotBarItem.cs`, `RecastItem.cs` | Hotbar slots and their cooldown state |
| `InventoryContainer.cs`, `InventoryItem.cs` | Bags and slots |
| `ChatLogPointers.cs` | Chat buffer |
| `JobResources.cs`, `JobResources.*.cs` | Gauges, one partial file per job |

- Never assign a number here. Values come from the mappers.
- `SourceSize` and `ItemSize` set how much is read and the step between entries. A wrong one corrupts every entry after the first.
- `-1` means FCS has no matching field. Code must skip it, not read from it.
