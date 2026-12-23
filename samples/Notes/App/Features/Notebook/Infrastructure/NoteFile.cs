namespace Notes.App.Features.Notebook.Infrastructure;

using System.Text.Json;
using ABox.Vsa;
using Notes.App.Features.Notebook.Domain;

// Keeps the notes in the file notes.json of the current folder.
public sealed class NoteFile : IRepository<Note, Guid> {
    const string Path = "notes.json";

    List<Note>? notes;

    List<Note> Notes => notes ??= File.Exists(Path) ? JsonSerializer.Deserialize<List<Note>>(File.ReadAllText(Path))! : [];

    public Task<Note?> GetAsync(Guid id, CancellationToken ct) => Task.FromResult(Notes.Find(note => note.Id == id));

    public Task<IReadOnlyList<Note>> ListAsync(Func<Note, bool> where, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<Note>>([.. Notes.Where(where)]);

    public void Add(Note entity) => Notes.Add(entity);

    public void Remove(Note entity) => Notes.Remove(entity);

    public Task SaveChangesAsync(CancellationToken ct) => File.WriteAllTextAsync(Path, JsonSerializer.Serialize(Notes), ct);
}
