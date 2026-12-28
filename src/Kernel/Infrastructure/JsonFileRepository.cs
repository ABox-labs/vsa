using ABox.Serialization.Converters;
using ABox.Vsa.Domain;

namespace ABox.Vsa.Infrastructure;

public class JsonFileRepository<T, TId>(ISerializer serializer, string? folder = null): IRepository<T, TId>
    where T : Entity<TId>
    where TId : notnull
{
    private readonly JsonFolder<T, TId> files = JsonFolder<T, TId>.Of(serializer, folder ?? Path.Combine("Data", typeof(T).FullName!));
    private readonly Dictionary<TId, T?> changes = new();

    public Task<T?> GetAsync(TId id, CancellationToken cancellationToken)
    {
        return files.GetAsync(id, cancellationToken);
    }

    public async Task<IReadOnlyList<T>> ListAsync(Func<T, bool> where, CancellationToken cancellationToken)
    {
        return [.. (await files.ListAsync(cancellationToken).ConfigureAwait(false)).Where(where)];
    }

    public void Add(T entity)
    {
        changes[entity.Id] = entity;
    }

    public void Remove(T entity)
    {
        changes[entity.Id] = null;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await files.SaveAsync(changes, cancellationToken).ConfigureAwait(false);
        changes.Clear();
    }
}
