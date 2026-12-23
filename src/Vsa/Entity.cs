namespace ABox.Vsa;

public abstract class Entity<TId> where TId : notnull {
    public TId Id { get; protected init; } = default!;
}
