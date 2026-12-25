using ABox.Composition;
using ABox.Composition.Microsoft;
using ABox.Composition.Scopes;
using ABox.Serialization.Converters;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa.Tests.Infrastructure;

public sealed class JsonFileRepositoryTests
{
    private string folder = "";

    [SetUp]
    public void MakeFolderName()
    {
        folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
    }

    [TearDown]
    public void DeleteFolder()
    {
        if(Directory.Exists(folder))
        {
            Directory.Delete(folder, true);
        }
    }

    [Test]
    public async Task Entity_is_there_after_a_restart()
    {
        using(OwnedScope first = App())
        {
            await Save(Repository(first), Order.Of("a/../b", 7));
        }
        using OwnedScope second = App();

        Order? order = await Repository(second).GetAsync("a/../b", CancellationToken.None);

        using(Assert.EnterMultipleScope())
        {
            Assert.That(order?.Id, Is.EqualTo("a/../b"));
            Assert.That(order?.Total, Is.EqualTo(7));
            Assert.That(Directory.GetFiles(folder), Has.Length.EqualTo(1));
        }
    }

    [Test]
    public async Task Other_repository_sees_changes_only_after_save()
    {
        using OwnedScope app = App();
        await Save(Repository(app), Order.Of("a", 1));
        OrderRepository writer = Repository(app);
        OrderRepository reader = Repository(app);
        writer.Add(Order.Of("a", 2));

        Order? before = await reader.GetAsync("a", CancellationToken.None);
        await writer.SaveChangesAsync(CancellationToken.None);
        Order? after = await reader.GetAsync("a", CancellationToken.None);

        using(Assert.EnterMultipleScope())
        {
            Assert.That(before?.Total, Is.EqualTo(1));
            Assert.That(after?.Total, Is.EqualTo(2));
        }
    }

    [Test]
    public async Task Save_removes_entity()
    {
        using OwnedScope app = App();
        OrderRepository repository = Repository(app);
        Order order = Order.Of("a", 1);
        await Save(repository, order);

        repository.Remove(order);
        await repository.SaveChangesAsync(CancellationToken.None);

        using(Assert.EnterMultipleScope())
        {
            Assert.That(await repository.GetAsync("a", CancellationToken.None), Is.Null);
            Assert.That(await repository.ListAsync(_ => true, CancellationToken.None), Is.Empty);
        }
    }

    [Test]
    public async Task Saves_at_the_same_time_keep_all_entities()
    {
        using OwnedScope first = App();

        await Task.WhenAll(Enumerable.Range(0, 50).Select(number =>
            Task.Run(() => Save(Repository(first), Order.Of($"{number % 10}", number)))));

        using OwnedScope second = App();
        Assert.That(await Repository(second).ListAsync(_ => true, CancellationToken.None), Has.Count.EqualTo(10));
    }

    [TestCase("{", "valid Order")]
    [TestCase("""{ "total": 1 }""", "ID")]
    [TestCase("""{ "id": "b" }""", "ID")]
    public void File_with_wrong_content_is_an_error(string text, string message)
    {
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "a.json"), text);
        using OwnedScope app = App();
        OrderRepository repository = Repository(app);

        Assert.That(
            () => repository.GetAsync("a", CancellationToken.None),
            Throws.TypeOf<InvalidDataException>().With.Message.Contains(message));
    }

    private static OwnedScope App()
    {
        return new CompositionRoot().Detect(typeof(JsonFileRepositoryTests).Assembly).Build(new MicrosoftBridge());
    }

    private static Task Save(OrderRepository repository, Order order)
    {
        repository.Add(order);
        return repository.SaveChangesAsync(CancellationToken.None);
    }

    private OrderRepository Repository(OwnedScope app)
    {
        return new OrderRepository(app.Services.GetRequiredService<ISerializer>(), folder);
    }
}
