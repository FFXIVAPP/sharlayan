# Properties

Contains `AssemblyInfo.cs`, which lets the test and harness projects see internal types.

- Version, author and package details are not here. They live in `version.props` and `Sharlayan.csproj`.
- Don't grant access to other assemblies. If a consumer needs something internal, discuss making it public.
