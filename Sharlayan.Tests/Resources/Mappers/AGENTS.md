# Tests: Mappers

One `*MapperTests.cs` file per mapper in `Sharlayan/Resources/Mappers/`, checking that each offset points at the intended FFXIVClientStructs (FCS) field.

`BeastmasterGaugeMapperTests.cs` covers one gauge in detail; `JobResourcesMapperTests.cs` covers them all more lightly.

- Compare against the FCS field, and pin a literal too where a wrong offset would be hard to spot. Repeating the mapper's own expression proves little.
- Some tests pin deliberate oddities, such as the swapped actor Y and Z, and `-1` for unmapped fields. Don't "fix" the expected value without checking why.
- When adding a gauge, add it to `Build_AllJobs_HaveAtLeastOneNonZeroMappedField`.
