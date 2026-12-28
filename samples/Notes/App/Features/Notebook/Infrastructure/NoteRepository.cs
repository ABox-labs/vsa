using ABox.Serialization.Converters;
using ABox.Vsa.Infrastructure;
using Notes.App.Features.Notebook.Domain;

namespace Notes.App.Features.Notebook.Infrastructure;

public sealed class NoteRepository(ISerializer serializer): JsonFileRepository<Note, Guid>(serializer, "Data/Notes");
