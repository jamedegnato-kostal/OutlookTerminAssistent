# Language branches

This repository currently maintains two language tracks:

| Branch | Language | Purpose |
|---|---|---|
| `main` | German | Primary project branch and source of published releases |
| `english` | English | Separate English-language development branch |

The `english` branch contains an English version of the Windows interface, notification-area menu, reminder overlay, application messages, documentation, release notes, GitHub issue templates and visual previews.

The English branch is intentionally kept separate from `main`. It is not merged into the German branch and does not publish GitHub Releases. Its CI workflow can build and test the application, but the release publishing workflow remains restricted to `main`.

The latest published release is still built from `main` and is therefore the German-language release. An English release will require a separate release decision and explicit testing.
