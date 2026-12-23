# Vocabulary

This document gives the one term for each concept of VSA. Read it before you name a type, a project or a folder, and before you write a document.

## Rules

- Use one term for each concept, in code and in documents.
- If a concept has no term here, add the term before you use it.
- If you change a term, change it in the code and the documents in the same PR.
- The terms of the rule engine are in `docs/vocabulary.md` of `ABox-labs/umpire`.

## Terms

| Term | Meaning |
|---|---|
| App | A library with the VSA structure. AppHost runs it |
| Kernel | The package `ABox.Vsa`: what an app uses at run time |
| Rules | The package `ABox.Vsa.Rules`: what Umpire checks |
| Concern | One part of VSA, with one folder in the kernel and one in the rules |
| Module | A feature or a plugin, and the class that registers its services |
| Feature | A module with one capability of the app |
| Plugin | A module that other modules use |
| Slice | One operation of a feature: a command, its handler and its response, or the handler of one event |
| Layer | A folder with one kind of code in a module, for example `Domain` |
| Shared domain | The part of a domain that other modules can use: `Domain/Shared` |
| Contracts | The messages and interfaces that a module gives to other modules |
| Command | A public message: each host can send it |
| Event | A message that says that something occurred. Zero or more handlers react to it |
