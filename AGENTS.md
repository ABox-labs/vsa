# ABox VSA

Read `README.md` for the structure of an app, the rules, the build and the tests.

## Rules

- `ABox.Vsa` references only the packages of `ABox-labs/core`. Do not reference AppHost or Umpire from it.
- `ABox.Vsa.Rules` references only Umpire. An app must not ship it.
- Keep `netstandard2.0` as the only target of `ABox.Vsa`. Unity needs it.
- Put hosting in `ABox-labs/apphost`, messages in `ABox-labs/core` and the rule engine in `ABox-labs/umpire`. Do not copy their code.
- For each rule of `VsaArchitecture`, `tests/Fixtures/Shop` breaks it one time and has a permitted use near it.
- `samples/Notes` has no findings, and each of its types has a place.
- In a namespace that starts with `ABox.`, put the `using` after the namespace line.

## Layout

| Path | Content |
|---|---|
| `src/Vsa/` | Package `ABox.Vsa`: the kernel |
| `src/Vsa.Rules/` | Package `ABox.Vsa.Rules`: the architecture and its concepts |
| `samples/Notes/` | An app with one feature |
| `tests/<Name>.Tests/` | NUnit tests of one package |
| `tests/Fixtures/Shop/` | An app that breaks each rule, and `findings.txt` |
| `tests/Packages/` | The sample with only the packages |

## Before you report a change

1. Run `dotnet test --solution ABox.Vsa.slnx`.
2. If you changed a project, a package or a rule, run `tests/Packages/check.sh`.
3. If you changed a rule, change `findings.txt` and the table in `README.md`.
