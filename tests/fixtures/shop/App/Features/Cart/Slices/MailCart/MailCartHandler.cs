using Shop.App.Plugins.Mail.Infrastructure;

namespace Shop.App.Features.Cart.Slices.MailCart;

public sealed class MailCartHandler(MailClient client)
{
    public override string? ToString()
    {
        return client.ToString();
    }
}
