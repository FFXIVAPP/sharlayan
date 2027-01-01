# Delegates

Internal stores that remember actors and party members between reads. Despite the name, these aren't C# delegates.

| File | Remembers |
|---|---|
| `PCWorkerDelegate.cs` | Player characters, and the current user |
| `NPCWorkerDelegate.cs` | NPCs, event objects and anything that is not a player or monster |
| `MonsterWorkerDelegate.cs` | Monsters |
| `PartyWorkerDelegate.cs` | Party members |
| `ChatLogWorkerDelegate.cs` | A paused flag; not currently used |

`Reader` owns one of each. `GetActors()` uses them to report new and removed actors, and resolvers use them to turn an entity id into an actor.

- Most NPCs are keyed by `NPCID2`, everything else by entity id. Using the wrong key creates duplicates.
- Actors that disappear are kept briefly before removal, because the game drops them for a moment during zone changes.
- Consumers may poll from several threads, so keep the collections concurrent.
