using ABox.Vsa.Messages;
using Shop.App.Plugins.Mail.Model;

namespace Shop.App.Plugins.Mail.Contracts;

public sealed record MailArrived(Mailbox Mailbox): IntegrationEvent;
