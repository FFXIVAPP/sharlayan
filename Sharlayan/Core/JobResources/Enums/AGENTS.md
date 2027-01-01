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

- Values must match the enums in FFXIVClientStructs. We copy them because its types are internal to the built library.
- Add a test comparing a new copy with the original, as `BeastmasterGaugeMapperTests` does.
