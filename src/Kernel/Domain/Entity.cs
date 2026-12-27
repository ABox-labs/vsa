using System.Text.Json.Serialization;

namespace ABox.Vsa.Domain;

public abstract class Entity<TId> where TId : notnull
{
    [JsonInclude]
    public TId Id { get; protected set; } = default!;
}
