# AGENTS.md - tests

Read the root `AGENTS.md` first. These tests run in CI with no game client and no `sqpack`, so nothing here may depend on a local install.

```powershell
dotnet build Sharlayan.sln -c Debug -m:1
dotnet test Sharlayan.Tests/Sharlayan.Tests.csproj -c Debug --no-build --filter "FullyQualifiedName~Gauge"
```

`build.ps1` doesn't build this project, so build the solution before using `--no-build`. `test.ps1` does everything in one step.

## What the key suites protect

| Suite | Catches |
|---|---|
| `Resources/Providers/FCSDependencyIntegrityTests` | Renamed FCS types and private fields, moved chain offsets, changed struct sizes |
| `Resources/Providers/GaugeBitFieldContractTests` | Gauge bits that no longer match FCS `[BitField]` declarations |
| `Resources/Mappers/*` | Mapper fields pointing at the wrong offset |
| `Core/PlayerInfoInterfaceParityTests` | Job fields missing from `IPlayerInfo` |

They can't catch a `[StaticAddress]` pattern that no longer matches the game, or a field whose meaning changed. Only the harness can.

## Writing tests

- A pinned number that fails after an FCS update is a prompt to look, not just a value to refresh. Confirm the reader still handles the new layout, then update the test and `DEPENDENCY.md` together.
- Comparing a mapper to the same expression it uses proves little. Pin a literal as well when the value matters.
- `Reader` and `MemoryHandler` need a live process. To test logic inside them, move it into a small pure class, as `LoggedInStateLatch` and `ChatLogResumePoint` do.
- For a new guard, break the code on purpose once and confirm the test fails.
