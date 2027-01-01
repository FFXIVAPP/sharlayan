# Tests: Core

Tests for the public value types and for decision logic that can run without a game.

| File | Protects |
|---|---|
| `PlayerInfoInterfaceParityTests.cs` | Every `PlayerInfo` property is also on `IPlayerInfo`. Fails when a new job is only half added |
| `StatusItemTests.cs` | `StatusItem` helpers such as beneficial and detrimental |
| `ChatLogResumePointTests.cs` | Where chat reading starts on the first read |

- Use plain in-memory values. If a test seems to need `Reader` or `MemoryHandler`, move the logic into a small pure class first.
- `MPMax` is a known exception in the parity test. Don't add others without a reason in the code.
