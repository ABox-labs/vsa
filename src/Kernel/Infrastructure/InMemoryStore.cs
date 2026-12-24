using System.Collections.Concurrent;
using ABox.Vsa.Domain;

namespace ABox.Vsa.Infrastructure;

public sealed class InMemoryStore<T, TId> where T : Entity<TId> where TId : notnull
{
    public ConcurrentDictionary<TId, T> Entities { get; } = new();
}
