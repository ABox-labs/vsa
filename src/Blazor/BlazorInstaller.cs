using ABox.Composition.Installers;
using ABox.Vsa.Blazor.Circuits;
using ABox.Vsa.Blazor.Views;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa.Blazor;

public sealed class BlazorInstaller: Installer
{
    protected override void Install(InstallContext context)
    {
        context.Services.AddRazorComponents().AddInteractiveServerComponents();
        context.Services.AddScoped<CircuitHandler, CircuitScope>();
        context.Services.AddSingleton<IStartupFilter, ViewEndpoints>();
    }
}
