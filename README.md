# ABox VSA

Vertical Slice Architecture (VSA) for .NET apps: a small kernel, and the rules that keep an app in its structure. An app is a library. [AppHost](https://github.com/ABox-labs/apphost) runs it, and [Umpire](https://github.com/ABox-labs/umpire) checks it.

| Package | Contains | Uses |
|---|---|---|
| `ABox.Vsa` | `Module`, `Plugin`, `Entity`, `IRepository` | `ABox.Messages` |
| `ABox.Vsa.Rules` | `VsaArchitecture`: the folders and the denied uses | `Umpire` |

## Structure of an app

```text
App/
  NotesSetup.cs                  installs the modules
  Features/<Feature>/
    <Feature>Module.cs           registers the services of the feature
    Domain/                      private to the feature
    Domain/Shared/               other features can use it
    Infrastructure/              files, databases, other systems
    Slices/<Slice>/              one operation: command, handler, response
  Plugins/<Plugin>/
    <Plugin>Plugin.cs
    Contracts/                   what the features can use
    Handlers/  Domain/  Infrastructure/
```

The full example is `samples/Notes`.

## Make an app

1. Make a library project with the wrapper SDK of AppHost and the two packages:

   ```xml
   <Project Sdk="Microsoft.NET.Sdk">
     <Sdk Name="ABox.AppHost.Wrapper" Version="0.1.0-preview.7" />
     <PropertyGroup>
       <TargetFramework>net10.0</TargetFramework>
     </PropertyGroup>
     <ItemGroup>
       <PackageReference Include="ABox.Vsa" Version="<version>" />
       <PackageReference Include="ABox.Vsa.Rules" Version="<version>" ExcludeAssets="runtime" PrivateAssets="all" />
     </ItemGroup>
   </Project>
   ```

2. Add `apphost.json`. `groupRoot` makes the feature the group of each operation:

   ```json
   {
     "hosts": ["Console"],
     "setup": "Notes.App.NotesSetup.AddNotes",
     "discovery": { "groupRoot": "Notes.App.Features" }
   }
   ```

3. Install the modules in the setup method:

   ```csharp
   public static IServiceCollection AddNotes(this IServiceCollection services) => services.AddModules(typeof(NotesSetup).Assembly);
   ```

4. Run an operation: `dotnet run -- notebook create-note --text hello`.

## Check an app

1. Add `.umpireconfig` to the folder of the app:

   ```ini
   [*]
   umpire.architecture = VsaArchitecture
   ```

2. Install the tool in the repository: `dotnet new tool-manifest`, then `dotnet tool install Umpire.Host --prerelease`.
3. Run `dotnet umpire validate`. The exit code is 1 if a rule finds a broken use.

| Code in | Must not use |
|---|---|
| A feature | Another feature, except its `Domain/Shared` |
| A feature | A plugin, except its `Contracts` and `Domain/Shared` |
| A plugin | A feature |
| A plugin | Another plugin, except its `Contracts` and `Domain/Shared` |
| `Domain` | `Infrastructure`, `Slices`, `Handlers` |
| `Domain/Shared` | The other types of `Domain` |
| `Infrastructure` | `Slices`, `Handlers` |

A feature or a plugin has no other folders than the ones above. To add rules, derive a class from `VsaArchitecture` and put its name in `.umpireconfig`.

## Messages

- An `ICommand<T>` that has a handler is an operation: each host can call it.
- An `IMessage<T>` is internal: only code in the app can send it, through `IBus`.

## Build and test

1. Install the .NET 10 SDK.
2. Run the tests: `dotnet test --solution ABox.Vsa.slnx`.
3. Pack the packages and run the sample with only them: `tests/Packages/check.sh`.

## Open questions

- Umpire selects a type by its folder. It has no rule for the handlers of a message, for example "exactly one handler", and none for internal access.
- Module settings, presenters, views and Unity have no design in this repository.
