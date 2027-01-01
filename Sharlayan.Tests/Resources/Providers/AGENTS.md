# Tests: Providers

Guards the contract between Sharlayan and FFXIVClientStructs (FCS).

| File | Protects |
|---|---|
| `FCSDependencyIntegrityTests.cs` | Type and private field names used as strings, chain offsets and struct sizes |
| `FFXIVClientStructsSignatureExtractorTests.cs` | Turning `[StaticAddress]` into a scanner signature |
| `GaugeBitFieldContractTests.cs` | Positions in `GaugeBitField` against FCS `[BitField]` attributes, and the decoding itself |

- Add an integrity test for every new string-based lookup and every size that drives a buffer. The compiler can't see either.
- A failure after an FCS update means something we read has changed. Check the reader first, then update the pinned value and `DEPENDENCY.md` together.
- A pass doesn't prove that a signature still matches the game. That takes a harness run.
