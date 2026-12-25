using ABox.Messages.Messages;

namespace ABox.Vsa.Blazor.Browser;

public sealed record OpenTab(string Url): JsRequest<Unit>
{
    public override string Function => "open";

    public override IReadOnlyList<object?> Arguments => [Url, "_blank", "noopener"];
}
