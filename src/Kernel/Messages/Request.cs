using ABox.Messages.Messages;

namespace ABox.Vsa.Messages;

public abstract record Request<TResponse>: Message<TResponse>;
