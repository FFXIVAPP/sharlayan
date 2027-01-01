# XIVDatabase models

Names and details of actions, statuses and zones, loaded from the user's own game files.

| File | Describes |
|---|---|
| `ActionItem.cs` | An action or ability |
| `StatusItem.cs` | A status effect, including stacks and whether it can be dispelled |
| `MapItem.cs` | A zone |

`LuminaXivDatabaseProvider` fills them at startup. `ActionLookup`, `StatusEffectLookup` and `ZoneLookup` in `Utilities/` serve them.

- `ActionItem` and `StatusItem` also exist in `Core/`, where they mean a hotbar slot and an active effect. Alias the import when a file needs both.
- Many `ActionItem` properties date from an older data source and may not be filled. Check the provider before relying on one.
