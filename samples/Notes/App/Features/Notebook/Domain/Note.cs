using ABox.Vsa.Domain;

namespace Notes.App.Features.Notebook.Domain;

public sealed class Note: Entity<Guid>
{
    public Note(Guid id, string text)
    {
        Id = id;
        Text = text;
    }

    public string Text
    {
        get;
    }
}
