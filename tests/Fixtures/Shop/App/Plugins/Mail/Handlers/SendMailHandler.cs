namespace Shop.App.Plugins.Mail.Handlers;

using Shop.App.Plugins.Mail.Infrastructure;

public sealed class SendMailHandler(MailClient client) {
    public MailClient Client => client;
}
