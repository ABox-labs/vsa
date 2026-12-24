using ABox.Vsa.Infrastructure;

namespace ABox.Vsa.Tests.Infrastructure;

public sealed class ReceiptFile(InMemoryStore<Receipt, int> store): InMemoryRepository<Receipt, int>(store);
