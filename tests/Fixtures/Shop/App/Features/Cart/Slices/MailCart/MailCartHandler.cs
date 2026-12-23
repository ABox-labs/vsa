namespace Shop.App.Features.Cart.Slices.MailCart;

using Shop.App.Plugins.Mail.Infrastructure;

// Broken: a feature uses the infrastructure of a plugin.
public sealed class MailCartHandler(MailClient client) {
    public override string? ToString() => client.ToString();
}
