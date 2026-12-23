namespace Shop.App.Plugins.Audit.Handlers;

using Shop.App.Plugins.Mail.Infrastructure;

// Broken: a plugin uses the infrastructure of another plugin.
public sealed class AuditHandler(MailClient client) {
    public override string? ToString() => client.ToString();
}
