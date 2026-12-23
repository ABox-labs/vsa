using System.ComponentModel;
using ABox.Messages.Contracts;

namespace Notes.App.Features.Activity.Slices.ListActivity;

[Description("Lists what occurred in the app.")]
public sealed record ListActivityCommand: ICommand<ListActivityResponse>
{
    public static Effect Effect => Effect.Read;
}
