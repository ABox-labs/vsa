using System.Reflection;
using ABox.Types.Scan;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.StaticWebAssets;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ABox.Vsa.Blazor.Views;

internal sealed class ViewEndpoints(TypesOf types): IStartupFilter
{
    private static readonly MethodInfo mapRoot = typeof(ViewEndpoints).GetMethod(nameof(MapRoot), BindingFlags.NonPublic | BindingFlags.Static)!;

    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
    {
        return app =>
        {
            if(FindRoot() is Type root)
            {
                MapViews(app, root);
            }
            next(app);
        };
    }

    private Type? FindRoot()
    {
        Type[] roots = [.. types.Declared.Where(type => typeof(ViewsRoot).IsAssignableFrom(type))];
        return roots.Length < 2 ? roots.FirstOrDefault() : throw new InvalidOperationException(
            $"The app has {roots.Length} views roots: {string.Join(", ", roots.Select(type => type.FullName))}. "
            + "Keep one component that inherits ViewsRoot.");
    }

    private static void MapViews(IApplicationBuilder app, Type root)
    {
        UseBuildAssets(app.ApplicationServices);
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAntiforgery();
        app.UseEndpoints(endpoints => mapRoot.MakeGenericMethod(root).Invoke(null, [endpoints]));
    }

    private static void UseBuildAssets(IServiceProvider services)
    {
        IWebHostEnvironment environment = services.GetRequiredService<IWebHostEnvironment>();
        if(!environment.IsDevelopment())
        {
            StaticWebAssetsLoader.UseStaticWebAssets(environment, services.GetRequiredService<IConfiguration>());
        }
    }

    private static void MapRoot<TRoot>(IEndpointRouteBuilder endpoints) where TRoot : ViewsRoot
    {
        endpoints.MapRazorComponents<TRoot>().AddInteractiveServerRenderMode();
    }
}
