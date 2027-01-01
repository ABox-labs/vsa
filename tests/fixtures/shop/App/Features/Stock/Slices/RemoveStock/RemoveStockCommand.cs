using ABox.Messages.Messages;
using Shop.App.Features.Stock.Domain;

namespace Shop.App.Features.Stock.Slices.RemoveStock;

public sealed record RemoveStockCommand(StockItem Item): Command<Unit>;
