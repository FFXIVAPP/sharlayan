# .github

GitHub configuration for the repository. Nothing here ships in the library.

| Item | Purpose |
|---|---|
| `workflows/` | CI and NuGet publishing |
| `ISSUE_TEMPLATE/` | Forms shown when someone opens an issue |
| `dependabot.yml` | Weekly NuGet and monthly GitHub Actions update PRs |
| `FUNDING.yml` | Sponsor links |

- Dependabot doesn't update the FFXIVClientStructs submodule; that is done by hand, as the root `AGENTS.md` describes.
- Lumina and Lumina.Excel are grouped because they have to work together. A Lumina major version needs a check against real game data, not just a passing build.
