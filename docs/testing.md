# Testing

This document says how to write a test and how to run the tests. Read it before you add or change a test, and before you open a PR.

## Where tests go

- Each project of `src/` has one test project: `tests/<Folder>.Tests/`, for example `tests/Kernel.Tests/` for `src/Kernel/`.
- A test helper stays in its test project. If a second test project needs it, ask the owner.
- Test apps go in `tests/fixtures/<name>/`. Each test app has `findings.txt`, the text file of its expected findings.
- `tests/fixtures/shop` breaks each rule of `VsaArchitecture` one time, and also has a permitted use for each rule with an exception.
- `tests/fixtures/custom` has an architecture that derives from `VsaArchitecture`.
- `samples/Notes` has no findings, and each of its types has a concept.

## Write a test

- Test the public API, with one behavior in each test.
- Name a test `Behavior_condition`, for example `Rule_fails_on_denied_use`.
- Choose the first test kind that shows the behavior: in process first, a real build last.
- A small, clean test set is better than a large set with failures.

## Run the tests

- Run the tests of the projects that you changed.
- Before a merge to `main`, run the full test set one time: `dotnet test --solution ABox.Vsa.slnx`.
- If you changed a project, a package or a rule, run `tests/Packages/check.sh`. It runs the sample with only the packages and `tests/Packages/Program.cs`, without AppHost.
