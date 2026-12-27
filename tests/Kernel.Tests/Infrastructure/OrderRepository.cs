using ABox.Serialization.Converters;
using ABox.Vsa.Infrastructure;

namespace ABox.Vsa.Tests.Infrastructure;

public sealed class OrderRepository(ISerializer serializer, string folder): JsonFileRepository<Order, string>(serializer, folder);
