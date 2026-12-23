using ABox.Vsa.Domain;

namespace ABox.Vsa.Tests.Infrastructure;

public sealed class Invoice: Entity<int>
{
    public Invoice(int id)
    {
        Id = id;
    }
}
