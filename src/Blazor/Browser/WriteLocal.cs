using ABox.Messages.Messages;

namespace ABox.Vsa.Blazor.Browser;

public sealed record WriteLocal(string Name, string Value): JsRequest<Unit>
{
    public override string Function => "localStorage.setItem";

    public override IReadOnlyList<object?> Arguments => [Name, Value];
}
