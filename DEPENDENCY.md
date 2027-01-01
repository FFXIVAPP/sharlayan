# FFXIVClientStructs dependency surface

Sharlayan 9 vendors [FFXIVClientStructs](https://github.com/aers/FFXIVClientStructs) as a git submodule at `Sharlayan/FFXIVClientStructs/`. This file catalogues exactly which FCS files Sharlayan reaches into, what we read from each, and the failure mode when an upstream change breaks the contract.

**Keep this file in sync** with `Sharlayan/Resources/Mappers/*`, `Sharlayan/Resources/Providers/FFXIVClientStructsDirectProvider.cs`, and `Sharlayan/Reader.GameState.cs`. A companion test at `Sharlayan.Tests/Resources/Providers/FCSDependencyIntegrityTests.cs` asserts at compile/run time that every binding in this file still resolves against the current submodule — run it after every FCS submodule bump.

All paths below are relative to `Sharlayan/FFXIVClientStructs/FFXIVClientStructs/`.

---

## Core singletons (`[StaticAddress]` scanned at runtime)

Each of these has a `public static partial Instance()` method decorated with `[StaticAddress(pattern, relativeFollowOffset, isPointer)]`. `FFXIVClientStructsSignatureExtractor` reflects over the attribute and converts the triple into a Sharlayan `Signature` at provider startup. If the attribute is removed or the type is renamed, the corresponding scanner key silently stops resolving.

| File | Type | Sharlayan scanner key(s) | Read at |
|---|---|---|---|
| `FFXIV/Client/Game/Object/GameObjectManager.cs` | `GameObjectManager` | `CHARMAP` | `_indexSorted` @ +0x20 (819-slot `Pointer<GameObject>` array) |
| `FFXIV/Client/Game/UI/PlayerState.cs` | `PlayerState` | `PLAYERINFO` | struct base (+0); per-job levels & EXP, Base{Str,Dex,Vit,Int,Mnd,Pie} |
| `FFXIV/Client/Game/Group/GroupManager.cs` | `GroupManager` | `PARTYMAP` (+0x20), `PARTYCOUNT` (+0x7FFC) | `MainGroup._partyMembers[0]` / `MainGroup.MemberCount` |
| `FFXIV/Client/Game/Control/TargetSystem.cs` | `TargetSystem` | `TARGET` | `Target` / `MouseOverTarget` / `FocusTarget` / `PreviousTarget` / `TargetObjectId` |
| `FFXIV/Client/Game/InventoryManager.cs` | `InventoryManager` | `INVENTORY` | `Inventories` pointer @ +0x1E08 |
| `FFXIV/Client/Game/JobGaugeManager.cs` | `JobGaugeManager` | `JOBRESOURCES` | struct base (+0); 22 gauges overlay at +0x08 |
| `FFXIV/Client/Game/GameMain.cs` | `GameMain` | `GAMEMAIN` (+0), `MAPINFO` (+0x4118) | `TerritoryLoadState` @ +0x4100; `TransitionTerritoryTypeId` / `CurrentMapId` |
| `FFXIV/Client/Game/UI/TerritoryInfo.cs` | `TerritoryInfo` | `ZONEINFO` | `MapIdOverride` @ +0x14 |
| `FFXIV/Client/Game/UI/UIState.cs` | `UIState` | `ENMITYMAP` (+0x08), `ENMITY_COUNT` (+0x108), `AGROMAP` (+0x110), `AGRO_COUNT` (+0xA10) | `Hate._hateInfo` / `Hate.HateArrayLength` / `Hater._haters` / `Hater.HaterCount` |
| `FFXIV/Client/Game/Conditions.cs` | `Conditions` | `CONDITIONS` | bool array (one byte per condition); 35 / 58 / 78 for cutscenes, 45 / 51 for moving between areas |
| `FFXIV/Client/Game/UI/ContentsFinder.cs` | `ContentsFinder` | `CONTENTSFINDER` | `QueueInfo.QueueState` @ +0x75 |
| `FFXIV/Client/Game/WeatherManager.cs` | `WeatherManager` | `WEATHER` | `WeatherId` @ +0x64 |
| `FFXIV/Client/Game/BGMSystem.cs` | `BGMSystem` | `BGMSYSTEM` | `Scenes` StdVector @ +0xC0 walked: each scene exposes `PlayingBgmId` (+0x0E), `BgmId` (+0x0C), `PreviousBgmId` (+0x10), `PlayState` (+0x50), `EnableCustomFade` (+0x30), `FadeOutTime` (+0x38), `FadeInTime` (+0x3C) into `BgmScenes[]`. Per-scene Lumina preset fades (`Preset*` floats in seconds) sourced from `BGMFade.SceneIn` → `BGMFadeType` (FadeOutTime / FadeInTime / FadeInStartTime / ResumeFadeInTime). Highest-priority non-silence `PlayingBgmId` also flat-mapped to `CurrentBgmId/SceneId/TargetId`. `isPointer=true` |
| `FFXIV/Client/Sound/SoundManager.cs` | `SoundManager` | `SOUNDMANAGER` | `ActiveSoundDataListHead` @ +0x230 walked via `ISoundData.Next` (+0x18) reading `SoundData.IsLoadingSoundResource` (+0xB8) → `AnySoundLoading`. First 8 floats of private `_FFTBlue1` (+0x1360, post-master-volume music-bus FFT) summed → `IsBgmAudible`. `isPointer=true` |
| `FFXIV/Client/System/Framework/Framework.cs` | `Framework` | `CHATLOG`, `HOTBAR` | Multi-hop base for UIModule chain (see below); `isPointer=true` |
| `FFXIV/Component/GUI/AtkStage.cs` | `AtkStage` | `RECAST` | Multi-hop base for NumberArray chain (see below); `isPointer=true` |

---

## Multi-hop chain dependencies (reflection-derived)

`CHATLOG`, `HOTBAR`, and `RECAST` walk a chain of FCS structs. Every hop offset is computed at provider-build time via `FieldOffsetReader.OffsetOf<T>(nameof(Field))`, which reads the `[FieldOffset]` attribute. When FCS bumps an offset, the scanner key automatically lands on the new address — no code change needed. The integrity test pins the **current known-good values** so a submodule bump that moved a field fails loudly and prompts a `DEPENDENCY.md` refresh.

### CHATLOG: `Framework` → `UIModule` → `RaptureLogModule`

| File | Field | Used offset | Why |
|---|---|---|---|
| `FFXIV/Client/System/Framework/Framework.cs` | `Framework.UIModule` | `0x2B68` | Deref hop to `UIModule*` |
| `FFXIV/Client/UI/UIModule.cs` | `UIModule.RaptureLogModule` | `0x1AC0` | Trailing offset to land on RaptureLogModule (was `0x19E0`; bumped by FCS "Update UIModule") |
| `FFXIV/Client/UI/Misc/RaptureLogModule.cs` | (exposed via `FFXIV/Component/Log/LogModule.cs`) | n/a | RaptureLogModule contains a `LogModule` instance Sharlayan parses via `ChatLogPointersMapper` |
| `FFXIV/Component/Log/LogModule.cs` | `LogModule.LogMessageIndex` / `LogMessageData` | `Marshal.OffsetOf` | Two `StdVector<T>` offsets (First/Last/End) for the ring buffer |

### HOTBAR: `Framework` → `UIModule` → `RaptureHotbarModule._hotbars[0]`

| File | Field | Used offset |
|---|---|---|
| `FFXIV/Client/System/Framework/Framework.cs` | `Framework.UIModule` | `0x2B68` |
| `FFXIV/Client/UI/UIModule.cs` | `UIModule.RaptureHotbarModule` | `0x57C60` (was `0x57B80`; bumped by FCS "Update UIModule") |
| `FFXIV/Client/UI/Misc/RaptureHotbarModule.cs` | `_hotbars` private array | `0xA0` (additive) |
| `FFXIV/Client/UI/Misc/RaptureHotbarModule.HotbarSlot.cs` | `HotbarSlot.PopUpHelp` / `.CommandId` / `_popUpKeybindHint` | `Marshal.OffsetOf` / `FieldOffsetReader` |

### RECAST: `AtkStage` → `AtkArrayDataHolder` → `NumberArrays[ActionBar]` → `IntArray` + 60

| File | Field / hop | Used offset | Why |
|---|---|---|---|
| `FFXIV/Component/GUI/AtkStage.cs` | `AtkStage.AtkArrayDataHolder` | `0x38` | Deref |
| `FFXIV/Component/GUI/AtkArrayDataHolder.cs` | `NumberArrays**` | `0x18` | Deref |
| `FFXIV/Component/GUI/AtkArrayData.cs` | `NumberArrayType.ActionBar` enum value | `7` (× 8 = `0x38` byte offset into the NumberArrays table) | Index selection |
| `FFXIV/Component/GUI/NumberArrayData.cs` | `NumberArrayData.IntArray` | `0x28` | Deref to `int*` |
| `FFXIV/Client/UI/Arrays/ActionBarNumberArray.cs` | `_bars` private array | `60` (=15 × 4, skips `HotBarLocked` header) | Trailing add |
| `FFXIV/Client/UI/Arrays/Common/ActionBarSlotNumberArray.cs` | per-slot fields | `Marshal.OffsetOf` | Reader.Actions indexes into this |

---

## Struct-field mappings (compile-time checked via `Marshal.OffsetOf<T>(nameof(T.Field))`)

Each entry below is `Sharlayan.Resources.Mappers.*Mapper.Build()` computing a byte offset from an FCS field. Because they use `nameof(FCSType.Field)`, an upstream rename is caught at **compile time** (Sharlayan.csproj won't build). Listed here so DEPENDENCY.md is a complete inventory — the integrity test covers them only via "Build does not throw".

| Mapper | FCS file(s) | Fields consumed |
|---|---|---|
| `ActorItemMapper` | `FFXIV/Client/Game/Object/GameObject.cs` + `FFXIV/Client/Game/Character/Character.cs` + `FFXIV/Client/Game/Character/CharacterData.cs` + `FFXIV/Client/Game/Character/BattleChara.cs` + `FFXIV/Client/Game/Character/CastInfo.cs` + `FFXIV/Common/Math/Vector3.cs` | GameObject `_name`, Character `EntityId` / `OwnerId` / `ObjectKind` / `Rotation` / `HitboxRadius` / `FateId` / `BaseId` / `CurrentDistance` / `Position` / `Health` / `MaxHealth` / `Mana` / `GatheringPoints` / `MaxGatheringPoints` / `CraftingPoints` / `MaxCraftingPoints` / `TitleId` / `ClassJob` / `Level` / `Icon` / `GMRank` / `TargetId` / `NameId` / `CombatTaggerId` / `TargetableStatus` / `EventId` / `RenderFlags` / `Flags`; BattleChara `CastInfo` / `StatusManager`, `SourceSize` = `FieldOffsetReader.SizeOf<BattleChara>()` (per-actor read size; CastInfo/StatusManager offsets exceed `sizeof(Character)`); CastInfo `IsCasting` / `Interruptible` / `ActionId` / `TargetId` / `CurrentCastTime` / `TotalCastTime`; unmapped fields (`ActionStatus`/`DifficultyRank`/`Gathering*`/`GrandCompany*`/`ModelID`/`Status`) = `-1` sentinel |
| `PartyMemberMapper` | `FFXIV/Client/Game/Group/PartyMember.cs` + `FFXIV/Common/Math/Vector3.cs` | `CurrentHP` / `MaxHP` / `CurrentMP` / `EntityId` / `_name` / `ClassJob` / `Level` / `Position` / `StatusManager` |
| `PlayerInfoMapper` | `FFXIV/Client/Game/UI/PlayerState.cs` | `CurrentClassJobId`, `BaseStrength` / `BaseDexterity` / `BaseVitality` / `BaseIntelligence` / `BaseMind` / `BasePiety`, `_classJobLevels` + `_classJobExperience` + `_attributes` (string-name reflection; `_attributes` backs every derived attribute — Strength, CriticalHitRate, HPMax, resistances — via base offset + `PlayerAttribute` index); `RPR` (ExpIdx 28) and `SGE` (ExpIdx 29) wired via `_classJobLevels` / `_classJobExperience`, same pattern as `VPR` (30) / `PCT` (31) / `BST` (32). **ExpArrayIndex values come from the game's `ClassJob` Excel sheet, not from FCS** — FCS types `ClassJob` as a bare byte and has no job enum. Re-read the sheet (Lumina, `ClassJob.ExpArrayIndex`) when a patch adds a job; both backing arrays are `FixedSizeArray35`, so index 34 is the ceiling. |
| `StatusItemMapper` | `FFXIV/Client/Game/StatusManager.cs` (nested `Status` struct) | `StatusId` / `Param` / `RemainingTime` / `SourceObject` |
| `InventoryItemMapper` | `FFXIV/Client/Game/InventoryItem.cs` | `Slot` / `ItemId` / `Quantity` / `SpiritbondOrCollectability` / `Condition` / `Flags` / `_materia` / `_materiaGrades` / `_stains` / `GlamourId`; `SourceSize` = `Marshal.SizeOf<InventoryItem>()` (expected 72 / 0x48, per-slot stride) |
| `InventoryContainerMapper` | `FFXIV/Client/Game/InventoryContainer.cs` | `Type` / `Size` / `Items` (slot-array pointer, expected 0x08 — offset 0 is the vtable) / `SourceSize` = `Marshal.SizeOf<InventoryContainer>()` (expected 32 / 0x20) |
| `HotBarItemMapper` | `FFXIV/Client/UI/Misc/RaptureHotbarModule.HotbarSlot.cs` + `FFXIV/Client/System/String/Utf8String.cs` | `HotbarSlot.CommandId` / `PopUpHelp` / `_popUpKeybindHint`; `Utf8String._inlineBuffer` |
| `RecastItemMapper` | `FFXIV/Client/UI/Arrays/Common/ActionBarSlotNumberArray.cs` | `Type` (offset 0 — renamed from `ActionType` in 7.57, which remains an `[Obsolete]` alias at the same offset) / `ActionId` / `IconId` / `Executable` / `GlobalCoolDownPercentage` / `CurrentCharges` / `Glows` / `ManaCost` / `InRange` |
| `TargetInfoMapper` | `FFXIV/Client/Game/Control/TargetSystem.cs` + `FFXIV/Client/Game/Character/Character.cs` | `Target` / `TargetObjectId` / `MouseOverTarget` / `FocusTarget` / `PreviousTarget`; `sizeof(Character)` |
| `EnmityItemMapper` | `FFXIV/Client/Game/UI/Hater.cs` (nested `HaterInfo`) | `_name` / `EntityId` / `Enmity` — used by `Reader.CurrentPlayer` for AGROMAP (mobs targeting you) |
| `HateItemMapper` | `FFXIV/Client/Game/UI/Hate.cs` (nested `HateInfo`) | `EntityId` / `Enmity` — used by `Reader.Target` for ENMITYMAP (enmity list on current target) |
| `JobResourcesMapper` | `FFXIV/Client/Game/Gauge/JobGauges.cs` (all 22 gauges in one file) | Per-gauge fields — see mapper source for the full table (PLD/WAR/DRK/GNB/MNK/DRG/NIN/SAM/RPR/VPR/BRD/MCH/DNC/BLM/SMN/RDM/PCT/WHM/SCH/AST/SGE, plus **BST** — `BeastmasterGauge` arrived in game patch 7.57; `TPGauge`/`PetTPGauge`/`PetTPAtLastUse`/`ActiveBattlehorn`/`InstinctualComboState`/`CurrentAffinity`/`ChainCount`/`KinshipState`/`InstinctState` at 0x08-0x10, gauge size 0x18. BLU is still the only job with no gauge at all). Two offsets come from private backing fields via string-name reflection: `BlackMageGauge.BitFieldD` (0x0D — Enochian/Paradox/AstralSoul bits; replaced the `[Obsolete]` `EnochianFlags` in 7.57) and `SummonerGauge.BitFieldE` (0x0E — AttunementType/AttunementCount; replaced `[Obsolete]` `Attunement`). Bit positions live in `GaugeBitField`; see [Gauge bitfield layouts](#gauge-bitfield-layouts). Summoner `Attunement` is surfaced as the raw byte. |
| `ChatLogPointersMapper` | `FFXIV/Component/Log/LogModule.cs` | `LogMessageIndex` / `LogMessageData` StdVector pairs |

---

### Gauge bitfield layouts

Some gauges pack several values into one byte. `Sharlayan/Utilities/GaugeBitField.cs` declares each
position once and `JobResourceResolver` decodes through it. FCS declares the same layout with
`[BitField]` attributes, and `GaugeBitFieldContractTests` compares the two by reflection, so an
upstream bit reshuffle fails a test. A field *moving* needs no change here; a field changing
*meaning* does. Positions below are start bit + width.

| FCS type | Backing field | Bitfields |
|----------|---------------|-----------|
| `BlackMageGauge` | `BitFieldD` (0x0D) | `EnochianActive` 0+1, `ParadoxActive` 1+1, `AstralSoulStacks` 2+3 |
| `SummonerGauge` | `BitFieldE` (0x0E) | `AttunementType` 0+2, `AttunementCount` 2+6 |
| `AstrologianGauge` | `CardsBacking` (0x08) | `Card1` 0+4, `Card2` 4+4, `Card3` 8+4, `CurrentArcana` 12+4 |
| `BeastmasterGauge` | `KinshipState` (0x0F) | `KinshipBattlehorn` 0+4, `KinshipClassification` 4+4 |
| `BeastmasterGauge` | `InstinctState` (0x10) | `NaturalInstinct` 0+2, `MasteredInstinct` 2+2 |

### Pinned FCS struct sizes

`FieldOffsetReader.SizeOf` / `Marshal.SizeOf` return whatever the current struct declares — unlike
`OffsetOf`, they never throw. A struct that SHRINKS upstream would silently truncate every read of
that type with no test failing, so `FCSStructSizes_MatchPinnedValues` in
`Sharlayan.Tests/Resources/Providers/FCSDependencyIntegrityTests.cs` pins the known-good values below.
Change one only after confirming the corresponding Reader still reads the whole record.

| FCS type | Size | Sizes what |
|----------|------|------------|
| `BattleChara` | `0x3810` | `ActorItemMapper.SourceSize` — per-actor read buffer |
| `Character` | `0x2370` | `TargetInfoMapper.Size` |
| `TargetSystem` | `0x6EF0` | `TargetInfoMapper.SourceSize` |
| `Group/PartyMember` | `0x490` | `PartyMemberMapper.SourceSize` |
| `StatusManager.Status` | `0x10` | `StatusItemMapper.SourceSize` — per-status stride |
| `HaterInfo` | `0x48` | `EnmityItemMapper.SourceSize` — agro list stride |
| `HateInfo` | `0x08` | `HateItemMapper.SourceSize` — hate list stride |
| `JobGaugeManager` | `0x60` | `JobResourcesMapper.SourceSize` |
| `PlayerState` | `0x928` | `PlayerInfoMapper.SourceSize` — per-poll read buffer |
| `RaptureHotbarModule.HotbarSlot` | `0xE8` | `HotBarItemMapper.ItemSize` — per-slot stride |
| `ActionBarSlotNumberArray` | `17 * 4` | `RecastItemMapper.ItemSize` — per-slot stride |
| `InventoryContainer` | `0x20` | `InventoryContainerMapper.SourceSize` — per-container stride |
| `InventoryItem` | `0x48` | `InventoryItemMapper.SourceSize` — per-slot stride |

## Reader-level consumers (not offset-mapped)

- **`Reader.GameState.cs`** reads these via Lumina (NuGet, not FCS):
  - `Lumina.Excel.Sheets.Weather` — `.Name` for `CurrentWeatherName`.
  - `Lumina.Excel.Sheets.BGM` — `.File` for `CurrentBgmFile`.
  - `Lumina.Excel.Sheets.BGMFade` / `BGMFadeType` — per-scene preset fade times.
- **`Reader.Lumina.cs`** exposes generic Lumina lookups for downstream consumers so they don't import Lumina themselves:
  - `GetZoneName(territoryId, language)` — `TerritoryType` → `PlaceName` join.
  - `GetExpTable()` — full `ParamGrow` sheet as `level → ExpToNext`.
  - `GetWeatherName(weatherId, language)` — generic form of the above.
- **`LuminaLookup.cs`** resolves a name in any shipped language to a row id: `Weather`, `Action`, `Status`, `PlaceName`, `ContentFinderCondition`, `Item`, `BNpcName`, `ENpcResident`, `Mount`, `Companion`.
- **`LuminaXivDatabaseProvider.cs`** reads `Action` / `Status` / `TerritoryType` / `PlaceName` from Lumina for `xivdatabase` content.

---

## When it breaks

Upstream FCS changes that will surface as failures (in order of severity):

1. **Renamed public struct field referenced via `nameof(T.Field)`** — Sharlayan.csproj fails to build. Trivial to spot and fix. Covers every mapper + provider + `Reader.GameState` site that uses the public field name.
2. **Renamed private field referenced by string in `FieldOffsetReader`** — passes compile; the integrity test catches it (`PrivateFieldOffset_*_Resolves`).
3. **Renamed singleton type (e.g. `BGMSystem` → `BGMPlayer`)** — the extractor cache's name lookup fails; integrity test catches it (`SingletonTypeNames_Resolve`).
4. **Changed `[FieldOffset]` on any referenced field** — the provider and `Reader.GameState` inherit the new offset automatically and **keep working**. The integrity test's documentation pins fail with a clear before/after value, prompting a `DEPENDENCY.md` refresh but not a fix.
5. **`[StaticAddress]` attribute removed** — test catches absence.
6. **`[StaticAddress]` pattern changed but attribute preserved** — silent; detected only by running `harness.ps1` against the current game binary (section [3] should list 22 locations; a key missing from it no longer matches).
