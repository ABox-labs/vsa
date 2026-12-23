using Shop.App.Plugins.Mail.Infrastructure;

namespace Shop.App.Plugins.Mail.Handlers;

public sealed class SendMailHandler(MailClient client)
{
    public MailClient Client => client;
}
