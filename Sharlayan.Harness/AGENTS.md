# AGENTS.md - harness

Read the root `AGENTS.md` first. The harness attaches to a running client and prints live values to compare with what the game shows. It is the only check that signatures and layouts match the installed game. All of it is in `Program.cs`, built by `Sharlayan.Harness.csproj`; `harness.ps1` at the root builds and starts it.

```powershell
pwsh ./harness.ps1
```

- Run it from an **elevated** terminal with the game already running. The game blocks memory reads from non-elevated processes.
- It keeps refreshing until Ctrl+C. Read the newest `reports/harness-<timestamp>.txt`; stopping with Ctrl+C skips the copy to `harness-report.txt`, so that one is often old.
- Reports are gitignored and contain character names. Don't commit or post them as they are.
- An agent usually can't run this. Ask the user for a run, say what to look for, and don't claim live verification without one.

## Reading the report

| Section | Healthy result |
|---|---|
| `[1]` Process | Client found, module details readable |
| `[2]` Struct sizes | No warnings. Expected sizes are typed into `Program.cs`, so a mismatch may only mean that number is out of date |
| `[3]` Scanner addresses | **22 locations.** A missing key means its signature no longer matches the game |
| `[3b]`, `[3c]`, `[3d]` | Player, actors, hotbars, gauges, game state and chat match the game |
| `[4]` Lumina sheets | Every sheet lists a row count. A column hash error usually means Lumina.Excel hasn't caught up with the patch |
| `[5]` Lumina lookups | Known names resolve to ids |

## Not yet confirmed against a live client

- The Beastmaster gauge.
- `GetInventory()` contents, whose slot reads were corrected in 9.2.0.
- Bard `SoulVoice` and `RadiantFinaleCoda`, which were once reported as wrong.

When adding a field that needs checking by eye, print the raw value beside the decoded one. That shows whether the offset or the decoding is at fault.
