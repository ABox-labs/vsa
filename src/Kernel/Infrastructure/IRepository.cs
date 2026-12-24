using ABox.Vsa.Domain;

namespace ABox.Vsa.Infrastructure;

public interface IRepository<T, TId> where T : Entity<TId> where TId : notnull
{
    Task<T?> GetAsync(TId id, CancellationToken cancellationToken);

    Task<IReadOnlyList<T>> ListAsync(Func<T, bool> where, CancellationToken cancellationToken);

    void Add(T entity);

    void Remove(T entity);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
