namespace OceanaAura.Web.Models.BuyVM;

public sealed class CheckoutPrice
{
    private readonly bool _applyTax;
    private readonly bool _taxDelivery;

    public CheckoutPrice(decimal subtotal, decimal delivery, string? region, bool taxDelivery = true)
    {
        _applyTax = region == "United Arab Emirates";
        _taxDelivery = taxDelivery;
        Subtotal = subtotal;
        Delivery = delivery;
    }

    public decimal Subtotal { get; }
    public decimal Delivery { get; }
    public decimal Tax => TaxFor(Subtotal);
    public decimal Total => TotalFor(Subtotal);

    public decimal TotalFor(decimal subtotal) => subtotal + Delivery + TaxFor(subtotal);
    private decimal TaxFor(decimal subtotal) => _applyTax
        ? Math.Round((subtotal + (_taxDelivery ? Delivery : 0m)) * 0.05m, 2, MidpointRounding.AwayFromZero)
        : 0m;

    public static CheckoutPrice ForCart(IReadOnlyList<OrderSummary> items, string? region, decimal? delivery = null) =>
        new(items.Sum(item => item.SubTotal), items.Count == 0 ? 0m : delivery ?? items[0].deliveryFee, region);
}
