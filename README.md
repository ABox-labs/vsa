# ABox VSA

Vertical Slice Architecture (VSA) for .NET apps: a small kernel, and the rules that keep an app in its structure. An app is a library. [AppHost](https://github.com/ABox-labs/apphost) runs it, and [Umpire](https://github.com/ABox-labs/umpire) checks it.

| Package | Contains |
|---|---|
| `ABox.Vsa` | The kernel: `VsaInstaller`, messages, presenters, entities and repositories |
| `ABox.Vsa.Blazor` | Blazor components that show presenters, and requests to the browser |
| `ABox.Vsa.Rules` | `VsaArchitecture`: the folders of an app and the uses that they deny |

To make an app, read the [app guide](https://github.com/ABox-labs/vsa/blob/main/docs/app.md). To change this repository, start with `AGENTS.md`.
