using Shop.App.Features.Cart.Infrastructure;

namespace Shop.App.Features.Cart.Domain;

public sealed class CartRules(CartStore store)
{
    public override string? ToString()
    {
        return store.ToString();
    }
}
