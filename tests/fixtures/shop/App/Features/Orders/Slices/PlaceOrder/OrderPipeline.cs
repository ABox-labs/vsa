using ABox.Messages.Pipelines;

namespace Shop.App.Features.Orders.Slices.PlaceOrder;

public sealed class OrderPipeline(PipelineBuilder builder)
{
    public override string? ToString()
    {
        return builder.ToString();
    }
}
