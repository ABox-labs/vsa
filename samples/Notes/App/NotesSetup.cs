using ABox.Vsa;
using Microsoft.Extensions.DependencyInjection;

namespace Notes.App;

public static class NotesSetup
{
    public static void Install(IServiceCollection services)
    {
        new VsaKernel().Install(services, typeof(NotesSetup).Assembly);
    }
}
