namespace Notes.App;

using ABox.Vsa;
using Microsoft.Extensions.DependencyInjection;

public static class NotesSetup {
    public static IServiceCollection AddNotes(this IServiceCollection services) => services.AddModules(typeof(NotesSetup).Assembly);
}
