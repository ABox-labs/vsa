namespace ABox.Vsa.Blazor.Browser;

public sealed record AskConfirm(string Text): JsRequest<bool>
{
    public override string Function => "confirm";

    public override IReadOnlyList<object?> Arguments => [Text];
}
