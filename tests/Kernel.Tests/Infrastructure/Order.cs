using System.Text.Json.Serialization;
using ABox.Vsa.Domain;

namespace ABox.Vsa.Tests.Infrastructure;

public sealed class Order: Entity<string>
{
    [JsonConstructor]
    private Order()
    {
    }

    [JsonInclude]
    public int Total { get; private set; }

    public static Order Of(string id, int total)
    {
        return new Order { Id = id, Total = total };
    }
}
