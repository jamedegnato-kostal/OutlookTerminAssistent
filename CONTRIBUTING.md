# Contributing

## Development workflow

1. Read `README.md`, `docs/PRODUCT_SPEC.md` and `docs/TECHNICAL_DESIGN.md`.
2. Keep each change focused on one clearly defined purpose.
3. Reuse the existing architecture and project conventions.
4. Add regression tests for changed behavior.
5. Update the README, roadmap, changelog and technical documentation where necessary.
6. Ensure that no secrets, calendar data, participant names or meeting URLs are included.

## Definition of done

- The change is implemented and limited to the required scope.
- `dotnet restore`, `dotnet build -c Release` and relevant tests complete successfully.
- Error paths and resource cleanup have been considered.
- Documentation and changelog describe the actual state.
- Windows security boundaries and the visible emergency exit remain intact.
- No confidential data or private keys have been added.

## Commit and pull request rules

- Sign every project commit: `git commit -S -m "English commit title"`.
- Commit titles, project documentation and user-facing text are written in English on this branch.
- Each commit should contain one coherent change. Avoid large, unrelated catch-all commits.
- Use `.github/PULL_REQUEST_TEMPLATE.md` for every pull request.
- Do not force-push to `main` or existing review branches.
- Before a PR is ready to merge, verify that GitHub marks the commit as **Verified**.

See [Git commit signing](docs/COMMIT_SIGNING.md) for key setup instructions.
