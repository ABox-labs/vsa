# App guide

This document gives the structure of a VSA app, how to make one, and the rules that Umpire checks. Read it before you make an app or change a rule. The full example is `samples/Notes`.

## Structure

```text
App/
  NotesSetup.cs                  installs VSA
  Features/<Feature>/
    <Feature>Module.cs           registers the services of the feature
    Domain/                      private to the feature
    Domain/Shared/               other features can use it
    Contracts/                   the events that other features can handle
    Infrastructure/              files, databases, other systems
    Slices/<Slice>/              one operation: command, handler, response; or the handler of one event
  Plugins/<Plugin>/
    <Plugin>Plugin.cs            registers the services of the plugin
    Contracts/  Handlers/        what other modules can use
    Domain/  Infrastructure/     private to the plugin
```

Plugins install before features, so a feature can replace a service.

## Make an app

1. Make a library project with the wrapper SDK of AppHost and the two packages. Replace each `<version>` with the latest version on [nuget.org](https://www.nuget.org/profiles/ABox-labs):

   ```xml
   <Project Sdk="Microsoft.NET.Sdk">
     <Sdk Name="ABox.AppHost.Wrapper" Version="<version>" />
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

3. Install VSA in the setup method:

   ```csharp
   public static IServiceCollection AddNotes(this IServiceCollection services)
   {
       return services.AddVsa(typeof(NotesSetup).Assembly);
   }
   ```

4. Run an operation: `dotnet run -- notebook create-note --text hello`.

## Messages

- An `ICommand<T>` that has a handler is an operation: each host can call it.
- An `IMessage<T>` is internal: only code in the app can send it, through `IBus`.
- An `IEvent` says that something occurred. Zero or more handlers can react to it, and no host can send it.

## Events

A feature puts its events in `Contracts/`. Another feature handles them in a slice of its own:

```csharp
// Features/Notebook/Contracts/NoteCreated.cs
public sealed record NoteCreated(Guid Id, string Text): IEvent;

// Features/Notebook/Slices/CreateNote/CreateNoteHandler.cs, after the save
await bus.Publish(new NoteCreated(note.Id, note.Text), envelope.Cancellation);

// Features/Activity/Slices/LogNoteCreated/NoteCreatedHandler.cs
public sealed class NoteCreatedHandler(ActivityFile activityFile): Handler<NoteCreated>
```

- `Publish` waits until each handler ends. The handlers run in the process and the scope of the publisher.
- If a handler throws, the other handlers run, and the result of `Publish` has the error. The bus writes no log, so read the result if a failure is important.
- If an event has no handler, the result has the error `message.no_handler`.

## Check an app

1. Add `.umpireconfig` to the folder of the app:

   ```ini
   [*]
   umpire.architecture = VsaArchitecture
   ```

2. Install the tool in the repository: `dotnet new tool-manifest`, then `dotnet tool install ABox.Umpire.Host --prerelease`.
3. Run `dotnet umpire validate`. The exit code is 1 if there is a finding.

## Rules

| Code in | Must not use |
|---|---|
| A feature | Another feature, except its `Contracts` and `Domain/Shared` |
| A feature | The `Infrastructure`, the private `Domain` and the plugin class of a plugin |
| A plugin | A feature |
| A plugin | The same private parts of another plugin |
| `Domain` | `Infrastructure`, `Slices`, `Handlers` |
| `Domain/Shared` | The other types of `Domain` |
| `Contracts` | The private `Domain`, `Infrastructure`, `Slices`, `Handlers` |
| `Infrastructure` | `Slices`, `Handlers` |

A feature or a plugin has no other folders than the ones in the structure.

## Add rules of your own

Derive a class from `VsaArchitecture`, and put its name in `.umpireconfig`. The VSA rules always stay.

```csharp
public sealed class ShopArchitecture: VsaArchitecture
{
    protected override void DefineAppRules(RuleBook ruleBook)
    {
        ruleBook.For<Slice>().Denies<Infrastructure>();
    }
}
```

`DefineAppPlacement` adds folders to `App/` in the same way.

## Limits

- Umpire selects a type by its folder. It has no rule for the number of handlers of a message, and none for internal access.
- The kernel has no module settings, presenters, views or test helpers.
