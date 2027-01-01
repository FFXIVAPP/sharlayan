# AGENTS.md

Guidance for coding agents working in this repository. Subdirectories carry their own `AGENTS.md` with local detail; the closest one to the file you are editing wins.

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
| `Sharlayan/FFXIVClientStructs/` | Third-party submodule; never edit it here |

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
- **Use `-m:1` for solution builds.** The library is built twice, with and without ILRepack, into the same `obj` folder. In parallel the two builds lock each other's files and fail with "being used by another process".
- **Check that the build succeeded before trusting `--no-build` tests.** After a failed build they run the previous binaries.
- Incremental builds hide warnings. Add `--no-incremental` when checking for new ones, such as `[Obsolete]` members after a dependency bump.

## Rules

- **Never hardcode a struct offset, size or byte pattern.** Derive it from FCS. See `Sharlayan/AGENTS.md`.
- **Game memory is untrusted.** Values can change mid-read and pointers can be null or stale. Bounds-check offsets, clamp counts before allocating, and return defaults when a read fails.
- **Read only.** The library must not write to the game, inject into it, or request more process access than it needs.
- Keep `DEPENDENCY.md` and `FCSDependencyIntegrityTests` in step with any change to what is read from FCS.
- Match the surrounding code style. Comments explain why, not what.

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
