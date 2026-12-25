using ABox.Vsa.Messages;

namespace ABox.Vsa.Blazor.Browser;

public abstract record JsRequest<TResponse>: Request<TResponse>
{
    public abstract string Function { get; }

    public virtual IReadOnlyList<object?> Arguments => [];
}
