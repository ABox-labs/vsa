using ABox.Vsa.Messages;

namespace ABox.Vsa.Tests.Messages;

public sealed record OrderPlaced(List<string> Log): IntegrationEvent;
