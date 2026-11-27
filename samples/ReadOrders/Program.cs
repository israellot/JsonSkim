using System.Text.Json.Serialization;
using IsraelLot.SimdJson;

ReadOnlySpan<byte> payload = """
    {"batch":"example","orders":[{"id":42,"items":[1,2,3]},{"id":93,"items":[]}]}
    """u8;

var batch = OrdersContext.DeserializeOrderBatch(payload)!;
foreach (var order in batch.Orders)
    Console.WriteLine(order.Id);

[SimdJsonSerializable(typeof(OrderBatch))]
internal static partial class OrdersContext { }

internal sealed class OrderBatch
{
    [JsonPropertyName("orders")] public List<Order> Orders { get; set; } = [];
}

internal sealed class Order
{
    [JsonPropertyName("id")] public long Id { get; set; }
}
