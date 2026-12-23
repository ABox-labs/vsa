# Architecture

This document says how the code splits into concerns, how projects reference each other, and where new code goes. Read it before you add a concern, a project or a rule.

## Concerns

A concern is one part of VSA. It has one folder in the kernel, and one in the rules if it has rules:

```text
src/Vsa/                              src/Vsa.Rules/
  VsaServiceCollectionExtensions        VsaArchitecture
  Modules/                              Modules/   Feature, Plugin, Slice
  Messages/                             Layers/    Domain, SharedDomain, Infrastructure,
  Domain/                                          Contracts, Handlers
  Infrastructure/
```

| File | Job |
|---|---|
| `AddVsa` | Calls the `Add<Concern>` method of each concern. It is the one entry of an app |
| `Add<Concern>` | Registers the services of one concern. It is `internal`, in the folder of the concern |
| `VsaArchitecture` | Calls the placement and the rules of each concern |
| `<Concern>Rules`, `<Concern>Placement` | The rules and the folders of one concern |

## Add a concern

1. Make the folder `src/Vsa/<Concern>/` with the public types that an app uses.
2. If it has services, add `Add<Concern>` and one line in `AddVsa`.
3. If an app has a folder for it, add the concept to `src/Vsa.Rules/` and to the placement.
4. If it denies a use, add the rule, and break it one time in `tests/fixtures/shop`.
5. Add its row to `docs/app.md`.

A concern does not change the file of another concern. If it must, the split is wrong: examine it first.

## References

- `ABox.Vsa` references only the packages of `ABox-labs/core`. It never references AppHost or Umpire.
- `ABox.Vsa.Rules` references only Umpire. An app does not ship it.
- The two projects do not reference each other.
- `ABox.Vsa` has the one target `netstandard2.0`, because Unity needs it.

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
| A type that an app uses at run time | The folder of its concern in `src/Vsa/` |
| A folder or a denied use of an app | The folder of its concern in `src/Vsa.Rules/` |
| A message type, a pipeline or the type scan | `ABox-labs/core` |
| A host, or the start of an app | `ABox-labs/apphost` |
| A kind of rule that Umpire does not have | `ABox-labs/umpire` |

## Build output

- Build output, packages and test results go to `artifacts/`. Generated code goes to `obj/`.
- Git ignores both. Never commit a generated file.
