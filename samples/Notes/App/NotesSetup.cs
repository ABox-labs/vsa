using ABox.Vsa;
using Microsoft.Extensions.DependencyInjection;

namespace Notes.App;

public static class NotesSetup
{
    public static IServiceCollection AddNotes(this IServiceCollection services)
    {
        return services.AddVsa(typeof(NotesSetup).Assembly);
    }
}
