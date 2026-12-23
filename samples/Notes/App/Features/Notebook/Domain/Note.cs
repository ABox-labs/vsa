namespace Notes.App.Features.Notebook.Domain;

using ABox.Vsa;

public sealed class Note : Entity<Guid> {
    public Note(Guid id, string text) {
        Id = id;
        Text = text;
    }

    public string Text { get; }
}
