using Shop.App.Features.Orders.Domain.Shared;

namespace Shop.App.Plugins.Audit.Domain;

public sealed record AuditEntry(OrderId Order);
