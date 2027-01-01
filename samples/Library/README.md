# Library sample

This sample shows how a library gives a typed API with normal VSA slices. Read it before you make an app that other projects extend with their own types.

`Prose` checks each line of a text with a style guide. `Blog` uses `Prose`, writes its own style guide, and adds its own check.

```csharp
Lines.StartsWithCapital().ShorterThan(40),
Lines.WithoutWord("very").Or(Lines.ShorterThan(20)),
```

`ShorterThan` is from `Prose`, and `WithoutWord` is from `Blog`.

## Projects

| Folder | Job |
|---|---|
| `Steps/` | The source generator. It writes one step for each public record that derives from `Check` |
| `Prose/` | The library |
| `Blog/` | The consumer. It is the app that runs |

## Parts of a check

| Part | Place | Access |
|---|---|---|
| The message: a record with the parameters | `Slices/ShorterThan/ShorterThan.cs` | `public` |
| The logic: its handler | `Slices/ShorterThan/ShorterThanHandler.cs` | `internal` |
| The step: `ShorterThan(40)` | Generated from the message | `public` |

- `Check` derives from `Request<bool>`, so a check is a request. `CheckTextHandler` sends it through `IBus`.
- `Domain/Shared` has only the base types: `Check`, `LineRule`, `CheckGroup` and `StyleGuide`.
- To add a check, add a slice. No other file changes, in `Prose` or in a consumer.

## Run it

In `Blog/`, a `|` starts a new line of the text:

```bash
dotnet run -- checks check-text --text "A good line|this has no capital"
```

## Limits

- Umpire does not find a slice that names a check of another slice of its feature. So no rule keeps the checks out of `CheckTextHandler`.
- Umpire does not follow a generated step. `Domain` must not use a slice, but a style guide in `Domain` can call the step of a check.
- Each check goes through the bus. One send is about 1.5 µs and 3.6 KB of memory on the test machine. A direct call is about 0.015 µs.
- The generator has the namespace of `Check` as a constant, so it works only for this library.
