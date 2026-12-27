using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using ABox.Messages.Messages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace ABox.Vsa.Blazor.Browser;

public sealed class JsRequestHandler<TResponse>(IServiceProvider services): Handler<JsRequest<TResponse>, TResponse>
{
    public override async Task<Result<TResponse>> HandleAsync(IEnvelope<JsRequest<TResponse>> envelope)
    {
        JsRequest<TResponse> request = envelope.Message;
        if(services.GetService<IJSRuntime>() is not { } js)
        {
            return new Error("js.no_runtime", $"{request.GetType().Name} needs a browser, and this host has none. Send it from a view.");
        }
        try
        {
            return await InvokeAsync(js, request, envelope.Cancellation);
        }
        catch(Exception e) when(IsJsFailure(e, envelope.Cancellation))
        {
            return new Error("js.failed", $"{request.GetType().Name} failed in the function {request.Function}: {e.Message}");
        }
        catch(InvalidOperationException e)
        {
            return new Error("js.not_ready", $"{request.GetType().Name} cannot call the browser before the view is interactive: {e.Message}");
        }
    }

    private static async Task<TResponse> InvokeAsync(IJSRuntime js, JsRequest<TResponse> request, CancellationToken cancellationToken)
    {
        object?[] arguments = [.. request.Arguments];
        if(typeof(TResponse) == typeof(Unit))
        {
            await js.InvokeVoidAsync(request.Function, cancellationToken, arguments);
            return (TResponse)(object)Unit.Value;
        }
        return await js.InvokeAsync<TResponse>(request.Function, cancellationToken, arguments);
    }

    private static bool IsJsFailure(Exception exception, CancellationToken cancellationToken)
    {
        return exception is JSException or JSDisconnectedException
            || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested);
    }
}
