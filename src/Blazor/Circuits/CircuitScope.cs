using ABox.Messages.Bus.Scopes;
using Microsoft.AspNetCore.Components.Server.Circuits;

namespace ABox.Vsa.Blazor.Circuits;

internal sealed class CircuitScope(ScopeContext scopeContext, IServiceProvider services): CircuitHandler
{
    public override Task OnCircuitOpenedAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        scopeContext.Context ??= SynchronizationContext.Current;
        services.JoinRouter();
        return Task.CompletedTask;
    }
}
