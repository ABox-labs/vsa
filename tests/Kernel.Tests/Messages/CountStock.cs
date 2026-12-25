using ABox.Vsa.Messages;

namespace ABox.Vsa.Tests.Messages;

public sealed record CountStock(string Product): Request<int>;
