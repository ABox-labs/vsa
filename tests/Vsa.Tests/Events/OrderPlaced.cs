using ABox.Messages.Contracts;

namespace ABox.Vsa.Tests.Events;

public sealed record OrderPlaced(List<string> Log): IEvent;
