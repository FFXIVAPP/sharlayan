# Mappers

Turn FFXIVClientStructs (FCS) fields into the byte offsets in `Models/Structures/`. Each `*Mapper.cs` has a `Build()` method for one structure, and `FieldOffsetReader.cs` reads offsets and sizes that `Marshal` can't.

Because offsets are calculated at runtime, a field that moves in a game patch needs no change here.

**Choosing a lookup**

- Public field: `Marshal.OffsetOf<T>(nameof(T.Field))`, so a rename fails the build.
- Private field, or a struct `Marshal` rejects: `FieldOffsetReader.OffsetOf<T>("_field")`, plus an integrity test.
- Size: `Marshal.SizeOf<T>()` or `FieldOffsetReader.SizeOf<T>()`, pinned in `FCSStructSizes_MatchPinnedValues` when it drives a buffer or step.

**Watch for**

- Never write a literal offset. Job EXP indexes in `PlayerInfoMapper.cs` are the exception: they come from the game's `ClassJob` sheet, which FCS doesn't cover.
- `ActorItemMapper.cs` must take its size from `BattleChara`, not `Character`, because casting and status data sit beyond the end of `Character`.
- Use `-1` for fields FCS doesn't have. `0` is a real location.
- `RecastItemMapper.cs` maps both `Type` and `Category` to one field, because the game stores an `ActionCategory` id there.
- Replace `[Obsolete]` FCS fields promptly; they are removed later.
- Update `DEPENDENCY.md` and `Sharlayan.Tests/Resources/Mappers/` with every change.
