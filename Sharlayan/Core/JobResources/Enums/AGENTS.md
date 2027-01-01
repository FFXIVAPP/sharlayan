# Gauge enums

Enums used by the gauge types in the parent directory.

| File | Job |
|---|---|
| `AstrologianCard.cs`, `AstrologianDraw.cs` | Astrologian |
| `AstrologianSeal.cs` | Astrologian; not currently used |
| `BardSong.cs` | Bard (defines `SongFlags`) |
| `BeastChakraType.cs`, `NadiFlags.cs` | Monk |
| `BeastmasterAffinity.cs` | Beastmaster |
| `DanceStep.cs` | Dancer |
| `DragoonMode.cs` | Dragoon |
| `Iaijutsu.cs`, `KaeshiAction.cs` | Samurai |
| `PictoFlags.cs` | Pictomancer (defines `CanvasFlags` and `CreatureFlags`) |
| `DreadCombo.cs`, `SerpentCombo.cs` | Viper |
| `AetherFlags.cs` | Summoner |

- Where FFXIVClientStructs has the same enum, values must match it. We copy them because its types are internal to the built library. A few, such as `DragoonMode` and `Iaijutsu`, are our own.
- Add a test comparing a new copy with the original, as `BeastmasterGaugeMapperTests` does.
