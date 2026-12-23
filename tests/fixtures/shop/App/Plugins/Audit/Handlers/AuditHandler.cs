using Shop.App.Plugins.Mail.Infrastructure;

namespace Shop.App.Plugins.Audit.Handlers;

public sealed class AuditHandler(MailClient client)
{
    public override string? ToString()
    {
        return client.ToString();
    }
}
