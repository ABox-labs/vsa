using System.Collections.Concurrent;
using ABox.Vsa.Domain;

namespace ABox.Vsa.Infrastructure;

public class InMemoryRepository<T, TId>: IRepository<T, TId>
    where T : Entity<TId>
    where TId : notnull
{
    private static readonly ConcurrentDictionary<TId, T> saved = new();

    private readonly Dictionary<TId, T?> changes = new();

    public Task<T?> GetAsync(TId id, CancellationToken cancellationToken)
    {
        return Task.FromResult(saved.TryGetValue(id, out T? entity) ? entity : null);
    }

    public Task<IReadOnlyList<T>> ListAsync(Func<T, bool> where, CancellationToken cancellationToken)
    {
        return Task.FromResult<IReadOnlyList<T>>([.. saved.Values.Where(where)]);
    }

    public void Add(T entity)
    {
        changes[entity.Id] = entity;
    }

    public void Remove(T entity)
    {
        changes[entity.Id] = null;
    }

    public virtual Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        foreach(KeyValuePair<TId, T?> change in changes)
        {
            if(change.Value is null)
            {
                saved.TryRemove(change.Key, out _);
            }
            else
            {
                saved[change.Key] = change.Value;
            }
        }
        changes.Clear();
        return Task.CompletedTask;
    }
}
