# Tests: Resources

Tests for `Sharlayan/Resources/`, the part that turns FFXIVClientStructs (FCS) into offsets and signatures. They are the main warning system after an FCS update.

| Directory | Covers |
|---|---|
| `Mappers/` | Field offsets for each structure |
| `Providers/` | Signature extraction, the FCS dependency contract and gauge bits |

Before trusting a pass after moving the submodule, rebuild FCS with `build.ps1`. Otherwise these run against the old structs.
