# Architecture

This document says how the code splits into two sides and into concerns, how projects reference each other, and where new code goes. Read it before you add a concern, a project or a rule.

## Two sides

| Side | Folder | Tests | Package | Runs |
|---|---|---|---|---|
| Kernel | `src/Kernel/` | `tests/Kernel.Tests/` | `ABox.Vsa` | In the app |
| Architecture | `src/Architecture/` | `tests/Architecture.Tests/` | `ABox.Vsa.Rules` | In the `umpire` tool |

A project keeps the name of its package, and each namespace starts with that name.

## Concerns

A concern is one part of VSA. It has one folder in the kernel, and one in the architecture if it has rules:

```text
src/Kernel/                           src/Architecture/
  VsaServiceCollectionExtensions        VsaArchitecture, App
  Modules/                              Modules/   Feature, Plugin
  Messages/                             Layers/    Domain, SharedDomain, Infrastructure,
  Domain/                                          Contracts, Handlers, Slice
  Infrastructure/
```

| File | Job |
|---|---|
| `AddVsa` | Calls the `Add<Concern>` method of each concern. It is the one entry of an app |
| `Add<Concern>` | Registers the services of one concern. It is `internal`, in the folder of the concern |
| `VsaArchitecture` | Calls the placement and the rules of each concern |
| `<Concern>Rules`, `<Concern>Placement` | The rules and the folders of one concern |

## Folders in a project

- The root has only the entry: the types that an app uses first. All other types go to a concern.
- `Modules/` in the architecture has the kinds of module. `Layers/` has the folders in a module, and `Slice` is one of them.
- If concern A uses concern B, B does not use A. `Modules` uses `Layers`, so `Layers` never uses `Modules`.
- The folders of a test project are the concerns of its project.

## Add a concern

1. Make the folder `src/Kernel/<Concern>/` with the public types that an app uses.
2. If it has services, add `Add<Concern>` and one line in `AddVsa`.
3. If an app has a folder for it, add the concept to `src/Architecture/` and to the placement.
4. If it denies a use, add the rule, and break it one time in `tests/fixtures/shop`.
5. Add its row to `docs/app.md`.

A concern does not change the file of another concern. If it must, the split is wrong: examine it first.

## References and package versions

- `ABox.Vsa` references only the packages of `ABox-labs/core`. It never references AppHost or Umpire.
- `ABox.Vsa.Rules` references only Umpire. An app does not ship it.
- The two projects do not reference each other.
- `ABox.Vsa` has the one target `netstandard2.0`, because Unity needs it.
- Each package version is in `Directory.Packages.props`. A project file has no package version.

## When a project exists

Make a project only for one of these reasons:

| Reason | Meaning |
|---|---|
| Keeps a dependency out | Its dependency must not reach another DLL |
| Different load place | It loads into another process or target |
| Installed separately | A consumer adds it on its own |
| Shared library | Two projects use it, and it is outside the job of the lower one |

When you add a project, add its row to `docs/map.md`.

## Where new code goes

| New code | Place |
|---|---|
| A type that an app uses at run time | The folder of its concern in `src/Kernel/` |
| A folder or a denied use of an app | The folder of its concern in `src/Architecture/` |
| A message type, a pipeline or the type scan | `ABox-labs/core` |
| A host, or the start of an app | `ABox-labs/apphost` |
| A kind of rule that Umpire does not have | `ABox-labs/umpire` |

## Build output

- Build output, packages and test results go to `artifacts/`. Generated code goes to `obj/`.
- Git ignores both. Never commit a generated file.
