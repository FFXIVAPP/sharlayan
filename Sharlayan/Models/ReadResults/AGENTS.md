# Read results

What `Reader.Get...()` methods return to consumers.

| File | Returned by |
|---|---|
| `ActorResult.cs` | `GetActors()`: current, new and removed actors |
| `CurrentPlayerResult.cs` | `GetCurrentPlayer()` |
| `PartyResult.cs` | `GetPartyMembers()` |
| `TargetResult.cs` | `GetTargetInfo()` |
| `ActionResult.cs` | `GetActions()` |
| `ChatLogResult.cs` | `GetChatLog()`, with the position to pass to the next call |
| `InventoryResult.cs` | `GetInventory()` |
| `JobResourceResult.cs` | `GetJobResources()` |
| `GameStateResult.cs`, `BgmSceneInfo.cs` | `GetGameState()` and its per-scene music details |

- Readers return an empty result when data isn't available, rather than throwing. Consumers still need to check for null inside it, for example `CurrentPlayerResult.Entity` before login.
- Create a new result for every call, and make setters internal on new properties.
- `ActorResult` is a partial exception: its `Current...` dictionaries are the live stores from `Delegates/`, so they keep changing. The `New...` and `Removed...` ones hold copies.
- Renaming or removing a property breaks consumers.
