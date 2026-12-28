# App guide

This document gives the structure of a VSA app, how to make one, and the rules that Umpire checks. Read it before you make an app or change a rule. The full example is `samples/Notes`.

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
    Domain/  Infrastructure/     private to the plugin
  Views/                         the Blazor components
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
| `Command<T>` | A host, or code in the app | One, and it gives a response |
| `Request<T>` | Code in the app | One, and it gives a response |
| `IntegrationEvent` | Code in the app | One or more, with no response |

- A handler derives from `Handler<TMessage, TResponse>`. The handler of an event derives from `Handler<TMessage>`.
- Send each message through `IBus`:

  ```csharp
  public sealed record NoteCreated(Guid Id): IntegrationEvent;

  Result sent = await bus.Send(new NoteCreated(note.Id), envelope.Cancellation);
  ```

- Put a message in the slice that owns it. Another feature uses only the requests and the events of a feature.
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
- `Run` sets `Busy` and `Error` of an `OpState`, and tells the view.
- End a handler with `Show()`, so that the view shows the change.
- An event reaches the presenters of its scope and of each scope that called `JoinRouter()`, for example each open browser tab. All other handlers run one time, in the scope of the sender.
- A command and its event can bring the same change. Make the handler safe for that, for example replace by ID.

## Views

`ABox.Vsa.Blazor` shows presenters in Blazor components that run on the server. The app stays a library, and AppHost generates the web project.

1. Change the SDK of the project to `Microsoft.NET.Sdk.Razor`, and add the package:

   ```xml
   <Project Sdk="Microsoft.NET.Sdk.Razor">
     <Sdk Name="ABox.AppHost.Wrapper" Version="<version>" />
     <PropertyGroup>
       <TargetFramework>net10.0</TargetFramework>
     </PropertyGroup>
     <ItemGroup>
       <PackageReference Include="ABox.Vsa.Blazor" Version="<version>" />
     </ItemGroup>
   </Project>
   ```

2. Add the host `Web` to `apphost.json`. If the app has more hosts, set `APPHOST_HOST=Web` to start this one.
3. Put the components in `App/Views/`. The page root inherits `ViewsRoot`, and an app has one:

   ```razor
   @inherits ViewsRoot
   <!DOCTYPE html>
   <html>
   <head><base href="/" /></head>
   <body>
       <Routes @rendermode="InteractiveServer" />
       <script src="_framework/blazor.web.js"></script>
   </body>
   </html>
   ```

   `Routes` is the component with the `Router` of Blazor. `_Imports.razor` needs these lines:

   ```razor
   @using Microsoft.AspNetCore.Components.Routing
   @using Microsoft.AspNetCore.Components.Web
   @using static Microsoft.AspNetCore.Components.Web.RenderMode
   @using ABox.Vsa.Blazor.Views
   ```

4. A page injects the presenter and gives it to its components. A component of one presenter inherits `PresenterComponent<T>`:

   ```razor
   @inherits PresenterComponent<NotebookPresenter>
   <button disabled="@Presenter.Create.Busy" @onclick="@(() => Presenter.CreateAsync("hello"))">Add</button>
   ```

   A component of more presenters inherits `PresenterWatcher` and calls `Watch(first, second)`.

5. To publish, use the generated project: `dotnet publish obj/host/<App>.Host.csproj -o out`. The output also contains the `.json` files of the project folder, so keep the data of the app in another folder.

If you write the web project yourself, use `Microsoft.NET.Sdk.Web`, and set `RequiresAspNetWebAssets` to `true`.

To call the browser, send a request through `IBus`: `AskConfirm`, `CopyText`, `OpenTab`, `ReadLocal` or `WriteLocal`. For another function, derive a record from `JsRequest<T>`. Outside a view, the result is an error.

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
| A plugin | A feature |
| A plugin | The same private parts of another plugin |
| A folder of a feature or a plugin | An installer, also the one of its own module |
| `Domain` | `Infrastructure`, `Slices`, `Slices/Shared`, `Presenters`, `Contracts`, `Handlers` |
| `Domain/Shared` | The other types of `Domain` |
| `Infrastructure` | `Slices`, `Slices/Shared`, `Presenters`, `Handlers` |
| `Slices`, `Slices/Shared` | `Presenters` |
| `Presenters`, `Contracts` | The private `Domain`, `Infrastructure`, `Handlers` |
| `Views` | The private `Domain`, `Infrastructure` |
| A feature | A pipeline or a behavior of its own. A handler and a presenter are permitted |

A feature or a plugin has no other folders than the ones in the structure. `Domain`, `Domain/Shared`, `Slices/Shared`, `Infrastructure`, `Presenters`, `Contracts`, `Handlers` and `Views` can have subfolders, for example `Domain/Prices/`.

| Part | Must have |
|---|---|
| A feature | One installer at most, and no other type directly in its folder |
| A plugin | One installer, and no other type directly in its folder |
| A slice | One handler or more, all for one kind of message: commands, requests or events |
| A type in `Domain/Shared` | No field, property or event that can change |
| A command | The kind `record` |
| A command or a request | One handler, in the slice of the message |

- The rule for the number of handlers skips a message that a package handles, for example a record that derives from `JsRequest<T>`.
- A response is the response type of a request in the same namespace. If a response contains other types of the feature, put them in `Domain/Shared`.

A slice can own a command and its event, but the handler of the event goes in another slice. `Slices/Shared` is not a slice, so it needs no handler.

A type outside `Features/`, `Plugins/` and `Views/` gets no check. To get a finding for it, add this line to `.umpireconfig`: `umpire.architecture.default_unplaced_type = denied`.

## Add rules of your own

Derive a class from `VsaArchitecture`, and put its name in `.umpireconfig`. Call `base` to keep the VSA rules.

```csharp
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
- An event with no handler gives the error `message.no_handler`.
- The kernel has no settings for a feature and no test helpers.
