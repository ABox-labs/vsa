using ABox.Vsa.Modules;
using Microsoft.Extensions.DependencyInjection;
using Notes.App.Features.Activity.Infrastructure;

namespace Notes.App.Features.Activity;

public sealed class ActivityModule: Module
{
    protected override void Configure(IServiceCollection services)
    {
        services.AddScoped<ActivityFile>();
    }
}
