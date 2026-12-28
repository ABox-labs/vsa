using ABox.Vsa.Infrastructure;

namespace ABox.Vsa.Tests.Infrastructure;

public sealed class InMemoryRepositoryTests
{
    [Test]
    public async Task Other_repository_sees_changes_only_after_save()
    {
        InMemoryRepository<Invoice, int> writer = new();
        InMemoryRepository<Invoice, int> reader = new();
        writer.Add(new Invoice(1));

        Invoice? before = await reader.GetAsync(1, CancellationToken.None);
        await writer.SaveChangesAsync(CancellationToken.None);
        Invoice? after = await reader.GetAsync(1, CancellationToken.None);

        using(Assert.EnterMultipleScope())
        {
            Assert.That(before, Is.Null);
            Assert.That(after, Is.Not.Null);
        }
    }

    [Test]
    public async Task Save_removes_entity()
    {
        Invoice invoice = new(2);
        InMemoryRepository<Invoice, int> repository = new();
        repository.Add(invoice);
        await repository.SaveChangesAsync(CancellationToken.None);

        repository.Remove(invoice);
        await repository.SaveChangesAsync(CancellationToken.None);

        Assert.That(await repository.ListAsync(found => found.Id == 2, CancellationToken.None), Is.Empty);
    }
}
