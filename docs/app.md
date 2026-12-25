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
    Presenters/                  the state that a view shows
  Plugins/<Plugin>/
    <Plugin>Installer.cs         registers the services of the plugin
    Contracts/  Handlers/        what other modules can use
    Domain/  Infrastructure/     private to the plugin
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
           context.Scoped<IRepository<Note, Guid>, NoteFile>();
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
    .UseContainer(new MicrosoftBridge())
    .Build();
await using OwnedScope scope = root.CreateChild();

Result<ListNotesResponse> notes = await scope.Services.GetRequiredService<IBus>().Send(new ListNotesCommand());
```

## Repositories

`IRepository<T, TId>` keeps its entities in memory if the app registers nothing. `Add` and `Remove` apply at `SaveChangesAsync`. To keep the entities after the app stops, implement `IRepository`, and register it in the installer of the feature.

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

`ABox.Vsa.Blazor` shows presenters in Blazor components that run on the server. The app must be a web project, because the project that AppHost generates has no script of Blazor.

1. Make a project with the web SDK and the SDK of AppHost:

   ```xml
   <Project Sdk="Microsoft.NET.Sdk.Web">
     <Sdk Name="ABox.AppHost.Sdk" Version="<version>" />
     <PropertyGroup>
       <TargetFramework>net10.0</TargetFramework>
     </PropertyGroup>
     <ItemGroup>
       <PackageReference Include="ABox.Vsa.Blazor" Version="<version>" />
     </ItemGroup>
   </Project>
   ```

2. Add the host `Web` to `apphost.json`.
3. Add `Program.cs`: `return await ABox.AppHost.AppBuilder.Create(args).Run();`
4. Put the components in `Views/`. The page root inherits `ViewsRoot`, and an app has one:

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

5. A page injects the presenter and gives it to its components. A component of one presenter inherits `PresenterComponent<T>`:

   ```razor
   @inherits PresenterComponent<NotebookPresenter>
   <button disabled="@Presenter.Create.Busy" @onclick="@(() => Presenter.CreateAsync("hello"))">Add</button>
   ```

   A component of more presenters inherits `PresenterWatcher` and calls `Watch(first, second)`.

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
| A feature | The private `Domain`, the `Infrastructure` and the installer of another feature |
| A feature | The `Infrastructure`, the private `Domain` and the installer of a plugin |
| A plugin | A feature |
| A plugin | The same private parts of another plugin |
| `Domain` | `Infrastructure`, `Slices`, `Handlers` |
| `Domain/Shared` | The other types of `Domain` |
| `Infrastructure` | `Slices`, `Handlers` |

A feature or a plugin has no other folders than the ones in the structure.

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

Override `DefinePlacement` in the same way to add or replace folders.

## Limits

- Umpire selects a type by its folder. So the rules permit the use of each type in a slice of another feature, also commands.
- `Presenters` has a place, but no rules of its own.
- Umpire has no rule for the number of handlers of a message, and none for internal access.
- An event with no handler gives the error `message.no_handler`.
- The kernel has no settings for a feature and no test helpers.
