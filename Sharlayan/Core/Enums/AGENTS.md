# Core enums

Public enums for values that come straight from game memory. Each file is a class that groups related enums.

| File | Contains |
|---|---|
| `Action.cs` | Hotbar containers |
| `Actor.cs` | Job, actor type, icon, status and similar |
| `Inventory.cs` | Bag containers and materia types |

- The numbers are the game's. Never renumber or reorder them, and give new members an explicit value.
- `Actor.Job` ids are row ids in the game's `ClassJob` sheet. FFXIVClientStructs has no job enum, so read new ones from the sheet.
- The game can hold values that aren't listed here. Code using these enums must cope with them.
- Gauge-specific enums belong in `Core/JobResources/Enums/`.
