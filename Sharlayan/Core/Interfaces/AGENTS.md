# Core interfaces

Public interfaces for the types in `Core/`, so consumers can depend on a contract rather than a class. Each `I*.cs` file matches the class of the same name, and `IJobResource.cs` is shared by all gauge types.

- When a class gains a public property, add it here too. A missing member still compiles and is simply invisible to anyone using the interface. Only `IPlayerInfo` has a test for this.
- Adding a member breaks consumers who implement the interface themselves. Mention it in the PR so a maintainer can choose the version.
- Keep them free of logic and of FFXIVClientStructs or Lumina types.
