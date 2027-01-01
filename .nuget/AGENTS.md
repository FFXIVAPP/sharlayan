# .nuget

Holds `NuGet.Config`, which names nuget.org as the package source.

- Package versions live in the `.csproj` files, not here.
- Don't add private feeds or credentials; contributors and CI must be able to restore without them.
