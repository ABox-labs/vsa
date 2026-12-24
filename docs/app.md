# App guide

This document gives the structure of a VSA app, how to make one, and the rules that Umpire checks. Read it before you make an app or change a rule. The full example is `samples/Notes`.

## Structure

```text
App/
  NotesSetup.cs                  installs VSA
  Features/<Feature>/
    <Feature>Module.cs           registers the services of the feature
    Domain/                      private to the feature
    Domain/Shared/               other modules can use it
    Infrastructure/              files, databases, other systems
    Slices/<Slice>/              one operation: command, handler, response
  Plugins/<Plugin>/
    <Plugin>Module.cs            registers the services of the plugin
    Contracts/  Handlers/        what other modules can use
    Domain/  Infrastructure/     private to the plugin
```

The class of a feature or a plugin derives from `Module`. Modules install in the order of their full names, so do not depend on the order.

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
     "setup": "Notes.App.NotesSetup.Install",
     "discovery": { "groupRoot": "Notes.App.Features" }
   }
   ```

3. Install VSA in the setup method:

   ```csharp
   public static void Install(IServiceCollection services)
   {
       new VsaKernel().Install(services, typeof(NotesSetup).Assembly);
   }
   ```

   To add services for the full app, derive a class from `VsaKernel` and override `Configure`.

4. Run an operation: `dotnet run -- notebook create-note --text hello`.

## Repositories

`IRepository<T, TId>` keeps its entities in memory if the app registers nothing. `Add` and `Remove` apply at `SaveChangesAsync`. To keep the entities after the app stops, implement `IRepository`, and register it in the module of the feature:

```csharp
services.AddScoped<IRepository<Note, Guid>, NoteFile>();
```

## Messages

- An `ICommand<T>` that has a handler is an operation: each host can call it.
- An `IMessage<T>` is internal: only code in the app can send it, through `IBus`.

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
| A feature | Another feature, except its `Domain/Shared` |
| A feature | The `Infrastructure`, the private `Domain` and the module class of a plugin |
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

- Umpire selects a type by its folder. It has no rule for the number of handlers of a message, and none for internal access.
- The kernel has no module settings, presenters, views or test helpers.
