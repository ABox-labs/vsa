namespace ABox.Vsa.Blazor.Browser;

public sealed record ReadLocal(string Name): JsRequest<string?>
{
    public override string Function => "localStorage.getItem";

    public override IReadOnlyList<object?> Arguments => [Name];
}
