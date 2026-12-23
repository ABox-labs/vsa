using System.Text.Json;
using ABox.Vsa.Infrastructure;
using Notes.App.Features.Notebook.Domain;

namespace Notes.App.Features.Notebook.Infrastructure;

public sealed class NoteFile: IRepository<Note, Guid>
{
    private const string Path = "notes.json";

    private List<Note>? notes;

    private List<Note> Notes => notes ??= File.Exists(Path) ? JsonSerializer.Deserialize<List<Note>>(File.ReadAllText(Path))! : [];

    public Task<Note?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        return Task.FromResult(Notes.Find(note => note.Id == id));
    }

    public Task<IReadOnlyList<Note>> ListAsync(Func<Note, bool> where, CancellationToken cancellationToken)
    {
        return Task.FromResult<IReadOnlyList<Note>>([.. Notes.Where(where)]);
    }

    public void Add(Note entity)
    {
        Notes.Add(entity);
    }

    public void Remove(Note entity)
    {
        Notes.Remove(entity);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return File.WriteAllTextAsync(Path, JsonSerializer.Serialize(Notes), cancellationToken);
    }
}
