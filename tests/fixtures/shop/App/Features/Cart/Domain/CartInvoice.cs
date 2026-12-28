using Shop.App.Plugins.Mail.Contracts;

namespace Shop.App.Features.Cart.Domain;

public sealed record CartInvoice(SendMail Mail);
