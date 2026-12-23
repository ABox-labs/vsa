namespace Shop.App.Plugins.Audit.Domain;

using Shop.App.Features.Orders.Domain.Shared;

// Broken: a plugin uses a feature.
public sealed record AuditEntry(OrderId Order);
