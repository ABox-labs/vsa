# App guide

This document gives the structure of a VSA app, how to make one, and the rules that Umpire checks. Read it before you make an app or change a rule. The full example is `samples/Notes`. `samples/Game` shows a plugin with a `Model`.

## Structure

```text
App/
  Features/<Feature>/
    <Feature>Installer.cs        registers the services of the feature
    Domain/                      private to the feature
    Domain/Shared/               other modules can use it
    Infrastructure/              files, databases, other systems
    Slices/<Slice>/              one operation: message, handler, response
    Slices/Shared/               types that more than one slice of the feature uses
    Presenters/                  the state that a view shows
  Plugins/<Plugin>/
    <Plugin>Installer.cs         registers the services of the plugin
    Contracts/  Handlers/        what other modules can use
    Model/                       objects that can change, and that other modules use directly
    Domain/  Infrastructure/     private to the plugin
    Domain/Shared/               other modules can use it
  Views/                         the components that show presenters
```

A feature or a plugin registers its services in an `Installer` of [`ABox.Composition`](https://github.com/ABox-labs/core/blob/main/src/Composition/Core/README.md). The app detects all installers, also `VsaInstaller`, so it has no setup code. The installers of the app run last, so they can replace a service of VSA.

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

2. Add `apphost.json`:

   ```json
   {
     "hosts": ["Console"]
   }
   ```

3. Register the services of each feature in its installer:

   ```csharp
   public sealed class NotebookInstaller: Installer
   {
       protected override void Install(InstallContext context)
       {
           context.Scoped<IRepository<Note, Guid>, JsonFileRepository<Note, Guid>>();
       }
   }
   ```

   To add services for the full app, put an installer in the folder `App/`.

4. Run an operation: `dotnet run -- notebook create-note --text hello`.

## Run an app without AppHost

Use the composition root and a bridge, for example from `ABox.Composition.Microsoft`:

```csharp
await using OwnedScope root = new CompositionRoot()
    .Detect()
    .Build(new MicrosoftBridge());
await using OwnedScope scope = root.CreateChild();

Result<ListNotesResponse> notes = await scope.Services.GetRequiredService<IBus>().Send(new ListNotesCommand());
```

## Repositories

A handler asks for the `IRepository<T, TId>` of its entity. `Add` and `Remove` apply at `SaveChangesAsync`. VSA has two repositories, and each one works for any entity with no class in the app:

| Repository | Keeps the saved entities | Registration |
|---|---|---|
| `InMemoryRepository` | Until the process stops. The apps of one process, for example the apps of a test run, share them. | None: it is the default |
| `JsonFileRepository` | In JSON files | In an installer of the app |

To use JSON for one entity, register it in the installer of the feature:

```csharp
context.Scoped<IRepository<Note, Guid>, JsonFileRepository<Note, Guid>>();
```

To use JSON for all entities, register it in an installer in the folder `App/`:

```csharp
context.Services.AddScoped(typeof(IRepository<,>), typeof(JsonFileRepository<,>));
```

The rules of `JsonFileRepository`:

- Each entity is one file, and its name is the ID.
- The folder is `Data/<full name of the entity type>`. For a different folder, derive from the class and give the folder to its constructor. Give each entity type its own folder.
- A folder that is not a full path starts at the working folder of the app.
- The repositories of one app share a cache for each folder. So only one process can write to the folder.
- `ListAsync` does not keep the order of `Add`.
- A file that does not give its entity is an `InvalidDataException`.

The entity must be readable from JSON:

| Part of the entity | Need |
|---|---|
| Constructor that is not public | `[JsonConstructor]` |
| Property with a setter that is not public | `[JsonInclude]`, if no constructor parameter sets it |
| Constructor parameter that can be null | The default value `null` |
| Private field with no property | Not possible: the file does not have its value |

For another store, implement `IRepository`.

## Messages

| Base record | Sender | Handlers |
|---|---|---|
| `Command<T>` | A host or a presenter | One, and it gives a response |
| `Request<T>` | A handler or a hook | One, and it gives a response |
| `IntegrationEvent` | Code in the app | One or more, with no response |

- A handler derives from `Handler<TMessage, TResponse>`. The handler of an event derives from `Handler<TMessage>`.
- Send each message through `IBus`:

  ```csharp
  public sealed record NoteCreated(Guid Id): IntegrationEvent;

  Result sent = await bus.Send(new NoteCreated(note.Id), envelope.Cancellation);
  ```

- The response of a command is a record that implements `IResponse`. If a command has no response, use `Unit`:

  ```csharp
  public sealed record CreateNoteResponse(Guid Id): IResponse;
  ```

- The response of a request can be each type, for example `int`. If it is a type of the feature, implement `IResponse`, so that the rules examine it.
- Put a message in the slice that owns it. The handlers and hooks of another feature can use its requests and events, and no other part of the slice.
- The key of a command is its name on each host. Give it the feature and the slice:

  ```csharp
  public sealed record CreateNoteCommand(string Text): Command<CreateNoteResponse>
  {
      public override string Key => "notebook/create-note";
  }
  ```

  If a command has no `Key`, its group is the slice folder: `create-note/create-note`. Two equal keys stop the start of the app.

## Presenters

A presenter holds the state that a view shows. It sends commands, and it handles the events that change its state.

```csharp
public sealed class NotebookPresenter(IBus bus): Presenter(bus), IHandler<NoteCreated>
{
    public IReadOnlyList<string> Notes { get; private set; } = [];

    public OpState Create { get; } = new();

    public Task CreateAsync(string text)
    {
        return Run(Create, async () => (await Bus.Send(new CreateNoteCommand(text))).Error);
    }

    public Task<Result> HandleAsync(IEnvelope<NoteCreated> envelope)
    {
        Notes = [.. Notes, envelope.Message.Text];
        return Show();
    }
}
```

- The app detects each presenter. Each scope has its own instance.
- Do not send an event from a presenter: send a command, and its handler sends the event. No rule finds this.
- `Run` sets `Busy` and `Error` of an `OpState`, and tells the view.
- End a handler with `Show()`, so that the view shows the change.
- An event reaches only the handlers and presenters in the scope of the sender. For example, an event of one browser tab does not reach the presenters of another tab.
- A command and its event can bring the same change. Make the handler safe for that, for example replace by ID.

## Views

A view shows presenters, and it uses one view technology. VSA has no view code: each view technology has its own repository. For Blazor, read the [views guide](https://github.com/ABox-labs/vsa-blazor/blob/main/docs/views.md) of `ABox.Vsa.Blazor`.

## Check an app

1. Add `.umpireconfig` to the folder of the app:

   ```ini
   [*]
   umpire.architecture = VsaArchitecture
   ```

2. Install the tool in the repository: `dotnet new tool-manifest`, then `dotnet tool install ABox.Umpire.Host --prerelease`.
3. If the app is not in the folder `App/`, add its folder: `umpire.architecture.root = Source`.
4. Run `dotnet umpire validate`. The exit code is 1 if there is a finding.

## Rules

| Code in | Must not use |
|---|---|
| A feature | The private `Domain`, the `Infrastructure`, the `Presenters`, `Slices/Shared` and the installer of another feature |
| A feature | The slices of another feature, except its requests, their responses and its events |
| A feature | The `Infrastructure`, the private `Domain` and the installer of a plugin |
| A plugin | A feature, and a command |
| A plugin | The same private parts of another plugin |
| A folder of a feature or a plugin | An installer, also the one of its own module |
| `Domain`, `Model` | `Infrastructure`, `Slices`, `Slices/Shared`, `Presenters`, `Contracts`, `Handlers`, messages and `IBus` |
| `Domain/Shared` | The other types of `Domain`, and a `Model` |
| `Model` | The private `Domain` |
| `Infrastructure` | `Slices`, `Slices/Shared`, `Presenters`, `Handlers` |
| `Slices`, `Slices/Shared` | `Presenters` |
| `Slices`, `Presenters` | A handler class of a slice. Send its message |
| A handler | The commands of another slice |
| `Presenters` | The requests of a slice |
| `Presenters`, a message, a response | The slices of another feature, also their requests and events |
| `Slices/Shared` | The slices |
| `Slices/Shared`, `Presenters`, `Contracts` | The private `Domain`, a `Model`, `Infrastructure`, `Handlers` |
| A message, a response | The private `Domain`, a `Model`, `Infrastructure` |
| A validator | `Infrastructure`, and the other slices |
| `Views` | The private `Domain`, a `Model`, `Infrastructure`, `Slices`, `Slices/Shared` |
| A feature or a plugin | `Views` |
| A feature | A pipeline or a behavior of its own. A handler, a presenter, a validator and a hook are permitted |

A feature or a plugin has no other folders than the ones in the structure. `Domain`, `Domain/Shared`, `Slices/Shared`, `Infrastructure`, `Presenters`, `Contracts`, `Handlers`, `Model` and `Views` can have subfolders, for example `Domain/Prices/`.

| Part | Must have |
|---|---|
| A feature | One installer at most, and no other type directly in its folder |
| A plugin | One installer, and no other type directly in its folder |
| A slice | One handler or one hook. Validators do not count |
| A type in `Domain/Shared` | No field, property or event that can change |
| A command, a response | The kind `record` |
| A command | A response that implements `IResponse`, or `Unit` |
| A command or a request in a slice | One handler, in the same slice |
| The handler of a command or a request in a feature | Its message in the same slice |
| A hook | A name that ends with `Hook` |

- No rule counts the handlers of a message that is not in a slice, for example in a plugin. Put a message that a package handles there, for example a browser request of `ABox.Vsa.Blazor` in `Presenters`.
- In these tables, a response is a type that implements `IResponse`. If a response contains other types of the feature, put them in `Domain/Shared`.

An event can have many handlers. Each one goes in its own slice, also in another feature. A slice can own a command and its event, but the handler of the event goes in another slice. `Slices/Shared` is not a slice, so it needs no handler.

A type outside `Features/`, `Plugins/` and `Views/` gets no check. To get a finding for it, add this line to `.umpireconfig`: `umpire.architecture.default_unplaced_type = denied`. With this line, a type in a subfolder such as `Domain/Prices/` also gives a finding.

## Add rules of your own

Derive a class from `VsaArchitecture`, and put its name in `.umpireconfig`. Call `base` to keep the VSA rules.

```csharp
using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;
using ABox.Vsa.Rules;
using ABox.Vsa.Rules.Concepts;

public sealed class ShopArchitecture: VsaArchitecture
{
    protected override void DefineRules(RuleBook ruleBook)
    {
        base.DefineRules(ruleBook);
        ruleBook.For<Slice>().Denies<Infrastructure>();
    }
}
```

Override `DefinePlacement` in the same way to add or replace folders. Other features and plugins cannot use a folder that you add to a feature or a plugin.

## Limits

- Umpire has no rule for internal access.
- A slice can have subfolders. No rule examines them.
- The rules for views apply only to the folder `Views/` in the root of the app, for example `App/Views/`.
- No rule finds two plugins that use each other.
- No rule finds a feature that calls a method of a `Model` when a request of the plugin is necessary.
- An event with no handler gives the error `message.no_handler`.
- The kernel has no settings for a feature and no test helpers.
