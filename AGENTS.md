# AGENTS.md

Guidance for coding agents working in this repository. Every directory has its own short `AGENTS.md`. Read this one, then the one in the directory you are changing; where they differ, the closer one wins.

## What this is

Sharlayan is a public .NET 10 library, published on NuGet, that reads Final Fantasy XIV's memory from outside the process. It has many consumers, so treat every public type as API.

- Struct layouts and signatures come from [FFXIVClientStructs](https://github.com/aers/FFXIVClientStructs) (FCS), vendored as a submodule at `Sharlayan/FFXIVClientStructs/` and read by reflection at runtime.
- Game data (action, status and zone names, and so on) comes from the user's own `sqpack` files through Lumina.

| Path | Contents |
|---|---|
| `Sharlayan/` | The library |
| `Sharlayan.Tests/` | xUnit tests; no game client needed |
| `Sharlayan.Harness/` | Console tool that checks live reads against a running client |
| `DEPENDENCY.md` | Inventory of everything Sharlayan reads from FCS |
| `.github/` | CI, publishing and issue templates |
| `.nuget/` | Package source |
| `build.ps1`, `test.ps1`, `harness.ps1` | Build everything, run the tests, run the harness |
| `PublishRelease.bat`, `RenameSymbolsToPackage.ps1`, `FixLineEndings.bat` | Old helpers, unused by CI. Don't publish with them |
| `Sharlayan/FFXIVClientStructs/` | Third-party submodule with its own rules; never edit it here |

## Build and test

Windows and PowerShell 7 are required. Clone with submodules, or run `git submodule update --init --recursive`.

```powershell
# Needed on a fresh clone and after every submodule change
pwsh ./build.ps1 -SkipSubmoduleUpdate

# Everyday loop
dotnet build Sharlayan.sln -c Debug -m:1
dotnet test Sharlayan.sln -c Debug --no-build
```

- **FCS is referenced as a prebuilt DLL.** Only `build.ps1` rebuilds it. After moving the submodule, a plain `dotnet build` still compiles against the old structs, so tests pass without proving anything.
- **Use `-m:1` for solution builds.** The solution builds the library twice into the same `obj` folder, because the test and harness projects reference it with an explicit `TargetFramework`. In parallel the two builds lock each other's files and fail with "being used by another process".
- **Check that the build succeeded before trusting `--no-build` tests.** After a failed build they run the previous binaries.
- Incremental builds hide warnings. Add `--no-incremental` when checking for new ones, such as `[Obsolete]` members after a dependency bump.

## Rules

- **Never hardcode a struct offset, size or byte pattern.** Derive it from FCS. See `Sharlayan/AGENTS.md`.
- **Game memory is untrusted.** Values can change mid-read and pointers can be null or stale. Bounds-check offsets, clamp counts before allocating, and return defaults when a read fails.
- **Read only.** The library must not write to the game, inject into it, or request more process access than it needs.
- Keep `DEPENDENCY.md` and `FCSDependencyIntegrityTests` in step with any change to what is read from FCS.

## C# conventions

`.editorconfig` has the full set. The main points:

- Opening braces go on the same line, `using` lines go inside the namespace, and instance members use `this.`.
- Prefer explicit types to `var`.
- Keep types `internal` unless consumers need them, and document new public members with XML comments.
- The library has nullable reference types off; tests and harness have them on. Say in the docs when something public can be null.
- Dispose what you own, and don't swallow exceptions silently. Report them through `MemoryHandler.RaiseException`.
- No blocking on async code (`.Result`, `.Wait()`).
- Comments explain why, not what.

## Keeping AGENTS.md current

Update the nearest `AGENTS.md` in the same commit whenever you add, rename, move or remove a file, or change a behaviour it describes. `AgentsMdTests` runs in CI and fails when:

- a directory has no `AGENTS.md`;
- a source file or subdirectory isn't mentioned in its directory's `AGENTS.md`;
- a file or directory it mentions no longer exists, or a table lists one that isn't in that directory;
- it is too long: 120 lines here, 60 elsewhere.

It includes files you haven't committed yet. It can't tell whether a description is still true, and a pattern such as `*Mapper.cs` already covers new matching files, so reread the file when you change behaviour. Write only what isn't obvious from the code, put each fact in one place, and fix a length failure by trimming rather than raising the limit.

## Updating FFXIVClientStructs

1. Move the pin: `git -C Sharlayan/FFXIVClientStructs fetch`, then `checkout <sha>`.
2. Run `pwsh ./build.ps1 -SkipSubmoduleUpdate`, then build and test the solution.
3. Fix compile errors, failed integrity tests and new `[Obsolete]` warnings.
4. Diff the old and new commits for the files in `DEPENDENCY.md`. Look for changed `[StaticAddress]` patterns and for fields that kept their place but changed meaning; neither breaks the build.
5. Run the harness against a live client if you can. If you can't, say so in the PR.

After a Lumina update, also check real sheet reads with the harness. The unit tests only cover the case where no `sqpack` is found.

## Versions and releases

The version lives in `Sharlayan/version.props`.

- Agents may raise **Patch**, once per change to library behaviour or dependencies. Docs, tests and scripts don't need a bump.
- **Major** and **Minor** are the maintainers' decision. Point out when a change seems to need one, such as new public API or a major version of a dependency that consumers inherit.

Publishing is automatic:

- A push or merge to `main` publishes a **stable** NuGet package.
- A maintainer's pull request publishes `X.Y.Z-prerelease.N`.

Published versions can't be replaced, so work on a branch and open a pull request. Don't push to `main` unless a maintainer explicitly asks for it.

## Pull requests

- Say what changed, why, and what was not verified, especially anything never checked against a live client.
- Keep the text about Sharlayan itself. Don't name or plan around one particular consumer.
