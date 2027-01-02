# Map

This document lists the projects of this repository. Read it to find a project, its reason and its references. Change it when you add or remove a project.

| Folder | Reason | References | Package |
|---|---|---|---|
| `src/Kernel/` | Installed separately | `ABox.Composition`, `ABox.Messages`, `ABox.Serialization` | `ABox.Vsa` |
| `src/Architecture/` | Keeps a dependency out: Umpire | `ABox.Umpire`, `ABox.Vsa` | `ABox.Vsa.Rules` |
| `samples/Notes/` | Shows one app | Both projects | None |
| `samples/Game/` | Shows features that share live objects, and content | Both projects | `tests/Game.Tests/` |
| `tests/Kernel.Tests/` | Tests of `ABox.Vsa` | `ABox.Vsa` | None |
| `tests/Architecture.Tests/` | Tests of `ABox.Vsa.Rules` | `ABox.Vsa.Rules` | None |
| `tests/Packages/` | Checks the packages | Both packages | None |
