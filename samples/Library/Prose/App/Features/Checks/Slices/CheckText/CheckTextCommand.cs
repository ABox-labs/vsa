using System.ComponentModel;
using ABox.Messages.Messages;

namespace Prose.App.Features.Checks.Slices.CheckText;

[Description("Gives the lines of a text that do not obey the style guide.")]
public sealed record CheckTextCommand(string Text): Command<CheckTextResponse>
{
    public override string Key => "checks/check-text";

    public override Effect Effect => Effect.Read;
}
