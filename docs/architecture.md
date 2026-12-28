# Architecture

This document says how the code splits into sides and into concerns, how projects reference each other, and where new code goes. Read it before you add a concern, a project or a rule.

## Sides

| Side | Folder | Tests | Package | Runs |
|---|---|---|---|---|
| Kernel | `src/Kernel/` | `tests/Kernel.Tests/` | `ABox.Vsa` | In the app |
| Blazor | `src/Blazor/` | None | `ABox.Vsa.Blazor` | In a web app |
| Architecture | `src/Architecture/` | `tests/Architecture.Tests/` | `ABox.Vsa.Rules` | In the `umpire` tool |

A project keeps the name of its package, and each namespace starts with that name.

## Folders

```text
src/Kernel/                    src/Architecture/
  VsaInstaller                   VsaArchitecture
  Domain/                        Concepts/   Feature, Plugin, Slice, Domain, SharedDomain,
  Infrastructure/                            Infrastructure, Presenters, Contracts, Handlers,
                                             PublicMessage, SharedSlice, Views
  Messages/                      Messages/   the evaluators of VSA and their steps
  Presenters/                  src/Blazor/
                                 BlazorInstaller
                                 Views/  Browser/  Circuits/
```

| Type | Job |
|---|---|
| `VsaInstaller` | Adds the services of VSA. The composition root of `ABox.Composition` detects it |
| `BlazorInstaller` | Adds Blazor, maps the views, and joins each circuit to the message router |
| `VsaArchitecture` | The placement and all rules, inline |
| A concept | The folder name of one part of an app |

- The root of a project has only the entry. All other types go to the folder of their concern.
- A concern is one part of VSA, for example `Domain` or `Infrastructure`.
- If concern A uses concern B, B does not use A.
- The folders of a test project are the concerns of its project.
- An evaluator of VSA has a code that starts with `VSA`, and a step in `MessageSteps`.
- A rule is inline in `VsaArchitecture`. Do not put rules in a static helper class.
- The root of an app is an option, not a concept. `VsaArchitecture` gives the default `App`.
- `DefinePlacement` and `DefineRules` of `VsaArchitecture` stay `virtual`. A derived class calls `base` to keep the VSA part.

## Add a concern

1. Make the folder `src/Kernel/<Concern>/` with the public types that an app uses.
2. If it has services, add them in `VsaInstaller`.
3. If an app has a folder for it, add the concept to `src/Architecture/Concepts/`, and one line to `DefinePlacement`.
4. If it denies a use, add the rule to `DefineRules`, and break it one time in `tests/fixtures/shop`.
5. Add its row to `docs/app.md`.

## References and package versions

- `ABox.Vsa` references only the packages of `ABox-labs/core`. It never references AppHost or Umpire.
- `ABox.Vsa` references `ABox.Composition` with `PrivateAssets="none"`. If not, an app with only `ABox.Vsa` does not get the generator that lists the installers.
- `ABox.Vsa.Blazor` references `ABox.Vsa` and ASP.NET Core. It uses no type of AppHost.
- `src/Blazor/buildTransitive/` gives the generated app of AppHost the property that adds the script of Blazor.
- `JsonFileRepository` gets its `ISerializer` from the app. The cache and the lock are in the internal `JsonFolder`, one for each serializer and folder.
- `ABox.Vsa.Rules` references Umpire and `ABox.Vsa`, because the rules name the types of the kernel. An app does not ship the rules.
- `ABox.Vsa` never references `ABox.Vsa.Rules`.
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
| A type that needs Blazor | The folder of its concern in `src/Blazor/` |
| A check that Umpire does not have, and that only VSA needs | `src/Architecture/Messages/` |
| A folder of an app | `src/Architecture/Concepts/` and `DefinePlacement` |
| A denied use | `DefineRules` in `VsaArchitecture` |
| A kind of message that only a VSA app has, and its pipeline | `src/Kernel/Messages/` and `VsaInstaller` |
| All other parts of messages, the type scan or the composition root | `ABox-labs/core` |
| A host, or the start of an app | `ABox-labs/apphost` |
| A kind of rule that Umpire does not have | `ABox-labs/umpire` |

## Build output

- Build output, packages and test results go to `artifacts/`. Generated code goes to `obj/`.
- Git ignores both. Never commit a generated file.
