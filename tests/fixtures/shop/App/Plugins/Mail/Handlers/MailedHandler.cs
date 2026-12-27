using ABox.Messages.Handlers;
using ABox.Messages.Messages;

namespace Shop.App.Plugins.Mail.Handlers;

public abstract class MailedHandler<TMessage, TResponse>: Handler<TMessage, TResponse> where TMessage : class, IMessage<TResponse>
{
}
