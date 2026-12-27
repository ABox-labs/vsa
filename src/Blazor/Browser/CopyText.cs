using ABox.Messages.Messages;

namespace ABox.Vsa.Blazor.Browser;

public sealed record CopyText(string Text): JsRequest<Unit>
{
    public override string Function => "navigator.clipboard.writeText";

    public override IReadOnlyList<object?> Arguments => [Text];
}
