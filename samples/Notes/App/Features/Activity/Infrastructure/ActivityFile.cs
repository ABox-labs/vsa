namespace Notes.App.Features.Activity.Infrastructure;

public sealed class ActivityFile
{
    private const string Path = "activity.log";

    public Task AddAsync(string line, CancellationToken cancellationToken)
    {
        return File.AppendAllLinesAsync(Path, [line], cancellationToken);
    }

    public async Task<IReadOnlyList<string>> ReadAsync(CancellationToken cancellationToken)
    {
        return File.Exists(Path) ? await File.ReadAllLinesAsync(Path, cancellationToken) : [];
    }
}
