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
| Architecture | The package `ABox.Vsa.Rules`: the concepts, the placement and the rules that Umpire checks |
| Concern | One part of VSA, with one folder in the kernel |
| Installer | The class that registers the services of a feature, a plugin or VSA. Its base is in `ABox.Composition` |
| Composition root | The place where the app detects its installers and builds its container. It is in `ABox.Composition` |
| Module | A feature or a plugin |
| Feature | A module with one capability of the app |
| Plugin | A module that other modules use |
| Slice | One operation of a feature: a message, its handler and its response, or one hook |
| Shared slice | The types that more than one slice of a feature uses: `Slices/Shared` |
| Layer | A folder with one kind of code in a module, for example `Domain` |
| Shared domain | The part of a domain that other modules can use: `Domain/Shared` |
| Contracts | The messages and interfaces that a plugin gives to other modules |
| Model | The objects of a plugin that can change and that other modules use directly: `Model` |
| Content | The concrete items that an app adds to a base type of a feature or a plugin, for example `Goblin` for `Monster` |
| Command | A public message: each host can send it |
| Request | An internal message with a response: only code in the app can send it |
| Response | The data that the handler of a command or a request gives back. Its marker is `IResponse` |
| Integration event | An internal message with no response. It says what occurred, and each of its handlers runs |
| Public message | A request or an event of a slice, and the response of the request. Other features can use it |
| Presenter | The state that a view shows, and the operations that the view can start |
| View | A component that shows one or more presenters |
