# Workflows

Builds and tests Sharlayan, and publishes it to NuGet.

| File | Runs on | Does |
|---|---|---|
| `ci.yml` | Pushes to any branch except `master` | Debug build and tests |
| `release.yml` | Pushes to `main`, PRs into `main`, manual runs | Release build, tests, NuGet publish |

**Editing `release.yml` can publish a package.** A push to `main` or a manual run publishes a stable version. A PR publishes a prerelease only when it comes from this repository and both its author and the person who triggered the run are on the maintainer list.

- `ci.yml` still filters pull requests on `master`, while the default branch is `main`. PRs from forks therefore get no CI run.
- Both workflows build through `build.ps1`, so they always compile the pinned FFXIVClientStructs from source.
- Publishing uses NuGet trusted publishing (OIDC). Never add an API key.
- Pin actions to a full commit SHA with the version in a comment.
- Don't put untrusted values such as PR titles or branch names into `run:` scripts, and don't use `pull_request_target`.
