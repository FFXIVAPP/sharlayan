# Sharlayan

[![CI](https://img.shields.io/github/actions/workflow/status/FFXIVAPP/sharlayan/ci.yml?branch=main&label=CI)](https://github.com/FFXIVAPP/sharlayan/actions/workflows/ci.yml)
[![Release](https://img.shields.io/github/actions/workflow/status/FFXIVAPP/sharlayan/release.yml?branch=main&label=release)](https://github.com/FFXIVAPP/sharlayan/actions/workflows/release.yml)
[![NuGet](https://img.shields.io/nuget/v/Sharlayan.svg?label=nuget)](https://www.nuget.org/packages/Sharlayan/)
[![NuGet Pre-release](https://img.shields.io/nuget/vpre/Sharlayan.svg?label=nuget%20pre-release)](https://www.nuget.org/packages/Sharlayan/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Sharlayan.svg)](https://www.nuget.org/packages/Sharlayan/)
[![Discord](https://img.shields.io/badge/Discord-Join-5865F2?logo=discord&logoColor=white)](https://discord.gg/sbXGYmNTuE)

Out-of-process memory reader for **Final Fantasy XIV** (Windows, DirectX 11). Originally a component of FFXIVAPP, Sharlayan has since been split into its own library. It exposes a stable C# API for reading game state (the player, party, actors, hotbars, chat log, inventory, job gauges, etc.) without injecting into the game process.

## What's new in 9.0

The long-dead [sharlayan-resources](https://github.com/FFXIVAPP/sharlayan-resources) JSON feed is gone. Signatures, struct offsets, and game-data lookups now come from two actively maintained upstreams:

- **[FFXIVClientStructs](https://github.com/aers/FFXIVClientStructs)** (vendored as a git submodule and ILRepacked into `Sharlayan.dll`) provides the game struct layouts and `[StaticAddress]` byte patterns.
- **[Lumina](https://github.com/NotAdam/Lumina)** reads `sqpack` directly for `xivdatabase` content - action names, status effects, territory/map rows - so the library no longer ships a separate JSON mirror of the game's Excel data.

`FFXIVClientStructsDirect` is the default provider. The legacy JSON-feed-backed provider was removed in the 9.0 rebuild; there is no fallback path.

## Upgrading to 9.3

9.3.0 moves the Lumina dependency from 7.x to 8.x. If your project references Lumina directly, move it to 8.0.1 or later, otherwise NuGet can report a package downgrade (`NU1605`).

## Installation

```powershell
dotnet add package Sharlayan
```

Sharlayan targets .NET 10. To build from source, clone with submodules and run `pwsh ./build.ps1 -SkipSubmoduleUpdate`, which needs PowerShell 7 and the .NET 10 SDK.

## Usage

```csharp
using System.Diagnostics;
using Sharlayan;
using Sharlayan.Models;

Process game = Process.GetProcessesByName("ffxiv_dx11").FirstOrDefault()
              ?? throw new InvalidOperationException("FFXIV not running");

SharlayanConfiguration configuration = new() {
    ProcessModel = new ProcessModel { Process = game },
    // ResourceProvider defaults to FFXIVClientStructsDirect since 9.0.
    // GameInstallPath is optional. Lumina reads action, status and zone names
    // from sqpack here, or from the running game's folder if it isn't set.
    GameInstallPath = Path.GetDirectoryName(game.MainModule!.FileName),
};

MemoryHandler handler = SharlayanMemoryManager.Instance.AddHandler(configuration);

// FFXIV's anti-tamper (ACG) blocks PROCESS_VM_READ from non-elevated processes -
// your consumer must run as Administrator or AddHandler will fail to attach.
```

Signature scanning runs in the background after `AddHandler`. Wait for the `OnMemoryLocationsFound` event, or check the matching `CanGet...()` method, before relying on a result. `GetCurrentPlayer()` has no such method; its `Entity` is null until a character is logged in.

Reading:

```csharp
var player = handler.Reader.GetCurrentPlayer().Entity;
if (player != null) {
    Console.WriteLine($"{player.Name} - {player.Job} Lv.{player.Level} HP {player.HPCurrent}/{player.HPMax}");
}

var actors  = handler.Reader.GetActors();        // PCs, NPCs, monsters
var party   = handler.Reader.GetPartyMembers();
var target  = handler.Reader.GetTargetInfo();
var chat    = handler.Reader.GetChatLog();       // first call primes the cursor; see below
var actions = handler.Reader.GetActions();       // hotbars + recast timers
var gauges  = handler.Reader.GetJobResources();  // job gauges; pass a job to resolve only that one
var bags    = handler.Reader.GetInventory();
var state   = handler.Reader.GetGameState();     // login, cutscene, duty finder, weather, music
```

To keep reading chat, pass the position from the previous result:

```csharp
chat = handler.Reader.GetChatLog(chat.PreviousArrayIndex, chat.PreviousOffset);
```

The first call skips lines already in the game's chat buffer. Set `ChatLogFirstRunReadsBacklog = true` in the configuration to receive them, for example to catch the login messages.

When switching processes:

```csharp
SharlayanMemoryManager.Instance.RemoveHandler(configuration.ProcessModel.ProcessID);
```

## Harness

`pwsh .\harness.ps1` (from an elevated terminal) builds Sharlayan + the `Sharlayan.Harness` tool, attaches to the running client, and produces a diagnostic report at `reports/harness-<timestamp>.txt`. Useful both for verifying a new FCS submodule bump and for eye-checking live-read fields against what you see in-game.

## Contributing

[AGENTS.md](AGENTS.md) covers building, testing, project rules and releases, for people as well as coding agents. [DEPENDENCY.md](DEPENDENCY.md) lists everything Sharlayan reads from FFXIVClientStructs.

## Credits

Sharlayan's 9.0 rebuild is built on the work of several upstream projects. Each retains its own license notice inside `Sharlayan/FFXIVClientStructs/LICENSE` and the respective NuGet packages; the MIT terms below reproduce as required:

- **[FFXIVClientStructs](https://github.com/aers/FFXIVClientStructs)** - MIT, © 2021-2026 aers. Provides every game struct layout and the `[StaticAddress]` signatures Sharlayan resolves at runtime.
- **[Lumina](https://github.com/NotAdam/Lumina)** and **Lumina.Excel** - MIT, © NotAdam and contributors. `sqpack` / Excel data loader used for actions, statuses, and territory data.
- **[Newtonsoft.Json](https://www.newtonsoft.com/json)** - MIT, © James Newton-King. JSON serialisation helpers.
- **[NLog](https://nlog-project.org/)** - BSD-3-Clause, © NLog authors.
- **[ILRepack](https://github.com/gluck/il-repack)** - Apache 2.0. Merges `FFXIVClientStructs.dll` + `InteropGenerator.Runtime.dll` into `Sharlayan.dll` at build time.

## License

Sharlayan is MIT-licensed - see [LICENSE.md](LICENSE.md). Not affiliated with or endorsed by Square Enix.

© 2010-2026 SQUARE ENIX CO., LTD. All Rights Reserved. A REALM REBORN is a registered trademark or trademark of Square Enix Co., Ltd. FINAL FANTASY, SQUARE ENIX and the SQUARE ENIX logo are registered trademarks or trademarks of Square Enix Holdings Co., Ltd.
