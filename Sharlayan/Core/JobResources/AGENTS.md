# Job gauges

Public types for each job's gauge, returned by `Reader.GetJobResources()` through `JobResourcesContainer`.

| Files | Jobs |
|---|---|
| `Paladin.cs`, `Warrior.cs`, `DarkKnight.cs`, `GunBreaker.cs` | Tanks |
| `WhiteMage.cs`, `Scholar.cs`, `Astrologian.cs`, `Sage.cs` | Healers |
| `Monk.cs`, `Dragoon.cs`, `Ninja.cs`, `Samurai.cs`, `Reaper.cs`, `Viper.cs` | Melee |
| `Bard.cs`, `Machinist.cs`, `Dancer.cs` | Ranged |
| `BlackMage.cs`, `Summoner.cs`, `RedMage.cs`, `Pictomancer.cs` | Casters |
| `Beastmaster.cs` | Limited job. Blue Mage has no gauge |

Enums used by these types are in `Enums/`.

- All gauges share the same memory in the game. Only the current job's values mean anything, so `GetJobResources(job)` is the better call when the job is known.
- Each type implements `IJobResource`. If a gauge has no timer, `Timer` stays at zero.
- Decoding belongs in `JobResourceResolver`, not in these classes.
- The full list of places to change for a new gauge is in `Sharlayan/AGENTS.md`.
