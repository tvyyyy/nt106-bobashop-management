using BobaShop.Domain.Entities;
using BobaShop.Domain.Enums;

namespace BobaShop.Application.Services;

public sealed class SizePricingOptions
{
    public decimal S { get; init; }
    public decimal M { get; init; }
    public decimal L { get; init; }
}

public sealed class OrderPriceCalculator(SizePricingOptions sizes)
{
    public decimal UnitPrice(decimal basePrice, DrinkSize size) => basePrice + (size switch
    {
        DrinkSize.S => sizes.S, DrinkSize.M => sizes.M, DrinkSize.L => sizes.L,
        _ => throw new ArgumentOutOfRangeException(nameof(size))
    });

    public void UpdateTotals(Order order)
    {
        order.TotalAmount = order.OrderDetails.Sum(line =>
            (line.UnitPrice + line.OrderDetailToppings.Sum(t => t.Price)) * line.Quantity);
        order.FinalAmount = order.TotalAmount - order.DiscountAmount;
    }
}
